using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class MaestroCodigosGrado
    {
        #region get/set
        public int Identificador { get; set; }
        public int TipoId { get; set; }
        public string TipoNombre { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Tienequiv { get; set; }
        public int IdEscala { get; set; }
        public string NombreEscala { get; set; }
        public string CodigoYNombre { get; set; }
        public int Instalacion_id { get; set; }
        public int InstalacionEmp { get; set; }
        public int InstalacionCent { get; set; }
        public int InstalacionGrup { get; set; }
        public List<ParaDropEscala> GradoListaValorar { get; set; }
        #endregion
        public class ParaDropEscala
        {
            public int Numero { get; set; }
            public string Nombre { get; set; }
        }

        public void CrearMaestroCodigosGrado(ManagerNomina _mn, int Tipo, string Codigo, string Nombre, int Escala)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into t_maestrocodigosgrado " +
                             "(tipo_id, codigo, nombre, escala_id, instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values ('" + Tipo + "','" +
                             Codigo + "','" +
                             Nombre + "','" +
                             Escala + "','" +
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

        public void ActualizarMaestroCodigosGrado(ManagerNomina _mn, int Tipo, string Codigo, string Nombre, int Escala, int Identificador)
        {

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update t_maestrocodigosgrado " +
                             "set tipo_id = '" + Tipo + "', " +
                             "codigo = '" + Codigo + "', " +
                             "nombre = '" + Nombre + "', " +
                             "escala_id = '" + Escala + "', " +
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where id = '" + Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public string BorrarMaestroCodigosGrado(ManagerNomina _mn, int Id)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "t_maestrocodigosgrado", Id);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from t_maestrocodigosgrado " +
                             "where id = '" + Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return "";
        }

        public List<MaestroCodigosGrado> ListaMaestroCodigosGrado(ManagerNomina _mn, string litwhere)
        {
            List<MaestroCodigosGrado> LosTopes = new List<MaestroCodigosGrado>();
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            string where = "";
            if (!string.IsNullOrEmpty(litwhere))
            {
                where = litwhere;
            }

            string Comando = "select t_maestrocodigosgrado.id, " +
                             "t_maestrocodigosgrado.tipo_id, isnull(t_maestrotiposgrado.nombre,'') nombretipo," +
                             "t_maestrocodigosgrado.codigo, " +
                             "t_maestrocodigosgrado.nombre, " +
                             "t_maestrocodigosgrado.escala_id, t_maestroescalas.nombre NOMBRESC,isnull(t_maestroescalas.valormaximo, 0) valormaximo, " +
                             "t_maestrocodigosgrado.instalacion_id,t_maestrocodigosgrado.instalacionemp_id,t_maestrocodigosgrado.instalacioncent_id,t_maestrocodigosgrado.instalaciongrup_id " +
                       "from t_maestrocodigosgrado " +
                       "inner join t_maestrotiposgrado on t_maestrotiposgrado.id = t_maestrocodigosgrado.tipo_id " +
                       "left join t_maestroescalas on t_maestroescalas.id = t_maestrocodigosgrado.escala_id " +
                       "where t_maestrocodigosgrado.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                       where + " " +
                       "and t_maestrocodigosgrado.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                       "and t_maestrocodigosgrado.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                       "and t_maestrocodigosgrado.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";


            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        MaestroCodigosGrado ElTope = new MaestroCodigosGrado();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.TipoId = Convert.ToInt32(reader["tipo_id"]);
                        ElTope.TipoNombre = Convert.ToString(reader["nombretipo"]);
                        ElTope.Codigo = Convert.ToString(reader["codigo"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        ElTope.IdEscala = Convert.ToInt32(reader["escala_id"]);
                        ElTope.NombreEscala = Convert.ToString(reader["NOMBRESC"]);
                        ElTope.CodigoYNombre = ElTope.Codigo + "-" + ElTope.Nombre;
                        ElTope.Instalacion_id = Convert.ToInt32(reader["instalacion_id"]);
                        ElTope.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        ElTope.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        ElTope.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);
                        ElTope.Tienequiv = "N";

                        List<ParaDropEscala> _este = new List<ParaDropEscala>();
                        for (int _i = 0; _i <= Convert.ToInt32(reader["valormaximo"]); _i++)
                        {
                            ParaDropEscala _nu = new ParaDropEscala();
                            _nu.Numero = _i;
                            _nu.Nombre = _i.ToString();
                            if (_i == 0) { _nu.Nombre = "Elija"; }
                            _este.Add(_nu);
                        }
                        ElTope.GradoListaValorar = _este;
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes.OrderBy(x => x.Nombre).ToList();
        }

        public int ComprobarNombre(ManagerNomina _mn, string Nombre, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite codigo  2=se repite nombre

            string _condicion = "";

            if (Identificador == -1)
            {
                // Alta
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and nombre COLLATE Modern_Spanish_CI_AI = '" + Nombre + "' ";
            }
            else
            {
                // Modificacion
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and id <> " + Identificador + " and nombre COLLATE Modern_Spanish_CI_AI = '" + Nombre + "' ";
            }

            List<MaestroCodigosGrado> LosTopes = new List<MaestroCodigosGrado>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select t_maestrocodigosgrado.id, t_maestrocodigosgrado.nombre " +
                      "from t_maestrocodigosgrado " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DatosError = 1;
                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;
        }

        public int ComprobarCodigo(ManagerNomina _mn, int Codigo, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite codigo

            string _condicion = "";
            if (Identificador == -1)
            {
                // Alta
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and codigo = " + Codigo;
            }
            else
            {
                // Alta
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and codigo = " + Codigo + " and Id <> " + Identificador;
            }

            List<Provincias> LosTopes = new List<Provincias>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select t_maestrocodigosgrado.id,t_maestrocodigosgrado.codigo,t_maestrocodigosgrado.nombre " +
                      "from t_maestrocodigosgrado " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        int _Identificador = Convert.ToInt32(reader["id"]);
                        int _Codigo = Convert.ToInt32(reader["codigo"]);
                        string _Nombre = Convert.ToString(reader["nombre"]);

                        if (Codigo == _Codigo)
                        {
                            DatosError = 1; //Se repite el codigo
                        }

                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return DatosError;

        }

        public MaestroCodigosGrado()
        {

        }
    }

}
