using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;

namespace NominaWeb
{
    public class Documentos
    {
        #region get/set
        public int Identificador { get; set; }
        public string Origen { get; set; }
        public int Origen_id { get; set; }
        public string Nombre { get; set; }
        public string NombreFichero { get; set; }
        public string Ruta { get; set; }
        public string Info { get; set; }
        public string Publico { get; set; }
		public int AreaId { get; set; }
		public string AreaNombre { get; set; }
        public string CodigoPC { get; set; }
        public string FechaSubidaStr { get; set; }
        public string RequiereFirma { get; set; }
        public DateTime FecFirma { get; set; }
        public string FecFirmaStr { get; set; }
        public string Dispositivo { get; set; }
        public string Consentimiento { get; set; }
        public string AcuseRecibo { get; set; }
        #endregion

        public int CrearMaestroDocumentos(ManagerNomina _mn, string Origen, int Origen_id,
                                          string Nombre, int AreaId, string Ruta,
                                          string Info, string Publico, string CodigoPC, string RequiereFirma)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into c_documentos " +
                             "(origen, origen_id, nombre, " +
                             "ruta,info,publico,requierefirma, " +
                             "instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id, area_id, codigopedidocompra, fecha_subida) " +
                             "values ('" +
                             Origen + "','" +
                             Origen_id + "','" +
                             Nombre + "','" +
                             Ruta + "','" +
                             Info + "','" +
                             Publico + "','" +
                             RequiereFirma + "','" +
                             _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                             _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                             _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                             _mn.login_datos.instalacion_datos.GrupoEstad + "','" +
                             AreaId + "','" +
                             CodigoPC + "', '" + DateTime.Now.ToShortDateString() + "') " +
                             ";SELECT SCOPE_IDENTITY()";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            var _idreciencreado = EstaInst.ExecuteScalar();
            Conexion.Close();

            return Convert.ToInt32(_idreciencreado);
        }

        public void ActualizarMaestroDocumentos(ManagerNomina _mn, Documentos R)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update c_documentos set " +
                             "origen    = '" + R.Origen + "', " +
                             "origen_id = '" + R.Origen_id + "', " +
                             "nombre    = '" + R.Nombre + "', " +
                             //"ruta      = '" + R.Ruta + "', " +
                             "info      = '" + R.Info + "', " +
                             "publico   = '" + R.Publico + "', " +
                             "requierefirma = '" + R.RequiereFirma + "', " +
                             "fecfirma = '" + R.FecFirmaStr + "', " +
                             "dispositivo = '" + R.Dispositivo + "', " +
                             "consentimiento = '" + R.Consentimiento + "', " +
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where id = '" + R.Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public string BorrarMaestroDocumentosSegunOrigen(ManagerNomina _mn,string origen, int origen_id)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select c_documentos.id from c_documentos " +
                             "where c_documentos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and c_documentos.origen = '" + origen + "' " +
                             "and c_documentos.origen_id = '" + origen_id + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            int _identificador = 0;
            try
            {
                var _este = EstaInst.ExecuteScalar();
                if (_este != null)
                {
                    _identificador = (int)_este;
                }
            }
            catch
            {

            }
            Conexion.Close();
            if (_identificador > 0)
            {
                this.BorrarMaestroDocumentos(_mn, _identificador);
            }

            return "";
        }

        public string BorrarMaestroDocumentos(ManagerNomina _mn, 
                                              int Identificador)
        {
            try
            {
                string RutaDocumentosCarpeta = new Documentos().ListaMaestroDocumentos(_mn, " and c_documentos.id = '" + Identificador + "' ")[0].Ruta;
                string[] Documentos = Directory.GetFiles(RutaDocumentosCarpeta);

                if (File.Exists(Documentos[0]))
                {
                    File.Delete(Documentos[0]);
                }

                if (Directory.GetFiles(RutaDocumentosCarpeta).Length == 0)
                {
                    Directory.Delete(RutaDocumentosCarpeta);
                }
            }
            catch
            {
                //return "Error";
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from c_documentos where id = '" + Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return "";
        }

        public string BorrarMaestroDocumentos(ManagerNomina _mn, 
                                              string litwhere)
        {
            string litwheremontado = " where c_documentos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (!string.IsNullOrEmpty(litwhere))
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }
            
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from c_documentos "+
                             litwheremontado + " " +
                             "and c_documentos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_documentos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_documentos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
            return "";
        }

        public void ActualizarDesdeFirma(ManagerNomina _mn, int Id, string Ip, string consentimiento, string acuseRecibo)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update c_documentos set fecfirma = '" + DateTime.Now + "',dispositivo = '" + Ip.Trim() + "', consentimiento = '" + consentimiento + "', acuserecibo = '" + acuseRecibo + "' " +
                             "where id = '" + Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public List<Documentos> ListaMaestroDocumentos(ManagerNomina _mn, string litwhere)
        {
            List<Documentos> LosTopes = new List<Documentos>();

			string litwheremontado = " where c_documentos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (!string.IsNullOrEmpty(litwhere))
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select c_documentos.id, c_documentos.origen, " +
                             "c_documentos.origen_id, c_documentos.nombre, " +
                             "c_documentos.ruta, c_documentos.info, " +
                             "c_documentos.publico," +
                             "c_documentos.requierefirma," +
                             "c_documentos.fecfirma," +
                             "c_documentos.dispositivo," +
                             "c_documentos.consentimiento," +
                             "c_documentos.area_id," +
                             "c_documentos.codigopedidocompra," +
                             "c_documentos.fecha_subida,  " +
                             "c_documentos.acuserecibo " +
                             "from c_documentos " +
                             "left join t_trabajadorcursos on t_trabajadorcursos.id = c_documentos.origen_id  " +
                             litwheremontado + " " +
                             "and c_documentos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_documentos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_documentos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Documentos ElTope = new Documentos();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Origen = Convert.ToString(reader["origen"]);
                        ElTope.Origen_id = Convert.ToInt32(reader["origen_id"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        ElTope.Ruta = Convert.ToString(reader["ruta"]) + "\\" + ElTope.Identificador.ToString(); // POR QUÉ ?
                        ElTope.Info = Convert.ToString(reader["info"]);
                        ElTope.Publico = Convert.ToString(reader["publico"]);
                        ElTope.RequiereFirma = Convert.ToString(reader["requierefirma"]);
                        ElTope.FecFirmaStr = "";
                        if (!string.IsNullOrEmpty(reader["fecfirma"].ToString()))
                        {
                            ElTope.FecFirma = Convert.ToDateTime(reader["fecfirma"]);
                            ElTope.FecFirmaStr = Convert.ToDateTime(reader["fecfirma"]).ToShortDateString();
                        }
                        ElTope.Dispositivo = Convert.ToString(reader["dispositivo"]);
                        ElTope.Consentimiento = Convert.ToString(reader["consentimiento"]);
                        ElTope.AcuseRecibo = Convert.ToString(reader["acuserecibo"]);
                        ElTope.AreaId = Convert.ToInt32(reader["area_id"]);

                        ElTope.CodigoPC = Convert.ToString(reader["codigopedidocompra"]);
                        if (!string.IsNullOrEmpty(reader["fecha_subida"].ToString()))
                        {
                            ElTope.FechaSubidaStr = Convert.ToDateTime(reader["fecha_subida"]).ToShortDateString();
                        }

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }
        public List<Documentos> ListaDocumentosDelTrabajador(ManagerNomina _mn, int Id)
        {
            List<Documentos> LosTopes = new List<Documentos>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            string Comando = "select c_documentos.id,c_documentos.origen,c_documentos.origen_id,c_documentos.nombre,c_documentos.ruta,c_documentos.info,c_documentos.area_id,c_documentos.fecha_subida,c_documentos.requierefirma,c_documentos.fecfirma,c_documentos.dispositivo,c_documentos.consentimiento,c_documentos.acuserecibo " +
                             "from c_documentos " +
                             "inner join t_trabajadorcursos on t_trabajadorcursos.curso_id = c_documentos.origen_id " +
                             "where c_documentos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                               "and c_documentos.origen = 'CURS' and t_trabajadorcursos.trab_id = " + Id + " " +
                             "union " +
                             "select c_documentos.id,c_documentos.origen,c_documentos.origen_id,c_documentos.nombre,c_documentos.ruta,c_documentos.info,c_documentos.area_id,c_documentos.fecha_subida,c_documentos.requierefirma,c_documentos.fecfirma,c_documentos.dispositivo,c_documentos.consentimiento,c_documentos.acuserecibo " +
                             "from c_documentos " +
                             "inner join c_trabajadores on c_trabajadores.id = c_documentos.origen_id " +
                             "where c_documentos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                               "and c_documentos.origen = 'TRAB' and c_trabajadores.id = " + Id + " " +
                             "union " +
                             "select c_documentos.id,c_documentos.origen,c_documentos.origen_id,c_documentos.nombre,c_documentos.ruta,c_documentos.info,c_documentos.area_id,c_documentos.fecha_subida,c_documentos.requierefirma,c_documentos.fecfirma,c_documentos.dispositivo,c_documentos.consentimiento,c_documentos.acuserecibo " +
                             "from c_documentos " +
                             "inner join t_trabajadorcursos on t_trabajadorcursos.id = c_documentos.origen_id  " +
                             "where c_documentos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                               "and c_documentos.origen = 'TRAC'  and t_trabajadorcursos.id in (select t_trabajadorcursos.id from t_trabajadorcursos where t_trabajadorcursos.instalacion_id = c_documentos.instalacion_id and t_trabajadorcursos.trab_id= " + Id + " ) " +
                             "union " +
                             "select c_documentos.id,c_documentos.origen,c_documentos.origen_id,c_documentos.nombre,c_documentos.ruta,c_documentos.info,c_documentos.area_id,c_documentos.fecha_subida,c_documentos.requierefirma,c_documentos.fecfirma,c_documentos.dispositivo,c_documentos.consentimiento,c_documentos.acuserecibo " +
                             "from c_documentos " +
                             "inner join c_trabajadores on c_trabajadores.div1_id = c_documentos.origen_id " +
                             "where c_documentos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                               "and c_documentos.origen = 'GRUP' and c_trabajadores.id = " + Id + " " +
                             "union " +
                             "select c_documentos.id,c_documentos.origen,c_documentos.origen_id,c_documentos.nombre,c_documentos.ruta,c_documentos.info,c_documentos.area_id,c_documentos.fecha_subida,c_documentos.requierefirma,c_documentos.fecfirma,c_documentos.dispositivo,c_documentos.consentimiento,c_documentos.acuserecibo " +
                             "from c_documentos " +
                             "inner join c_empresas on c_empresas.id = c_documentos.origen_id " +
                             "inner join c_trabajadores on c_trabajadores.empresa_id = c_empresas.id " +
                             "where c_documentos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                               "and c_documentos.origen = 'EMPR' and c_trabajadores.id = " + Id + " " +
                             "union " +
                             "select c_documentos.id,c_documentos.origen,c_documentos.origen_id,c_documentos.nombre,c_documentos.ruta,c_documentos.info,c_documentos.area_id,c_documentos.fecha_subida,c_documentos.requierefirma,c_documentos.fecfirma,c_documentos.dispositivo,c_documentos.consentimiento,c_documentos.acuserecibo " +
                             "from c_documentos " +
                             "inner join t_trabajadorpuesto on t_trabajadorpuesto.puesto_id = c_documentos.origen_id " +
                             "inner join c_trabajadores on c_trabajadores.id = t_trabajadorpuesto.trab_id " +
                             "where c_documentos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                               "and c_documentos.origen = 'PUES' and c_trabajadores.id = " + Id + " " +
                             "union " +
                             "select c_documentos.id,c_documentos.origen,c_documentos.origen_id,c_documentos.nombre,c_documentos.ruta,c_documentos.info,c_documentos.area_id,c_documentos.fecha_subida,c_documentos.requierefirma,c_documentos.fecfirma,c_documentos.dispositivo,c_documentos.consentimiento,c_documentos.acuserecibo " +
                             "from c_documentos " +
                             "inner join c_TrabajadoresResponsables on c_TrabajadoresResponsables.resp_id = c_documentos.origen_id " +
                             "inner join c_trabajadores on c_trabajadores.id = c_TrabajadoresResponsables.trab_id " +
                             "where c_documentos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                               "and c_documentos.origen = 'RESP' and c_trabajadores.id = " + Id + " " +
                             "union " +
                             "select c_documentos.id,c_documentos.origen,c_documentos.origen_id,c_documentos.nombre,c_documentos.ruta,c_documentos.info,c_documentos.area_id,c_documentos.fecha_subida,c_documentos.requierefirma,c_documentos.fecfirma,c_documentos.dispositivo,c_documentos.consentimiento,c_documentos.acuserecibo " +
                             "from c_documentos " +
                             "inner join t_trabajadorcapacidad on t_trabajadorcapacidad.id = c_documentos.origen_id " +
                             "inner join c_trabajadores on c_trabajadores.id = t_trabajadorcapacidad.trab_id " +
                             "where c_documentos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                               "and c_documentos.origen = 'TITU' and c_trabajadores.id = " + Id + " " +
                             "union " +

                             "select c_documentos.id,c_documentos.origen,c_documentos.origen_id,c_documentos.nombre,c_documentos.ruta,c_documentos.info,c_documentos.area_id,c_documentos.fecha_subida,c_documentos.requierefirma,c_documentos.fecfirma,c_documentos.dispositivo,c_documentos.consentimiento,c_documentos.acuserecibo " +
                             "from c_trabajadoresavisoscab " +
                             "inner join c_documentos on c_documentos.origen_id = c_trabajadoresavisoscab.id and c_documentos.origen = 'INCI' " +
                             "where c_trabajadoresavisoscab.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             " and c_trabajadoresavisoscab.trab_id = " + Id + " " +

                             "union " +
                             "select c_documentos.id,c_documentos.origen,c_documentos.origen_id,c_documentos.nombre,c_documentos.ruta,c_documentos.info,c_documentos.area_id,c_documentos.fecha_subida,c_documentos.requierefirma,c_documentos.fecfirma,c_documentos.dispositivo,c_documentos.consentimiento,c_documentos.acuserecibo " +
                             "from c_documentos " +
                             "inner join c_TrabajadoresMandos on c_TrabajadoresMandos.mand_id = c_documentos.origen_id " +
                             "inner join c_trabajadores on c_trabajadores.div1_id = c_TrabajadoresMandos.div1_id " +
                             "where c_documentos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                               "and c_documentos.origen = 'MAND' and c_trabajadores.id = " + Id + " " +
                             // FALTA AÑADIR CORRECCION (PARA BUENOHERMANOS, QUIERE VER TODOS LOS JUSTIFICANTES DE UN EMPLEADO)
                             "union " +
                             "select c_documentos.id,c_documentos.origen,c_documentos.origen_id,c_documentos.nombre,c_documentos.ruta,c_documentos.info,c_documentos.area_id,c_documentos.fecha_subida,c_documentos.requierefirma,c_documentos.fecfirma,c_documentos.dispositivo,c_documentos.consentimiento,c_documentos.acuserecibo " +
                             "from p_hcocab " +
                             "inner join c_documentos on c_documentos.origen_id = p_HcoCab.id and c_documentos.origen = 'CORR' " +
                             "where p_hcocab.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                               "and p_hcocab.trab_id = " + Id +" " +
                             "order by origen";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Documentos ElTope = new Documentos();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Origen = Convert.ToString(reader["origen"]);
                        ElTope.Origen_id = Convert.ToInt32(reader["origen_id"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        ElTope.Ruta = Convert.ToString(reader["ruta"]);
                        ElTope.Info = Convert.ToString(reader["info"]);
						ElTope.AreaId = Convert.ToInt32(reader["area_id"]);
						

                        if (!string.IsNullOrEmpty(reader["fecha_subida"].ToString()))
                        {
                            ElTope.FechaSubidaStr = Convert.ToDateTime(reader["fecha_subida"]).ToShortDateString();
                        }

                        ElTope.RequiereFirma = Convert.ToString(reader["requierefirma"]);
                        ElTope.FecFirmaStr = "";
                        if (!string.IsNullOrEmpty(reader["fecfirma"].ToString()))
                        {
                            ElTope.FecFirma = Convert.ToDateTime(reader["fecfirma"]);
                            ElTope.FecFirmaStr = Convert.ToDateTime(reader["fecfirma"]).ToString();
                        }
                        ElTope.Dispositivo = Convert.ToString(reader["dispositivo"]);
                        ElTope.Consentimiento = Convert.ToString(reader["consentimiento"]);
                        ElTope.AcuseRecibo = Convert.ToString(reader["acuserecibo"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }
        public string ComprobarRutaParaDocumentos(string RutaAComprobar,
                                                  int id_instalacion,
                                                  int id_elemento,
                                                  int id_paraDocumento)
        {
            /*if (string.IsNullOrEmpty(RutaAComprobar) == false)
            {
                // P.E. Carpeta Temporales: localizar la ruta
                DirectoryInfo ElDirectorio = new DirectoryInfo(RutaAComprobar);
                if (ElDirectorio.Exists == false)
                {
                    ElDirectorio.Create();
                }
                // Localizar instalacion_id dentro de esa ruta
                RutaAComprobar = RutaAComprobar + "\\" + id_instalacion;
                ElDirectorio = new DirectoryInfo(RutaAComprobar);
                if (ElDirectorio.Exists == false)
                {
                    ElDirectorio.Create();
                }
                // Localizar el id del elemento (id_notificacion, 
                // id_puesto, id_usuario, id_curso, id trabajador ...)
                RutaAComprobar = RutaAComprobar + "\\" + id_elemento;
                ElDirectorio = new DirectoryInfo(RutaAComprobar);
                if (ElDirectorio.Exists == false)
                {
                    ElDirectorio.Create();
                }

                if (id_paraDocumento > -1)
                {
                    // Localizar el id del documento (id de la tabla c_documentos, 
                    RutaAComprobar = RutaAComprobar + "\\" + id_paraDocumento;
                    ElDirectorio = new DirectoryInfo(RutaAComprobar);
                    if (ElDirectorio.Exists == false)
                    {
                        ElDirectorio.Create();
                    }
                }

            }*/
            return RutaAComprobar;
        }

        public string EncriptarFichero(string Fichero,
                                       string CarpetaTmp,
                                       string CarpetaDestino,
                                       string BorrarDespuesDeEncriptar)
        {
            string _ficherofinal = "";

            if (string.IsNullOrEmpty(CarpetaTmp) == false &&
                string.IsNullOrEmpty(CarpetaDestino) == false)
            {
                GestorCrypto _accesocrypt = new GestorCrypto("R");

                //// Borrar todo lo que haya en la carpeta temporal del usuario logeado
                //Array.ForEach(Directory.GetFiles(@CarpetaTmp), File.Delete);

                // Copiar el fichero a la carpeta temporal del usuario logeado
                FileInfo _original = new FileInfo(@CarpetaTmp + "\\" + @Fichero);
                //_original.CopyTo(CarpetaTmp + "\\" + _original.Name);

                // Encriptar esa copia del tmp
                _ficherofinal = CarpetaTmp + "\\" + _original.Name + ".encrypt";
                _accesocrypt.EncriptarFichero(CarpetaTmp + "\\" + _original.Name, 
                                             _ficherofinal,
                                             BorrarDespuesDeEncriptar);

                // Copiar el encriptado a la carpeta de destino final
                FileInfo _encriptado = new FileInfo(@_ficherofinal);
                // Borrar si ya existe en destino uno igual
                FileInfo _aborrar = new FileInfo(CarpetaDestino + "\\\\" + _encriptado.Name);
                _aborrar.Delete();
                // Finalmente crearlo
                _encriptado.CopyTo(CarpetaDestino + "\\" + _encriptado.Name);
                _ficherofinal = CarpetaDestino + "\\" + _encriptado.Name;
            }
            return _ficherofinal;
        }

        public string DesEncriptarFichero(string Fichero, string RutaTmpApliweb, string NominaOResto)
        {
            string _ficherofinal = ""; string _ficherofinalaborrar = "";

            //string _carpetatmp = "";

            //_carpetatmp = this.ComprobarRutaParaDocumentos(RutaTmpApliweb,
            //                                                _mn.login_datos.instalacion_datos.IdInstalacion,
            //                                                _mn.login_datos.DatosLogin.Id);

            string _rdo = "";
            if (string.IsNullOrEmpty(RutaTmpApliweb) == false)
            {
                GestorCrypto _accesocrypt = new GestorCrypto(NominaOResto);

                // Borrar todo lo que haya en la carpeta temporal del usuario logeado
                Array.ForEach(Directory.GetFiles(@RutaTmpApliweb), File.Delete);

                // Copiar el fichero a la carpeta temporal del usuario logeado
                FileInfo _original = new FileInfo(@Fichero);
                _original.CopyTo(RutaTmpApliweb + "\\" + _original.Name);

                // Desencriptar esa copia del tmp
                _ficherofinal = RutaTmpApliweb + "\\" + _original.Name;
                _ficherofinalaborrar = _ficherofinal;
                _ficherofinal = _ficherofinal.Replace(".encrypt", "");
                _rdo = _original.Name.Replace(".encrypt", "");
                _accesocrypt.DesencriptarFichero(RutaTmpApliweb + "\\" + _original.Name, _ficherofinal);

                // Borra el .encrypt
                FileInfo _aborrar = new FileInfo(@_ficherofinalaborrar);
                _aborrar.Delete();

            }
            return _rdo;
        }

        public string RecuperarRutaTmpFichero(string Fichero, string RutaTmpApliweb, string NominaOResto)
        {
            string _ficherofinal = "";

            if (string.IsNullOrEmpty(RutaTmpApliweb) == false)
            {
                GestorCrypto _accesocrypt = new GestorCrypto(NominaOResto);

                // Borrar todo lo que haya en la carpeta temporal del usuario logeado
                Array.ForEach(Directory.GetFiles(@RutaTmpApliweb), File.Delete);

                // Copiar el fichero a la carpeta temporal del usuario logeado
                FileInfo _original = new FileInfo(@Fichero);
                _original.CopyTo(RutaTmpApliweb + "\\" + _original.Name);

                // Desencriptar esa copia del tmp
                _ficherofinal = RutaTmpApliweb + "\\" + _original.Name;

            }
            return _ficherofinal;
        }


        public string[] MoverDocumentoASaveTmp(ManagerNomina _mn, string Fichero, string NombreFicheroFinal)
        {
            string _rutatmp = "";

            _rutatmp = this.ComprobarRutaParaDocumentos(_mn.login_datos.instalacion_datos.RutaSaveCarpeta,
                                                        _mn.login_datos.instalacion_datos.IdInstalacion,
                                                        _mn.login_datos.Identificador,
                                                        -1);

            if (!string.IsNullOrEmpty(_rutatmp))
            {
                // Borrar todo lo que haya en la carpeta temporal del usuario logeado
                Array.ForEach(Directory.GetFiles(_rutatmp), File.Delete);

                // Copiar el fichero a la carpeta temporal del usuario logeado
                FileInfo _original = new FileInfo(@Fichero);
                _original.CopyTo(_rutatmp + "\\" + NombreFicheroFinal);
            }

            string[] _args2 = new string[] { _rutatmp, NombreFicheroFinal };
            return _args2;
        }

        public string GetDondeGuardarDocumentoTmp(ManagerNomina _mn, string BorrarContenidoCarpeta)
        {
            string _rdo = "";
            _rdo = this.ComprobarRutaParaDocumentos(
                                             _mn.login_datos.instalacion_datos.RutaTmp,
                                             _mn.login_datos.instalacion_datos.IdInstalacion,
                                             _mn.login_datos.Identificador,
                                             -1);

            if (!string.IsNullOrEmpty(_rdo))
            {
                if (BorrarContenidoCarpeta == "S")
                {
                    this.BorrarCarpeta(_rdo, false);
                }
            }
            return _rdo;
        }

        public void BorrarCarpeta(string _carpetaAborrar, bool BorrarCarpeta)
        {
            if (string.IsNullOrEmpty(_carpetaAborrar) == false)
            {
                try {
                    Array.ForEach(Directory.GetFiles(_carpetaAborrar), File.Delete);
                    if (BorrarCarpeta)
                    {
                        Directory.Delete(_carpetaAborrar);
                    }
                }
                catch { }
            }
        }

        public string[] DondeGuardarFin(ManagerNomina _mn, string TipoDocumento, int IdRecienCreado, int IdDocumento)
        {
            string _dondeguardar = "";
            Instalaciones _datosinst = _mn.login_datos.instalacion_datos;

            switch (TipoDocumento)
            {
                case ManagerNomina.DOCUMENTO_EMPRESA:                { _dondeguardar = _datosinst.RutaEmpresaCarpeta;        break; }
                case ManagerNomina.DOCUMENTO_GRUPO:                  { _dondeguardar = _datosinst.RutaGruposCarpeta;         break; }
                case ManagerNomina.DOCUMENTO_CURSO:                  { _dondeguardar = _datosinst.RutaCursos;                break; }
                case ManagerNomina.DOCUMENTO_PUESTO:                 { _dondeguardar = _datosinst.RutaPuestos;               break; }
                case ManagerNomina.DOCUMENTO_TRABAJADOR:             { _dondeguardar = _datosinst.RutaTrabParticular;        break; }
                case ManagerNomina.DOCUMENTO_TRABAJADORCURSO:        { _dondeguardar = _datosinst.RutaTrabCursos;            break; }
                case ManagerNomina.DOCUMENTO_PROYECTO:               { _dondeguardar = _datosinst.RutaProyectos;             break; }
                case ManagerNomina.DOCUMENTO_VACANTE:                { _dondeguardar = _datosinst.RutaVacantesCarpeta;       break; }
                case ManagerNomina.DOCUMENTO_NOTIFICACIONES:         { _dondeguardar = _datosinst.RutaNotificaciones;        break; }
                case ManagerNomina.DOCUMENTO_INCIDENCIAS:            { _dondeguardar = _datosinst.RutaTrabIncidencias;       break; }
                case ManagerNomina.DOCUMENTO_TABLON:                 { _dondeguardar = _datosinst.RutaTablonCarpeta;         break; }
                case ManagerNomina.DOCUMENTO_CORRECCION:             { _dondeguardar = _datosinst.RutaCorreccion;            break; }
                case ManagerNomina.DOCUMENTO_TITULO:                 { _dondeguardar = _datosinst.RutaTrabTitulos;           break; }
                case ManagerNomina.DOCUMENTO_FABRICADO_PEDIDOCOMPRA: { _dondeguardar = _datosinst.RutaFabricadoPedidoCompra; break; }
                case ManagerNomina.DOCUMENTO_FABRICADO_ORDENFABRICA: { _dondeguardar = _datosinst.RutaFabricadoOrdenFabrica; break; }
                case ManagerNomina.DOCUMENTO_FABRICADO_ARTICULO:     { _dondeguardar = _datosinst.RutaFabricadoArticulo;     break; }
                case ManagerNomina.DOCUMENTO_FABRICADO_ALBARAN:      { _dondeguardar = _datosinst.RutaFabricadoAlbaran;      break; }
                case ManagerNomina.DOCUMENTO_FABRICADO_LOGO_CLIENTE: { _dondeguardar = _datosinst.RutaFabricadoLogoCliente;  break; }
            }

            _dondeguardar = new Documentos().ComprobarRutaParaDocumentos(_dondeguardar, _datosinst.IdInstalacion, IdRecienCreado, IdDocumento);
            return new string[] { _dondeguardar, TipoDocumento };
        }
        
        public int GuardarDocumento(ManagerNomina _mn,
                                     string TipoDocumento,
                                     string NombreDocumento,
									 int AreaId,
                                     string InforDocumento,
                                     string PublicoPrivado,
                                     int IdTablaOrigen,
                                     string ListaAdjuntos,
                                     string CarpetaTmp,
                                     bool EsElUltimo,
                                     string BorrarDespuesDeEncriptar,
                                     string CodigoPC,
                                     string RequiereFirma)
        {

            string[] Args0 = this.DondeGuardarFin(_mn, TipoDocumento, IdTablaOrigen, -1);

            string _carpetaFin = Convert.ToString(Args0[0]);
            string _tipoOrigenEnTablaC_Documentos = Convert.ToString(Args0[1]);

            // Insert en tabla c_documentos
            _carpetaFin = _carpetaFin.Replace("\\", "\\\\");
            int _idreciencreado_EnC_Documentos = this.CrearMaestroDocumentos(
                                                         _mn,
                                                         _tipoOrigenEnTablaC_Documentos,
                                                         IdTablaOrigen,
                                                         NombreDocumento,
														 AreaId,
                                                         _carpetaFin,
                                                         InforDocumento,
                                                         PublicoPrivado, CodigoPC, RequiereFirma);


            Args0 = this.DondeGuardarFin(_mn, TipoDocumento, IdTablaOrigen, _idreciencreado_EnC_Documentos);

            _carpetaFin = Convert.ToString(Args0[0]);
            _tipoOrigenEnTablaC_Documentos = Convert.ToString(Args0[1]);



            // Encriptar y colocar los ficheros en su carpeta destino
            string _ficheroencriptadofinal = "";
            foreach (string _fichero in ListaAdjuntos.Split(';'))
            {
                _ficheroencriptadofinal = this.EncriptarFichero(_fichero,
                                                                CarpetaTmp,
                                                                _carpetaFin,
                                                                BorrarDespuesDeEncriptar);
            }

            // Borrar basura (documentos originales subidos a tmp)
            if (EsElUltimo)
            {
                this.BorrarCarpeta(CarpetaTmp, true);
            }

            return _idreciencreado_EnC_Documentos;
        }
        public Documentos()
        {

        }
    }

}
