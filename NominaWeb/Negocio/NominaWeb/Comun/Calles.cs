using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class Calles
    {
        #region get/set
        private int id;
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        private int identificador;
        public int Identificador
        {
            get { return identificador; }
            set { identificador = value; }
        }
        private string codCalle;
        public string CodCalle
        {
            get { return codCalle; }
            set { codCalle = value; }
        }
        private string desCalle;
        public string DesCalle
        {
            get { return desCalle; }
            set { desCalle = value; }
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
        
        public void CrearMaestroCalles(ManagerNomina _mn, string CodCalle, string DesCalle)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into c_Calles (CodCalle,DescCalle,instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) values "+
                             "('" + CodCalle + "','" + DesCalle + "','"+
                             _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                             _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                             _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                             _mn.login_datos.instalacion_datos.GrupoEstad + "')";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestrocalles = null;
            new MaestrosEnMemoria().CargaMaestro_Calles(_mn);
        }

        public void ActualizarMaestroCalles(ManagerNomina _mn, int Identificador, string CodCalle, string DesCalle)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update c_Calles set CodCalle = '" + CodCalle + "', DescCalle='" + DesCalle + "', "+
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             " where id = " + Identificador +" "+
                                "and instalacion_id = '"+ _mn.login_datos.instalacion_datos.IdInstalacion +"'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestrocalles = null;
            new MaestrosEnMemoria().CargaMaestro_Calles(_mn);
        }

        public string BorrarMaestroCalles(ManagerNomina _mn,  int Identificador)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "c_calles", Identificador);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from c_Calles "+
                             " where id = " + Identificador + " " +
                                "and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestrocalles = null;
            new MaestrosEnMemoria().CargaMaestro_Calles(_mn);

            return "";
        }

        public List<Calles> ListaMaestroCalles(ManagerNomina _mn)
        {
            List<Calles> LosTopes = new List<Calles>();

            if (_mn.login_datos.maestrocalles != null && _mn.login_datos.maestrocalles.Count > 0)
            {
                return _mn.login_datos.maestrocalles;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select id, CodCalle, DescCalle,instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id " +
                             "from c_Calles " +
                             "where instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             " and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             " and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             " and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Calles ElTope = new Calles();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.CodCalle = Convert.ToString(reader["CodCalle"]);
                        ElTope.DesCalle = new Traduccion().Traduce(_mn, Convert.ToString(reader["DescCalle"]));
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

        public Calles()
        {

        }
    }

}
