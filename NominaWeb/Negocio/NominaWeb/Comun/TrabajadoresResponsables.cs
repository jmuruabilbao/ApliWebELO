using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class TrabajadoresResponsables
    {
        #region get/set
        public int Id { get; set; }
        public int Resp_id { get; set; }
        public int Trab_id { get; set; }
        public string Nombre { get; set; }
        public string NombreT { get; set; }
        public string ValiMarcajes { get; set; }
        public string Cons { get; set; }

        #endregion

        //public void CrearMaestroResponsables(ManagerNomina _mn,int Codigo, string Nombre)
        //{
        //    string Conecta = _mn.login_datos.instalacion_datos.Conexion;
        //    string Comando = "insert into c_TrabajadoresResponsables (codigo, nombre, instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
        //                     "values (" + Codigo + ",'" + Nombre + "','" +
        //                     _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
        //                     _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
        //                     _mn.login_datos.instalacion_datos.CentroEstad + "','" +
        //                     _mn.login_datos.instalacion_datos.GrupoEstad + "')";

        //    SqlConnection Conexion = new SqlConnection(Conecta);
        //    Conexion.Open();
        //    SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
        //    EstaInst.ExecuteNonQuery();
        //    Conexion.Close();
        //}

        public void InsertNuevo(ManagerNomina _mn, int IdResponsable, int Identificador, bool Validar, bool SoloCon)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into c_TrabajadoresResponsables (resp_id, trab_id, vali, cons, instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values (" + IdResponsable + ",'" + Identificador + "','" + (Validar ? "S" : "N") + "','" + (SoloCon ? "S" : "N") + "','" +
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

        public void BorrarNuevo(ManagerNomina _mn, int IdResponsable, int Identificador)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from c_TrabajadoresResponsables " +
                             "where resp_id = '" + IdResponsable + "' " +
                             "and trab_id = '" + Identificador + "' " +
                             "and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public void BorrarRespTrab(ManagerNomina _mn, int Identificador)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from c_TrabajadoresResponsables " +
                             "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' and " +
                             "( resp_id = '" + Identificador + "' or trab_id = '" + Identificador + "') ";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public int ActualizarValoracion(ManagerNomina _mn, int RespId, bool Validar)
        {
            int _rdo = 0;
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update c_TrabajadoresResponsables set " +
                             "vali = '" + (Validar ? "S" : "N") + "', " +
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where resp_id = '" + RespId + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            _rdo = EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return _rdo;
        }

        public int ActualizarSoloConsulta(ManagerNomina _mn, int RespId, bool SoloCon)
        {
            int _rdo = 0;
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update c_TrabajadoresResponsables set " +
                             "cons = '" + (SoloCon ? "S" : "N") + "', " +
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where resp_id = '" + RespId + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            _rdo = EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return _rdo;
        }

        public List<TrabajadoresResponsables> ListaResponsablesTrabID(ManagerNomina _mn, string litwhere)
        {
            string litwheremontado = " where c_TrabajadoresResponsables.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (string.IsNullOrEmpty(litwhere) == false)
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }

            List<TrabajadoresResponsables> LosTopes = new List<TrabajadoresResponsables>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select c_TrabajadoresResponsables.resp_id, c_TrabajadoresResponsables.trab_id, " +
                                    "isnull(R.apellido1, '') + ' ' + isnull(R.apellido2, '') + ', ' + isnull(R.nombre, '') NomR, " +
                                    "isnull(T.apellido1, '') + ' ' + isnull(T.apellido2, '') + ', ' + isnull(T.nombre, '') NomT " +
                             "from c_TrabajadoresResponsables " +
                             "inner join c_trabajadores R on R.id = c_TrabajadoresResponsables.resp_id " +
                             "inner join c_trabajadores T on T.id = c_TrabajadoresResponsables.trab_id " +
                             litwheremontado + " " +
                             "and c_TrabajadoresResponsables.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_TrabajadoresResponsables.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_TrabajadoresResponsables.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresResponsables ElTope = new TrabajadoresResponsables();
                        ElTope.Resp_id = Convert.ToInt32(reader["resp_id"]);
                        ElTope.Trab_id = Convert.ToInt32(reader["trab_id"]);
                        ElTope.Nombre = Convert.ToString(reader["NomR"]);
                        ElTope.NombreT = Convert.ToString(reader["NomT"]);
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes.ToList();
        }

        public List<TrabajadoresResponsables> ListaMaestroResponsables(ManagerNomina _mn, string litwhere)
        {
            string litwheremontado = " where c_TrabajadoresResponsables.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (string.IsNullOrEmpty(litwhere) == false)
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }

            List<TrabajadoresResponsables> LosTopes = new List<TrabajadoresResponsables>();

            string joinempresa = "inner join c_trabajadores on c_trabajadores.id = c_TrabajadoresResponsables.resp_id ";

            // Si viene desde la asignacion de responsables, litwhere vendra a nulos
            // y devolvera los responsables de la empresa del drop de arriba
            // Si viene desde maestrotrabajadores, vendra con 'and trab_id = x'
            // y devolvera todos los responsables de ese trabajador
            if (string.IsNullOrEmpty(litwhere))
            {
                if (_mn.login_datos.empresa_actual > 0)
                {
                    joinempresa = "inner join c_trabajadores on c_trabajadores.id = c_TrabajadoresResponsables.resp_id " +
                                  "and c_trabajadores.empresa_id = '" + _mn.login_datos.empresa_actual + "' ";
                }
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select distinct c_TrabajadoresResponsables.resp_id, " +
                             "c_trabajadores.codigo + ' - ' + isnull(c_trabajadores.Apellido1,'') +' '+ isnull(c_trabajadores.Apellido2,'') + ', ' + isnull(c_trabajadores.Nombre,'') Nombre " +
                             "from c_TrabajadoresResponsables " +
                             joinempresa +
                             litwheremontado + " " +
                             "and c_TrabajadoresResponsables.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_TrabajadoresResponsables.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_TrabajadoresResponsables.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresResponsables ElTope = new TrabajadoresResponsables();
                        ElTope.Resp_id = Convert.ToInt32(reader["resp_id"]);
                        ElTope.Nombre = Convert.ToString(reader["Nombre"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes.OrderBy(x => x.Nombre).ToList();
        }

        public List<TrabajadoresResponsables> ListaMaestroResponsables_y_mandos(ManagerNomina _mn)
        {
            List<TrabajadoresResponsables> LosTopes = new List<TrabajadoresResponsables>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select distinct c_TrabajadoresResponsables.resp_id RoM, " +
                             "c_trabajadores.codigo + ' - ' + isnull(c_trabajadores.Apellido1,'') +' '+ isnull(c_trabajadores.Apellido2,'') + ', ' + isnull(c_trabajadores.Nombre,'') Nombre " +
                             "from c_TrabajadoresResponsables " +
                             "inner join c_trabajadores on c_trabajadores.id = c_TrabajadoresResponsables.resp_id " +
                             "where c_TrabajadoresResponsables.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " + " " +
                             "and c_TrabajadoresResponsables.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_TrabajadoresResponsables.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_TrabajadoresResponsables.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "UNION " +
                             "select distinct c_TrabajadoresMandos.mand_id RoM, " +
                             "c_trabajadores.codigo + ' - ' + isnull(c_trabajadores.Apellido1,'') +' '+ isnull(c_trabajadores.Apellido2,'') + ', ' + isnull(c_trabajadores.Nombre,'') Nombre " +
                             "from c_TrabajadoresMandos " +
                             "inner join c_trabajadores on c_trabajadores.id = c_TrabajadoresMandos.mand_id " +
                             "where c_TrabajadoresMandos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " + " " +
                             "and c_TrabajadoresMandos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_TrabajadoresMandos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_TrabajadoresMandos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresResponsables ElTope = new TrabajadoresResponsables();
                        ElTope.Resp_id = Convert.ToInt32(reader["Rom"]);
                        ElTope.Nombre = Convert.ToString(reader["Nombre"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes.OrderBy(x => x.Nombre).ToList();
        }

        public List<TrabajadoresResponsables> ListaOtrosResponsables(ManagerNomina _mn)
        {
            TrabajadoresCP _accesotcp = new TrabajadoresCP();
            List<TrabajadoresCP> _encp = _accesotcp.Get_ListaTrabajadores(_mn, " and p_trabajadores.trat <> 2");

            List<TrabajadoresResponsables> LosTopes = new List<TrabajadoresResponsables>();

            string joinempresa = "";
            if (_mn.login_datos.empresa_actual > 0)
            {
                joinempresa = "and c_trabajadores.empresa_id = '" + _mn.login_datos.empresa_actual + "' ";
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select distinct c_trabajadores.id, " +
                                             "c_trabajadores.codigo + ' - ' + c_trabajadores.Apellido1 +' '+ c_trabajadores.Apellido2 + ', ' + c_trabajadores.Nombre Nombre " +
                             "from c_trabajadores " +
                             //"inner join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id " +
                             "where not c_trabajadores.id  IN( " +
                                    "select c_TrabajadoresResponsables.resp_id " +
                                    "from c_TrabajadoresResponsables " +
                                    "where c_TrabajadoresResponsables.resp_id = c_trabajadores.id) " +
                             "and c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             //"and p_trabajadores.trat = '0' " +
                             joinempresa +
                             "Order by Nombre ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresResponsables ElTope = new TrabajadoresResponsables();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["Nombre"]);

                        if (_encp.Count > 0)
                        {
                            if (_encp.Find(x => x.Trab_id == ElTope.Id) == null)
                            {
                                continue;
                            }
                            else
                            {
                                LosTopes.Add(ElTope);
                            }
                        }
                        else
                        {
                            LosTopes.Add(ElTope);
                        }
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

        public List<TrabajadoresResponsables> ListaPosibles(ManagerNomina _mn, int Identificador)
        {
            TrabajadoresCP _accesotcp = new TrabajadoresCP();
            List<TrabajadoresCP> _encp = _accesotcp.Get_ListaTrabajadores(_mn, " and p_trabajadores.trat <> 2");

            List<TrabajadoresResponsables> LosTopes = new List<TrabajadoresResponsables>();

            string joinempresa = "";
            if (_mn.login_datos.empresa_actual > 0)
            {
                joinempresa = "and c_trabajadores.empresa_id = '" + _mn.login_datos.empresa_actual + "' ";
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select distinct c_trabajadores.id, " +
                                             "c_empresas.empresa + '' + c_trabajadores.codigo + ' - ' + c_trabajadores.Apellido1 +' '+ c_trabajadores.Apellido2 + ', ' + c_trabajadores.Nombre Nombre " +
                             "from c_trabajadores ";
            if (_mn.login_datos.instalacion_datos.TieneCP == "S")
            {
                Comando += " inner join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id and (p_trabajadores.trat = 0 or p_trabajadores.trat = 9) ";
            }
            Comando += "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                       "where NOT c_trabajadores.id  IN(select c_TrabajadoresResponsables.trab_id " +
                                                 "from c_TrabajadoresResponsables " +
                                                 "where c_TrabajadoresResponsables.trab_id = c_trabajadores.id AND c_TrabajadoresResponsables.resp_id = " + Identificador + ") " +
                       "and c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                       "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                       "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                       "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                       "Order by Nombre";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresResponsables ElTope = new TrabajadoresResponsables();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["Nombre"]);

                        if (_encp.Count > 0)
                        {
                            if (_encp.Find(x => x.Trab_id == ElTope.Id) == null)
                            {
                                continue;
                            }
                            else
                            {
                                LosTopes.Add(ElTope);
                            }
                        }
                        else
                        {
                            LosTopes.Add(ElTope);
                        }
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;

        }

        public List<TrabajadoresResponsables> ListaResponsabilizados(ManagerNomina _mn, int Identificador)
        {
            List<TrabajadoresResponsables> LosTopes = new List<TrabajadoresResponsables>();

            string joinempresa = "inner join c_trabajadores on c_trabajadores.id = c_TrabajadoresResponsables.trab_id ";
            //if (_mn.login_datos.empresa_actual > 0)
            //{
            //    joinempresa = "inner join c_trabajadores on c_trabajadores.id = c_TrabajadoresResponsables.trab_id " +
            //                  "and c_trabajadores.empresa_id = '" + _mn.login_datos.empresa_actual + "' ";
            //}

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select c_trabajadores.id, c_trabajadoresResponsables.resp_id, c_trabajadoresresponsables.trab_id, " +
                                    "c_empresas.empresa + '' + c_trabajadores.codigo + ' - ' + c_trabajadores.Apellido1 +' '+ c_trabajadores.Apellido2 + ', ' + c_trabajadores.Nombre Nombre, " +
                                    "c_TrabajadoresResponsables.vali,c_TrabajadoresResponsables.cons " +
                             //"p_trabajadores.trat " +
                             "from c_TrabajadoresResponsables " +
                             joinempresa +
                             "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                             //"inner join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id " +
                             "where c_TrabajadoresResponsables.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and c_TrabajadoresResponsables.resp_id = '" + Identificador + "' " +
                             "and c_TrabajadoresResponsables.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_TrabajadoresResponsables.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_TrabajadoresResponsables.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             ////"and p_trabajadores.trat = '0' " +
                             "Order by c_trabajadores.codigo";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresResponsables ElTope = new TrabajadoresResponsables();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["Nombre"]);
                        ElTope.Resp_id = Convert.ToInt32(reader["resp_id"]);
                        ElTope.Trab_id = Convert.ToInt32(reader["trab_id"]);
                        ElTope.ValiMarcajes = string.IsNullOrEmpty(reader["vali"].ToString()) ? "N" : reader["vali"].ToString();
                        ElTope.Cons = string.IsNullOrEmpty(reader["cons"].ToString()) ? "N" : reader["cons"].ToString();
                        //ElTope.Trat = Convert.ToInt32(reader["trat"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;

        }

        public void ActualizarAsignacion(ManagerNomina _mn, int Codigo, string Nombre, int Identificador)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update c_TrabajadoresResponsables " +
                             "set codigo=" + Codigo + ", nombre = '" + Nombre + "', " +
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where codigo = '" + Identificador + "' " +
                             " and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public List<TrabajadoresResponsables> ListaResponsablesDelTrabajador(ManagerNomina _mn, string litwhere)
        {
            string litwheremontado = " where c_TrabajadoresResponsables.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (string.IsNullOrEmpty(litwhere) == false)
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }


            List<TrabajadoresResponsables> LosTopes = new List<TrabajadoresResponsables>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            string Comando = "select c_TrabajadoresResponsables.resp_id, " +
                             "isnull(c_trabajadores.apellido1,'') + ' ' + isnull(c_trabajadores.apellido2,'') + ', ' + isnull(c_trabajadores.nombre,'') NOMBRE " +
                             "from c_TrabajadoresResponsables " +
                             "left join c_Trabajadores on c_Trabajadores.id = c_TrabajadoresResponsables.resp_id" +
                             litwheremontado +
                             "and c_TrabajadoresResponsables.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_TrabajadoresResponsables.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_TrabajadoresResponsables.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresResponsables ElTope = new TrabajadoresResponsables();
                        ElTope.Resp_id = Convert.ToInt32(reader["resp_id"]);
                        ElTope.Nombre = Convert.ToString(reader["NOMBRE"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }

        public void BorrarDuplicados(ManagerNomina _mn, int IdResponsable, int TrabId)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from c_TrabajadoresResponsables " +
                             "where trab_id = '" + TrabId + "'  " +
                             "and resp_id <> '" + IdResponsable + "' " +
                             "and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public void DuplicarResponsabilizados(ManagerNomina _mn, int NuevoRespId, int TrabId)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "INSERT INTO c_TrabajadoresResponsables (resp_id, trab_id, instalacion_id, instalacionemp_id, instalacioncent_id, instalaciongrup_id) " +
                             "SELECT " + TrabId + ", trab_id, instalacion_id, instalacionemp_id, instalacioncent_id, instalaciongrup_id  " +
                             "FROM   c_TrabajadoresResponsables " +
                             "WHERE  resp_id = '" + NuevoRespId + "' ";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public List<TrabajadoresResponsables> ListaParaExcel(ManagerNomina _mn)
        {
            List<TrabajadoresResponsables> LosTopes = new List<TrabajadoresResponsables>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select distinct " +
                                     "c_TrabajadoresResponsables.resp_id, " +
                                     "C.empresa + A.codigo + ' - ' + isnull(A.Apellido1, '') + ' ' + isnull(A.Apellido2, '') + ', ' + isnull(A.Nombre, '') NombreR ," +
                                     "c_TrabajadoresResponsables.trab_id, " +
                                     "D.empresa + B.codigo + ' - ' + isnull(B.Apellido1, '') + ' ' + isnull(B.Apellido2, '') + ', ' + isnull(B.Nombre, '') NombreT ," +
                                     "c_TrabajadoresResponsables.vali,c_TrabajadoresResponsables.cons " +
                             "from c_TrabajadoresResponsables " +
                             "inner join c_trabajadores A on A.id = c_TrabajadoresResponsables.resp_id " +
                             "inner join c_trabajadores B on B.id = c_TrabajadoresResponsables.trab_id " +
                             "inner join c_empresas C on C.id = A.empresa_id " +
                             "inner join c_empresas D on D.id = B.empresa_id " +
                             "where c_TrabajadoresResponsables.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and c_TrabajadoresResponsables.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_TrabajadoresResponsables.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_TrabajadoresResponsables.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "UNION " +
                             "select 0," +
                                    "'Sin Responsable'," +
                                    "B.id," +
                                    "D.empresa + B.codigo + ' - ' + isnull(B.Apellido1, '') + ' ' + isnull(B.Apellido2, '') + ', ' + isnull(B.Nombre, '') NombreT ,'N','N' " +
                             "from c_trabajadores B " +
                             "inner join c_empresas D on D.id = B.empresa_id " +
                             "inner join p_trabajadores on p_trabajadores.trab_id = B.id and (p_trabajadores.trat = 0 or p_trabajadores.trat = 9) " +
                             "where B.id not in (select trab_id from c_TrabajadoresResponsables " +
                                                "where c_TrabajadoresResponsables.trab_id = B.id) " +
                             "and B.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and B.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and B.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresResponsables ElTope = new TrabajadoresResponsables();
                        ElTope.Resp_id = Convert.ToInt32(reader["resp_id"]);
                        ElTope.Nombre = Convert.ToString(reader["NombreR"]);
                        ElTope.Trab_id = Convert.ToInt32(reader["trab_id"]);
                        ElTope.NombreT = Convert.ToString(reader["NombreT"]);
                        ElTope.ValiMarcajes = Convert.ToString(reader["vali"]);
                        ElTope.Cons = Convert.ToString(reader["cons"]);
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes.OrderBy(x => x.Nombre).ToList();
        }

        public string LiteralResponsabilizados(ManagerNomina _mn, string litwhere)
        {
            string _rdo = ""; int _trabid = 0;

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select c_TrabajadoresResponsables.resp_id, c_TrabajadoresResponsables.trab_id " +
                             "from c_TrabajadoresResponsables " +
                             "where c_TrabajadoresResponsables.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                               "and c_TrabajadoresResponsables.resp_id = " + _mn.login_datos.Trab_id + " " +
                               litwhere + " " +
                               "and c_TrabajadoresResponsables.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                               "and c_TrabajadoresResponsables.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                               "and c_TrabajadoresResponsables.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        _trabid = Convert.ToInt32(reader["trab_id"]);
                        _rdo = _rdo + _trabid + ",";
                    }
                    reader.Close();
                }
                connection.Close();
            }
            _rdo = "(" + _rdo + ")";
            _rdo = _rdo.Replace(",)", ")");
            if (_rdo == "()") { _rdo = ""; }
            return _rdo;
        }

        public List<TrabajadoresResponsables> ListaCalendariosDeResponsabilizados(ManagerNomina _mn, int Identificador)
        {
            List<TrabajadoresResponsables> LosTopes = new List<TrabajadoresResponsables>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select p_turnosmaestros.id, cast(p_turnosmaestros.codigo as varchar) +'-'+ isnull(p_turnosmaestros.nombre,'') Nombre " +
                             "from c_TrabajadoresResponsables " +
                             "inner join c_trabajadores on c_trabajadores.id = c_TrabajadoresResponsables.trab_id " +
                             "inner join p_TurnosMaestros on p_TurnosMaestros.codigo = c_Trabajadores.codigo " +
                             "where c_TrabajadoresResponsables.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                               "and c_TrabajadoresResponsables.resp_id = '" + Identificador + "' " +
                               "and c_TrabajadoresResponsables.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                               "and c_TrabajadoresResponsables.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                               "and c_TrabajadoresResponsables.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "order by c_trabajadores.codigo";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresResponsables ElTope = new TrabajadoresResponsables();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["Nombre"]);
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;

        }

        public TrabajadoresResponsables()
        {

        }
    }

}
