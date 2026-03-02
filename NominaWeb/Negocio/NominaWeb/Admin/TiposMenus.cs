using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class TiposMenus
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
        private string url_Imagen;
        public string Url_Imagen
        {
            get { return url_Imagen; }
            set { url_Imagen = value; }
        }
        private int menu_id;
        public int Menu_id
        {
            get { return menu_id; }
            set { menu_id = value; }
        }
        private string info;
        public string Info
        {
            get { return info; }
            set { info = value; }
        }
        private int instalacion_id;
        public int Instalacion_id
        {
            get { return instalacion_id; }
            set { instalacion_id = value; }
        }
        private string abreviatura;
        public string Abreviatura
        {
            get { return abreviatura; }
            set { abreviatura = value; }
        }
        private string ficheroIni;
        public string FicheroIni
        {
            get { return ficheroIni; }
            set { ficheroIni = value; }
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

        public List<TiposMenus> GetTiposMenus(ManagerNomina _mn)
        {
            List<TiposMenus> LosTiposMenus = new List<TiposMenus>();
            string Comando = "";
            string Conecta = "";

            string where = "";

            if (_mn.login_datos.MenuId != 0)
            {
                where = " id_menu > 0 and ";
            }

            Conecta = _mn.login_datos.instalacion_datos.Conexion;
            Comando = "select * from a_TiposMenus " +
                      "where " + where +
                      "a_TiposMenus.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and a_TiposMenus.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                      "and a_TiposMenus.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                      "and a_TiposMenus.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TiposMenus ElTusua = new TiposMenus();

                        ElTusua.Id = Convert.ToInt32(reader["id"]);
                        ElTusua.Nombre = Convert.ToString(reader["nombre"]);
                        ElTusua.Url_Imagen = Convert.ToString(reader["url_imagen"]);
                        ElTusua.Menu_id = Convert.ToInt32(reader["id_menu"]);
                        ElTusua.Info = Convert.ToString(reader["info"]);
                        ElTusua.Instalacion_id = Convert.ToInt32(reader["instalacion_id"]);
                        ElTusua.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        ElTusua.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        ElTusua.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);                       
                        LosTiposMenus.Add(ElTusua);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTiposMenus;
        }

        public TiposMenus()
        {

        }
    }

}
