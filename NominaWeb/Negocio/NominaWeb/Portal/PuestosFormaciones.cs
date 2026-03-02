using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class Puestoformaciones
    {
        #region get/set

        public int Identificador { get; set; }
        public int IdentificadorNot { get; set; }
        public int Idpuesto { get; set; }
        public int Idformacion { get; set; }
        public string CodPuesto { get; set; }
        public string NombrePuesto { get; set; }
        public int TipoPuesto { get; set; }
        public string DescTipoPuesto { get; set; }
        public string CodCurso { get; set; }
        public string NombreCurso { get; set; }
        public string NombreCodigoyCurso { get; set; }
        public string CodPuestoNot { get; set; }
        public string NombreNot { get; set; }
        public int ValorMinimo { get; set; }
        public int Instalacion_id { get; set; }
        public int InstalacionEmp { get; set; }
        public int InstalacionCent { get; set; }
        public int InstalacionGrup { get; set; }
        public string Area { get; set; }
        #endregion

        public class PuestoformacionesParaExcel
        {
            public int TPuestoFormacionId { get; set; }
            public int IdTrabajador { get; set; }
            public string CodTrabajador { get; set; }
            public string ApeNomTrabajador { get; set; }
            public int Idpuesto { get; set; }
            public int Idformacion { get; set; }
            public string CodPuesto { get; set; }
            public string NombrePuesto { get; set; }
            public string CodyNombrePuesto { get; set; }
            public int TipoPuesto { get; set; }
            public string DescTipoPuesto { get; set; }
            public string CodigoCurso { get; set; }
            public string NombreCurso { get; set; }
            public string NombreCodigoyCurso { get; set; }
            public string AsistCurso { get; set; }
            public string Area { get; set; }
        }

        public void InsertNuevo(ManagerNomina _mn, int Idpuesto, int Idformacion, int ValorMinimo)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into t_puestoformacion "+
                             "(puesto_id, forma_id, valorminimo, instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values (" + Idpuesto + ",'" + Idformacion + "','"+ValorMinimo+"','" +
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

        public string BorrarNuevo(ManagerNomina _mn, int Id)
        {
            TablasBorres _este = new TablasBorres();

            // Para evitar que borre una formacion de este puesto que forme parte de una Plantilla
            List<Puestoformaciones> _lasformapu = this.Get_ListaPuestosFormaciones(_mn,"");
            int _puesid = _lasformapu.Find(x => x.Identificador == Id).Idpuesto;
            string _rdo1 = _este.BorrePrevio(_mn, "t_puestoformacion", _puesid);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from t_puestoformacion where id = " + Id;

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return "";
        }

        public List<Puestoformaciones> ListaMaestroPuestos(ManagerNomina _mn)
        {
            List<Puestoformaciones> LosTopes = new List<Puestoformaciones>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select distinct t_puestoformacion.puesto_id, t_maestropuestos.codigo, t_maestropuestos.nombre " +
                             "from t_puestoformacion " +
                             "inner join t_maestropuestos on t_maestropuestos.id = t_puestoformacion.puesto_id " +
                             "where t_puestoformacion.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and t_puestoformacion.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and t_puestoformacion.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and t_puestoformacion.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "Order by t_maestropuestos.nombre ASC";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Puestoformaciones ElTope = new Puestoformaciones();
                        ElTope.Identificador = Convert.ToInt32(reader["puesto_id"]);
                        ElTope.CodPuesto = Convert.ToString(reader["codigo"]);
                        ElTope.NombrePuesto = Convert.ToString(reader["nombre"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

        public List<Puestoformaciones> ListaOtrosPuestoformaciones(ManagerNomina _mn)
        {
            List<Puestoformaciones> LosTopes = new List<Puestoformaciones>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select t_maestropuestos.id, t_maestropuestos.codigo, t_maestropuestos.nombre " +
                             "from t_maestropuestos " +
                             "where not t_maestropuestos.id IN( " +
                                 " select distinct t_puestoformacion.puesto_id " +
                                 " from t_puestoformacion "+
                                 " where t_puestoformacion.instalacion_id = t_maestropuestos.instalacion_id " +
                                 ") " +
                             "and t_maestropuestos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and t_maestropuestos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and t_maestropuestos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and t_maestropuestos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "Order by nombre ASC";
                             
                             // +"left join maestroescalas on maestroescalas.id = Puestoformaciones.instalacion_id ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Puestoformaciones ElTope = new Puestoformaciones();
                        ElTope.IdentificadorNot = Convert.ToInt32(reader["id"]);
                        ElTope.CodPuestoNot = Convert.ToString(reader["codigo"]);
                        ElTope.NombreNot = Convert.ToString(reader["nombre"]);
                       
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

        public List<Puestoformaciones> ListaDeAsignacion(ManagerNomina _mn, int Identificador)
        {
            List<Puestoformaciones> _estepuestoyatieneestaformacion = this.ListaFormacionesDePuesto(_mn, Identificador);

            List<Puestoformaciones> LosTopes = new List<Puestoformaciones>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select t_maestrocodigosfor.id, isnull(t_maestrocodigosfor.codigo, '') cod_forma, isnull(t_maestrocodigosfor.nombre,'') nom_forma " +
                             "from t_maestrocodigosfor  " +
                             "where t_maestrocodigosfor.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                               "and t_maestrocodigosfor.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                               "and t_maestrocodigosfor.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                               "and t_maestrocodigosfor.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Puestoformaciones ElTope = new Puestoformaciones();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.NombreCurso = Convert.ToString(reader["nom_forma"]);
                        ElTope.CodCurso = Convert.ToString(reader["cod_forma"]);  //ElTope.CodCurso = Convert.ToString(reader["cod_curso_area_for"]);
                        ElTope.NombreCodigoyCurso = "[" + ElTope.CodCurso + "] " + ElTope.NombreCurso;
                        if (LosTopes.Find(x => x.NombreCurso == ElTope.NombreCurso) == null)
                        {
                            if (_estepuestoyatieneestaformacion.Find(x => x.CodCurso == ElTope.CodCurso && x.NombreCurso == ElTope.NombreCurso) == null)
                            {
                                LosTopes.Add(ElTope);
                            }
                        }
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;

        }
        
        public void ActualizarAsignacion(ManagerNomina _mn, int Valorminimo,  int Identificador)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update t_puestoformacion "+
                             "set valorminimo = '" + Valorminimo + "', "+
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where id = '" + Identificador + "' "+
                             "and t_puestoformacion.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }
        
        public List<Puestoformaciones> ListaFormacionesDePuesto(ManagerNomina _mn, int Identificador)
        {

            List<Puestoformaciones> LosTopes = new List<Puestoformaciones>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            string Comando = "select t_puestoformacion.id, t_puestoformacion.forma_id, " +
                                    "t_puestoformacion.valorminimo, " +
                                    "t_puestoformacion.instalacion_id,t_puestoformacion.instalacionemp_id,t_puestoformacion.instalacioncent_id,t_puestoformacion.instalaciongrup_id, " +
                                    "'' cod_curso_area_for, isnull(t_maestrocodigosfor.codigo, '') cod_forma, isnull(t_maestrocodigosfor.nombre,'') nom_forma " +
                             "from t_puestoformacion " +
                             "inner join t_maestrocodigosfor on t_maestrocodigosfor.id = t_puestoformacion.forma_id " +
                             "where t_puestoformacion.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                               "and t_puestoformacion.puesto_id = '" + Identificador + "' " +
                               "and t_puestoformacion.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                               "and t_puestoformacion.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                               "and t_puestoformacion.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Puestoformaciones ElTope = new Puestoformaciones();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.CodCurso = Convert.ToString(reader["cod_curso_area_for"]);
                        ElTope.NombreCurso = Convert.ToString(reader["cod_forma"]) + "-" + Convert.ToString(reader["nom_forma"]);
                        ElTope.NombreCodigoyCurso = ElTope.NombreCurso;
                        ElTope.ValorMinimo = Convert.ToInt32(reader["valorminimo"]);
                        ElTope.Idformacion = Convert.ToInt32(reader["forma_id"]);
                        ElTope.ValorMinimo = Convert.ToInt32(reader["valorminimo"]);
                        ElTope.Instalacion_id = Convert.ToInt32(reader["instalacion_id"]);
                        ElTope.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        ElTope.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        ElTope.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);                       
                        
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                //else
                //{
                //    Puestoformaciones ElTope = new Puestoformaciones();
                //    ElTope.Identificador = -1;
                //    ElTope.Nombre = "Sin datos";

                //    LosTopes.Add(ElTope);
                //}
                connection.Close();
            }

            return LosTopes;

        }
        public int ObtenerValorMaximo(ManagerNomina _mn, int Idformacion)
        {
            return 2;
        }

        public List<Puestoformaciones> Get_ListaPuestosFormaciones(ManagerNomina _mn, string litwhere)
        {
            string _s = "";
            string litwheremontado = " where t_puestoformacion.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (string.IsNullOrEmpty(litwhere) == false)
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }

            List<Puestoformaciones> LosTopes = new List<Puestoformaciones>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select isnull(t_maestrocodigosfor.codigo,'') cod_curso, isnull(t_maestrocodigosfor.nombre,'') descripcion, " +
                                    "t_puestoformacion.id, t_maestroareas.nombre area, t_puestoformacion.puesto_id,t_puestoformacion.forma_id,  " +
                                    "t_puestoformacion.instalacion_id,t_puestoformacion.instalacionemp_id," +
                                    "t_puestoformacion.instalacioncent_id,t_puestoformacion.instalaciongrup_id, " +
                                    "isnull(t_maestropuestos.codigo,'') codpuesto, isnull(t_maestropuestos.nombre,'') nompuesto, t_maestropuestos.tipopuesto " +
                             "from t_puestoformacion " +
                             "inner join t_maestrocodigosfor on t_maestrocodigosfor.id = t_puestoformacion.forma_id " +
                             "inner join t_maestroareas on t_maestroareas.id = t_maestrocodigosfor.area_id " +
                             "inner join t_maestropuestos on t_maestropuestos.id = t_puestoformacion.puesto_id " +
                             litwheremontado + " " +
                             "and t_puestoformacion.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and t_puestoformacion.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and t_puestoformacion.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Puestoformaciones ElTope = new Puestoformaciones();

                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Area = Convert.ToString(reader["area"]);
                        ElTope.CodCurso = Convert.ToString(reader["cod_curso"]);
                        ElTope.NombreCurso = Convert.ToString(reader["descripcion"]);
                        ElTope.NombreCodigoyCurso = "[" + ElTope.CodCurso + "] " + Convert.ToString(reader["descripcion"]);
                        ElTope.Idpuesto = Convert.ToInt32(reader["puesto_id"]);
                        ElTope.CodPuesto = Convert.ToString(reader["codpuesto"]);
                        ElTope.NombrePuesto = Convert.ToString(reader["nompuesto"]);
                        ElTope.TipoPuesto = Convert.ToInt32(reader["tipopuesto"]);
                        ElTope.DescTipoPuesto = "";
                        switch (ElTope.TipoPuesto)
                        {
                            case 01: { ElTope.DescTipoPuesto = "RRHH"; break; }
                            case 02: { ElTope.DescTipoPuesto = "Evaluación Riesgos"; break; }
                            case 03: { ElTope.DescTipoPuesto = "Área Operativa"; break; }
                        }
                        ElTope.Idformacion = Convert.ToInt32(reader["forma_id"]);
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

        public List<PuestoformacionesParaExcel> Get_ListaPuestosFormacionesParaExcel(ManagerNomina _mn, string litwhere)
        {
            string _s = "";
            string litwheremontado = " where t_puestoformacion.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (string.IsNullOrEmpty(litwhere) == false)
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }

            List<PuestoformacionesParaExcel> LosTopes = new List<PuestoformacionesParaExcel>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select isnull(t_maestrocodigosfor.codigo,'') codcurso, t_maestrocodigosfor.nombre, t_puestoformacion.id, t_maestroareas.nombre area, t_puestoformacion.puesto_id," +
                             "t_puestoformacion.forma_id,  " +
                             "t_puestoformacion.instalacion_id,t_puestoformacion.instalacionemp_id," +
                             "t_puestoformacion.instalacioncent_id,t_puestoformacion.instalaciongrup_id, " +
                             "isnull(t_maestropuestos.codigo,'') codpuesto, isnull(t_maestropuestos.nombre,'') nompuesto, t_maestropuestos.tipopuesto, " +
                             "t_trabajadorpuesto.trab_id, c_trabajadores.id IdTrab, c_trabajadores.codigo codemp, " +
                             "isnull(c_trabajadores.apellido1,'') + ' ' + isnull(c_trabajadores.apellido2,'') + ', ' + isnull(c_trabajadores.nombre,'') nombemp, " +
	                         "isnull(t_trabajadorcursos.asistencia, 'N') Realizado " +
                             "from t_puestoformacion " +
                             "inner join t_maestrocodigosfor on t_maestrocodigosfor.id = t_puestoformacion.forma_id " +
                             "inner join t_maestroareas on t_maestroareas.id = t_maestrocodigosfor.area_id " +
                             "inner join t_maestropuestos on t_maestropuestos.id = t_puestoformacion.puesto_id " +
                             "inner join t_trabajadorpuesto on t_trabajadorpuesto.puesto_id = t_puestoformacion.puesto_id " +
                             "inner join c_trabajadores on c_trabajadores.id = t_trabajadorpuesto.trab_id " +
                             "inner join t_trabajadorcursos on t_trabajadorcursos.trab_id = c_trabajadores.id and t_trabajadorcursos.curso_id = forma_id " +
                             litwheremontado + " " +
                             "and t_puestoformacion.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and t_puestoformacion.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and t_puestoformacion.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        PuestoformacionesParaExcel ElTope = new PuestoformacionesParaExcel();

                        ElTope.TPuestoFormacionId = Convert.ToInt32(reader["id"]);
                        ElTope.Area = Convert.ToString(reader["area"]);
                        ElTope.CodigoCurso = Convert.ToString(reader["codcurso"]);
                        ElTope.NombreCurso = Convert.ToString(reader["descripcion"]);
                        ElTope.NombreCodigoyCurso = "[" + ElTope.CodigoCurso + "] " + Convert.ToString(reader["descripcion"]);
                        ElTope.Idpuesto = Convert.ToInt32(reader["puesto_id"]);
                        ElTope.CodPuesto = Convert.ToString(reader["codpuesto"]);
                        ElTope.NombrePuesto = Convert.ToString(reader["nompuesto"]);
                        ElTope.TipoPuesto = Convert.ToInt32(reader["tipopuesto"]);
                        ElTope.CodyNombrePuesto = ElTope.CodPuesto + "-" + ElTope.NombrePuesto;
                        ElTope.DescTipoPuesto = "";
                        switch (ElTope.TipoPuesto)
                        {
                            case 01: { ElTope.DescTipoPuesto = "RRHH"; break; }
                            case 02: { ElTope.DescTipoPuesto = "Evaluación Riesgos"; break; }
                            case 03: { ElTope.DescTipoPuesto = "Área Operativa"; break; }
                        }
                        ElTope.Idformacion = Convert.ToInt32(reader["forma_id"]);
                        ElTope.IdTrabajador = Convert.ToInt32(reader["IdTrab"]);
                        ElTope.CodTrabajador = Convert.ToString(reader["codemp"]);
                        ElTope.ApeNomTrabajador = Convert.ToString(reader["nombemp"]);
                        ElTope.AsistCurso = Convert.ToString(reader["Realizado"]);
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }
        public Puestoformaciones()
        {

        }
    }

}
