using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class Idiomas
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
        private string imagen;
        public string Imagen
        {
            get { return imagen; }
            set { imagen = value; }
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

        public List<Idiomas> GetIdiomas(ManagerNomina _mn,
                                        string desdedonde, 
                                        string conectioninicial,
                                        int instalacionidinicial)
        {
            List<Idiomas> LosIdiomas = new List<Idiomas>();
            string _comando = "";
            string _conecta = "";
            if (desdedonde == "INICIO")
            {
                _conecta = conectioninicial;
                _comando = "select id,nombre,url_imagen,abreviatura,url_fichero from a_idiomas where instalacion_id = '" + instalacionidinicial +"'";
            }
            else
            {
                _conecta = _mn.login_datos.instalacion_datos.Conexion;
                _comando = "select id,nombre,url_imagen,abreviatura,url_fichero from a_idiomas " +
                          "where a_idiomas.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                          "and a_idiomas.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                          "and a_idiomas.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                          "and a_idiomas.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            }

            using (SqlConnection connection = new SqlConnection(_conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(_comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Idiomas ElIdio = new Idiomas();

                        ElIdio.Id = Convert.ToInt32(reader["id"]);
                        ElIdio.Nombre = Convert.ToString(reader["nombre"]);
                        ElIdio.Imagen = Convert.ToString(reader["url_imagen"]);
                        ElIdio.Abreviatura = Convert.ToString(reader["abreviatura"]);
                        ElIdio.FicheroIni = Convert.ToString(reader["url_fichero"]);
                        LosIdiomas.Add(ElIdio);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosIdiomas;
        }

        public Idiomas()
        {

        }
    }

}
