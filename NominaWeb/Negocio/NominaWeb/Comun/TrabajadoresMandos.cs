using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class TrabajadoresMandos
    {
        #region get/set
        public int Id { get; set; }
        public int Mand_id { get; set; }
        public int Div1_id { get; set; }
        public string Nombre { get; set; }
        public string Vali { get; set; }
        public string Grupo { get; set; }
        public int Trab_id { get; set; }
        public string NombreTrab { get; set; }
        #endregion

        public void InsertNuevo(ManagerNomina _mn, int IdResponsable, int Identificador, bool Validar)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into c_TrabajadoresMandos (mand_id, div1_id, vali, instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values (" + IdResponsable + ",'" + Identificador + "','" + (Validar ? "S" : "N") + "','" +
                             _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                             _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                             _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                             _mn.login_datos.instalacion_datos.GrupoEstad + "')";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public string BorrarNuevo(ManagerNomina _mn, int Trab_id, int Grupo_id)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from c_TrabajadoresMandos " +
                             "where mand_id = '" + Trab_id + "' " +
                             "  and div1_id = '" + Grupo_id + "' " +
                             "  and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return "";
        }

        public void BorrarMando(ManagerNomina _mn, int trab_id)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from c_TrabajadoresMandos " +
                             "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' and " +
                             "mand_id = '" + trab_id + "' ";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public int ActualizarValoracion(ManagerNomina _mn, int MandId, bool Validar)
        {
            int _rdo = 0;
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update c_TrabajadoresMandos set " +
                             "vali = '" + (Validar ? "S" : "N") + "', " +
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where mand_id = '" + MandId + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            _rdo = EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return _rdo;
        }

        public List<TrabajadoresMandos> ListaMaestroMandos(ManagerNomina _mn, string litwhere)
        {
            string litwheremontado = " where c_Trabajadoresmandos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (string.IsNullOrEmpty(litwhere) == false)
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }

            List<TrabajadoresMandos> LosTopes = new List<TrabajadoresMandos>();

            string joinempresa = "inner join c_trabajadores on c_trabajadores.id = c_TrabajadoresMandos.mand_id ";

            // Si viene desde la asignacion de mandos, litwhere vendra a nulos
            // y devolvera los mandos de la empresa del drop de arriba
            // Si viene desde maestrotrabajadores, vendra con 'and div1_id = x'
            // y devolvera todos los mandos de esa division
            if (string.IsNullOrEmpty(litwhere))
            {
                if (_mn.login_datos.empresa_actual > 0)
                {
                    joinempresa = "inner join c_trabajadores on c_trabajadores.id = c_TrabajadoresMandos.mand_id " +
                                  "and c_trabajadores.empresa_id = '" + _mn.login_datos.empresa_actual + "' ";
                }
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select distinct c_TrabajadoresMandos.mand_id, " +
                             "c_trabajadores.codigo + ' - ' + isnull(c_trabajadores.Apellido1,'') +' '+ isnull(c_trabajadores.Apellido2,'') + ', ' + isnull(c_trabajadores.Nombre,'') Nombre " +
                             "from c_TrabajadoresMandos " +
                             joinempresa +
                             litwheremontado + " " +
                             "and c_TrabajadoresMandos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_TrabajadoresMandos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_TrabajadoresMandos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresMandos ElTope = new TrabajadoresMandos();
                        ElTope.Mand_id = Convert.ToInt32(reader["mand_id"]);
                        ElTope.Nombre = Convert.ToString(reader["Nombre"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes.OrderBy(x => x.Nombre).ToList();
        }

        public List<TrabajadoresMandos> ListaOtrosMandos(ManagerNomina _mn)
        {
            TrabajadoresCP _accesotcp = new TrabajadoresCP();
            List<TrabajadoresCP> _encp = _accesotcp.Get_ListaTrabajadores(_mn, " and p_trabajadores.trat <> 2");

            List<TrabajadoresMandos> LosTopes = new List<TrabajadoresMandos>();

            string joinempresa = "";
            if (_mn.login_datos.empresa_actual > 0)
            {
                joinempresa = "and c_trabajadores.empresa_id = '" + _mn.login_datos.empresa_actual + "' ";
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select distinct c_trabajadores.id, " +
                             "CAST(c_trabajadores.codigo as varchar) + ' - ' + c_trabajadores.apellido1 +' '+ c_trabajadores.apellido2 +', '+ c_trabajadores.nombre NOMBRTR " +
                             "from c_trabajadores " +
                             //"inner join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id " +
                             "where not c_trabajadores.id  IN( " +
                                    "select c_TrabajadoresMandos.mand_id " +
                                    "from c_TrabajadoresMandos " +
                                    "where c_TrabajadoresMandos.mand_id = c_trabajadores.id) " +
                             "and c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             joinempresa +
                             //" and p_trabajadores.trat = 0 " +
                             "Order by NOMBRTR ";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresMandos ElTope = new TrabajadoresMandos();
                        ElTope.Mand_id = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["NOMBRTR"]);

                        if (_encp.Count > 0)
                        {
                            if (_encp.Find(x => x.Trab_id == ElTope.Mand_id) == null)
                            {
                                continue;
                            }
                            else
                            {
                                LosTopes.Add(ElTope);
                            }
                        }
                        else
                        {
                            LosTopes.Add(ElTope);
                        }
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

        public List<TrabajadoresMandos> ListaPosibles(ManagerNomina _mn, int Identificador)
        {

            List<TrabajadoresMandos> LosTopes = new List<TrabajadoresMandos>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select distinct c_grupos.id, CAST(c_grupos.codigo as varchar) + ' - ' + c_grupos.Nombre Nombre " +
                             "from c_grupos " +
                             "where NOT c_grupos.id IN(select c_TrabajadoresMandos.div1_id " +
                                                         "from c_TrabajadoresMandos " +
                                                         "where c_TrabajadoresMandos.instalacion_id = c_grupos.instalacion_id " +
                                                         "and c_TrabajadoresMandos.div1_id = c_grupos.id " +
                                                         "and c_TrabajadoresMandos.mand_id = " + Identificador + ") " +
                             "and c_grupos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and c_grupos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_grupos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_grupos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "Order by Nombre";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresMandos ElTope = new TrabajadoresMandos();
                        ElTope.Mand_id = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["Nombre"]).Replace("\r", "");
                        ElTope.Nombre = ElTope.Nombre.Replace("\n", "");

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;

        }

        public List<TrabajadoresMandos> ListaAsignados(ManagerNomina _mn, int Identificador)
        {

            List<TrabajadoresMandos> LosTopes = new List<TrabajadoresMandos>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select c_grupos.id, CAST(c_grupos.codigo as varchar) + ' - ' +  c_grupos.Nombre Nombre, c_trabajadoresmandos.vali " +
                             "from c_TrabajadoresMandos " +
                             "inner join c_grupos on c_grupos.id = c_TrabajadoresMandos.div1_id " +
                             "where c_TrabajadoresMandos.mand_id = '" + Identificador + "' " +
                             "and c_TrabajadoresMandos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and c_TrabajadoresMandos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_TrabajadoresMandos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_TrabajadoresMandos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "Order by Nombre";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresMandos ElTope = new TrabajadoresMandos();
                        ElTope.Mand_id = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["Nombre"]);
                        ElTope.Vali = Convert.ToString(reader["vali"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }

        public List<TrabajadoresMandos> ListaMandadosPorGrupo(ManagerNomina _mn, string litwhere)
        {
            string litwheremontado = " where c_trabajadoresmandos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (string.IsNullOrEmpty(litwhere) == false)
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }

            List<TrabajadoresMandos> LosTopes = new List<TrabajadoresMandos>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select c_trabajadoresmandos.div1_id,c_trabajadores.id, c_trabajadores.codigo + ' - ' + isnull(c_trabajadores.apellido1,'') +' '+ isnull(c_trabajadores.apellido2,'') +', '+ isnull(c_trabajadores.nombre,'') trabaja " +
                             "from c_trabajadoresmandos " +
                             "inner join c_trabajadores on c_trabajadores.div1_id = c_trabajadoresmandos.div1_id " +
                             "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                             litwheremontado + " " +
                             "and c_TrabajadoresMandos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_TrabajadoresMandos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_TrabajadoresMandos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "order by c_empresas.empresa, c_trabajadores.codigo";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresMandos ElTope = new TrabajadoresMandos();
                        ElTope.Mand_id = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["Nombre"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }

        public List<TrabajadoresMandos> ListaMandosDelTrabajador(ManagerNomina _mn, string litwhere)
        {
            string litwheremontado = " where c_TrabajadoresMandos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (string.IsNullOrEmpty(litwhere) == false)
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }


            List<TrabajadoresMandos> LosTopes = new List<TrabajadoresMandos>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            string Comando = "select  c_TrabajadoresMandos.mand_id,  isnull(c_Grupos.nombre,'') DIVNOMBRE, " +
                              "isnull(c_trabajadores.apellido1,'') + ' ' + isnull(c_trabajadores.apellido2,'') + ', ' + isnull(c_trabajadores.nombre,'') NOMBRE " +
                              "from c_TrabajadoresMandos " +
                              "left join c_Trabajadores on c_Trabajadores.id = c_TrabajadoresMandos.mand_id " +
                              "left join c_Grupos on c_Grupos.id = c_TrabajadoresMandos.div1_id " +
                        litwheremontado +
                        "and c_TrabajadoresMandos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                        "and c_TrabajadoresMandos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                        "and c_TrabajadoresMandos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresMandos ElTope = new TrabajadoresMandos();
                        ElTope.Mand_id = Convert.ToInt32(reader["mand_id"]);
                        ElTope.Grupo = Convert.ToString(reader["DIVNOMBRE"]);
                        ElTope.Nombre = Convert.ToString(reader["NOMBRE"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }

        public List<string> ListaMandoOResponsableEnCascada(ManagerNomina _mn, int TrabId)
        {
            List<string> _rdo = new List<string>();

            //List<TrabajadoresMandos> ListaMandos = new TrabajadoresMandos().ListaMaestroMandos(_mn, " and 1 = 1 ");

            foreach (TrabDiv1Nombre _este in new TrabajadoresMandos().ListaTrabajadoresDeUnMandoOResponsable(_mn, "S", "S", "S", TrabId, "N"))
            {
                _rdo.Add(Convert.ToString(_este.TrabId));

                // 108-Zahor, 100-Demo, 127-SimaSport, 116-Matrici sin cascada
                if (_mn.login_datos.instalacion_datos.IdInstalacion != 108 &&
                    _mn.login_datos.instalacion_datos.IdInstalacion != 100 &&
                    _mn.login_datos.instalacion_datos.IdInstalacion != 127 &&
                    _mn.login_datos.instalacion_datos.IdInstalacion != 116)
                {
                    foreach (TrabDiv1Nombre _este2 in new TrabajadoresMandos().ListaTrabajadoresDeUnMandoOResponsable(_mn, "S", "S", "S", _este.TrabId, "N"))
                    {
                        if (!_rdo.Contains(_este2.TrabId.ToString())) { _rdo.Add(Convert.ToString(_este2.TrabId)); }
                        foreach (TrabDiv1Nombre _este3 in new TrabajadoresMandos().ListaTrabajadoresDeUnMandoOResponsable(_mn, "S", "S", "S", _este2.TrabId, "N"))
                        {
                            if (!_rdo.Contains(_este3.TrabId.ToString())) { _rdo.Add(Convert.ToString(_este3.TrabId)); }

                            foreach (TrabDiv1Nombre _este4 in new TrabajadoresMandos().ListaTrabajadoresDeUnMandoOResponsable(_mn, "S", "S", "S", _este3.TrabId, "N"))
                            {
                                if (!_rdo.Contains(_este4.TrabId.ToString())) { _rdo.Add(Convert.ToString(_este4.TrabId)); }
                            }
                        }
                    }
                }
            }

            return _rdo;
        }

        public List<TrabDiv1Nombre> ListaTrabajadoresDeUnMandoOResponsable(
                                                               ManagerNomina _mn,
                                                               string IncluirMando,
                                                               string IncluirResponsable,
                                                               string IncluirAlPropio,
                                                               int TrabAComprobar,
                                                               string ConElCheckDeSoloConsulta,
                                                               string hazsiosi = "N")
        {
            List<TrabDiv1Nombre> _montardropTrab = new List<TrabDiv1Nombre>();

            string _litwhere = ""; string _litconvali = "";
            if (_mn.login_datos.PerfilGestionId != ManagerNomina.TIPOUSUARIO_PERSONAL || hazsiosi == "S")
            {
                if (IncluirMando == "S")
                {
                    _litwhere = _litwhere + " ( c_trabajadores.div1_id in " +
                                "(select c_trabajadoresmandos.div1_id " +
                                "from c_trabajadoresmandos " +
                                "where c_trabajadoresmandos.instalacion_id = '" + _mn.login_datos.Instalacion + "' " +
                                "and c_trabajadoresmandos.mand_id = '" + TrabAComprobar + "' ) ) ";
                }
                if (IncluirResponsable == "S")
                {
                    if (ConElCheckDeSoloConsulta == "S")
                    {
                        _litconvali = " and c_TrabajadoresResponsables.Cons = 'S' ";
                    }

                    if (IncluirMando == "S") { _litwhere = _litwhere + " or "; }
                    _litwhere = _litwhere + " ( c_trabajadores.id in " +
                                   "(select c_TrabajadoresResponsables.trab_id " +
                                   "from c_TrabajadoresResponsables " +
                                   "where c_TrabajadoresResponsables.instalacion_id = '" + _mn.login_datos.Instalacion + "' " +
                                   "and c_TrabajadoresResponsables.resp_id = '" + TrabAComprobar + "'" + _litconvali + " ) ) ";
                }
                if (IncluirAlPropio == "S")
                {
                    if (IncluirMando == "S" || IncluirResponsable == "S") { _litwhere = _litwhere + " or "; }
                    _litwhere = _litwhere + " ( c_trabajadores.id = '" + TrabAComprobar + "' )";
                }
                _litwhere = " and ( " + _litwhere + " ) ";
            }

            List<TrabajadoresCP> _listaTrabajadoresCP = new TrabajadoresCP().Get_ListaTrabajadoresSinTenerEnCuentaElPuesto(_mn, "");
            foreach (TrabDiv1Nombre _este in new TrabajadoresAdmin().GetTrabajadoresYGrupo1(_mn, _litwhere, _listaTrabajadoresCP))
            {
                TrabDiv1Nombre _cadatrabdiv = new TrabDiv1Nombre();
                _cadatrabdiv.TrabId = _este.TrabId;
                _cadatrabdiv.Div1Id = _este.Div1Id;
                _cadatrabdiv.Empresa = _este.Empresa;
                _cadatrabdiv.CodEmpresa = _este.CodEmpresa;
                _cadatrabdiv.Codigo = _este.Codigo;
                _cadatrabdiv.Apellido1 = _este.Apellido1;
                _cadatrabdiv.Apellido2 = _este.Apellido2;
                _cadatrabdiv.Nombre = _este.Nombre;
                _cadatrabdiv.NombreTrab = _este.NombreTrab;
                _cadatrabdiv.CodigoyApellidosyNombre = _cadatrabdiv.Codigo + "-" + _cadatrabdiv.Apellido1 + " " + _cadatrabdiv.Apellido2 + ", " + _cadatrabdiv.Nombre;
                _montardropTrab.Add(_cadatrabdiv);
            }

            return _montardropTrab;
        }


        public void DuplicarMandados(ManagerNomina _mn, int NuevoMandoId, int TrabId)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "INSERT INTO c_TrabajadoresMandos (mand_id, div1_id, instalacion_id, instalacionemp_id, instalacioncent_id, instalaciongrup_id) " +
                             "SELECT " + NuevoMandoId + ", div1_id, instalacion_id, instalacionemp_id, instalacioncent_id, instalaciongrup_id " +
                             "FROM   c_TrabajadoresMandos " +
                             "WHERE  mand_id = '" + TrabId + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }


        //if (IncluirResponsable == "S")
        //{
        //    _litwhere = " and c_trabajadores.id in " +
        //                   "(select c_TrabajadoresResponsables.trab_id " +
        //                   "from c_TrabajadoresResponsables " +
        //                   "where c_TrabajadoresResponsables.resp_id = '" + TrabAComprobar + "')";

        //    foreach (TrabDiv1Nombre _este in new TrabajadoresAdmin().GetTrabajadoresYGrupo1(_litwhere))
        //    {
        //        TrabDiv1Nombre _cadatrabdiv = new TrabDiv1Nombre();
        //        _cadatrabdiv.TrabId = _este.TrabId;
        //        _cadatrabdiv.Div1Id = _este.Div1Id;
        //        _cadatrabdiv.NombreTrab = _este.NombreTrab;

        //        if (_montardropTrab.Find(x => x.TrabId == _cadatrabdiv.TrabId) == null)
        //        {
        //            _montardropTrab.Add(_cadatrabdiv);
        //        }
        //    }
        //}

        //if (IncluirAlPropio == "S")
        //{
        //    _litwhere = " and c_trabajadores.id = '" + TrabAComprobar + "'";

        //    foreach (TrabDiv1Nombre _este in new TrabajadoresAdmin().GetTrabajadoresYGrupo1(_litwhere))
        //    {
        //        TrabDiv1Nombre _cadatrabdiv = new TrabDiv1Nombre();
        //        _cadatrabdiv.TrabId = _este.TrabId;
        //        _cadatrabdiv.Div1Id = _este.Div1Id;
        //        _cadatrabdiv.NombreTrab = _este.NombreTrab;

        //        if (_montardropTrab.Find(x => x.TrabId == _cadatrabdiv.TrabId) == null)
        //        {
        //            _montardropTrab.Add(_cadatrabdiv);
        //        }
        //    }
        //}

        public List<TrabajadoresMandos> ListaParaExcel(ManagerNomina _mn)
        {
            List<TrabajadoresMandos> LosTopes = new List<TrabajadoresMandos>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select distinct c_Trabajadoresmandos.mand_id, C.empresa + A.codigo + ' - ' + isnull(A.Apellido1,'') +' '+ isnull(A.Apellido2,'') + ', ' + isnull(A.Nombre,'') Nombre , " +
                                             "c_Trabajadoresmandos.div1_id, c_grupos.codigo + ' - ' + c_grupos.Nombre NombreG , " +
                                             "c_Trabajadoresmandos.vali " +
                             "from c_Trabajadoresmandos " +
                             "inner join c_trabajadores A on A.id = c_Trabajadoresmandos.mand_id " +
                             "inner join c_grupos on c_grupos.id = c_Trabajadoresmandos.div1_id " +
                             "inner join c_empresas C on C.id = A.empresa_id " +
                             "where c_TrabajadoresMandos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and c_TrabajadoresMandos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_TrabajadoresMandos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_TrabajadoresMandos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresMandos ElTope = new TrabajadoresMandos();
                        ElTope.Mand_id = Convert.ToInt32(reader["mand_id"]);
                        ElTope.Nombre = Convert.ToString(reader["Nombre"]);
                        ElTope.Div1_id = Convert.ToInt32(reader["div1_id"]);
                        ElTope.Grupo = Convert.ToString(reader["NombreG"]);
                        ElTope.Vali = Convert.ToString(reader["vali"]);
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes.OrderBy(x => x.Nombre).ToList();
        }

        public TrabajadoresMandos()
        {

        }
    }

}
