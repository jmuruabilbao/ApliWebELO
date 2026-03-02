using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class TrabajadoresPartesIE
    {
        #region get/set
        public int Id { get; set; }
        public int IdTrabajador { get; set; }
        public DateTime Fecha { get; set; }
        public string FechaStr { get; set; }
        public int ClienteObra_id { get; set; }
        public int Trabajorealizado_id { get; set; }
        public int In01_id { get; set; }
        public int In02_id { get; set; }
        public int In03_id { get; set; }
        public int In04_id { get; set; }
        public int In05_id { get; set; }
        public int In06_id { get; set; }
        public int In07_id { get; set; }
        public int In08_id { get; set; }
        public int In09_id { get; set; }
        public int In10_id { get; set; }
        public decimal Val01 { get; set; }
        public decimal Val02 { get; set; }
        public decimal Val03 { get; set; }
        public decimal Val04 { get; set; }
        public decimal Val05 { get; set; }
        public decimal Val06 { get; set; }
        public decimal Val07 { get; set; }
        public decimal Val08 { get; set; }
        public decimal Val09 { get; set; }
        public decimal Val10 { get; set; }
        public string Observaciones { get; set; }
        public string Validado { get; set; }
        public int Resp_id { get; set; }
        public DateTime FechaRespon { get; set; }
        public string FechaResponStr { get; set; }

        public string CodTrabajador { get; set; }
        public string NombreTrabajador { get; set; }
        public string CodyNombreTrabajador { get; set; }
        public string CodEmpresa { get; set; }
        public string Traba { get; set; }
        public string CodigoInci01 { get; set; }
        public string NombreInci01 { get; set; }
        public string CodigoInci02 { get; set; }
        public string NombreInci02 { get; set; }
        public string CodigoInci03 { get; set; }
        public string NombreInci03 { get; set; }
        public string CodigoInci04 { get; set; }
        public string NombreInci04 { get; set; }
        public string CodigoInci05 { get; set; }
        public string NombreInci05 { get; set; }
        public string CodigoInci06 { get; set; }
        public string NombreInci06 { get; set; }
        public string CodigoInci07 { get; set; }
        public string NombreInci07 { get; set; }
        public string CodigoInci08 { get; set; }
        public string NombreInci08 { get; set; }
        public string CodigoInci09 { get; set; }
        public string NombreInci09 { get; set; }
        public string CodigoInci10 { get; set; }
        public string NombreInci10 { get; set; }

        public string CodigoResp { get; set; }
        public string NombreResp { get; set; }
        public string CodigoObra { get; set; }
        public string NombreObra { get; set; }
        public string CodigoClte { get; set; }
        public string NombreClte { get; set; }
        public string NombreClteYNombreObra { get; set; }
        public string NombreTrabajo { get; set; }
        public int Instalacion_id { get; set; }
        public int InstalacionEmp { get; set; }
        public int InstalacionCent { get; set; }
        public int InstalacionGrup { get; set; }
        public string Tooltip { get; set; }
        public string TooltipValor { get; set; }
        #endregion

        public class TrabajadoresPartesIEMovil
        {
            public int IdTrabajador { get; set; }
            public DateTime Fecha { get; set; }
            public string FechaStr { get; set; }
            public int In01_id { get; set; }
            public decimal Val01 { get; set; }
            public string Val01str { get; set; }
            public int In02_id { get; set; }
            public decimal Val02 { get; set; }
            public string Val02str { get; set; }
            public int In03_id { get; set; }
            public decimal Val03 { get; set; }
            public string Val03str { get; set; }
            public int In04_id { get; set; }
            public decimal Val04 { get; set; }
            public string Val04str { get; set; }
            public int In05_id { get; set; }
            public decimal Val05 { get; set; }
            public string Val05str { get; set; }
            public int In06_id { get; set; }
            public decimal Val06 { get; set; }
            public string Val06str { get; set; }
            public int In07_id { get; set; }
            public decimal Val07 { get; set; }
            public string Val07str { get; set; }
            public int In08_id { get; set; }
            public decimal Val08 { get; set; }
            public string Val08str { get; set; }
            public int In09_id { get; set; }
            public decimal Val09 { get; set; }
            public string Val09str { get; set; }
            public int In10_id { get; set; }
            public decimal Val10 { get; set; }
            public string Val10str { get; set; }


            public string YaValidado { get; set; }
        }

        private TrabajadoresCP TR = new TrabajadoresCP();
        private List<TrabajadoresCP> LosTrabajadores = new List<TrabajadoresCP>();

        public int ComprobarClave(ManagerNomina _mn, int Trab_Id, string Fecha, int CliObra_id, int Trabajo_id, int In01_id, int Identificador)
        {
            int DatosError = 0;  // 0=ok

            string _condicion = "";
            if (Identificador == -1)
            {
                // Alta
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and t_trabajadorpartesIE.trab_id = '" + Trab_Id + "' " +
                             "and t_trabajadorpartesIE.Fecha  = '" + Fecha + "' ";
                             //"and t_trabajadorpartesIE.clienteobra_id = '" + CliObra_id + "' " +
                             //"and t_trabajadorpartesIE.trabajorealizado_id = ' " + Trabajo_id + "' " +
                             //"and t_trabajadorpartesIE.in01_id = ' " + In01_id + "' ";
            }
            else
            {
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and t_trabajadorpartesIE.trab_id = '" + Trab_Id + "' " +
                             "and t_trabajadorpartesIE.Fecha = '" + Fecha + "' " +
                             //"and t_trabajadorpartesIE.clienteobra_id = '" + CliObra_id + "' " +
                             //"and t_trabajadorpartesIE.trabajorealizado_id = ' " + Trabajo_id + "' " +
                             //"and t_trabajadorpartesIE.in01_id = ' " + In01_id + "' " +
                             "and t_trabajadorpartesIE.id <> " + Identificador;
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select t_trabajadorpartesIE.id " +
                      "from t_trabajadorpartesIE " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DatosError = 1; //Se repite
                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            if (DatosError == 1)
            {
                return DatosError;
            }

            return DatosError;
        }

        public void CrearTrabajadoresPartesIE(ManagerNomina _mn, int Trab_Id, string Fecha, int ClienteObra_id, int Trabajo_id, int In01_id,
                                              string Val01, string Observaciones, int Resp_id, string FechaResp, string Validado,
                                              int In02_id, string Val02, int In03_id, string Val03, int In04_id, string Val04, int In05_id, string Val05,
                                              int In06_id, string Val06, int In07_id, string Val07, int In08_id, string Val08, int In09_id, string Val09, int In10_id, string Val10)
        {
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            if (string.IsNullOrEmpty(Fecha)) { Fecha = "null"; }
            if (string.IsNullOrEmpty(FechaResp)) { FechaResp = "null"; }
            if (Validado == "S" && FechaResp == "null") { FechaResp = DateTime.Now.ToShortDateString(); }
            if (string.IsNullOrEmpty(Observaciones) == false)
            {
                Observaciones = Observaciones.Replace("\0", "");
                Observaciones = Observaciones.Replace("\r", "");
                Observaciones = Observaciones.Replace("\"", "");
                Observaciones = Observaciones.Replace("\'", "");
                Observaciones = Observaciones.Replace("~", "");
                Observaciones = Observaciones.Replace("\n", "");
                Observaciones = Observaciones.Replace("\t", " ");
                Observaciones = Observaciones.Replace("<", " ");
                Observaciones = Observaciones.Replace(">", " ");
                Observaciones = Observaciones.Replace('"', ' ').Trim();
            }

            Comando = "insert into t_trabajadorpartesIE (trab_id, resp_id, Fecha, in01_id, va01, in02_id, va02, in03_id, va03, in04_id, va04, in05_id, va05, in06_id, va06, in07_id, va07, in08_id, va08, in09_id, va09, in10_id, va10," + 
                      "FechaResp, obse,  parv, clienteobra_id, trabajorealizado_id, " +
                      "instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                      "values ('" + Trab_Id + "','" + Resp_id + "','" + Fecha + "','" +
                      In01_id + "','" + Val01.ToString().Replace(",", ".") + "','" +
                      In02_id + "','" + Val02.ToString().Replace(",", ".") + "','" +
                      In03_id + "','" + Val03.ToString().Replace(",", ".") + "','" +
                      In04_id + "','" + Val04.ToString().Replace(",", ".") + "','" +
                      In05_id + "','" + Val05.ToString().Replace(",", ".") + "','" +
                      In06_id + "','" + Val06.ToString().Replace(",", ".") + "','" +
                      In07_id + "','" + Val07.ToString().Replace(",", ".") + "','" +
                      In08_id + "','" + Val08.ToString().Replace(",", ".") + "','" +
                      In09_id + "','" + Val09.ToString().Replace(",", ".") + "','" +
                      In10_id + "','" + Val10.ToString().Replace(",", ".") + "','" +
                      FechaResp + "','" +
                      Observaciones + "','" + 
                      Validado + "','" +
                      ClienteObra_id + "','" +
                      Trabajo_id + "','" +
                      _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                      _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                      _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                      _mn.login_datos.instalacion_datos.GrupoEstad + "')";
            Comando = Comando.Replace("'null'", "null");

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public string BorrarTrabajadoresPartesIE(ManagerNomina _mn, int Id)
        {
            if (_mn.login_datos.PerfilGestionId != ManagerNomina.TIPOUSUARIO_PERSONAL &&
                _mn.login_datos.ES_DIRECTOR_DELGRUPO == "N" &&
                _mn.login_datos.ES_GESTOR_DEUNASOLAEMPRESA == "N" &&
                _mn.login_datos.ES_DIRECTOR_DEUNASOLAEMPRESA == "N" &&
                _mn.login_datos.TIENEPERSONASASUCARGO == "N")
            {
                TrabajadoresPartesIE _aborrar = this.ListaTrabajadoresPartesIE(_mn, Id, "")[0];
                if (_aborrar.Resp_id > 0 || _aborrar.FechaRespon != DateTime.MinValue)
                {
                    return ManagerNomina._elM.Traduce(_mn, "No se puede borrar. Ya valiado.");
                }
            }

            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "t_trabajadorpartesIE", Id);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "delete from t_trabajadorpartesIE " +
                      "where Id = '" + Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return "";
        }

        public string ActualizarTrabajadoresPartesIE(ManagerNomina _mn, int Id, int Trab_Id, string Fecha, int ClienteObra_id, int Trabajo_id, int In01_id,
                                                     string Val01, string Observaciones, int Resp_id, string FechaResp, string Validado,
                                                     int In02_id, string Val02, int In03_id, string Val03, int In04_id, string Val04, int In05_id, string Val05,
                                                     int In06_id, string Val06, int In07_id, string Val07, int In08_id, string Val08, int In09_id, string Val09, int In10_id, string Val10)
        {
            if (_mn.login_datos.PerfilGestionId != ManagerNomina.TIPOUSUARIO_PERSONAL &&
               _mn.login_datos.ES_DIRECTOR_DELGRUPO == "N" &&
               _mn.login_datos.ES_GESTOR_DEUNASOLAEMPRESA == "N" &&
               _mn.login_datos.ES_DIRECTOR_DEUNASOLAEMPRESA == "N" &&
               _mn.login_datos.TIENEPERSONASASUCARGO == "N")
            {
                TrabajadoresPartesIE _aborrar = this.ListaTrabajadoresPartesIE(_mn, Id, "")[0];
                if (_aborrar.Resp_id > 0 || _aborrar.FechaRespon != DateTime.MinValue)
                {
                    return ManagerNomina._elM.Traduce(_mn, "No se puede modificar. Ya valiado.");
                }
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            if (string.IsNullOrEmpty(Fecha)) { Fecha = "null"; }
            if (string.IsNullOrEmpty(FechaResp)) { FechaResp = "null"; }
            if (Validado == "S" && FechaResp == "null") { FechaResp = DateTime.Now.ToShortDateString(); }
            if (string.IsNullOrEmpty(Observaciones) == false)
            {
                Observaciones = Observaciones.Replace("\0", "");
                Observaciones = Observaciones.Replace("\r", "");
                Observaciones = Observaciones.Replace("\"", "");
                Observaciones = Observaciones.Replace("\'", "");
                Observaciones = Observaciones.Replace("~", "");
                Observaciones = Observaciones.Replace("\n", "");
                Observaciones = Observaciones.Replace("\t", " ");
                Observaciones = Observaciones.Replace("<", " ");
                Observaciones = Observaciones.Replace(">", " ");
                Observaciones = Observaciones.Replace('"', ' ').Trim();
            }

            Comando = "update t_trabajadorpartesIE " +
                      "set trab_id = '" + Trab_Id + "', " +
                      "Fecha = '" + Fecha + "', " +
                      "clienteobra_id = '" + ClienteObra_id + "', " +
                      "trabajorealizado_id = '" + Trabajo_id + "', " +
                      "in01_id = '" + In01_id + "', va01 = '" + Val01.ToString().Replace(",", ".") + "', " +
                      "in02_id = '" + In02_id + "', va02 = '" + Val02.ToString().Replace(",", ".") + "', " +
                      "in03_id = '" + In03_id + "', va03 = '" + Val03.ToString().Replace(",", ".") + "', " +
                      "in04_id = '" + In04_id + "', va04 = '" + Val04.ToString().Replace(",", ".") + "', " +
                      "in05_id = '" + In05_id + "', va05 = '" + Val05.ToString().Replace(",", ".") + "', " +
                      "in06_id = '" + In06_id + "', va06 = '" + Val06.ToString().Replace(",", ".") + "', " +
                      "in07_id = '" + In07_id + "', va07 = '" + Val07.ToString().Replace(",", ".") + "', " +
                      "in08_id = '" + In08_id + "', va08 = '" + Val08.ToString().Replace(",", ".") + "', " +
                      "in09_id = '" + In09_id + "', va09 = '" + Val09.ToString().Replace(",", ".") + "', " +
                      "in10_id = '" + In10_id + "', va10 = '" + Val10.ToString().Replace(",", ".") + "', " +
                      "obse = '" + Observaciones + "', " +
                      "resp_id = '" + Resp_id + "', " +
                      "FechaResp = '" + FechaResp + "', " +
                      "parv = '" + Validado + "', " +
                      "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                      "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                      "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                      "where Id = '" + Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
            Comando = Comando.Replace("'null'", "null");

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return "";
        }

        public List<TrabajadoresPartesIE> ListaTrabajadores(ManagerNomina _mn)
        {
            this.LosTrabajadores = TR.Get_ListaTrabajadores(_mn, "");

            List<TrabajadoresPartesIE> LosTopes = new List<TrabajadoresPartesIE>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_trabajadores.id, c_trabajadores.codigo, c_trabajadores.apellido1 +' '+ c_trabajadores.apellido2 +', '+ c_trabajadores.nombre trabaja " +
                      "from c_trabajadores " +
                      "inner join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id " +
                      "where c_trabajadores.empresa_id       = '" + _mn.login_datos.empresa_actual + "' " +
                      "and c_trabajadores.instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                      "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                      "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                      "order by apellido1 ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresPartesIE ElTope = new TrabajadoresPartesIE();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Traba = Convert.ToString(reader["trabaja"]);
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }

        public List<TrabajadoresPartesIE> ListaTrabajadoresPartesIE(ManagerNomina _mn, int Id, string litwhere)
        {
            string _s = "";

            List<TrabajadoresPartesIE> LosTopes = new List<TrabajadoresPartesIE>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            if (Id > 0)
            {
                litwhere = "and t_trabajadorpartesIE.Id = '" + Id + "' ";
            }
            else
            {

                if (string.IsNullOrEmpty(litwhere))
                {
                    if (_mn.login_datos.empresa_actual > 0)
                    {
                        litwhere = "and c_empresas.id = '" + _mn.login_datos.empresa_actual + "' ";
                    }
                }
            }

            Comando = "select t_trabajadorpartesIE.Id, c_trabajadores.id IDTRAB, " +
                             "t_trabajadorpartesIE.Fecha, " +
                             "t_trabajadorpartesIE.clienteobra_id, " +
                             "t_trabajadorpartesIE.trabajorealizado_id, " +

                             "t_trabajadorpartesIE.in01_id, isnull(t_trabajadorpartesIE.va01, 0) va01, " +
                             "t_trabajadorpartesIE.in02_id, isnull(t_trabajadorpartesIE.va02, 0) va02, " +
                             "t_trabajadorpartesIE.in03_id, isnull(t_trabajadorpartesIE.va03, 0) va03, " +
                             "t_trabajadorpartesIE.in04_id, isnull(t_trabajadorpartesIE.va04, 0) va04, " +
                             "t_trabajadorpartesIE.in05_id, isnull(t_trabajadorpartesIE.va05, 0) va05, " +
                             "t_trabajadorpartesIE.in06_id, isnull(t_trabajadorpartesIE.va06, 0) va06, " +
                             "t_trabajadorpartesIE.in07_id, isnull(t_trabajadorpartesIE.va07, 0) va07, " +
                             "t_trabajadorpartesIE.in08_id, isnull(t_trabajadorpartesIE.va08, 0) va08, " +
                             "t_trabajadorpartesIE.in09_id, isnull(t_trabajadorpartesIE.va09, 0) va09, " +
                             "t_trabajadorpartesIE.in10_id, isnull(t_trabajadorpartesIE.va10, 0) va10, " +

                             "isnull(t_trabajadorpartesIE.Obse,'') Obse, " +
                             "t_trabajadorpartesIE.resp_id, " +
                             "t_trabajadorpartesIE.FechaResp, " +
                             "isnull(t_trabajadorpartesIE.parv, 'N') parv, " +
                             "t_trabajadorpartesIE.instalacion_id,t_trabajadorpartesIE.instalacionemp_id,t_trabajadorpartesIE.instalacioncent_id,t_trabajadorpartesIE.instalaciongrup_id, " +

                             "isnull(ci01.codigo,0) codinci01, isnull(ci01.nombre,'') desincidencia01, " +
                             "isnull(ci02.codigo,0) codinci02, isnull(ci02.nombre,'') desincidencia02, " +
                             "isnull(ci03.codigo,0) codinci03, isnull(ci03.nombre,'') desincidencia03, " +
                             "isnull(ci04.codigo,0) codinci04, isnull(ci04.nombre,'') desincidencia04, " +
                             "isnull(ci05.codigo,0) codinci05, isnull(ci05.nombre,'') desincidencia05, " +
                             "isnull(ci06.codigo,0) codinci06, isnull(ci06.nombre,'') desincidencia06, " +
                             "isnull(ci07.codigo,0) codinci07, isnull(ci07.nombre,'') desincidencia07, " +
                             "isnull(ci08.codigo,0) codinci08, isnull(ci08.nombre,'') desincidencia08, " +
                             "isnull(ci09.codigo,0) codinci09, isnull(ci09.nombre,'') desincidencia09, " +
                             "isnull(ci10.codigo,0) codinci10, isnull(ci10.nombre,'') desincidencia10, " +

                             "isnull(t_partestrabajosarealizar.descripcion,'') destrabajorealizado, " +
                             "TrabResp.codigo RespCodigo, isnull(TrabResp.apellido1, '') + ' ' + isnull(TrabResp.apellido2, '') + ', ' + isnull(TrabResp.nombre, '') RespNombre, " +
                             "c_empresas.empresa, " +
                             "c_trabajadores.codigo CODTRAB, isnull(c_trabajadores.apellido1,'') +' '+ isnull(c_trabajadores.apellido2,'') +', '+ isnull(c_trabajadores.nombre,'') trabaja, " +
                             "t_partesclientesobras.codigo codobra, t_partesclientesobras.nombre nomobra, " +
                             "t_partesclientes.codigo codclie, t_partesclientes.nombre nombclie " +

                       "from t_trabajadorpartesIE " +
                       "inner join c_trabajadores on c_trabajadores.id = t_trabajadorpartesIE.trab_id " +
                       "left join c_trabajadores TrabResp on TrabResp.id = t_trabajadorpartesIE.resp_id " +
                       "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +

                       "left join c_incidencias ci01 on ci01.id = t_trabajadorpartesIE.in01_id " +
                       "left join c_incidencias ci02 on ci02.id = t_trabajadorpartesIE.in02_id " +
                       "left join c_incidencias ci03 on ci03.id = t_trabajadorpartesIE.in03_id " +
                       "left join c_incidencias ci04 on ci04.id = t_trabajadorpartesIE.in04_id " +
                       "left join c_incidencias ci05 on ci05.id = t_trabajadorpartesIE.in05_id " +
                       "left join c_incidencias ci06 on ci06.id = t_trabajadorpartesIE.in06_id " +
                       "left join c_incidencias ci07 on ci07.id = t_trabajadorpartesIE.in07_id " +
                       "left join c_incidencias ci08 on ci08.id = t_trabajadorpartesIE.in08_id " +
                       "left join c_incidencias ci09 on ci09.id = t_trabajadorpartesIE.in09_id " +
                       "left join c_incidencias ci10 on ci10.id = t_trabajadorpartesIE.in10_id " +

                       "left join t_partestrabajosarealizar on t_partestrabajosarealizar.id = t_trabajadorpartesIE.trabajorealizado_id " +
                       "left join t_partesclientesobras on t_partesclientesobras.id = t_trabajadorpartesIE.clienteobra_id " +
                       "left join t_partesclientes on t_partesclientes.id = t_partesclientesobras.cliente_id " +
                       "where t_trabajadorpartesIE.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                       litwhere + " " +
                       "and t_trabajadorpartesIE.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                       "and t_trabajadorpartesIE.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                       "and t_trabajadorpartesIE.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                       "order by trabaja";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresPartesIE ElTope = new TrabajadoresPartesIE();
                        ElTope.Id = Convert.ToInt32(reader["Id"]);
                        ElTope.IdTrabajador = Convert.ToInt32(reader["IDTRAB"]);
                        ElTope.ClienteObra_id = Convert.ToInt32(reader["clienteobra_id"]);
                        ElTope.Trabajorealizado_id = Convert.ToInt32(reader["trabajorealizado_id"]);
                        ElTope.In01_id = Convert.ToInt32(reader["in01_id"]);
                        ElTope.In02_id = Convert.ToInt32(reader["in02_id"]);
                        ElTope.In03_id = Convert.ToInt32(reader["in03_id"]);
                        ElTope.In04_id = Convert.ToInt32(reader["in04_id"]);
                        ElTope.In05_id = Convert.ToInt32(reader["in05_id"]);
                        ElTope.In06_id = Convert.ToInt32(reader["in06_id"]);
                        ElTope.In07_id = Convert.ToInt32(reader["in07_id"]);
                        ElTope.In08_id = Convert.ToInt32(reader["in08_id"]);
                        ElTope.In09_id = Convert.ToInt32(reader["in09_id"]);
                        ElTope.In10_id = Convert.ToInt32(reader["in10_id"]);
                        ElTope.Val01 = Convert.ToDecimal(reader["va01"]);
                        ElTope.Val02 = Convert.ToDecimal(reader["va02"]);
                        ElTope.Val03 = Convert.ToDecimal(reader["va03"]);
                        ElTope.Val04 = Convert.ToDecimal(reader["va04"]);
                        ElTope.Val05 = Convert.ToDecimal(reader["va05"]);
                        ElTope.Val06 = Convert.ToDecimal(reader["va06"]);
                        ElTope.Val07 = Convert.ToDecimal(reader["va07"]);
                        ElTope.Val08 = Convert.ToDecimal(reader["va08"]);
                        ElTope.Val09 = Convert.ToDecimal(reader["va09"]);
                        ElTope.Val10 = Convert.ToDecimal(reader["va10"]);

                        _s = Convert.ToString(reader["Fecha"]);
                        if (string.IsNullOrEmpty(_s)) { ElTope.FechaStr = ""; } else { ElTope.Fecha = Convert.ToDateTime(_s); ElTope.FechaStr = Convert.ToDateTime(_s).ToShortDateString(); }
                        ElTope.Validado = Convert.ToString(reader["parv"]);
                        ElTope.Observaciones = Convert.ToString(reader["obse"]);
                        if (string.IsNullOrEmpty(ElTope.Observaciones) == false)
                        {
                            ElTope.Observaciones = ElTope.Observaciones.Replace("\0", "");
                            ElTope.Observaciones = ElTope.Observaciones.Replace("\r", "");
                            ElTope.Observaciones = ElTope.Observaciones.Replace("\"", "");
                            ElTope.Observaciones = ElTope.Observaciones.Replace("\'", "");
                            ElTope.Observaciones = ElTope.Observaciones.Replace("~", "");
                            ElTope.Observaciones = ElTope.Observaciones.Replace("\n", "");
                            ElTope.Observaciones = ElTope.Observaciones.Replace("\t", " ");
                            ElTope.Observaciones = ElTope.Observaciones.Replace("<", " ");
                            ElTope.Observaciones = ElTope.Observaciones.Replace(">", " ");
                            ElTope.Observaciones = ElTope.Observaciones.Replace('"', ' ').Trim();
                        }
                        ElTope.Resp_id = Convert.ToInt32(reader["resp_id"]);
                        _s = Convert.ToString(reader["FechaResp"]);
                        if (string.IsNullOrEmpty(_s)) { ElTope.FechaResponStr = ""; } else { ElTope.FechaRespon = Convert.ToDateTime(_s); ElTope.FechaResponStr = Convert.ToDateTime(_s).ToShortDateString(); }

                        ElTope.CodTrabajador = Convert.ToString(reader["CODTRAB"]);
                        ElTope.NombreTrabajador = Convert.ToString(reader["trabaja"]);
                        ElTope.CodyNombreTrabajador = ElTope.CodTrabajador + "-" + ElTope.NombreTrabajador;
                        ElTope.CodEmpresa = Convert.ToString(reader["empresa"]);
                        ElTope.CodigoResp = Convert.ToString(reader["RespCodigo"]);
                        ElTope.NombreResp = Convert.ToString(reader["RespNombre"]);
                        ElTope.CodigoObra = Convert.ToString(reader["codobra"]);
                        ElTope.NombreObra = Convert.ToString(reader["nomobra"]);
                        ElTope.CodigoClte = Convert.ToString(reader["codclie"]);
                        ElTope.NombreClte = Convert.ToString(reader["nombclie"]);
                        ElTope.NombreClteYNombreObra = ElTope.NombreClte + "-" + ElTope.NombreObra;
                        ElTope.CodigoInci01 = Convert.ToString(reader["codinci01"]);
                        ElTope.NombreInci01 = Convert.ToString(reader["desincidencia01"]);
                        ElTope.CodigoInci02 = Convert.ToString(reader["codinci02"]);
                        ElTope.NombreInci02 = Convert.ToString(reader["desincidencia02"]);
                        ElTope.CodigoInci03 = Convert.ToString(reader["codinci03"]);
                        ElTope.NombreInci03 = Convert.ToString(reader["desincidencia03"]);
                        ElTope.CodigoInci04 = Convert.ToString(reader["codinci04"]);
                        ElTope.NombreInci04 = Convert.ToString(reader["desincidencia04"]);
                        ElTope.CodigoInci05 = Convert.ToString(reader["codinci05"]);
                        ElTope.NombreInci05 = Convert.ToString(reader["desincidencia05"]);
                        ElTope.CodigoInci06 = Convert.ToString(reader["codinci06"]);
                        ElTope.NombreInci06 = Convert.ToString(reader["desincidencia06"]);
                        ElTope.CodigoInci07 = Convert.ToString(reader["codinci07"]);
                        ElTope.NombreInci07 = Convert.ToString(reader["desincidencia07"]);
                        ElTope.CodigoInci08 = Convert.ToString(reader["codinci08"]);
                        ElTope.NombreInci08 = Convert.ToString(reader["desincidencia08"]);
                        ElTope.CodigoInci09 = Convert.ToString(reader["codinci09"]);
                        ElTope.NombreInci09 = Convert.ToString(reader["desincidencia09"]);
                        ElTope.CodigoInci10 = Convert.ToString(reader["codinci10"]);
                        ElTope.NombreInci10 = Convert.ToString(reader["desincidencia10"]);
                        ElTope.NombreTrabajo = Convert.ToString(reader["destrabajorealizado"]);

                        ElTope.Tooltip = ""; ElTope.TooltipValor = "";
                        if (String.IsNullOrEmpty(ElTope.NombreInci01) == false && ElTope.Val01 != 0) { ElTope.Tooltip += ElTope.NombreInci01 + " | "; ElTope.TooltipValor = ElTope.Val01.ToString("N02"); }
                        if (String.IsNullOrEmpty(ElTope.NombreInci02) == false && ElTope.Val02 != 0) { ElTope.Tooltip += ElTope.NombreInci02 + " | "; ElTope.TooltipValor = ElTope.Val02.ToString("N02"); }
                        if (String.IsNullOrEmpty(ElTope.NombreInci03) == false && ElTope.Val03 != 0) { ElTope.Tooltip += ElTope.NombreInci03 + " | "; ElTope.TooltipValor = ElTope.Val03.ToString("N02"); }
                        if (String.IsNullOrEmpty(ElTope.NombreInci04) == false && ElTope.Val04 != 0) { ElTope.Tooltip += ElTope.NombreInci04 + " | "; ElTope.TooltipValor = ElTope.Val04.ToString("N02"); }
                        if (String.IsNullOrEmpty(ElTope.NombreInci05) == false && ElTope.Val05 != 0) { ElTope.Tooltip += ElTope.NombreInci05 + " | "; ElTope.TooltipValor = ElTope.Val05.ToString("N02"); }
                        if (String.IsNullOrEmpty(ElTope.NombreInci06) == false && ElTope.Val06 != 0) { ElTope.Tooltip += ElTope.NombreInci06 + " | "; ElTope.TooltipValor = ElTope.Val06.ToString("N02"); }
                        if (String.IsNullOrEmpty(ElTope.NombreInci07) == false && ElTope.Val07 != 0) { ElTope.Tooltip += ElTope.NombreInci07 + " | "; ElTope.TooltipValor = ElTope.Val07.ToString("N02"); }
                        if (String.IsNullOrEmpty(ElTope.NombreInci08) == false && ElTope.Val08 != 0) { ElTope.Tooltip += ElTope.NombreInci08 + " | "; ElTope.TooltipValor = ElTope.Val08.ToString("N02"); }
                        if (String.IsNullOrEmpty(ElTope.NombreInci09) == false && ElTope.Val09 != 0) { ElTope.Tooltip += ElTope.NombreInci09 + " | "; ElTope.TooltipValor = ElTope.Val09.ToString("N02"); }
                        if (String.IsNullOrEmpty(ElTope.NombreInci10) == false && ElTope.Val10 != 0) { ElTope.Tooltip += ElTope.NombreInci10 + " | "; ElTope.TooltipValor = ElTope.Val10.ToString("N02"); }

                        LosTopes.Add(ElTope);
                    }
                    reader.Close();
                } 
                connection.Close();
            }
            return LosTopes;
        }

        public void CambioEstatusPartesIE(ManagerNomina _mn, int Id)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string _validado = ""; string Comando = "";
            TrabajadoresPartesIE _este = this.ListaTrabajadoresPartesIE(_mn, Id, "")[0];
            if (_este.Validado == "S") { _validado = "N"; } else { _validado = "S"; }
            if (_este.Validado == "S")
            {
                _validado = "N";
                Comando = "update t_trabajadorpartesIE set parv = '" + _validado + "', FechaResp = '" + DateTime.Now.ToShortDateString() + "' " +
                          "where Id = '" + Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
            }
            else
            {
                _validado = "S";
                Comando = "update t_trabajadorpartesIE set parv = '" + _validado + "', FechaResp = '" + DateTime.Now.ToShortDateString() + "' " +
                          "where Id = '" + Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
            }

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public void CrearTrabajadoresPartesIEDesdeMovil(ManagerNomina _mn, string Fecha, int Resp_id, int Trab_Id, 
                                                        int In01, string Val01, int In02, string Val02, int In03, string Val03, int In04, string Val04, int In05, string Val05,
                                                        int In06, string Val06, int In07, string Val07, int In08, string Val08, int In09, string Val09, int In10, string Val10)
        {
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            int ClienteObra_id = -1; string FechaResp = "null"; int Trabajo_id = -1; string Observaciones = ""; string Validado = "N";
            if (string.IsNullOrEmpty(Fecha)) { Fecha = "null"; }

            if (In01 > 0 || In02 > 0 || In03 > 0 || In04 > 0 || In05 > 0 || In06 > 0 || In07 > 0 || In08 > 0 || In09 > 0 || In10 > 0)
            {
                Comando = "delete from t_trabajadorpartesIE " +
                          "where instalacion_id = " + _mn.login_datos.instalacion_datos.IdInstalacion + " and trab_id = " + Trab_Id + " and fecha = '" + Fecha + "' ";
                Comando = Comando.Replace("'null'", "null");

                SqlConnection Conexion = new SqlConnection(Conecta);
                Conexion.Open();
                SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
                EstaInst.ExecuteNonQuery();
                Conexion.Close();
            }

            this.CrearTrabajadoresPartesIE(_mn, Trab_Id, Fecha, ClienteObra_id, Trabajo_id,
                                           In01, Val01,
                                           Observaciones, Resp_id, FechaResp, Validado,
                                           In02, Val02, In03, Val03, In04, Val04, In05, Val05,
                                           In06, Val06, In07, Val07, In08, Val08, In09, Val09, In10, Val10);

        }

        public TrabajadoresPartesIE()
        {

        }
    }

}

