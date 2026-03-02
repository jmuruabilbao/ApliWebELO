using System;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class Registro
    {
        public int UserId { get; set; }
        public DateTime Fecha { get; set; }
        public string URL { get; set; }

        public void Crear(ManagerNomina _mn, Registro R)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into a_registro (user_id, fecha, url, instalacion_id, instalacionemp_id, instalacioncent_id, instalaciongrup_id) " +
                             "values ('" + R.UserId + "','" + R.Fecha + "', '" + R.URL + "', '" +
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

        public Registro()
        {

        }
    }

}
