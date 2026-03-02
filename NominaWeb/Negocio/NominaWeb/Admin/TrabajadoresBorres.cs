using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
namespace NominaWeb
{
    public class TrabajadoresBorres
    {
        #region get/set
        public int Identificador { get; set; }
        public string Aplicacion { get; set; }
        public int Sequencial { get; set; }
        public string BorrarEn { get; set; }
        public string Instruccion { get; set; }
        public int Instalacion_id { get; set; }
        public int InstalacionEmp { get; set; }
        public int InstalacionCent { get; set; }
        public int InstalacionGrup { get; set; }
        #endregion

        public int ComprobarClave(ManagerNomina _mn, string Aplicacion, int Secuencial, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite codigo  2=se repite nombre

            string _condicion = "";

            if (Identificador == -1)
            {
                // Alta
                _condicion = "where c_TrabajadoresBorres.instalacion_id    = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             " and c_TrabajadoresBorres.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             " and c_TrabajadoresBorres.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             " and c_TrabajadoresBorres.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             " and c_TrabajadoresBorres.aplicacion      = '" + Aplicacion + "' " +
                             " and c_TrabajadoresBorres.sequencial = '" + Secuencial + "' ";
            }
            else
            {
                // Modificacion
                _condicion = "where c_TrabajadoresBorres.instalacion_id    = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             " and c_TrabajadoresBorres.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             " and c_TrabajadoresBorres.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             " and c_TrabajadoresBorres.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             " and c_TrabajadoresBorres.aplicacion      = '" + Aplicacion + "' " +
                             " and c_TrabajadoresBorres.sequencial = '" + Secuencial + "' " +
                             " and c_TrabajadoresBorres.id <> '" + Identificador + "' ";
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_TrabajadoresBorres.aplicacion " +
                      "from c_TrabajadoresBorres " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        string _Aplicacion = Convert.ToString(reader["aplicacion"]);

                        ManagerNomina _miNomina = new ManagerNomina();
                        DatosError = _miNomina.ComprobarSignos(Aplicacion, _Aplicacion);

                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;
        }
        public void CrearTrabajadoresBorres(ManagerNomina _mn, string Aplicacion, int Sequencial, string Borraren, string Instruccion)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into c_TrabajadoresBorres (aplicacion,sequencial,borraren,instruccion," +
                             "instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values ('" + Aplicacion + "','" + Sequencial + "','" +
                             Borraren + "','" + Instruccion + "','" +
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

        public void ActualizarTrabajadoresBorres(ManagerNomina _mn, int IdTaskLog, string Aplicacion, int Sequencial, string Borraren, string Instruccion)
        {

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update c_TrabajadoresBorres " +
                             "set c_TrabajadoresBorres.aplicacion ='" + Aplicacion + "', " +
                             "c_TrabajadoresBorres.sequencial ='" + Sequencial + "', " +
                             "c_TrabajadoresBorres.borraren ='" + Borraren + "', instruccion ='" + Instruccion + "', " +
                             "c_TrabajadoresBorres.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "c_TrabajadoresBorres.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "c_TrabajadoresBorres.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where c_TrabajadoresBorres.id = '" + IdTaskLog + "' and c_TrabajadoresBorres.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }
        public string BorrarTrabajadoresBorres(ManagerNomina _mn, int Identificador)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from c_TrabajadoresBorres " +
                             "where c_TrabajadoresBorres.id = '" + Identificador + "' and c_TrabajadoresBorres.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
            return "";
        }

        public void BorrarTrabajador(ManagerNomina _mn, string condicion, int Identificador) // bool BorrarDeCP, bool BorrarDePO)
        {
            // Seleccionamos las tablas y las instrucciones
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select c_TrabajadoresBorres.instruccion, c_TrabajadoresBorres.borraren, c_TrabajadoresBorres.instalacion_id " +
                             "from c_TrabajadoresBorres " +
                             "where c_TrabajadoresBorres.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             condicion +
                             "order by c_TrabajadoresBorres.sequencial";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        string BorrarEn = Convert.ToString(reader["borraren"]).Trim();
                        string Instruccion = Convert.ToString(reader["instruccion"]).Trim();
                        string Instalacion_id = Convert.ToString(reader["instalacion_id"]);
                        string Trab = Convert.ToString(Identificador);

                        // Remplazamos las incognitas de la instruccion
                        Instruccion = Instruccion.Replace("#", Instalacion_id);
                        Instruccion = Instruccion.Replace("?", Trab);

                        if (BorrarEn.Trim().ToUpper() == "A_LOGINES")
                        {
                        }

                        // Borrar en cada tabla seleccionada anteriormente las celdas que contienen al trabajador
                        string Comando2 = "delete from " + BorrarEn + " " + Instruccion;
                        SqlConnection Conexion = new SqlConnection(Conecta);
                        Conexion.Open();
                        SqlCommand EstaInst = new SqlCommand(Comando2, Conexion);
                        EstaInst.ExecuteNonQuery();
                        Conexion.Close();
                    }
                    reader.Close();
                }
                connection.Close();
            }

            //// Ultimo paso de este proceso de borres: c_trabajadores y p_trabajadores
            //if (_mn.login_datos.instalacion_datos.TieneCP == "S" &&
            //    _mn.login_datos.instalacion_datos.TieneRH == "N")
            //{
            //    BorrarDePO = true;
            //}
            //if (_mn.login_datos.instalacion_datos.TieneCP == "N" &&
            //    _mn.login_datos.instalacion_datos.TieneRH == "S")
            //{
            //    BorrarDeCP = true;
            //}

            //// Borrar CP=>S  Borrar PORTAL=>S
            //if (BorrarDeCP && BorrarDePO)
            //{
            Conecta = _mn.login_datos.instalacion_datos.Conexion;
            SqlConnection Conexion1 = new SqlConnection(Conecta);
            Comando = "delete from p_trabajadores " +
                      "where p_Trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and p_Trabajadores.trab_id = '" + Identificador + "'";
            SqlCommand EstaInst1 = new SqlCommand(Comando, Conexion1);
            Conexion1.Open();
            EstaInst1.ExecuteNonQuery();
            Conexion1.Close();

            Comando = "delete from c_trabajadores " +
                      "where c_Trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and c_Trabajadores.id = '" + Identificador + "'";
            Conexion1.Open();
            EstaInst1 = new SqlCommand(Comando, Conexion1);
            EstaInst1.ExecuteNonQuery();
            Conexion1.Close();

            this.EliminarCarpetas1de2(_mn, Identificador);
            //}
            //else
            //{
            //    // Borrar CP=>S  Borrar PORTAL=>N
            //    if (BorrarDeCP && BorrarDePO == false)
            //    {
            //        Comando = "delete from p_trabajadores " +
            //                  "where p_Trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
            //                  "and p_Trabajadores.trab_id = '" + Identificador + "'";
            //        SqlConnection Conexion = new SqlConnection(Conecta);
            //        Conexion.Open();
            //        SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            //        EstaInst.ExecuteNonQuery();
            //        Conexion.Close();
            //    }
            //    else
            //    {
            //        // Borrar CP=>N  Borrar PORTAL=>S
            //        if (BorrarDeCP == false && BorrarDePO)
            //        {
            //            // Solo borrar de a_logines, y ya ha sido borrado 
            //            // desde la tabla c_trabajadoresborres
            //            this.EliminarCarpetas1de2(_mn, Identificador);
            //        }
            //    }
            //}
        }

        public void EliminarCarpetas1de2(ManagerNomina _mn, int Trab_id)
        {
            // Documentos Trabajador / Fotos
            if (string.IsNullOrEmpty(_mn.login_datos.instalacion_datos.RutaFotos) == false)
            {
                this.EliminarCarpetas2de2(_mn.login_datos.instalacion_datos.RutaFotos,
                                          Trab_id, "", "");
            }
            // Documentos Trabajador / Particulares
            if (string.IsNullOrEmpty(_mn.login_datos.instalacion_datos.RutaTrabParticular) == false)
            {
                this.EliminarCarpetas2de2(_mn.login_datos.instalacion_datos.RutaTrabParticular,
                                          Trab_id, "", "");
            }
            // Documentos Trabajador / Correccion de Incidencias
            if (string.IsNullOrEmpty(_mn.login_datos.instalacion_datos.RutaCorreccion) == false)
            {
                this.EliminarCarpetas2de2(_mn.login_datos.instalacion_datos.RutaCorreccion,
                                          Trab_id, "", "");
            }
            // Documentos del Trabajador / Cursos
            if (string.IsNullOrEmpty(_mn.login_datos.instalacion_datos.RutaTrabCursos) == false)
            {
                this.EliminarCarpetas2de2(_mn.login_datos.instalacion_datos.RutaTrabCursos,
                                          Trab_id, "", "");
            }
            // Documentos del Trabajador / Pedir Avisos
            if (string.IsNullOrEmpty(_mn.login_datos.instalacion_datos.RutaTrabIncidencias) == false)
            {
                this.EliminarCarpetas2de2(_mn.login_datos.instalacion_datos.RutaTrabIncidencias,
                                          Trab_id, "", "");
            }
            // Documentos del Trabajador / Proyectos
            if (string.IsNullOrEmpty(_mn.login_datos.instalacion_datos.RutaTrabPoryectos) == false)
            {
                this.EliminarCarpetas2de2(_mn.login_datos.instalacion_datos.RutaTrabPoryectos,
                                          Trab_id, "", "");
            }
            // Documentos del Trabajador / Titulos
            if (string.IsNullOrEmpty(_mn.login_datos.instalacion_datos.RutaTrabPoryectos) == false)
            {
                this.EliminarCarpetas2de2(_mn.login_datos.instalacion_datos.RutaTrabTitulos,
                                          Trab_id, "", "");
            }
            // Documentos del Trabajador / Nominas y 10T
            if (string.IsNullOrEmpty(_mn.login_datos.instalacion_datos.RutaNominas) == false)
            {
                this.EliminarCarpetas2de2(_mn.login_datos.instalacion_datos.RutaNominas,
                                          Trab_id, _mn.login_datos.DatosLogin.CodEmpresa, _mn.login_datos.DatosLogin.Codigo);
            }
        }

        public void EliminarCarpetas2de2(string carpeta,
                                         int idaborrar,
                                         string codempresa,
                                         string codtrabajador)
        {
            // Borrar por Id
            if (string.IsNullOrEmpty(codempresa) == false &&
                string.IsNullOrEmpty(codtrabajador) == false)
            {
                carpeta = carpeta + @"\" + codempresa + codtrabajador;
            }
            else
            {
                carpeta = carpeta + @"\" + idaborrar.ToString();
            }

            if (string.IsNullOrEmpty(carpeta) == false)
            {
                if (Directory.Exists(carpeta))
                {
                    try
                    {
                        // Borrar todo lo que haya en cada carpeta
                        Array.ForEach(Directory.GetFiles(@carpeta), File.Delete);
                        Directory.Delete(carpeta, true);
                    }
                    catch
                    {

                    }
                }
            }
        }

        public List<TrabajadoresBorres> ListaTrabajadoresBorres(ManagerNomina _mn, string litwhere)
        {
            List<TrabajadoresBorres> LosTopes = new List<TrabajadoresBorres>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select c_TrabajadoresBorres.id,c_TrabajadoresBorres.aplicacion, " +
                             "c_TrabajadoresBorres.sequencial,c_TrabajadoresBorres.borraren,c_TrabajadoresBorres.instruccion, " +
                             "c_TrabajadoresBorres.instalacion_id,c_TrabajadoresBorres.instalacionemp_id,c_TrabajadoresBorres.instalacioncent_id,c_TrabajadoresBorres.instalaciongrup_id " +
                             "from c_TrabajadoresBorres " +
                             "where c_TrabajadoresBorres.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and c_TrabajadoresBorres.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_TrabajadoresBorres.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_TrabajadoresBorres.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             litwhere;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresBorres ElTope = new TrabajadoresBorres();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Aplicacion = Convert.ToString(reader["aplicacion"]);
                        ElTope.Sequencial = Convert.ToInt32(reader["sequencial"]);
                        ElTope.BorrarEn = Convert.ToString(reader["borraren"]);
                        ElTope.Instruccion = Convert.ToString(reader["instruccion"]);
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

        public TrabajadoresBorres()
        {

        }
    }

}
