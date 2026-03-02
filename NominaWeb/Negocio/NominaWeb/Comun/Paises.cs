using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class Paises
    {
        public int Identificador { get; set; }
        public string Nombre { get; set; }
        public int Codigo { get; set; }
        public int Instalacion_id { get; set; }
        public int InstalacionEmp { get; set; }
        public int InstalacionCent { get; set; }
        public int InstalacionGrup { get; set; }

        public void CrearMaestroPais(ManagerNomina _mn, int Codigo, string Nombre)
        {

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into c_pais (codigo, nombre, instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values (" + Codigo + ",'" + Nombre + "','" +
                             _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                             _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                             _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                             _mn.login_datos.instalacion_datos.GrupoEstad + "')";
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            TablaLog _esta = new TablaLog();
            TablaLog _busca = _esta.ListaMaestroTablaLog(_mn).Find(x => x.Tabla == "c_pais");
            if (_busca != null)
            {
                _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_pais", "A", Codigo.ToString());
            }

            _mn.login_datos.maestropaises = null;
            new MaestrosEnMemoria().CargaMaestro_Paises(_mn);
        }

        public void ActualizarMaestroPais(ManagerNomina _mn, int Id, int Codigo, string Nombre)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update c_pais " +
                             "set codigo=" + Codigo + ", " +
                             "nombre = '" + Nombre + "', " +
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where id = '" + Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            TablaLog _esta = new TablaLog();
            TablaLog _busca = _esta.ListaMaestroTablaLog(_mn).Find(x => x.Tabla == "c_pais");
            if (_busca != null)
            {
                _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_pais", "M", Codigo.ToString());
            }

            _mn.login_datos.maestropaises = null;
            new MaestrosEnMemoria().CargaMaestro_Paises(_mn);
        }

        public string BorrarMaestroPais(ManagerNomina _mn, int Id)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "c_pais", Id);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from c_pais where id = '" + Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();


            _mn.login_datos.maestropaises = null;
            new MaestrosEnMemoria().CargaMaestro_Paises(_mn);

            TablaLog _esta = new TablaLog();
            TablaLog _busca = _esta.ListaMaestroTablaLog(_mn).Find(x => x.Tabla == "c_pais");
            if (_busca != null)
            {
                string Codigo = new Paises().ListaMaestroPais(_mn, " and c_pais.id = '" + Id + "' ")[0].Codigo.ToString();
                _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_pais", "B", Codigo);
            }
            return "";
        }

        public List<Paises> ListaMaestroPais(ManagerNomina _mn, string litwhere)
        {
            if (_mn.login_datos.maestropaises != null && _mn.login_datos.maestropaises.Count > 0)
            {
                return _mn.login_datos.maestropaises;
            }
            
            List<Paises> LosTopes = new List<Paises>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select c_pais.id, " +
                                    "c_pais.codigo, " +
                                    "c_pais.nombre, " +
                                    "c_pais.instalacion_id,c_pais.instalacionemp_id,c_pais.instalacioncent_id,c_pais.instalaciongrup_id " +
                             "from c_pais " +
                             "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             litwhere +
                             " order by nombre ";
            string CodigosLOPD = "";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Paises ElTope = new Paises();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Codigo = Convert.ToInt32(reader["codigo"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        ElTope.Instalacion_id = Convert.ToInt32(reader["instalacion_id"]);
                        ElTope.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        ElTope.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        ElTope.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);

                        CodigosLOPD += ElTope.Codigo + ", ";
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            TablaLog _esta = new TablaLog();
            TablaLog _busca = _esta.ListaMaestroTablaLog(_mn).Find(x => x.Tabla == "c_pais");
            if (_busca != null)
            {
                _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_pais", "C", CodigosLOPD);
            }

            return LosTopes;
        }

        public List<Paises> ListaMaestroPaisSoloEstos(ManagerNomina _mn)
        {
            if (_mn.login_datos.maestropaises != null && _mn.login_datos.maestropaises.Count > 0)
            {
                return _mn.login_datos.maestropaises;
            }

            List<Paises> LosTopes = new List<Paises>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "";

            try
            {
                Comando = new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and a_parametros.nombre = 'LISTA_PAISES' ")[0].Valor;
                Comando = Comando.Replace("#", Convert.ToString(_mn.login_datos.instalacion_datos.IdInstalacion));
            }
            catch { }

            if (string.IsNullOrEmpty(Comando))
            {
                Comando = "select c_pais.id, " +
                                 "c_pais.codigo, " +
                                 "c_pais.nombre, " +
                                 "c_pais.instalacion_id,c_pais.instalacionemp_id,c_pais.instalacioncent_id,c_pais.instalaciongrup_id " +
                          "from c_pais " +
                          "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                          "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                          "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                          "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                          "order by nombre ";
            }
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Paises ElTope = new Paises();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Codigo = Convert.ToInt32(reader["codigo"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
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

        public int ComprobarCodigo(ManagerNomina _mn, int Codigo, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite codigo

            string _condicion = "";
            if (Identificador == -1)
            {
                // Alta
                _condicion = "where c_pais.codigo = " + Codigo +
                             " and instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             " and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             " and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             " and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            }
            else
            {
                _condicion = "where c_pais.codigo = " + Codigo + " and c_pais.id <> " + Identificador +
                             " and instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             " and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             " and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             " and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_pais.codigo, c_pais.nombre " +
                      "from c_pais " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        int _Codigo = Convert.ToInt32(reader["codigo"]);
                        string _Nombre = Convert.ToString(reader["nombre"]);

                        if (Codigo == _Codigo)
                        {
                            DatosError = 1; //Se repite el codigo
                        }

                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;

        }

        public int ComprobarNombre(ManagerNomina _mn, int Codigo, string Nombre, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite codigo  2=se repite nombre

            string _condicion = "";

            if (Identificador == -1)
            {
                // Alta
                _condicion = "where nombre COLLATE Modern_Spanish_CI_AI = '" + Nombre + "' " +
                             " and instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             " and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             " and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             " and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            }
            else
            {
                // Modificacion
                _condicion = "where codigo <> " + Codigo + " and nombre COLLATE Modern_Spanish_CI_AI = '" + Nombre + "' " +
                             " and instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             " and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             " and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             " and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_pais.codigo, c_pais.nombre " +
                      "from c_pais " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        int _Codigo = Convert.ToInt32(reader["codigo"]);
                        string _Nombre = Convert.ToString(reader["nombre"]);

                        ManagerNomina _miNomina = new ManagerNomina();
                        DatosError = _miNomina.ComprobarSignos(Nombre, _Nombre);

                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;
        }

        public Paises()
        {

        }
    }

}
