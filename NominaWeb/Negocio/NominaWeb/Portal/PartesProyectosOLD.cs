using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace NominaWeb
{
    public class PartesClientesObrasOLD
    {

        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string NombreCliente { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }

        public int Crear(ManagerNomina _mn, int ClienteId, int Codigo, string Nombre)
        {
            int _rdo = -1;
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into t_partesclientesobras (cliente_id,codigo,nombre,instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values ('" +
                             ClienteId + "','" +
                             Codigo + "','" +
                             Nombre + "','" +
                             _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                             _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                             _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                             _mn.login_datos.instalacion_datos.GrupoEstad + "'); SELECT SCOPE_IDENTITY();";

            Comando = Comando.Replace("'null'", "null");

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();

            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            var _idreciencreado = EstaInst.ExecuteScalar();
            _rdo = Convert.ToInt32(_idreciencreado);

            Conexion.Close();
            return _rdo;
        }

        public void Actualizar(ManagerNomina _mn, int ClienteId, int Codigo, string Nombre, int Id)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update t_partesclientesobras set " + 
                             "cliente_id    = '" + ClienteId + "', " +
                             "codigo        = '" + Codigo    + "', " +
                             "nombre        = '" + Nombre    + "', " +
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where id = '" + Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            Comando = Comando.Replace("'null'", "null");

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public string Borrar(ManagerNomina _mn, int Id)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "t_partesclientesobras", Id);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from t_partesclientesobras " +
                             "where id = '" + Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
            
            return "";
        }

        public List<PartesClientesObras> Listar(ManagerNomina _mn, string litwhere)
        {
            List<PartesClientesObras> LosTopes = new List<PartesClientesObras>();

            string litwheremontado = " where t_partesclientesobras.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (string.IsNullOrEmpty(litwhere) == false)
            {
                litwheremontado = litwheremontado + " " + litwhere + " ";
            }
            
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando;

            Comando = "select t_partesclientesobras.id,  " +
                      "t_partesclientesobras.cliente_id, " +
                      "t_partesclientesobras.codigo,     " +
                      "t_partesclientesobras.nombre,     " +
                      "CAST(t_PartesClientes.Codigo as varchar)  + ' - ' + t_partesClientes.Nombre NombreCliente  " +
                      "from t_partesclientesobras " +
                      "inner join t_partesclientes on t_partesclientes.id = t_partesclientesobras.cliente_id " +
                      litwheremontado + 
                      "and t_partesclientesobras.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                      "and t_partesclientesobras.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                      "and t_partesclientesobras.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                      "order by t_partesclientesobras.nombre ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        PartesClientesObras ElTope = new PartesClientesObras();

                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.ClienteId = Convert.ToInt32(reader["cliente_id"]);
                        ElTope.NombreCliente = Convert.ToString(reader["NombreCliente"]);
                        ElTope.Codigo = Convert.ToString(reader["codigo"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;

        }

        public List<PartesClientesObras> ListarConTareas(ManagerNomina _mn, string litwhere)
        {
            List<PartesClientesObras> LosTopes = new List<PartesClientesObras>();

            string litwheremontado = " where t_partesclientesobras.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (string.IsNullOrEmpty(litwhere) == false)
            {
                litwheremontado = litwheremontado + " " + litwhere + " ";
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando;

            Comando = "select distinct               " +
                      "t_partesclientesobras.id,         " +
                      "t_partesclientesobras.cliente_id, " +
                      "t_partesclientesobras.codigo,     " +
                      "t_partesclientesobras.nombre,     " +
                      "CAST(t_PartesClientes.Codigo as varchar)  + ' - ' + t_partesClientes.Nombre NombreCliente  " +
                      "from t_partesclientesobras " +
                      "inner join t_partesclientes on t_partesclientes.id        = t_partesclientesobras.cliente_id " +
                      "inner join t_partestareas   on t_partestareas.proyecto_id = t_partesclientesobras.id         " +
                      litwheremontado +
                      "and t_partesclientesobras.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                      "and t_partesclientesobras.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                      "and t_partesclientesobras.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                      "order by t_partesclientesobras.nombre ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        PartesClientesObras ElTope = new PartesClientesObras();

                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.ClienteId = Convert.ToInt32(reader["cliente_id"]);
                        ElTope.NombreCliente = Convert.ToString(reader["NombreCliente"]);
                        ElTope.Codigo = Convert.ToString(reader["codigo"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;

        }

        public int ComprobarCodigo(ManagerNomina _mn, int Codigo, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite codigo

            string _condicion = "";
            if (Identificador == -1)
            {
                // Alta
                _condicion = "where t_partesclientesobras.instalacion_id   = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and t_partesclientesobras.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and t_partesclientesobras.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and t_partesclientesobras.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and t_partesclientesobras.codigo = '" + Codigo + "' ";
            }
            else
            {
                _condicion = "where t_partesclientesobras.instalacion_id   = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and t_partesclientesobras.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and t_partesclientesobras.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and t_partesclientesobras.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and t_partesclientesobras.codigo = '" + Codigo + "' " +
                             "and t_partesclientesobras.id    <> '" + Identificador + "' ";
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select t_partesclientesobras.codigo, t_partesclientesobras.nombre " +
                      "from t_partesclientesobras " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                            DatosError = 1; //Se repite el codigo
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;
        }
        
        public PartesClientesObrasOLD()
        {

        }
    }

}
