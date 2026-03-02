using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class PuestosCapacidades
    {
        #region get/set
        private int id;
        public int Id { get; set; }
        public int Idpuesto { get; set; }
        public int Area { get; set; }
        public int Idconocimiento { get; set; }
        public int IdConocimientos { get; set; }
        public string CodPuesto { get; set; }
        public string Nombre { get; set; }
        public int ValorMaximo { get; set; }
        public int ValorMinimo { get; set; }
        public int Instalacion_id { get; set; }
        public int InstalacionEmp { get; set; }
        public int InstalacionCent { get; set; }
        public int InstalacionGrup { get; set; }
        public static int ConAptResActual = 1;
        // VESUVIUS - DIAS PROPUESTA PARA PASAR AL SIGUIENTE NIVEL
        public int Nivel1 { get; set; }
        public int Nivel2 { get; set; }
        public int Nivel3 { get; set; }
        public int MinmoPersonas { get; set; }
        #endregion
        
        public void InsertNuevo(ManagerNomina _mn, int IdPuesto, int IdConocimiento, int ValorMinimo)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            if (_mn.login_datos.instalacion_datos.IdInstalacion == 120 ) { if (IdPuesto != 1) { ConAptResActual = IdPuesto; }  }

            string Comando = "insert into t_puestocapacidad " +
                             "(area, puesto_id, conaptres_id, valorminimo, instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values (" + ConAptResActual + ", " + IdPuesto + ",'" + IdConocimiento + "','" + ValorMinimo + "','" +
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

        public string BorrarNuevo(ManagerNomina _mn, int IdPuesto, int ConAptresId)
        {
            //TablasBorres _este = new TablasBorres();
            //string _rdo1 = _este.BorrePrevio("t_puestocapacidad", Identificador);
            //if (string.IsNullOrEmpty(_rdo1) == false)
            //{
            //    return _rdo1;
            //}

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from t_puestocapacidad "+
                             "where puesto_id = '" + IdPuesto + "' and conaptres_id = '"+ConAptresId+"' "+
                               "and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return "";
        }
        
        public List<PuestosCapacidades> ListaMaestroPuestosCapacidades(ManagerNomina _mn)
        {
            List<PuestosCapacidades> LosTopes = new List<PuestosCapacidades>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select distinct t_maestropuestos.id, " +
                             "t_maestropuestos.codigo, " +
                             "t_maestropuestos.nombre Nombre " +
                             "from t_puestocapacidad " +
                             "inner join t_maestrocapacidades on t_maestrocapacidades.id = t_puestocapacidad.conaptres_id and t_puestocapacidad.area = '" + ConAptResActual + "' " +
                             "inner join t_maestropuestos on t_maestropuestos.id = t_puestocapacidad.puesto_id " +
                             "where t_puestocapacidad.instalacion_id   = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and t_puestocapacidad.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and t_puestocapacidad.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and t_puestocapacidad.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' "+
                             "Order by Nombre ASC";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        PuestosCapacidades ElTope = new PuestosCapacidades();
                        ElTope.Idpuesto = Convert.ToInt32(reader["id"]);
                        ElTope.CodPuesto = Convert.ToString(reader["codigo"]);
                        ElTope.Nombre = Convert.ToString(reader["Nombre"]);

                        LosTopes.Add(ElTope);
                    }
                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

        public List<PuestosCapacidades> ListaOtrosPuestosCapacidades(ManagerNomina _mn) //Sin puestos_No asignados 
        {
            List<PuestosCapacidades> LosTopes = new List<PuestosCapacidades>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select distinct t_maestropuestos.id, " +
                             "t_maestropuestos.codigo, " +
                             "t_maestropuestos.Nombre " +
                             "from t_maestropuestos " +
                             "where not t_maestropuestos.id in( " +
                                    "select t_puestocapacidad.puesto_id " +
                                    "from t_puestocapacidad " +
                                    "where t_puestocapacidad.instalacion_id = t_maestropuestos.instalacion_id "+
                                    " and t_puestocapacidad.puesto_id = t_maestropuestos.id " +
                                    " and t_puestocapacidad.area = '"+ConAptResActual+"' " +
                                    ") " +
                             "and t_maestropuestos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and t_maestropuestos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and t_maestropuestos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and t_maestropuestos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' "+
                             "Order by Nombre ASC";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        PuestosCapacidades ElTope = new PuestosCapacidades();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.CodPuesto = Convert.ToString(reader["codigo"]);
                        ElTope.Nombre = Convert.ToString(reader["Nombre"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

        public List<PuestosCapacidades> ListaPosibles(ManagerNomina _mn, int Identificador) //Disponibles
        {

            List<PuestosCapacidades> LosTopes = new List<PuestosCapacidades>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select distinct t_maestrocapacidades.id, " +
                             "t_maestrocapacidades.nombre Nombre " +
                             "from t_maestrocapacidades " +
                             "where NOT t_maestrocapacidades.id IN (select t_puestocapacidad.conaptres_id " +
                                                                    "from t_puestocapacidad " +
                                                                    "where t_puestocapacidad.instalacion_id = t_maestrocapacidades.instalacion_id "+
                                                                    "and t_puestocapacidad.conaptres_id = t_maestrocapacidades.id "+
                                                                    "and t_puestocapacidad.puesto_id = " + Identificador + ") " +
                             "and t_maestrocapacidades.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and t_maestrocapacidades.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and t_maestrocapacidades.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and t_maestrocapacidades.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' "+
                             "and t_maestrocapacidades.area = '" + ConAptResActual + "' " +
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
                        PuestosCapacidades ElTope = new PuestosCapacidades();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["Nombre"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;

        }

        public void ActualizarAsignacion(ManagerNomina _mn, int ValorMinimo, int IdPuesto, int IdValor)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update t_puestocapacidad " +
                             "set valorminimo = '" + ValorMinimo + "', " +
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where t_puestocapacidad.puesto_id      = '" + IdPuesto + "' " +
                             "  and t_puestocapacidad.conaptres_id   = '" + IdValor + "' " + 
                             "  and t_puestocapacidad.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";


            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public List<PuestosCapacidades> ListaResponsabilizados(ManagerNomina _mn, int Identificador) //Asignados
        {

            List<PuestosCapacidades> LosTopes = new List<PuestosCapacidades>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select t_puestocapacidad.id id, " +
                             "t_maestrocapacidades.id idConoc, " +
                             "t_maestrocapacidades.nombre Nombre, " +
                             "t_puestocapacidad.valorminimo, " +
                             "t_puestocapacidad.instalacion_id,t_puestocapacidad.instalacionemp_id,t_puestocapacidad.instalacioncent_id,t_puestocapacidad.instalaciongrup_id " +
                             "from t_puestocapacidad " +
                             "inner join t_maestrocapacidades on t_maestrocapacidades.id = t_puestocapacidad.conaptres_id and t_puestocapacidad.area = '" + ConAptResActual + "' " +
                             "where t_puestocapacidad.puesto_id =" + Identificador + " " +
                             "and t_puestocapacidad.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and t_puestocapacidad.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and t_puestocapacidad.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and t_puestocapacidad.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' "+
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
                        PuestosCapacidades ElTope = new PuestosCapacidades();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.IdConocimientos = Convert.ToInt32(reader["idConoc"]);
                        ElTope.Nombre = Convert.ToString(reader["Nombre"]);
                        ElTope.ValorMaximo = Convert.ToInt32(reader["valorminimo"]);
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
                //    PuestosCapacidades ElTope = new PuestosCapacidades();
                //    ElTope.Id = -1;
                //    ElTope.Nombre = "Sin datos";

                //    LosTopes.Add(ElTope);
                //}
                connection.Close();
            }

            return LosTopes;

        }

        public int ObtenerValorMaximo(ManagerNomina _mn, int IdConocimientos)
        {
            string _s = "";
            int DatosError = -1;  // 0=ok  1=se repite codigo

            List<PuestosCapacidades> LosTopes = new List<PuestosCapacidades>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select t_maestrocapacidades.id, t_maestroescalas.valormaximo " +
                      "from t_maestrocapacidades " +
                      "left join t_maestroescalas on t_maestroescalas.id = t_maestrocapacidades.escala_id " +
                      "where t_maestrocapacidades.id = '" + IdConocimientos + "' "+
                      "and t_maestrocapacidades.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and t_maestrocapacidades.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                      "and t_maestrocapacidades.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                      "and t_maestrocapacidades.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        _s = Convert.ToString(reader["valormaximo"]);
                        if (string.IsNullOrEmpty(_s)) { DatosError = 0; } else { DatosError = Convert.ToInt32(_s); }
                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;
        }

        public void CambiaConAptRes(int ConAptRes)
        {
            ConAptResActual = ConAptRes;
        }

		public List<PuestosCapacidades> Get_ListaPuestosCapacidades(ManagerNomina _mn, string litwhere)
        {
            string _s = "";
            string litwheremontado = " where t_puestocapacidad.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (string.IsNullOrEmpty(litwhere) == false)
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }

            List<PuestosCapacidades> LosTopes = new List<PuestosCapacidades>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select t_maestrocapacidades.nombre, t_puestocapacidad.id, t_puestocapacidad.area, t_puestocapacidad.puesto_id," +
                             "t_puestocapacidad.conaptres_id,t_puestocapacidad.valorminimo, t_puestocapacidad.nivel1, t_puestocapacidad.nivel2, t_puestocapacidad.nivel3, " +
                             "isnull(t_puestocapacidad.minimo_personas,0) minimo_personas,t_puestocapacidad.instalacion_id,t_puestocapacidad.instalacionemp_id," +
                             "t_puestocapacidad.instalacioncent_id,t_puestocapacidad.instalaciongrup_id " +
                             "from t_puestocapacidad " +
                             "inner join t_maestrocapacidades on t_maestrocapacidades.id = t_puestocapacidad.conaptres_id " +
                             litwheremontado + " " +
                             "and t_puestocapacidad.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and t_puestocapacidad.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and t_puestocapacidad.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        PuestosCapacidades ElTope = new PuestosCapacidades();

                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Area = Convert.ToInt32(reader["area"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        ElTope.Idpuesto = Convert.ToInt32(reader["puesto_id"]);
                        ElTope.IdConocimientos = Convert.ToInt32(reader["conaptres_id"]);
                        ElTope.ValorMinimo = Convert.ToInt32(reader["valorminimo"]);
                        ElTope.Nivel1 = reader["nivel1"] != DBNull.Value ? Convert.ToInt32(reader["nivel1"]) : 0;
                        ElTope.Nivel2 = reader["nivel2"] != DBNull.Value ? Convert.ToInt32(reader["nivel2"]) : 0;
                        ElTope.Nivel3 = reader["nivel3"] != DBNull.Value ? Convert.ToInt32(reader["nivel3"]) : 0;
                        ElTope.MinmoPersonas = reader["minimo_personas"] != DBNull.Value ? Convert.ToInt32(reader["minimo_personas"]) : 0;
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

        //Maria
        public void UpdateMinimosN3(ManagerNomina _mn, int conaptresId, int valorMinimo)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update t_puestocapacidad " +
                             "set valorminimo = '" + valorMinimo + "' " +
                             "where t_puestocapacidad.conaptres_id = '"+conaptresId+"'"+
                             " and t_puestocapacidad.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             " and t_puestocapacidad.instalacionemp_id ='" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             " and t_puestocapacidad.instalacioncent_id ='" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             " and t_puestocapacidad.instalaciongrup_id ='" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public void UpdateDiasPorNivel(ManagerNomina _mn, int conaptresId, int n1, int n2, int n3)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update t_puestocapacidad set " +
                             " nivel1 = '" + n1 + "', " +
                             " nivel2 = '" + n2 + "', " +
                             " nivel3 = '" + n3 + "' " +
                             "where t_puestocapacidad.conaptres_id = '" + conaptresId + "'" +
                             " and t_puestocapacidad.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             " and t_puestocapacidad.instalacionemp_id ='" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             " and t_puestocapacidad.instalacioncent_id ='" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             " and t_puestocapacidad.instalaciongrup_id ='" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public void UpdatePersonasMinimas(ManagerNomina _mn, int ConAptResId, int NumeroPersonas)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update t_puestocapacidad set minimo_personas = '" + NumeroPersonas + "' " +
                             "where t_puestocapacidad.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "  and t_puestocapacidad.conaptres_id   = '" + ConAptResId + "' ";
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public PuestosCapacidades()
        {

        }
    }

}
