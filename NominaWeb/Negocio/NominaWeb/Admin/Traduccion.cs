using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class Traduccion
    {
        #region get/set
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
        private string traducido;
        public string Traducido
        {
            get { return traducido; }
            set { traducido = value; }
        }
        private int idioma;
        public int Idioma
        {
            get { return idioma; }
            set { idioma = value; }
        }
        private string desctitul;
        public string Desctitul
        {
            get { return desctitul; }
            set { desctitul = value; }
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

        public List<Traduccion> GetListaTraducciones(ManagerNomina _mn, string Nombre, int Idioma)
        {
            if (ManagerNomina.maestrotraducciones != null && ManagerNomina.maestrotraducciones.Count > 0)
            {
                if (Idioma == -1)
                {
                    return ManagerNomina.maestrotraducciones;
                }
                else
                {
                    if ((string.IsNullOrEmpty(Nombre) == false)) // && (Idioma > 0))
                    {
                        return ManagerNomina.maestrotraducciones.FindAll(x => x.Nombre == Nombre
                                                                           && x.Idioma == Idioma);
                    }
                }
            }

            List<Traduccion> LosTopes = new List<Traduccion>();

            string Conecta = "";
            if (_mn.login_datos.instalacion_datos == null)
            {
                Conecta = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
                Conecta = _mn.CryptoAige("D", Conecta);
                //NominaWeb.ManagerNomina MiManager1 = new NominaWeb.ManagerNomina(0);
            }
            else
            {
                if (string.IsNullOrEmpty(_mn.login_datos.instalacion_datos.Conexion))
                {
                    Conecta = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
                    Conecta = _mn.CryptoAige("D", Conecta);
                }
                else
                {
                    Conecta = _mn.login_datos.instalacion_datos.Conexion;
                }
            }

            string Comando = "select a_traductor.id,a_traductor.nombre,a_traductor.traducido,a_traductor.id_idioma, " +
                                    "a_traductor.instalacion_id,a_traductor.instalacionemp_id,a_traductor.instalacioncent_id,a_traductor.instalaciongrup_id " +
                             "from a_traductor " +
                             "where a_traductor.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and a_traductor.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and a_traductor.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and a_traductor.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            //" and a_traductor.nombre = 'HORAS'";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Traduccion ElTope = new Traduccion();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        if (ElTope.Nombre == "Se ha producido un error durante la actualización")
                        {
                        }
                        if (ElTope.Nombre == "HORAS")
                        {
                        }
                        ElTope.Traducido = Convert.ToString(reader["traducido"]);
                        ElTope.Idioma = Convert.ToInt32(reader["id_idioma"]);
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

            ManagerNomina.maestrotraducciones = LosTopes;

            return LosTopes;
        }

        //public List<Traduccion> Traducir(ManagerNomina _mn, string ElTexto)
        //{
        //    List<Traduccion> LasTraducciones = new List<Traduccion>();
        //    string Comando = "";
        //    string Conecta = "";

        //    if (_mn.login_datos.instalacion_datos == null)
        //    {
        //        Conecta = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
        //    }
        //    else
        //    {
        //        Conecta = _mn.login_datos.instalacion_datos.Conexion;
        //    }

        //    Comando = "select * from a_traductor " +
        //              "where a_traductor.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
        //              "and a_traductor.nombre = '" + ElTexto.ToString() + "' " +
        //              "and a_traductor.id_idioma = '" + _mn.login_datos.Idioma_id + "' ";
        //    using (SqlConnection connection = new SqlConnection(Conecta))
        //    {
        //        connection.Open();
        //        SqlCommand select = new SqlCommand(Comando, connection);
        //        SqlDataReader reader = select.ExecuteReader();
        //        if (reader.HasRows)
        //        {
        //            while (reader.Read())
        //            {
        //                Traduccion LaTraduc = new Traduccion();

        //                LaTraduc.Id = Convert.ToInt32(reader["id"]);
        //                LaTraduc.Nombre = Convert.ToString(reader["nombre"]);
        //                LaTraduc.Traducido = Convert.ToString(reader["traducido"]);
        //                LaTraduc.Idioma = Convert.ToInt32(reader["id_idioma"]);
        //                LasTraducciones.Add(LaTraduc);
        //            }

        //            reader.Close();
        //        }
        //        connection.Close();
        //    }

        //    return LasTraducciones;
        //}

        /// <summary>
        /// Traduce el texto pasado como parámetro al idioma del usuario.
        /// </summary>
        /// <param name="ElTexto">Texto que deseamos traducir</param>
        /// <returns>El texto pasado como parámetro traducido al idioma del usuario</returns>
        /// <remarks>
        /// <para>La traducción se realiza al idioma definido en la propiedad Idioma.</para>
        /// <para>No traduce textos NULL</para>
        /// <para>No traduce textos vacios</para>
        /// <para>No traduce textos de 1 solo caracter</para>
        /// <para>No traduce textos que comienzan por #NT#</para>
        /// <para>No traduce lo que empieza con un numero.</para>
        /// <para>Además</para>
        /// <para>Elimina los ":" al final de cualquier texto.</para>
        /// <para>Cambia las comillas simples (') por comillas dobles (").</para>
        /// <para>Las comparaciones son siempre "Case Sensitive".</para>
        /// <para>Si no encuentra una traducción adecuada incluye la palabra pasada 
        /// como parametro en a_traductor para que pueda ser traducida posteriormente.</para>
        /// </remarks>
        /// <seealso cref="Usuario"/>
        /// <seealso cref="Idioma"/>
        /// <seealso cref="Traductor"/>

        public string Traduce(ManagerNomina _mn, string ElTexto, Logines datoslogin = null, int idiomadestino = -1)
        {
            int _idiomaaUsar = idiomadestino;

            if (_mn != null)
            {
                if (_mn.login_datos.instalacion_datos != null)
                {
                    if (_mn.login_datos.instalacion_datos.TieneTRA == "N")
                    {
                        return ElTexto;
                    }
                    else
                    {
                        _idiomaaUsar = _mn.login_datos.Idioma_id;
                        if (idiomadestino > 0) { _idiomaaUsar = idiomadestino; }
                        if (datoslogin == null && _idiomaaUsar == ManagerNomina.ID_IDIOMA_CASTELLANO)
                        {
                            return ElTexto;
                        }
                        else
                        {
                            if (datoslogin != null && datoslogin.Idioma_id == ManagerNomina.ID_IDIOMA_CASTELLANO)
                            {
                                return ElTexto;
                            }
                        }
                    }
                }
            }
            else
            {
                // Para coger DEFAULT_IDIOMA de a_parametros si aun no hay mn
                ManagerNomina _mnpaginainicio = new ManagerNomina();
                _mnpaginainicio.login_datos = new Logines();
                _mnpaginainicio.login_datos.instalacion_datos = new Instalaciones();
                _mnpaginainicio.login_datos.instalacion_datos.IdInstalacion = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["InstId"].ToString());
                _mnpaginainicio.login_datos.instalacion_datos.EmpresaEstad = 0;
                Instalaciones _estaInstalacion = new Instalaciones().GetDatosInstalacionDesdeLogin(_mnpaginainicio, _mnpaginainicio.login_datos.instalacion_datos.IdInstalacion, "INICIO");
                if (_estaInstalacion != null)
                {
                    _mnpaginainicio.login_datos.instalacion_datos = _estaInstalacion;
                }
                _mnpaginainicio.login_datos.Idioma_id = ManagerNomina.ID_IDIOMA_CASTELLANO;
                try
                {
                    _mnpaginainicio.login_datos.Idioma_id = Convert.ToInt32(new ParametrosGenericos().ListaMaestroParametrosGenericos(_mnpaginainicio, " and nombre = 'DEFAULT_IDIOMA' ")[0].Valor);
                }
                catch { _mnpaginainicio.login_datos.Idioma_id = ManagerNomina.ID_IDIOMA_CASTELLANO; }
                _idiomaaUsar = _mnpaginainicio.login_datos.Idioma_id;
                new MaestrosEnMemoria().CargaMaestro_Traducciones(_mnpaginainicio);
                new MaestrosEnMemoria().CargaMaestro_ParametrosGenericos(_mnpaginainicio);
                _mn = _mnpaginainicio;
            }

            if (ElTexto == "DEFAULT_LITERAL")
            {
                try
                {
                    ElTexto = _mn.login_datos.maestroparamgen.Find(x => x.Nombre == "DEFAULT_LITERAL").Valor.ToString();
                }
                catch { }
            }


            if (ElTexto == "Gestión de Avisos")
            {

            }
            //EXCEPCION: No hay nada que traducir.
            if (string.IsNullOrEmpty(ElTexto) == true || ElTexto == "  " ||
                ElTexto.Trim() == " " || ElTexto == " ")
            {
                return "";
            }

            ////EXCEPCION: No traducimos textos de 1 solo caracter
            //if (ElTexto.Trim().Length == 1)
            //{
            //    return ElTexto;
            //}

            //EXCEPCION: No traducimos textos de 1 solo caracter
            if (ElTexto.Trim().Length == 1)
            {
                return ElTexto;
            }

            //EXCEPCION: No traducimos textos que comienzan por #NT#
            if (ElTexto.Trim().Length >= 4)
            {
                if (ElTexto.Substring(0, 4) == "#NT#")
                {
                    return ElTexto.Replace("#NT#", "");
                }
            }


            //EXCEPCION: No traducimos lo que empieza con un numero.
            if (ElTexto.Trim().Substring(0, 1) == "0" ||
                ElTexto.Trim().Substring(0, 1) == "1" ||
                ElTexto.Trim().Substring(0, 1) == "2" ||
                ElTexto.Trim().Substring(0, 1) == "3" ||
                ElTexto.Trim().Substring(0, 1) == "4" ||
                ElTexto.Trim().Substring(0, 1) == "5" ||
                ElTexto.Trim().Substring(0, 1) == "6" ||
                ElTexto.Trim().Substring(0, 1) == "7" ||
                ElTexto.Trim().Substring(0, 1) == "8" ||
                ElTexto.Trim().Substring(0, 1) == "9")
            {
                return ElTexto;
            }

            //Eliminamos los ":" al final de cualquier texto
            if (ElTexto.Substring(ElTexto.Length - 1, 1) == ":")
            {
                ElTexto = ElTexto.Substring(0, ElTexto.Length - 1);
            }

            //Cambiamos las comillas simples (') por comillas dobles (")
            ElTexto = ElTexto.Replace(Convert.ToChar("'"), '"');

            string TextoTraducido = ElTexto;

            // datoslogin solo viene con valor desde el email de bienvenida
            if (datoslogin != null)
            {
                _idiomaaUsar = datoslogin.Idioma_id;
            }
            if (idioma > 0 && idiomadestino < 0)
            {
                _idiomaaUsar = idiomadestino;
            }

            try
            {
                List<Traduccion> LasTraducciones = this.GetListaTraducciones(_mn,
                                                                             ElTexto.ToString(),
                                                                             _idiomaaUsar);

                // ------------------------------------
                // Si no ha encontrado registros!!
                // ------------------------------------
                if (LasTraducciones.Count == 0)
                {
                    //Verificamos si se trata de un texto previamente traducido
                    string Comando = "select count(*) from a_traductor " +
                                     "where a_traductor.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                                     "and a_traductor.traducido = '" + ElTexto + "'" +
                                     "and a_traductor.id_idioma = " + _idiomaaUsar;
                    string Conecta = "";
                    if (_mn.login_datos.instalacion_datos == null)
                    {
                        Conecta = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
                        //NominaWeb.ManagerNomina MiManager1 = new NominaWeb.ManagerNomina(0);
                    }
                    else
                    {
                        Conecta = _mn.login_datos.instalacion_datos.Conexion;
                    }

                    int _cuantos = 0;
                    SqlConnection Conexion = new SqlConnection(Conecta);
                    Conexion.Open();
                    SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
                    _cuantos = (int)EstaInst.ExecuteScalar();
                    Conexion.Close();

                    //No se trata de una traduccion
                    if (_cuantos == 0)
                    {
                        //Creamos uno con valores por defecto.
                        this.CrearMaestroTraduccion(_mn, ElTexto, _mn.login_datos.Idioma_id, "#ES#" + ElTexto);
                    }

                }
                else
                {

                    // ------------------------------------------------------------------
                    // Comparamos las cadenas devueltas con el texto a traducir.
                    // * * COMPARACION --> CASE SENSITIVE.
                    // ------------------------------------------------------------------
                    string TextoOriginal = ElTexto;
                    bool CaseMatches = false;

                    foreach (Traduccion LaFila in LasTraducciones)
                    {

                        TextoTraducido = LaFila.Traducido;
                        TextoOriginal = LaFila.Nombre;

                        if (TextoOriginal.Equals(ElTexto) == true)
                        {
                            //Traduccion correcta y exacta (Case sensitive)
                            CaseMatches = true;

                            //Si no ha sido traducido aun devolvemos el texto original.
                            if (TextoTraducido.Length >= 4 && TextoTraducido.Substring(0, 4) == "#ES#")
                            {
                                //Pendiente de traducir....
                                TextoTraducido = LaFila.Nombre;
                            }

                            //Salimos con la primera coincidencidencia
                            break;
                        }
                    }

                    // ---------------------------------------------------------------
                    // Si no ha encontrado la traduccion Case Sensitive ...
                    //  ... creamos una nueva entrada como una traduccion adicional.
                    // ---------------------------------------------------------------
                    if (CaseMatches == false)
                    {
                        //Creamos traduccion con valores por defecto.
                        this.CrearMaestroTraduccion(_mn, ElTexto, _mn.login_datos.Idioma_id, "#ES#" + ElTexto);

                        //Devolvemos el texto original.
                        TextoTraducido = ElTexto;
                    }

                }
            }
            catch (Exception) { }

            return TextoTraducido;
        }



        public void CrearMaestroTraduccion(ManagerNomina _mn, string ElTexto, int Idioma, string Traducido)
        {

            //if (ManagerNomina.idioma_actual == ManagerNomina.ID_IDIOMA_CASTELLANO)
            //{
            //    return;
            //}

            string Comando = "";
            string Conecta = "";
            if (_mn.login_datos.instalacion_datos == null)
            {
                Conecta = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
                //NominaWeb.ManagerNomina MiManager1 = new NominaWeb.ManagerNomina(0);
            }
            else
            {
                Conecta = _mn.login_datos.instalacion_datos.Conexion;
            }

            Comando = "select count(*) from a_traductor " +
                      "where a_traductor.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and a_traductor.nombre = '" + ElTexto + "' " +
                      "and a_traductor.traducido = '" + Traducido + "' " +
                      "and a_traductor.id_idioma = '" + ManagerNomina.ID_IDIOMA_CASTELLANO + "' ";
            int _cuantos = 0;
            try
            {
                SqlConnection Conexion = new SqlConnection(Conecta);
                Conexion.Open();
                SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
                _cuantos = (int)EstaInst.ExecuteScalar();
                Conexion.Close();
                if (_cuantos == 0)
                {
                    Comando = "insert into a_traductor " +
                              "(nombre,traducido,id_idioma, " +
                              "instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                              "values ('" +
                              ElTexto + "','" +
                              Traducido + "','" + ManagerNomina.ID_IDIOMA_CASTELLANO + "','" +
                              _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                              _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                              _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                              _mn.login_datos.instalacion_datos.GrupoEstad + "')";
                    //SqlConnection Conexion = new SqlConnection(Conecta);
                    Conexion.Open();
                    SqlCommand EstaInst1 = new SqlCommand(Comando, Conexion);
                    EstaInst1.ExecuteNonQuery();
                    Conexion.Close();

                    if (ManagerNomina.maestrotraducciones != null)
                    {
                        Traduccion _esta = new Traduccion();
                        _esta.nombre = ElTexto;
                        _esta.Traducido = Traducido;
                        _esta.Idioma = ManagerNomina.ID_IDIOMA_CASTELLANO;
                        _esta.instalacion_id = _mn.login_datos.instalacion_datos.IdInstalacion;
                        _esta.instalacionEmp = _mn.login_datos.instalacion_datos.EmpresaEstad;
                        _esta.InstalacionCent = _mn.login_datos.instalacion_datos.CentroEstad;
                        _esta.InstalacionGrup = _mn.login_datos.instalacion_datos.GrupoEstad;
                        ManagerNomina.maestrotraducciones.Add(_esta);
                    }
                }
            }
            catch (Exception) { }
        }

        public Traduccion()
        {
        }
    }
}