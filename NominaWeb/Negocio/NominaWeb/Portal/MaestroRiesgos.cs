using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class MaestroRiesgos
    {
        #region get/set

        public int Valor { get; set; }
        public int Valormaximo { get; set; }
        public int Pto1 { get; set; }
        public string Txt1 { get; set; }
        public int Pto2 { get; set; }
        public string Txt2 { get; set; }
        public int Pto3 { get; set; }
        public string Txt3 { get; set; }
        public int Pto4 { get; set; }
        public string Txt4 { get; set; }
        public int Pto5 { get; set; }
        public string Txt5 { get; set; }
        public int Pto6 { get; set; }
        public string Txt6 { get; set; }
        public int Pto7 { get; set; }
        public string Txt7 { get; set; }
        public int Pto8 { get; set; }
        public string Txt8 { get; set; }
        public int Pto9 { get; set; }
        public string Txt9 { get; set; }
        public int Pto10 { get; set; }
        public string Txt10 { get; set; }
        public int Pto11 { get; set; }
        public string Txt11 { get; set; }
        public int Pto12 { get; set; }
        public string Txt12 { get; set; }
        public int Pto13 { get; set; }
        public string Txt13 { get; set; }
        public int Pto14 { get; set; }
        public string Txt14 { get; set; }
        public int Pto15 { get; set; }
        public string Txt15 { get; set; }
        public int Pto16 { get; set; }
        public string Txt16 { get; set; }
        public int Pto17 { get; set; }
        public string Txt17 { get; set; }
        public int Pto18 { get; set; }
        public string Txt18 { get; set; }
        public int Pto19 { get; set; }
        public string Txt19 { get; set; }
        public int Pto20 { get; set; }
        public string Txt20 { get; set; }
        public int Pto21 { get; set; }
        public string Txt21 { get; set; }
        public int Pto22 { get; set; }
        public string Txt22 { get; set; }
        public int Pto23 { get; set; }
        public string Txt23 { get; set; }
        public int Pto24 { get; set; }
        public string Txt24 { get; set; }
        public int Pto25 { get; set; }
		public string NombrePuesto { get; set; }
        public string Txt25 { get; set; }

        private int id;
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        private string nombre;
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        private int identificador;
        public int Identificador
        {
            get { return identificador; }
            set { identificador = value; }
        }
        private int idescala;
        public int IdEscala
        {
            get { return idescala; }
            set { idescala = value; }
        }
        private string nombreEscala;
        public string NombreEscala
        {
            get { return nombreEscala; }
            set { nombreEscala = value; }
        }
        private int instalacion_id;
        public int Instalacion_id
        {
            get { return instalacion_id; }
            set { instalacion_id = value; }
        }
        private int instalacionEmp;
        public int InstalacionEmp
        {
            get { return instalacionEmp; }
            set { instalacionEmp = value; }
        }
        private int instalacionCent;
        public int InstalacionCent
        {
            get { return instalacionCent; }
            set { instalacionCent = value; }
        }
        private int instalacionGrup;
        public int InstalacionGrup
        {
            get { return instalacionGrup; }
            set { instalacionGrup = value; }
        }
        #endregion

        public void CrearMaestroMaestroRiesgos(ManagerNomina _mn, string Nombre, int Escala)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into t_maestroriesgos (nombre,escala_id,instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values ('" + Nombre + "','" + Escala + "','" +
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

        public void ActualizarMaestroMaestroRiesgos(ManagerNomina _mn, string Nombre, int Escala, int Identificador)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update t_maestroriesgos " +
                             "set nombre = '" + Nombre + "', escala_id = '" + Escala + "', " +
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where id = '" + Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public string BorrarMaestroMaestroRiesgos(ManagerNomina _mn, int Codigo)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn,"t_maestroriesgos", Codigo);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from t_maestroriesgos " +
                             "where id = '" + Codigo + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return "";
        }

        public List<MaestroRiesgos> ListaMaestroMaestroRiesgos(ManagerNomina _mn, string litwhere)
        {
            List<MaestroRiesgos> LosTopes = new List<MaestroRiesgos>();
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            string where = "";
            if (!string.IsNullOrEmpty(litwhere))
            {
                where = litwhere;
            }

            string Comando = "select t_maestroriesgos.id, " +
                             "t_maestroriesgos.nombre, " +
                             "t_maestroriesgos.escala_id, " +
                             "t_maestroescalas.nombre NOMBRESC, " +
                             "t_maestroriesgos.instalacion_id,t_maestroriesgos.instalacionemp_id,t_maestroriesgos.instalacioncent_id,t_maestroriesgos.instalaciongrup_id " +
                       "from t_maestroriesgos " +
                       "left join t_maestroescalas on t_maestroescalas.id = t_maestroriesgos.escala_id " +
                       "where t_maestroescalas.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                       "and t_maestroescalas.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                       "and t_maestroescalas.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                       "and t_maestroescalas.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                       where;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        MaestroRiesgos ElTope = new MaestroRiesgos();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        ElTope.IdEscala = Convert.ToInt32(reader["escala_id"]);
                        ElTope.NombreEscala = Convert.ToString(reader["NOMBRESC"]);
                        ElTope.Instalacion_id = Convert.ToInt32(reader["instalacion_id"]);
                        ElTope.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        ElTope.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        ElTope.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }


        public List<MaestroRiesgos> ListaRiesgosDelTrabajador(ManagerNomina _mn, string litwhere)
        {
            string litwheremontado = " where t_maestroriesgos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (string.IsNullOrEmpty(litwhere) == false)
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }

			List<MaestroPuestos> ListaPuestos = new MaestroPuestos().ListaMaestroMaestroPuestos(_mn, "");

            List<MaestroRiesgos> LosTopes = new List<MaestroRiesgos>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            string Comando = "select t_maestroriesgos.id, " +
                              "t_maestroriesgos.nombre, " +
                              "t_puestoriesgo.valorminimo, " +
                              "t_maestroriesgos.escala_id, " +
                              "t_maestroescalas.*, " +
							  "isnull(t_puestoriesgo.puesto_id, '-1') PuestoId, " +
							  "t_maestroriesgos.instalacion_id,t_maestroriesgos.instalacionemp_id,t_maestroriesgos.instalacioncent_id,t_maestroriesgos.instalaciongrup_id " +
                        "from t_maestroriesgos " +
                        "left join t_maestroescalas on t_maestroescalas.id = t_maestroriesgos.escala_id " +
                        "left join t_puestoriesgo on t_puestoriesgo.riesgo_id = t_maestroriesgos.id " +
                        "left join t_trabajadorpuesto on t_trabajadorpuesto.puesto_id =  t_puestoriesgo.puesto_id " +
                        litwheremontado +
                        "and t_maestroescalas.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                        "and t_maestroescalas.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                        "and t_maestroescalas.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                        "and t_maestroescalas.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        MaestroRiesgos ElTope = new MaestroRiesgos();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        ElTope.IdEscala = Convert.ToInt32(reader["escala_id"]);
                        ElTope.Valor = Convert.ToInt32(reader["valorminimo"]);
                        ElTope.Valormaximo = Convert.ToInt32(reader["valormaximo"]);
                        ElTope.Txt1 = Convert.ToString(reader["txt1"]);
                        ElTope.Pto1 = Convert.ToInt32(reader["pto1"]);
                        ElTope.Txt2 = Convert.ToString(reader["txt2"]);
                        ElTope.Pto2 = Convert.ToInt32(reader["pto2"]);
                        ElTope.Txt3 = Convert.ToString(reader["txt3"]);
                        ElTope.Pto3 = Convert.ToInt32(reader["pto3"]);
                        ElTope.Txt4 = Convert.ToString(reader["txt4"]);
                        ElTope.Pto4 = Convert.ToInt32(reader["pto4"]);
                        ElTope.Txt5 = Convert.ToString(reader["txt5"]);
                        ElTope.Pto5 = Convert.ToInt32(reader["pto5"]);
                        ElTope.Txt6 = Convert.ToString(reader["txt6"]);
                        ElTope.Pto6 = Convert.ToInt32(reader["pto6"]);
                        ElTope.Txt7 = Convert.ToString(reader["txt7"]);
                        ElTope.Pto7 = Convert.ToInt32(reader["pto7"]);
                        ElTope.Txt8 = Convert.ToString(reader["txt8"]);
                        ElTope.Pto8 = Convert.ToInt32(reader["pto8"]);
                        ElTope.Txt9 = Convert.ToString(reader["txt9"]);
                        ElTope.Pto9 = Convert.ToInt32(reader["pto9"]);
                        ElTope.Txt10 = Convert.ToString(reader["txt10"]);
                        ElTope.Pto10 = Convert.ToInt32(reader["pto10"]);
                        ElTope.Txt11 = Convert.ToString(reader["txt11"]);
                        ElTope.Pto11 = Convert.ToInt32(reader["pto11"]);
                        ElTope.Txt12 = Convert.ToString(reader["txt12"]);
                        ElTope.Pto12 = Convert.ToInt32(reader["pto12"]);
                        ElTope.Txt13 = Convert.ToString(reader["txt13"]);
                        ElTope.Pto13 = Convert.ToInt32(reader["pto13"]);
                        ElTope.Txt14 = Convert.ToString(reader["txt14"]);
                        ElTope.Pto14 = Convert.ToInt32(reader["pto14"]);
                        ElTope.Txt15 = Convert.ToString(reader["txt15"]);
                        ElTope.Pto15 = Convert.ToInt32(reader["pto15"]);
                        ElTope.Txt16 = Convert.ToString(reader["txt16"]);
                        ElTope.Pto16 = Convert.ToInt32(reader["pto16"]);
                        ElTope.Txt17 = Convert.ToString(reader["txt17"]);
                        ElTope.Pto17 = Convert.ToInt32(reader["pto17"]);
                        ElTope.Txt18 = Convert.ToString(reader["txt18"]);
                        ElTope.Pto18 = Convert.ToInt32(reader["pto18"]);
                        ElTope.Txt19 = Convert.ToString(reader["txt19"]);
                        ElTope.Pto19 = Convert.ToInt32(reader["pto19"]);
                        ElTope.Txt20 = Convert.ToString(reader["txt20"]);
                        ElTope.Pto20 = Convert.ToInt32(reader["pto20"]);
                        ElTope.Txt21 = Convert.ToString(reader["txt21"]);
                        ElTope.Pto21 = Convert.ToInt32(reader["pto21"]);
                        ElTope.Txt22 = Convert.ToString(reader["txt22"]);
                        ElTope.Pto22 = Convert.ToInt32(reader["pto22"]);
                        ElTope.Txt23 = Convert.ToString(reader["txt23"]);
                        ElTope.Pto23 = Convert.ToInt32(reader["pto23"]);
                        ElTope.Txt24 = Convert.ToString(reader["txt24"]);
                        ElTope.Pto24 = Convert.ToInt32(reader["pto24"]);
                        ElTope.Txt25 = Convert.ToString(reader["txt25"]);
                        ElTope.Pto25 = Convert.ToInt32(reader["pto25"]);

						int PuestoId = Convert.ToInt32(reader["PuestoId"]);
						ElTope.NombrePuesto = PuestoId > -1 ? ListaPuestos.Find(x => x.Identificador == PuestoId).Nombre : "";

						if (ElTope.Valor > 0)
						{
							ElTope.NombreEscala = Convert.ToString(reader["txt" + ElTope.Valor.ToString()]) + " (" + ElTope.Valor + ")";
						}
						else
						{
							ElTope.NombreEscala = "(" + ElTope.Valor.ToString() + ")";
						}

						ElTope.Instalacion_id = Convert.ToInt32(reader["instalacion_id"]);
                        ElTope.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        ElTope.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        ElTope.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }

        public List<MaestroRiesgos> ListaEscalas(ManagerNomina _mn)
        {
            List<MaestroRiesgos> LosTopes = new List<MaestroRiesgos>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select id, nombre " +
                      "from t_maestroEscalas " +
                      "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                      "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                      "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        MaestroRiesgos ElTope = new MaestroRiesgos();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }
        public int ComprobarNombre(ManagerNomina _mn, string Nombre, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite codigo  2=se repite nombre

            string _condicion = "";

            if (Identificador == -1)
            {
                // Alta
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and nombre COLLATE Modern_Spanish_CI_AI = '" + Nombre + "'";
            }
            else
            {
                // Modificacion
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and id <> " + Identificador + " and nombre COLLATE Modern_Spanish_CI_AI = '" + Nombre + "'";
            }

            List<MaestroRiesgos> LosTopes = new List<MaestroRiesgos>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select t_maestroriesgos.id, t_maestroriesgos.nombre " +
                      "from t_maestroriesgos " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DatosError = 1;
                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;
        }

        public MaestroRiesgos()
        {

        }
    }

}
