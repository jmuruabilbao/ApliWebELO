using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class MatriciLEPrecios
    {
        #region get/set
        public int Id { get; set; }
        public int Noche { get; set; }
        public decimal Penin { get; set; }
        public decimal Euro { get; set; }
        public decimal Resto { get; set; }
        public string Conc { get; set; }
        public decimal Penif { get; set; }
        public decimal Eurof { get; set; }
        public decimal Restf { get; set; }
        #endregion

        public void Actualizar(ManagerNomina _mn, MatriciLEPrecios R)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update p_LargaEstanciaPrecios set " +
                             "noche = '" + R.Noche + "', " +
                             "penin = '" + R.Penin.ToString().Replace(',', '.') + "', " +
                             "euro  = '" + R.Euro.ToString().Replace(',', '.') + "', " +
                             "resto = '" + R.Resto.ToString().Replace(',', '.') + "', " +
                             "conc  = '" + R.Conc + "', " +
                             "penif = '" + R.Penif.ToString().Replace(',', '.') + "', " +
                             "eurof = '" + R.Eurof.ToString().Replace(',', '.') + "', " +
                             "restf = '" + R.Restf.ToString().Replace(',', '.') + "', " +
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where id = '" + R.Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }
        
        public List<MatriciLEPrecios> Listar(ManagerNomina _mn, int Id = -1)
        {
            List<MatriciLEPrecios> LosTopes = new List<MatriciLEPrecios>();

            string litwhere = (Id > -1 ? " and id = '" + Id + "' " : "");
                
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select p_LargaEstanciaPrecios.id, " +
                                    "p_LargaEstanciaPrecios.noche, " +
                                    "p_LargaEstanciaPrecios.penin, " +
                                    "p_LargaEstanciaPrecios.euro, " +
                                    "p_LargaEstanciaPrecios.resto, " +
                                    "p_LargaEstanciaPrecios.conc, " +
                                    "p_LargaEstanciaPrecios.penif, " +
                                    "p_LargaEstanciaPrecios.eurof, " +
                                    "p_LargaEstanciaPrecios.restf  " +
                             "from p_LargaEstanciaPrecios " +
                             "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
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
                        MatriciLEPrecios ElTope = new MatriciLEPrecios();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Noche = Convert.ToInt32(reader["noche"]);
                        ElTope.Penin = Convert.ToDecimal(reader["penin"]);
                        ElTope.Euro = Convert.ToDecimal(reader["euro"]);
                        ElTope.Resto = Convert.ToDecimal(reader["resto"]);
                        ElTope.Conc = Convert.ToString(reader["conc"]);
                        ElTope.Penif = Convert.ToDecimal(reader["penif"]);
                        ElTope.Eurof = Convert.ToDecimal(reader["eurof"]);
                        ElTope.Restf = Convert.ToDecimal(reader["restf"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }
        

        public MatriciLEPrecios()
        {

        }
    }

}
