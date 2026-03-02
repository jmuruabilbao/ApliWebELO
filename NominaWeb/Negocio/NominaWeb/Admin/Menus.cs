using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class Menus
    {
        #region get/set
        public int Identificador { get; set; }
        public int Codigo { get; set; }
        public string Nombre { get; set; }
        public int Programa_id { get; set; }
        public string Info { get; set; }
        public string Textoarriba { get; set; }
        public string MostrarCreacion { get; set; }
        public string L1b1imagen { get; set; }

        public string L1b2imagen { get; set; }
        public string L1b3imagen { get; set; }
        public string L1b4imagen { get; set; }
        public string L1b5imagen { get; set; }
        public string L2b1imagen { get; set; }
        public string L2b2imagen { get; set; }
        public string L2b3imagen { get; set; }
        public string L2b4imagen { get; set; }
        public string L2b5imagen { get; set; }

        public string L1b1texto { get; set; }
        public string L1b2texto { get; set; }
        public string L1b3texto { get; set; }
        public string L1b4texto { get; set; }
        public string L1b5texto { get; set; }
        public string L2b1texto { get; set; }
        public string L2b2texto { get; set; }
        public string L2b3texto { get; set; }
        public string L2b4texto { get; set; }
        public string L2b5texto { get; set; }

        public string L1b1param { get; set; }
        public string L1b2param { get; set; }
        public string L1b3param { get; set; }
        public string L1b4param { get; set; }
        public string L1b5param { get; set; }
        public string L2b1param { get; set; }
        public string L2b2param { get; set; }
        public string L2b3param { get; set; }
        public string L2b4param { get; set; }
        public string L2b5param { get; set; }

        public int L1b1progra_id { get; set; }
        public int L1b2progra_id { get; set; }
        public int L1b3progra_id { get; set; }
        public int L1b4progra_id { get; set; }
        public int L1b5progra_id { get; set; }
        public int L2b1progra_id { get; set; }
        public int L2b2progra_id { get; set; }
        public int L2b3progra_id { get; set; }
        public int L2b4progra_id { get; set; }
        public int L2b5progra_id { get; set; }

        public string colorM01 { get; set; }
        public string colorM02 { get; set; }
        public string colorM03 { get; set; }
        public string colorM04 { get; set; }
        public string colorM05 { get; set; }
        public string colorM06 { get; set; }
        public string colorM07 { get; set; }
        public string colorM08 { get; set; }
        public string colorM09 { get; set; }
        public string colorM10 { get; set; }

        public int Instalacion_id { get; set; }
        public int InstalacionEmp { get; set; }
        public int InstalacionCent { get; set; }
        public int InstalacionGrup { get; set; }

        public string Ruta01 { get; set; }
        public string Ruta02 { get; set; }
        public string Ruta03 { get; set; }
        public string Ruta04 { get; set; }
        public string Ruta05 { get; set; }
        public string Ruta06 { get; set; }
        public string Ruta07 { get; set; }
        public string Ruta08 { get; set; }
        public string Ruta09 { get; set; }
        public string Ruta10 { get; set; }
        public string Funcion { get; set; }
        public string MovilUsu { get; set; }
        public string MovilRes { get; set; }
        #endregion

        private Traduccion _elM = new Traduccion();

        public void CrearMenus(ManagerNomina _mn, Menus R)
        {
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "insert into a_menus (Codigo, Nombre, Programa_id, Info, Textoarriba, " +
                                             "L1b1imagen, L1b2imagen, L1b3imagen, L1b4imagen, L1b5imagen, " +
                                             "L2b1imagen, L2b2imagen, L2b3imagen, L2b4imagen, L2b5imagen, " +
                                             "L1b1texto,  L1b2texto,  L1b3texto,  L1b4texto,  L1b5texto, " +
                                             "L2b1texto,  L2b2texto,  L2b3texto,  L2b4texto,  L2b5texto, " +
                                             "L1b1progra_id, L1b2progra_id,  L1b3progra_id,  L1b4progra_id,  L1b5progra_id, " +
                                             "L2b1progra_id, L2b2progra_id,  L2b3progra_id,  L2b4progra_id,  L2b5progra_id, " +
                                             "L1b1param,  L1b2param,  L1b3param,  L1b4param,  L1b5param, " +
                                             "L2b1param,  L2b2param,  L2b3param,  L2b4param,  L2b5param, " +
                                            "instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id, MostrarCreacion, movilusu, movilres) " +
                      "values ('" + R.Codigo + "', '" + R.Nombre + "', '" + R.Programa_id + "', '" + R.Info + "', '" + R.Textoarriba + "', '" +
                      R.L1b1imagen + "', '" + R.L1b2imagen + "', '" + R.L1b3imagen + "', '" + R.L1b4imagen + "', '" + R.L1b5imagen + "', '" +
                      R.L2b1imagen + "', '" + R.L2b2imagen + "', '" + R.L2b3imagen + "', '" + R.L2b4imagen + "', '" + R.L2b5imagen + "', '" +
                      R.L1b1texto + "', '" + R.L1b2texto + "', '" + R.L1b3texto + "', '" + R.L1b4texto + "', '" + R.L1b5texto + "', '" +
                      R.L2b1texto + "', '" + R.L2b2texto + "', '" + R.L2b3texto + "', '" + R.L2b4texto + "', '" + R.L2b5texto + "', '" +
                      R.L1b1progra_id + "', '" + R.L1b2progra_id + "', '" + R.L1b3progra_id + "', '" + R.L1b4progra_id + "', '" + R.L1b5progra_id + "', '" +
                      R.L2b1progra_id + "', '" + R.L2b2progra_id + "', '" + R.L2b3progra_id + "', '" + R.L2b4progra_id + "', '" + R.L2b5progra_id + "', '" +
                      R.L1b1param + "', '" + R.L1b2param + "', '" + R.L1b3param + "', '" + R.L1b4param + "', '" + R.L1b5param + "', '" +
                      R.L2b1param + "', '" + R.L2b2param + "', '" + R.L2b3param + "', '" + R.L2b4param + "', '" + R.L2b5param + "', '" +
                      _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                      _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                      _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                      _mn.login_datos.instalacion_datos.GrupoEstad + "','" + R.MostrarCreacion + "'" +
                      R.MovilUsu + "', '" + R.MovilRes + "')";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestromenus = null;
            new MaestrosEnMemoria().CargaMaestro_Menus(_mn);
        }

        public void ActualizarMenus(ManagerNomina _mn, Menus R, bool Restablecer)
        {
            string colores = "";
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
           

            if (Restablecer)
            {


                colores = "colorM01     = '#228b22', " +
                     "colorM02     = '#000080' , " +
                     "colorM03     = '#ff6347', " +
                     "colorM04     = '#ff1493', " +
                     "colorM05     = '#8b008b' , " +
                     "colorM06     = '#a52a2a', " +
                     "colorM07     =  '#db7093' , " +
                     "colorM08     = '#6495ed' , " +
                     "colorM09     = '#ff6347', " +
                     "colorM10     = '#8b008b', ";

            }
            else
            {
                colores = "colorM01     = '" + R.colorM01 + "', " +
                      "colorM02     = '" + R.colorM02 + "', " +
                      "colorM03     = '" + R.colorM03 + "', " +
                      "colorM04     = '" + R.colorM04 + "', " +
                      "colorM05     = '" + R.colorM05 + "', " +
                      "colorM06     = '" + R.colorM06 + "', " +
                      "colorM07     = '" + R.colorM07 + "', " +
                      "colorM08     = '" + R.colorM08 + "', " +
                      "colorM09     = '" + R.colorM09 + "', " +
                      "colorM10     = '" + R.colorM10 + "', ";
            }
            Comando = "update a_menus set " +
                      "Codigo        = '" + R.Codigo + "', " +
                      "Nombre        = '" + R.Nombre + "', " +
                      "Programa_id   = '" + R.Programa_id + "', " +
                      "Info          = '" + R.Info + "', " +
                      "Textoarriba   = '" + R.Textoarriba + "', " +
                      "L1b1imagen    = '" + R.L1b1imagen + "', " +
                      "L1b2imagen    = '" + R.L1b2imagen + "', " +
                      "L1b3imagen    = '" + R.L1b3imagen + "', " +
                      "L1b4imagen    = '" + R.L1b4imagen + "', " +
                      "L1b5imagen    = '" + R.L1b5imagen + "', " +
                      "L2b1imagen    = '" + R.L2b1imagen + "', " +
                      "L2b2imagen    = '" + R.L2b2imagen + "', " +
                      "L2b3imagen    = '" + R.L2b3imagen + "', " +
                      "L2b4imagen    = '" + R.L2b4imagen + "', " +
                      "L2b5imagen    = '" + R.L2b5imagen + "', " +
                      "L1b1texto     = '" + R.L1b1texto + "', " +
                      "L1b2texto     = '" + R.L1b2texto + "', " +
                      "L1b3texto     = '" + R.L1b3texto + "', " +
                      "L1b4texto     = '" + R.L1b4texto + "', " +
                      "L1b5texto     = '" + R.L1b5texto + "', " +
                      "L2b1texto     = '" + R.L2b1texto + "', " +
                      "L2b2texto     = '" + R.L2b2texto + "', " +
                      "L2b3texto     = '" + R.L2b3texto + "', " +
                      "L2b4texto     = '" + R.L2b4texto + "', " +
                      "L2b5texto     = '" + R.L2b5texto + "', " +
                      "L1b1progra_id = '" + R.L1b1progra_id + "', " +
                      "L1b2progra_id = '" + R.L1b2progra_id + "', " +
                      "L1b3progra_id = '" + R.L1b3progra_id + "', " +
                      "L1b4progra_id = '" + R.L1b4progra_id + "', " +
                      "L1b5progra_id = '" + R.L1b5progra_id + "', " +
                      "L2b1progra_id = '" + R.L2b1progra_id + "', " +
                      "L2b2progra_id = '" + R.L2b2progra_id + "', " +
                      "L2b3progra_id = '" + R.L2b3progra_id + "', " +
                      "L2b4progra_id = '" + R.L2b4progra_id + "', " +
                      "L2b5progra_id = '" + R.L2b5progra_id + "', " +
                      "L1b1param     = '" + R.L1b1param + "', " +
                      "L1b2param     = '" + R.L1b2param + "', " +
                      "L1b3param     = '" + R.L1b3param + "', " +
                      "L1b4param     = '" + R.L1b4param + "', " +
                      "L1b5param     = '" + R.L1b5param + "', " +
                      "L2b1param     = '" + R.L2b1param + "', " +
                      "L2b2param     = '" + R.L2b2param + "', " +
                      "L2b3param     = '" + R.L2b3param + "', " +
                      "L2b4param     = '" + R.L2b4param + "', " +
                      "L2b5param     = '" + R.L2b5param + "', " +
                    colores +

                      "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                      "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                      "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "', " +
                      "MostrarCreacion    = '" + R.MostrarCreacion + "', " +
                      "movilusu    = '" + R.MovilUsu + "', " +
                      "movilres    = '" + R.MovilRes + "' " +
                      "where id = '" + R.Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestromenus = null;
            new MaestrosEnMemoria().CargaMaestro_Menus(_mn);
        }

        public string BorrarMenus(ManagerNomina _mn, int Identificador)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn,"a_menus", Identificador);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from a_menus " +
                             "where id = " + Identificador + " " +
                             "and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestromenus = null;
            new MaestrosEnMemoria().CargaMaestro_Menus(_mn);
            return "";
        }

        public List<Menus> ListaMenus(ManagerNomina _mn, int Id, int Codigo, string DesdeMantMenus, string Litwhere)
        {
            // Si viene desde el Mantenimento de Menus, no se traduce
            if (string.IsNullOrEmpty(DesdeMantMenus) || DesdeMantMenus == "N")
            {
                if (_mn.login_datos.maestromenus != null)
                {
                    if (_mn.login_datos.maestromenus.Count > 0)
                    {
                        if (Id > 0)
                        {
                            return _mn.login_datos.maestromenus.FindAll(x => x.Identificador == Id);
                        }
                        if (Codigo > 0)
                        {
                            return _mn.login_datos.maestromenus.FindAll(x => x.Codigo == Codigo);
                        }
                        return _mn.login_datos.maestromenus;
                    }
                }
            }

            string _litwhere = "";
            if (Codigo > 0)
            {
                _litwhere = " and a_menus.codigo = '" + Codigo + "' ";
            }
            if (Id > 0)
            {
                _litwhere = " and a_menus.id = '" + Id + "' ";
            }
            if (string.IsNullOrEmpty(Litwhere) == false)
            {
                _litwhere += Litwhere;
            }

            List<Menus> LosTopes = new List<Menus>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select a_menus.id,codigo,a_menus.nombre,programa_id,a_menus.info,textoarriba, " +
                             "l1b1imagen, l1b1texto, A.funcion ruta01, l1b1param, l1b1progra_id, colorM01, " +
                             "l1b2imagen, l1b2texto, B.funcion ruta02, l1b2param, l1b2progra_id,colorM02,  " +
                             "l1b3imagen, l1b3texto, C.funcion ruta03, l1b3param, l1b3progra_id,colorM03,  " +
                             "l1b4imagen, l1b4texto, D.funcion ruta04, l1b4param, l1b4progra_id,colorM04,  " +
                             "l1b5imagen, l1b5texto, E.funcion ruta05, l1b5param, l1b5progra_id,colorM05,  " +
                             "l2b1imagen, l2b1texto, F.funcion ruta06, l2b1param, l2b1progra_id,colorM06,  " +
                             "l2b2imagen, l2b2texto, G.funcion ruta07, l2b2param, l2b2progra_id,colorM07,  " +
                             "l2b3imagen, l2b3texto, H.funcion ruta08, l2b3param, l2b3progra_id,colorM08,  " +
                             "l2b4imagen, l2b4texto, I.funcion ruta09, l2b4param, l2b4progra_id,colorM09,  " +
                             "l2b5imagen, l2b5texto, J.funcion ruta10, l2b5param, l2b5progra_id,colorM10,  " +
                             "a_menus.instalacion_id,a_menus.instalacionemp_id,a_menus.instalacioncent_id,a_menus.instalaciongrup_id, MostrarCreacion,movilusu,movilres " +
                             "from a_menus " +
                             "left join a_programas A on A.id = a_menus.l1b1progra_id " +
                             "left join a_programas B on B.id = a_menus.l1b2progra_id " +
                             "left join a_programas C on C.id = a_menus.l1b3progra_id " +
                             "left join a_programas D on D.id = a_menus.l1b4progra_id " +
                             "left join a_programas E on E.id = a_menus.l1b5progra_id " +
                             "left join a_programas F on F.id = a_menus.l2b1progra_id " +
                             "left join a_programas G on G.id = a_menus.l2b2progra_id " +
                             "left join a_programas H on H.id = a_menus.l2b3progra_id " +
                             "left join a_programas I on I.id = a_menus.l2b4progra_id " +
                             "left join a_programas J on J.id = a_menus.l2b5progra_id " +
                             "where a_menus.instalacion_id    = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                              " and a_menus.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                              " and a_menus.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                              " and a_menus.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' "+
                              _litwhere;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Menus ElTope = new Menus();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Codigo = Convert.ToInt32(reader["Codigo"]);
                        ElTope.Nombre = Convert.ToString(reader["Nombre"]);
                        ElTope.Programa_id = Convert.ToInt32(reader["Programa_id"]);
                        ElTope.Info = Convert.ToString(reader["Info"]);
                        ElTope.Textoarriba = Convert.ToString(reader["Textoarriba"]);
                        ElTope.MostrarCreacion = Convert.ToString(reader["MostrarCreacion"]);

                        ElTope.L1b1imagen = Convert.ToString(reader["L1b1imagen"]);
                        ElTope.L1b2imagen = Convert.ToString(reader["L1b2imagen"]);
                        ElTope.L1b3imagen = Convert.ToString(reader["L1b3imagen"]);
                        ElTope.L1b4imagen = Convert.ToString(reader["L1b4imagen"]);
                        ElTope.L1b5imagen = Convert.ToString(reader["L1b5imagen"]);
                        ElTope.L2b1imagen = Convert.ToString(reader["L2b1imagen"]);
                        ElTope.L2b2imagen = Convert.ToString(reader["L2b2imagen"]);
                        ElTope.L2b3imagen = Convert.ToString(reader["L2b3imagen"]);
                        ElTope.L2b4imagen = Convert.ToString(reader["L2b4imagen"]);
                        ElTope.L2b5imagen = Convert.ToString(reader["L2b5imagen"]);

                        ElTope.L1b1texto = Convert.ToString(reader["L1b1texto"]);
                        ElTope.L1b2texto = Convert.ToString(reader["L1b2texto"]);
                        ElTope.L1b3texto = Convert.ToString(reader["L1b3texto"]);
                        ElTope.L1b4texto = Convert.ToString(reader["L1b4texto"]);
                        ElTope.L1b5texto = Convert.ToString(reader["L1b5texto"]);
                        ElTope.L2b1texto = Convert.ToString(reader["L2b1texto"]);
                        ElTope.L2b2texto = Convert.ToString(reader["L2b2texto"]);
                        ElTope.L2b3texto = Convert.ToString(reader["L2b3texto"]);
                        ElTope.L2b4texto = Convert.ToString(reader["L2b4texto"]);
                        ElTope.L2b5texto = Convert.ToString(reader["L2b5texto"]);

                        ElTope.colorM01 = Convert.ToString(reader["colorM01"]);
                        ElTope.colorM02 = Convert.ToString(reader["colorM02"]);
                        ElTope.colorM03 = Convert.ToString(reader["colorM03"]);
                        ElTope.colorM04 = Convert.ToString(reader["colorM04"]);
                        ElTope.colorM05 = Convert.ToString(reader["colorM05"]);
                        ElTope.colorM06 = Convert.ToString(reader["colorM06"]);
                        ElTope.colorM07 = Convert.ToString(reader["colorM07"]);
                        ElTope.colorM08 = Convert.ToString(reader["colorM08"]);
                        ElTope.colorM09 = Convert.ToString(reader["colorM09"]);
                        ElTope.colorM10 = Convert.ToString(reader["colorM10"]);

                        if ( _mn.login_datos.Idioma_id != ManagerNomina.ID_IDIOMA_CASTELLANO &&
                            (string.IsNullOrEmpty(DesdeMantMenus) || DesdeMantMenus == "N"))
                        {
                            ElTope.Textoarriba = _elM.Traduce(_mn, ElTope.Textoarriba);
                            ElTope.L1b1texto = _elM.Traduce(_mn, ElTope.L1b1texto);
                            ElTope.L1b2texto = _elM.Traduce(_mn, ElTope.L1b2texto);
                            ElTope.L1b3texto = _elM.Traduce(_mn, ElTope.L1b3texto);
                            ElTope.L1b4texto = _elM.Traduce(_mn, ElTope.L1b4texto);
                            ElTope.L1b5texto = _elM.Traduce(_mn, ElTope.L1b5texto);
                            ElTope.L2b1texto = _elM.Traduce(_mn, ElTope.L2b1texto);
                            ElTope.L2b2texto = _elM.Traduce(_mn, ElTope.L2b2texto);
                            ElTope.L2b3texto = _elM.Traduce(_mn, ElTope.L2b3texto);
                            ElTope.L2b4texto = _elM.Traduce(_mn, ElTope.L2b4texto);
                            ElTope.L2b5texto = _elM.Traduce(_mn, ElTope.L2b5texto);
                        }

                        ElTope.L1b1param = Convert.ToString(reader["L1b1param"]);
                        ElTope.L1b2param = Convert.ToString(reader["L1b2param"]);
                        ElTope.L1b3param = Convert.ToString(reader["L1b3param"]);
                        ElTope.L1b4param = Convert.ToString(reader["L1b4param"]);
                        ElTope.L1b5param = Convert.ToString(reader["L1b5param"]);
                        ElTope.L2b1param = Convert.ToString(reader["L2b1param"]);
                        ElTope.L2b2param = Convert.ToString(reader["L2b2param"]);
                        ElTope.L2b3param = Convert.ToString(reader["L2b3param"]);
                        ElTope.L2b4param = Convert.ToString(reader["L2b4param"]);
                        ElTope.L2b5param = Convert.ToString(reader["L2b5param"]);

                        ElTope.L1b1progra_id = Convert.ToInt32(reader["l1b1progra_id"]);
                        ElTope.L1b2progra_id = Convert.ToInt32(reader["l1b2progra_id"]);
                        ElTope.L1b3progra_id = Convert.ToInt32(reader["l1b3progra_id"]);
                        ElTope.L1b4progra_id = Convert.ToInt32(reader["l1b4progra_id"]);
                        ElTope.L1b5progra_id = Convert.ToInt32(reader["l1b5progra_id"]);
                        ElTope.L2b1progra_id = Convert.ToInt32(reader["l2b1progra_id"]);
                        ElTope.L2b2progra_id = Convert.ToInt32(reader["l2b2progra_id"]);
                        ElTope.L2b3progra_id = Convert.ToInt32(reader["l2b3progra_id"]);
                        ElTope.L2b4progra_id = Convert.ToInt32(reader["l2b4progra_id"]);
                        ElTope.L2b5progra_id = Convert.ToInt32(reader["l2b5progra_id"]);

                        ElTope.Ruta01 = Convert.ToString(reader["ruta01"]);
                        ElTope.Ruta02 = Convert.ToString(reader["ruta02"]);
                        ElTope.Ruta03 = Convert.ToString(reader["ruta03"]);
                        ElTope.Ruta04 = Convert.ToString(reader["ruta04"]);
                        ElTope.Ruta05 = Convert.ToString(reader["ruta05"]);
                        ElTope.Ruta06 = Convert.ToString(reader["ruta06"]);
                        ElTope.Ruta07 = Convert.ToString(reader["ruta07"]);
                        ElTope.Ruta08 = Convert.ToString(reader["ruta08"]);
                        ElTope.Ruta09 = Convert.ToString(reader["ruta09"]);
                        ElTope.Ruta10 = Convert.ToString(reader["ruta10"]);

                        ElTope.Instalacion_id = Convert.ToInt32(reader["instalacion_id"]);
                        ElTope.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        ElTope.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        ElTope.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);

                        ElTope.MovilUsu = Convert.ToString(reader["movilusu"]);
                        ElTope.MovilRes = Convert.ToString(reader["movilres"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

        public List<Menus> ListaProgramas(ManagerNomina _mn, string litwhere)
        {
            List<Menus> LosTopes = new List<Menus>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select id, funcion,nombre,instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id " +
                             "from a_programas " +
                             "where instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             " and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             " and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             " and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                            litwhere + " order by nombre";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Menus ElTope = new Menus();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Funcion = Convert.ToString(reader["funcion"]);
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

        public Menus()
        {

        }
    }
}
