using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class MatriciLEOtroImporte
    {
        #region get/set
        public int Id { get; set; }
        public int GrupoId { get; set; }
        public string GrupoCodigo { get; set; }
        public string CodigoyNombre { get; set; }
        public string Formula { get; set; }

        #endregion

        public void Crear(ManagerNomina _mn, MatriciLEOtroImporte R)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into p_LargaEstanciaOtroImporte (Grupo_id, Formula, instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values (" + R.GrupoId + ",'" + R.Formula + "','" +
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

        public void Actualizar(ManagerNomina _mn, MatriciLEOtroImporte R)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update p_LargaEstanciaOtroImporte set " +
                             "grupo_id = '" + R.GrupoId + "', " +
                             "formula  = '" + R.Formula + "', " +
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

        public string Borrar(ManagerNomina _mn, int Id)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from p_largaestanciaotroimporte where id = '" + Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
            
            return "";
        }
        
        public List<MatriciLEOtroImporte> Listar(ManagerNomina _mn, int Id = -1)
        {
            List<MatriciLEOtroImporte> LosTopes = new List<MatriciLEOtroImporte>();

            string litwhere = (Id > -1 ? " and p_LargaEstanciaOtroImporte.id = '" + Id + "' " : "");
                
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select p_LargaEstanciaOtroImporte.id, " +
                                    "p_LargaEstanciaOtroImporte.grupo_id, " +
                                    "p_LargaEstanciaOtroImporte.formula,  " +
                                    "c_grupos.codigo codigogrupo," +
                                    "c_grupos.codigo + ' - ' + c_grupos.nombre GrupoStr " +
                             "from p_LargaEstanciaOtroImporte " +
                             "inner join c_grupos on c_grupos.id = p_LargaEstanciaOtroImporte.grupo_id " +
                             "where p_LargaEstanciaOtroImporte.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "  and p_LargaEstanciaOtroImporte.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "  and p_LargaEstanciaOtroImporte.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "  and p_LargaEstanciaOtroImporte.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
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
                        MatriciLEOtroImporte ElTope = new MatriciLEOtroImporte();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.GrupoId = Convert.ToInt32(reader["grupo_id"]);
                        ElTope.GrupoCodigo = Convert.ToString(reader["codigogrupo"]);
                        ElTope.CodigoyNombre = Convert.ToString(reader["GrupoStr"]);
                        ElTope.Formula = Convert.ToString(reader["formula"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }
        
        public MatriciLEOtroImporte()
        {

        }
    }

}
