using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.IO;

namespace NominaWeb
{
    public class MaestrosEnMemoria
    {
        private string Comando = "";
        SqlCommand cmd = new SqlCommand();
        private string _litset = "";

        // Funciones ///////////////////////////////////////////////////
        // Recibe ConexionNomina. En Betico se actualiza datos de trabajadores 
        // que estan en 2 BD distintas de Nomina
        public void ActualizarMaestrosDeNomina(ManagerNomina _mn,
                                               string calle, string provincia, string localidad,
                                               string calendario, string pais,
                                               string empresas, string trabajadores,
                                               string fotos, string responsables,
                                               string cursosnomina,
                                               string ConexionNomina)
        {
            SqlConnection conNom = new SqlConnection(ConexionNomina);
            SqlConnection conSlg = new SqlConnection(_mn.login_datos.instalacion_datos.Conexion);
            SqlCommand EstaInstE = new SqlCommand();

            if (calle == "S")
            {
                // Calles //////////////////////////////////////////////////////////
                Comando = "delete from c_calles " +
                          "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
                conSlg.Open();
                EstaInstE = new SqlCommand(Comando, conSlg);
                EstaInstE.ExecuteNonQuery();

                cmd = new SqlCommand("select * from calles", conNom);
                SqlDataReader dr;
                conNom.Open();
                dr = cmd.ExecuteReader(System.Data.CommandBehavior.SingleResult);
                while (dr.Read())
                {
                    string _cod = Convert.ToString(dr["CODCALLE"]);
                    string _nom = Convert.ToString(dr["DESCCALLE"]);

                    Comando = "insert into c_calles " +
                              "(codcalle, desccalle," +
                              "instalacion_id, instalacionemp_id, instalacioncent_id, instalaciongrup_id) " +
                              "VALUES ('" +
                              _cod + "','" +
                              _nom.Trim() + "'," +
                              _mn.login_datos.instalacion_datos.IdInstalacion + "," +
                              _mn.login_datos.instalacion_datos.EmpresaEstad + "," +
                              _mn.login_datos.instalacion_datos.CentroEstad + "," +
                              _mn.login_datos.instalacion_datos.GrupoEstad + ") ";
                    EstaInstE = new SqlCommand(Comando, conSlg);
                    EstaInstE.ExecuteNonQuery();
                }
                dr.Close();
                conNom.Close();
                conSlg.Close();
            }

            if (provincia == "S")
            {
                // Provincias //////////////////////////////////////////////////////////
                Comando = "delete from c_provincia " +
                      "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
                conSlg.Open();
                EstaInstE = new SqlCommand(Comando, conSlg);
                EstaInstE.ExecuteNonQuery();

                cmd = new SqlCommand("select * from provincias", conNom);
                SqlDataReader dr1;
                conNom.Open();
                dr1 = cmd.ExecuteReader(System.Data.CommandBehavior.SingleResult);
                while (dr1.Read())
                {
                    string _cod = Convert.ToString(dr1["CODPROVINCIA"]);
                    string _nom = Convert.ToString(dr1["DESCPROVINCIA"]);

                    Comando = "insert into c_provincia " +
                              "(codigo, nombre," +
                              "instalacion_id, instalacionemp_id, instalacioncent_id, instalaciongrup_id) " +
                              "VALUES ('" +
                              _cod + "','" +
                              _nom.Trim() + "'," +
                              _mn.login_datos.instalacion_datos.IdInstalacion + "," +
                              _mn.login_datos.instalacion_datos.EmpresaEstad + "," +
                              _mn.login_datos.instalacion_datos.CentroEstad + "," +
                              _mn.login_datos.instalacion_datos.GrupoEstad + ") ";
                    EstaInstE = new SqlCommand(Comando, conSlg);
                    EstaInstE.ExecuteNonQuery();
                }
                dr1.Close();
                conNom.Close();
                conSlg.Close();
            }

            if (pais == "S")
            {
                // Paises //////////////////////////////////////////////////////////
                Comando = "delete from c_pais " +
                      "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
                conSlg.Open();
                EstaInstE = new SqlCommand(Comando, conSlg);
                EstaInstE.ExecuteNonQuery();

                cmd = new SqlCommand("select * from paises", conNom);
                SqlDataReader dr2;
                conNom.Open();
                dr2 = cmd.ExecuteReader(System.Data.CommandBehavior.SingleResult);
                while (dr2.Read())
                {
                    string _cod = Convert.ToString(dr2["CODPAIS"]);
                    string _nom = Convert.ToString(dr2["DESCPAIS"]);

                    Comando = "insert into c_pais " +
                              "(codigo, nombre," +
                              "instalacion_id, instalacionemp_id, instalacioncent_id, instalaciongrup_id) " +
                              "VALUES ('" +
                              _cod + "','" +
                              _nom.Trim() + "'," +
                              _mn.login_datos.instalacion_datos.IdInstalacion + "," +
                              _mn.login_datos.instalacion_datos.EmpresaEstad + "," +
                              _mn.login_datos.instalacion_datos.CentroEstad + "," +
                              _mn.login_datos.instalacion_datos.GrupoEstad + ") ";
                    EstaInstE = new SqlCommand(Comando, conSlg);
                    EstaInstE.ExecuteNonQuery();
                }
                dr2.Close();
                conNom.Close();
                conSlg.Close();
            }

            if (localidad == "S")
            {
                // Poblaciones //////////////////////////////////////////////////////////
                _mn.login_datos.maestroprovincias = null;
                List<Provincias> _lasprov = new Provincias().ListaProvincias(_mn);
                Comando = "delete from c_localidades " +
                          "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
                conSlg.Open();
                EstaInstE = new SqlCommand(Comando, conSlg);
                EstaInstE.ExecuteNonQuery();

                cmd = new SqlCommand("select * from localidades", conNom);
                SqlDataReader dr3;
                conNom.Open();
                dr3 = cmd.ExecuteReader(System.Data.CommandBehavior.SingleResult);
                while (dr3.Read())
                {
                    string _pro = Convert.ToString(dr3["CODPROVINCIA"]);
                    if (_pro == "48")
                    {

                    }
                    string _loc = Convert.ToString(dr3["CODLOCALIDAD"]);
                    string _nom = Convert.ToString(dr3["DESCLOCALIDAD"]);

                    Provincias _estap = _lasprov.Find(x => x.Codigo == Convert.ToInt32(_pro));
                    if (_estap != null)
                    {
                        Comando = "insert into c_localidades " +
                                  "(provincia_id, codigo, nombre," +
                                  "instalacion_id, instalacionemp_id, instalacioncent_id, instalaciongrup_id) " +
                                  "VALUES ('" +
                                  _estap.Identificador + "','" +
                                  _loc + "','" +
                                  _nom.Replace("'", "").Trim() + "'," +
                                  _mn.login_datos.instalacion_datos.IdInstalacion + "," +
                                  _mn.login_datos.instalacion_datos.EmpresaEstad + "," +
                                  _mn.login_datos.instalacion_datos.CentroEstad + "," +
                                  _mn.login_datos.instalacion_datos.GrupoEstad + ") ";
                        EstaInstE = new SqlCommand(Comando, conSlg);
                        EstaInstE.ExecuteNonQuery();
                    }
                }
                dr3.Close();
                conNom.Close();
                conSlg.Close();
            }

            if (responsables == "S")
            {
                // Empresas //////////////////////////////////////////////////////////
                this.ActualizarResponsablesErreka(_mn);
            }

            if (calendario == "S")
            {
                string _calendariosdenomina = "N";
                try
                {
                    _calendariosdenomina = Convert.ToString(new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'CALENDARIOS_DE_NOMINA' ")[0].Valor);
                }
                catch { _calendariosdenomina = "N"; }
                if (_calendariosdenomina == "S")
                {
                    this.ActualizarCalendariosMaestros(_mn, ConexionNomina);
                    this.ActualizarCalendariosMeses(_mn, ConexionNomina);
                    this.ActualizarCalendariosEnp_Trabajadores(_mn, ConexionNomina);
                }
            }

            // Actualizar Empresas. Betico no, que no se puede (en vez de tener distintas empresas,
            // tiene en la 001001 varios centros de coste)
            if (empresas == "S" && _mn.login_datos.instalacion_datos.IdInstalacion != 132)
            {
                // Empresas //////////////////////////////////////////////////////////
                this.ActualizarEmpresas(_mn, ConexionNomina);
            }

            if (trabajadores == "S")
            {
                // Trabajadores //////////////////////////////////////////////////////////
                this.ActualizarTrabajadores(_mn, null, ConexionNomina);
            }

            if (fotos == "S")
            {
                string _carpetafotos = "";
                try
                {
                    _carpetafotos = Convert.ToString(new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'CARPETA_FOTOS' ")[0].Valor);
                    _carpetafotos = _carpetafotos.Replace("-", @"\");
                }
                catch { _carpetafotos = "N"; }

                // Si en Parametros esta indicado lo de copiar / pegar fotos
                if (string.IsNullOrEmpty(_carpetafotos) == false)
                {
                    string[] ArgsDias = _carpetafotos.Split(new Char[] { '|' });
                    string _origen = ArgsDias[0];
                    string _destin = ArgsDias[1];

                    // Borrar todas las imagenes de Destino
                    var allfiles0 = Directory.GetFiles(@_destin, "*.*", SearchOption.AllDirectories).Where(s => s.ToUpper().EndsWith(".PNG") || s.ToUpper().EndsWith(".JPG"));
                    foreach (var file in allfiles0)
                    {
                        FileInfo _aborrar = new FileInfo(file);
                        if (_aborrar.Exists && _aborrar.Name.Trim().ToUpper() != "NO_IMAGE.PNG")
                        {
                            _aborrar.Delete();
                        }
                    }

                    // Copiar de Origen a Destino
                    var allfilesEnOrigen = Directory.GetFiles(@_origen, "*.*", SearchOption.AllDirectories).Where(s => s.ToUpper().EndsWith(".PNG") || s.ToUpper().EndsWith(".JPG"));
                    foreach (var fileenOrigen in allfilesEnOrigen)
                    {
                        FileInfo _copiareste = new FileInfo(fileenOrigen);
                        if (_copiareste.Name.Length != 13)
                        {
                            continue;
                        }

                        FileInfo _siexiste = new FileInfo(_destin.ToUpper() + @"\" + _copiareste.Name.ToUpper());
                        if (_siexiste.Exists)
                        {
                            _siexiste.Delete();
                        }
                        File.Copy(_copiareste.FullName, _destin + @"\" + _copiareste.Name.ToUpper());

                    }
                }
            }

            //if (cursosnomina == "S")
            //{
            //    this.ActualizarCursosIrizarEM(_mn, ConexionNomina);
            //}
        }


        private class EmailsTrabajadores
        {
            public string CodEmpresa { get; set; }
            public string CodTrabajador { get; set; }
            public string Email { get; set; }
        }

        private class ErrekaResponsablesPortalAntiguo
        {
            public string RespEmpresa { get; set; }
            public string RespCodTrabajador { get; set; }
            public string SubEmpresa { get; set; }
            public string SubCodTrabajador { get; set; }
            public int IdRespEnPortalNuevo { get; set; }
            public int IdSubEnPortalNuevo { get; set; }
        }

        private class CursosIEM
        {
            public string CodEmpresa { get; set; }
            public string CodTrabajador { get; set; }
            public string CodCurso { get; set; }
            public string DescripcionOriginal { get; set; }
            public string DescripcionAGuardar { get; set; }
            public DateTime FecDesde { get; set; }
            public DateTime FecHasta { get; set; }
            public string ExterInter { get; set; }
            public string Proveedor { get; set; }
        }

        // Recibe ConexionNomina. En Betico se accede a 2 BD distintas, y aquí
        // viene primero con la grande y luego con la de delegaciones
        public void ActualizarTrabajadores(ManagerNomina _mn, TrabajadoresAdmin SoloEste, string ConexNomi)
        {
            string _s = ""; string _todoslostrabosolouno = ""; int _leng = 0; int _nuevo = 0;
            TrabajadoresAdmin _estesolo = new TrabajadoresAdmin();

            if (string.IsNullOrEmpty(ConexNomi) ||
                _mn.login_datos.instalacion_datos.TieneNO == "N")
            {
                return;
            }

            SqlConnection conNom = new SqlConnection(ConexNomi);
            SqlConnection conSlg = new SqlConnection(_mn.login_datos.instalacion_datos.Conexion);
            List<TrabajadoresAdmin> _lostrabSlg = new TrabajadoresAdmin().Get_ListaTrabajadores(_mn, " and 1 = 1");
            List<TrabajadoresCP> _lostrabP_traba = new List<TrabajadoresCP>();
            List<EmpresasAdmin> _lasempradm = new EmpresasAdmin().Get_ListaEmpresasAdmin(_mn, "");
            _mn.login_datos.maestrocalles = null;
            List<Calles> _lascalles = new Calles().ListaMaestroCalles(_mn);
            _mn.login_datos.maestroprovincias = null;
            List<Provincias> _lasprovi = new Provincias().ListaProvincias(_mn);
            _mn.login_datos.maestropaises = null;
            List<Paises> _lospais = new Paises().ListaMaestroPais(_mn, "");
            _mn.login_datos.maestrolocalidades = null;
            List<Localidades> _lasloca = new Localidades().ListaPoblacionesPorProvincia(_mn, -1);

            // Guarda en una Lista los mails de Nomina 
            List<EmailsTrabajadores> _losmails = new List<EmailsTrabajadores>();
            // No hacerlo para Amenabar Timereport. El email viene de TimeReport
            if (_mn.login_datos.instalacion_datos.IdInstalacion != 134)
            {
                cmd = new SqlCommand("select CODEMPRESA,CODTRABAJADOR," +
                                 "isnull(EMAIL,'') EMAIL from emailtrabajadores", conNom);
                SqlDataReader drf;
                conNom.Open();
                drf = cmd.ExecuteReader(System.Data.CommandBehavior.SingleResult);
                while (drf.Read())
                {
                    EmailsTrabajadores _este = new EmailsTrabajadores();
                    _este.CodEmpresa = Convert.ToString(drf["CODEMPRESA"]);
                    _este.CodTrabajador = Convert.ToString(drf["CODTRABAJADOR"]);
                    _este.Email = Convert.ToString(drf["EMAIL"]);

                    if (string.IsNullOrEmpty(_este.Email) == false)
                    {
                        if (_losmails.Find(x => x.CodEmpresa == _este.CodEmpresa &&
                                                x.CodEmpresa == _este.CodTrabajador) == null)
                        {
                            _losmails.Add(_este);
                        }
                    }
                }
                conNom.Close();
            }

            // Recorrer Trabajadores
            SqlDataReader drf1;
            conNom.Open();
            conSlg.Open();
            int contador = 0;

            //if (SoloEste != null)
            //{
            //    _todoslostrabosolouno = " WHERE CODEMPRESA = '" + SoloEste.CodEmpresa + "' and CODTRABAJADOR = '" + SoloEste.Codigo + "' AND FECBAJA is NULL ";
            //}
            //else
            //{
            //    _todoslostrabosolouno = " WHERE FECBAJA is NULL ";
            //}
            cmd = new SqlCommand("select CODEMPRESA,CODTRABAJADOR," +
                                 "isnull(CLAVEDOMI,'') CLAVEDOMI," +
                                 "isnull(PROVINCIA,'') PROVINCIA," +
                                 "isnull(PAIS,' ') PAIS," +
                                 "isnull(LOCALIDAD,'') LOCALIDAD, " +
                                 "isnull(APELLIDO1,'') APELLIDO1," +
                                 "isnull(APELLIDO2,'') APELLIDO2," +
                                 "isnull(NOMBRE,'') NOMBRE,IDENTIFICACION, " +
                                 "isnull(DNI,'') DNI, " +
                                 "isnull(DOMICILIO,'') DOMICILIO, " +
                                 "isnull(NUMERO,'') NUMERO, " +
                                 "isnull(LETRA,'') LETRA, " +
                                 "isnull(PISO,'') PISO, " +
                                 "isnull(MANO,'') MANO, " +
                                 "isnull(CPOSTAL,'') CPOSTAL, " +
                                 "isnull(TELF1,'') TELF1, " +
                                 "isnull(TELF2,'') TELF2, " +
                                 "isnull(EMAIL,'') EMAIL, " +
                                 "isnull(CCPROV,'') CCPROV, " +
                                 "isnull(CCCUENTA,'') CCCUENTA, " +
                                 "isnull(CCDIGI,'') CCDIGI, " +
                                 "isnull(ESTCIVIL,'') ESTCIVIL, " +
                                 "isnull(HIJOSHAC,0) HIJOSHAC, " +
                                 "isnull(TPRETENCION,0) TPRETENCION, " +
                                 "isnull(SEXO,'') SEXO, " +
                                 "FECNACI, " +
                                 "isnull(FOTO,'no_image.png') FOTO " +
                                 "from trabajadores " + _todoslostrabosolouno, conNom);
            if (_mn.login_datos.instalacion_datos.IdInstalacion == 134)
            {
                // Amenabar 134
                string _origenBD = "";
                string Comando = "select Valor from Parametros where clave = 'viewsDB'";
                using (SqlConnection connection = new SqlConnection(_mn.login_datos.instalacion_datos.ConexionOtra))
                {
                    connection.Open();
                    SqlCommand select = new SqlCommand(Comando, connection);
                    SqlDataReader reader = select.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            _origenBD = reader["valor"].ToString();
                        }

                        reader.Close();
                    }
                    connection.Close();
                }

                cmd = new SqlCommand("select isnull(REPLICATE('0',6-LEN(RTRIM(CODEMPRESA))) + RTRIM(CODEMPRESA),'') CODEMPRESA, " +
                                     "isnull(CODEMPLEADO,'') CODTRABAJADOR," +
                                     "'' CLAVEDOMI," +
                                     "'' PROVINCIA," +
                                     "'' PAIS," +
                                     "'' LOCALIDAD, " +
                                     "'' APELLIDO1," +
                                     "'' APELLIDO2," +
                                     "isnull(EMPLEADO,'') NOMBRE," +
                                     "'1' IDENTIFICACION, " +
                                     "isnull(DNI,'') DNI, " +
                                     "'' DOMICILIO, " +
                                     "'' NUMERO, " +
                                     "'' LETRA, " +
                                     "'' PISO, " +
                                     "'' MANO, " +
                                     "'' CPOSTAL, " +
                                     "'' TELF1, " +
                                     "'' TELF2, " +
                                     "isnull(EMAIL,'') EMAIL, " +
                                     "'' CCPROV, " +
                                     "'' CCCUENTA, " +
                                     "'' CCDIGI, " +
                                     "'' ESTCIVIL, " +
                                     "0 HIJOSHAC, " +
                                     "0 TPRETENCION, " +
                                     "'' SEXO, " +
                                     "null FECNACI, " +
                                     "isnull(FOTO,'') FOTO " +
                                     "from " + _origenBD + ".dbo._TIMEREPORT$vw_Empleados " + _todoslostrabosolouno, conNom);
            }
            drf1 = cmd.ExecuteReader(System.Data.CommandBehavior.SingleResult);
            while (drf1.Read())
            {
                string _NomiCodem = Convert.ToString(drf1["CODEMPRESA"]);
                string _NomiCodtr = Convert.ToString(drf1["CODTRABAJADOR"]);
                string _NomiCalle = Convert.ToString(drf1["CLAVEDOMI"]);
                string _NomiCProv = Convert.ToString(drf1["PROVINCIA"]);
                string _NomiCpais = Convert.ToString(drf1["PAIS"]);
                string _NomiCloca = Convert.ToString(drf1["LOCALIDAD"]);
                string _NomiDni = Convert.ToString(drf1["DNI"]);
                _litset = "";

                if (_mn.login_datos.instalacion_datos.IdInstalacion == 134)
                {
                    _leng = _NomiCodtr.Length;
                    _nuevo = Convert.ToInt32(_NomiCodtr.Substring(_NomiCodtr.IndexOf("-") + 1, _leng - _NomiCodtr.IndexOf("-") - 1));
                    _NomiCodtr = _nuevo.ToString("00000");
                    //_NomiCodtr = _NomiCodtr.Substring(_NomiCodtr.IndexOf("-") + 1, _leng - _NomiCodtr.IndexOf("-") - 1).ToString("00000");
                }

                if (_NomiCodtr == "8008")
                {
                }

                TrabajadoresAdmin _este = new TrabajadoresAdmin();

                if (_mn.login_datos.instalacion_datos.IdInstalacion != 133)
                {
                    // Distinto de Irizar
                    _este = _lostrabSlg.Find(x => x.BuscarEnNominaComo == _NomiCodem && x.Codigo == _NomiCodtr);
                }
                else
                {
                    // Irizar por DNI
                    _este = _lostrabSlg.Find(x => x.Dni.ToUpper().Trim() == _NomiDni.ToUpper().Trim());
                    EmpresasAdmin _estaea = _lasempradm.Find(x => x.Codigo == _NomiCodem);
                    if (_este != null && _estaea != null)
                    {
                        _litset = _litset + " codigo = '" + _NomiCodtr + "' ,";
                        _litset = _litset + " empresa_id = '" + _estaea.Id + "' ,";
                    }

                }
                if (_este != null)
                {
                    if (_mn.login_datos.instalacion_datos.IdInstalacion != 133)
                    {

                    }

                    _litset = _litset + " apellido1 = '" + Convert.ToString(drf1["APELLIDO1"]).Trim() + "' ,";
                    _litset = _litset + " apellido2 = '" + Convert.ToString(drf1["APELLIDO2"]).Trim() + "' ,";
                    _litset = _litset + " nombre = '" + Convert.ToString(drf1["NOMBRE"]).Trim() + "' ,";

                    _litset = _litset + " identificacion_id = '" + Convert.ToString(drf1["IDENTIFICACION"]) + "' ,";
                    _litset = _litset + " dni = '" + Convert.ToString(drf1["DNI"]).Trim() + "' ,";
                    _litset = _litset + " domicilio = '" + Convert.ToString(drf1["DOMICILIO"]).Trim().Replace("'", "") + "' ,";
                    _litset = _litset + " cpostal = '" + Convert.ToString(drf1["CPOSTAL"]).Replace("'", "") + "' ,";
                    _litset = _litset + " numero = '" + Convert.ToString(drf1["NUMERO"]).Trim().Replace("'", "") + "' ,";
                    _litset = _litset + " piso = '" + Convert.ToString(drf1["PISO"]).Trim().Replace("'", "") + "' ,";
                    _litset = _litset + " letra = '" + Convert.ToString(drf1["LETRA"]).Trim().Replace("'", "") + "' ,";
                    _litset = _litset + " mano = '" + Convert.ToString(drf1["MANO"]).Trim().Replace("'", "") + "' ,";
                    _litset = _litset + " telf1 = '" + Convert.ToString(drf1["TELF1"]).Trim().Replace("'", "") + "' ,";
                    _litset = _litset + " telf2 = '" + Convert.ToString(drf1["TELF2"]).Trim().Replace("'", "") + "' ,";
                    if (_mn.login_datos.instalacion_datos.IdInstalacion == 133) // Irizar pasar la foto
                    {
                        _litset = _litset + " imagen = '" + Convert.ToString(drf1["FOTO"]) + "' ,";
                    }

                    _s = Convert.ToString(drf1["fecnaci"]);
                    if (string.IsNullOrEmpty(_s) == false)
                    {
                        _litset = _litset + " fechanaci = '" + Convert.ToDateTime(_s).ToShortDateString() + "' , ";
                    }

                    if (_losmails.Find(x => x.CodEmpresa == _NomiCodem &&
                                            x.CodTrabajador == _NomiCodtr) != null)
                    {
                        _litset = _litset + " email = '" +
                                                    _losmails.Find(x => x.CodEmpresa == _NomiCodem &&
                                                                        x.CodTrabajador == _NomiCodtr).Email.Trim() + "' ,";
                    }
                    else
                    {
                        if (_mn.login_datos.instalacion_datos.IdInstalacion == 134) // Amenabar no tiene nada en _losmails
                        {
                            _litset = _litset + " email = '" + Convert.ToString(drf1["EMAIL"]).Trim().Replace("'", "") + "' ,";
                        }
                        else
                        {
                            _litset = _litset + " email = '' ,";
                        }
                    }
                    _litset = _litset + " ccprov = '" + Convert.ToString(drf1["CCPROV"]) + "' ,";
                    _litset = _litset + " cccuenta = '" + Convert.ToString(drf1["CCCUENTA"]) + "' ,";
                    _litset = _litset + " ccdigi = '" + Convert.ToString(drf1["CCDIGI"]) + "' ,";
                    _litset = _litset + " estcivil = '" + Convert.ToString(drf1["ESTCIVIL"]) + "' ,";
                    _litset = _litset + " sexo = '" + Convert.ToString(drf1["SEXO"]).Trim() + "' ,";
                    _litset = _litset + " hijoshac = '" + Convert.ToString(drf1["HIJOSHAC"]) + "' ,";
                    _litset = _litset + " tpretencion = '" + Convert.ToString(drf1["TPRETENCION"]).Replace(",", ".") + "' ,";

                    if (string.IsNullOrEmpty(_NomiCalle) == false)
                    {
                        Calles _estec = _lascalles.Find(x => x.CodCalle == _NomiCalle);
                        if (_estec != null)
                        {
                            _litset = _litset + " clavedomi_id = '" + _estec.Identificador + "' , ";
                        }
                    }

                    if (string.IsNullOrEmpty(_NomiCProv) == false)
                    {
                        Provincias _estap = _lasprovi.Find(x => x.Codigo == Convert.ToInt32(_NomiCProv));
                        if (_estap != null)
                        {
                            _litset = _litset + " provincia_id = '" + _estap.Identificador + "' , ";
                        }
                    }

                    if (string.IsNullOrEmpty(_NomiCpais) == false)
                    {
                        Paises _estep = _lospais.Find(x => x.Codigo == Convert.ToInt32(_NomiCpais));
                        if (_estep != null)
                        {
                            _litset = _litset + " pais_id = '" + _estep.Identificador + "' , ";
                        }
                    }

                    if (string.IsNullOrEmpty(_NomiCloca) == false)
                    {
                        Localidades _estal = _lasloca.Find(x => x.Codigo == Convert.ToInt32(_NomiCloca));
                        if (_estal != null)
                        {
                            _litset = _litset + " poblacion_id = '" + _estal.Identificador + "' , ";
                        }
                    }

                    if (string.IsNullOrEmpty(_litset) == false)
                    {
                        Comando = "update c_trabajadores set " + _litset + " " +
                                  "where id = '" + _este.Id + "' " +
                                  "and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
                        Comando = Comando.Replace(",  where ", " where ").Trim();
                        Comando = Comando.Replace(", where ", " where ").Trim();
                        SqlCommand EstaInstE = new SqlCommand(Comando, conSlg);
                        EstaInstE = new SqlCommand(Comando, conSlg);
                        EstaInstE.ExecuteNonQuery();
                    }
                }
                contador++;
            }

            if (_mn.login_datos.instalacion_datos.IdInstalacion == 133) // Irizar pasar la foto
            {
                Comando = "update c_trabajadores set imagen = 'no_image.png' " +
                          "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                          "and (imagen is null or imagen = '')";
                SqlCommand EstaInstE = new SqlCommand(Comando, conSlg);
                EstaInstE = new SqlCommand(Comando, conSlg);
                EstaInstE.ExecuteNonQuery();
            }

            conNom.Close();
            conSlg.Close();
        }

        // Recibe ConexionNomina. De todas formas Betico no accede aqui. No puede
        // porque las delegaciones son todas 001001 pero cda una en un centro
        public void ActualizarEmpresas(ManagerNomina _mn, string ConexNomi)
        {
            if (string.IsNullOrEmpty(ConexNomi) ||
                _mn.login_datos.instalacion_datos.TieneNO == "N")
            {
                return;
            }

            SqlConnection conNom = new SqlConnection(ConexNomi);
            SqlConnection conSlg = new SqlConnection(_mn.login_datos.instalacion_datos.Conexion);
            List<EmpresasAdmin> _lasemprSlg = new EmpresasAdmin().Get_ListaEmpresasAdmin(_mn, null);
            _mn.login_datos.maestrocalles = null;
            List<Calles> _lascalles = new Calles().ListaMaestroCalles(_mn);
            _mn.login_datos.maestroprovincias = null;
            List<Provincias> _lasprovi = new Provincias().ListaProvincias(_mn);
            _mn.login_datos.maestropaises = null;
            List<Paises> _lospais = new Paises().ListaMaestroPais(_mn, "");
            _mn.login_datos.maestrolocalidades = null;
            List<Localidades> _lasloca = new Localidades().ListaPoblacionesPorProvincia(_mn, -1);
            int contador = 0;
            cmd = new SqlCommand("select CODEMPRESA," +
                                 "isnull(RAZONSOCIAL,'') RAZONSOCIAL," +
                                 "IDENTIFICACION," +
                                 "isnull(CIF,'') CIF, " +
                                 "isnull(CLAVEDOMI,'') CLAVEDOMI," +
                                 "isnull(DOMICILIO,'') DOMICILIO, " +
                                 "isnull(NUMERO,'') NUMERO, " +
                                 "isnull(LETRA,'') LETRA, " +
                                 "isnull(PISO,'') PISO, " +
                                 "isnull(MANO,'') MANO, " +
                                 "isnull(CPOSTAL,'') CPOSTAL, " +
                                 "isnull(POBLACION,'') POBLACION, " +
                                 "isnull(PROVINCIA,'') PROVINCIA " +
                                 "from Empresas", conNom);
            // Amenabar Timereport
            if (_mn.login_datos.instalacion_datos.IdInstalacion == 134)
            {
                string _origenBD = "";
                string Comando = "select Valor from Parametros where clave = 'viewsDB'";
                using (SqlConnection connection = new SqlConnection(_mn.login_datos.instalacion_datos.ConexionOtra))
                {
                    connection.Open();
                    SqlCommand select = new SqlCommand(Comando, connection);
                    SqlDataReader reader = select.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            _origenBD = reader["valor"].ToString();
                        }

                        reader.Close();
                    }
                    connection.Close();
                }
                cmd = new SqlCommand("select distinct isnull(REPLICATE('0',6-LEN(RTRIM(CODEMPRESA))) + RTRIM(CODEMPRESA),'') CODEMPRESA, " +
                                     "isnull(EMPRESA, '') RAZONSOCIAL, " +
                                     "'1' IDENTIFICACION," +
                                     "'' CIF, " +
                                     "'' CLAVEDOMI," +
                                     "'' DOMICILIO, " +
                                     "'' NUMERO, " +
                                     "'' LETRA, " +
                                     "'' PISO, " +
                                     "'' MANO, " +
                                     "'' CPOSTAL, " +
                                     "'' POBLACION, " +
                                     "'' PROVINCIA " +
                                     "from " + _origenBD + ".dbo._TIMEREPORT$vw_Empleados", conNom);
            }

            SqlDataReader drf;
            conNom.Open();
            conSlg.Open();
            drf = cmd.ExecuteReader(System.Data.CommandBehavior.SingleResult);
            while (drf.Read())
            {
                string _NomiCodem = Convert.ToString(drf["CODEMPRESA"]);
                string _NomiCalle = Convert.ToString(drf["CLAVEDOMI"]);
                string _NomiCProv = Convert.ToString(drf["PROVINCIA"]);
                _litset = "";

                EmpresasAdmin _este = _lasemprSlg.Find(x => x.Codigo == _NomiCodem);
                if (_este != null)
                {
                    _litset = _litset + " razonsocial = '" + Convert.ToString(drf["RAZONSOCIAL"]) + "' ,";
                    _litset = _litset + " identificacion_id = '" + Convert.ToString(drf["IDENTIFICACION"]) + "' ,";
                    _litset = _litset + " cif = '" + Convert.ToString(drf["CIF"]) + "' ,";
                    _litset = _litset + " domicilio = '" + Convert.ToString(drf["DOMICILIO"]).Replace("'", "") + "' ,";
                    _litset = _litset + " cpostal = '" + Convert.ToString(drf["CPOSTAL"]) + "' ,";
                    _litset = _litset + " numero = '" + Convert.ToString(drf["NUMERO"]) + "' ,";
                    _litset = _litset + " piso = '" + Convert.ToString(drf["PISO"]) + "' ,";
                    _litset = _litset + " letra = '" + Convert.ToString(drf["LETRA"]) + "' ,";
                    _litset = _litset + " mano = '" + Convert.ToString(drf["MANO"]) + "' ,";
                    _litset = _litset + " poblacion = '" + Convert.ToString(drf["POBLACION"]) + "' ,";

                    if (string.IsNullOrEmpty(_NomiCalle) == false)
                    {
                        Calles _estec = _lascalles.Find(x => x.CodCalle == _NomiCalle);
                        if (_estec != null)
                        {
                            _litset = _litset + " clavedomi_id = '" + _estec.Identificador + "' , ";
                        }
                    }

                    if (string.IsNullOrEmpty(_NomiCProv) == false)
                    {
                        Provincias _estap = _lasprovi.Find(x => x.Codigo == Convert.ToInt32(_NomiCProv));
                        if (_estap != null)
                        {
                            _litset = _litset + " provincia_id = '" + _estap.Identificador + "' , ";
                        }
                    }

                    if (string.IsNullOrEmpty(_litset) == false)
                    {
                        Comando = "update c_empresas set " + _litset + " " +
                                  "where id = '" + _este.Id + "' " +
                                  "and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
                        Comando = Comando.Replace(",  where", " where ").Trim();
                        Comando = Comando.Replace(", where", " where ").Trim();
                        SqlCommand EstaInstE = new SqlCommand(Comando, conSlg);
                        EstaInstE = new SqlCommand(Comando, conSlg);
                        EstaInstE.ExecuteNonQuery();
                    }
                }
                contador++;
            }
            conNom.Close();
            conSlg.Close();
        }

        public void ActualizarCalendariosMaestros(ManagerNomina _mn, string ConexNomi)
        {
            return;
        }

        public void ActualizarCalendariosMeses(ManagerNomina _mn, string ConexNomi)
        {
                return;
        }

        public void ActualizarCalendariosEnp_Trabajadores(ManagerNomina _mn, string ConexNomi)
        {
                return;
        }

        public void ActualizarResponsablesErreka(ManagerNomina _mn)
        {
            if (_mn.login_datos.Instalacion != 104)
            {
                return;
            }
        }


        public void ActualizarCursosIrizarEM(ManagerNomina _mn, string ConexNomi)
        {
            return;
        }

        public void MaestrosInicialesEnManager(ManagerNomina _mn)
        {

            this.CargaMaestro_Menus(_mn);
            this.CargaMaestro_Traducciones(_mn);
            this.CargaMaestro_ParametrosGenericos(_mn);

            string _texto = "";
            try
            {
                if (_mn.login_datos.maestroparamgen.Find(x => x.Nombre == "BORRALOGINESSIBAJA") != null)
                {
                    _texto = _mn.login_datos.maestroparamgen.Find(x => x.Nombre == "BORRALOGINESSIBAJA").Valor.ToString();
                }
            }
            catch { }
            if (_texto == "S")
            {
                SqlConnection conSlg = new SqlConnection(_mn.login_datos.instalacion_datos.Conexion);
                SqlCommand EstaInstE = new SqlCommand();
                Comando = "delete from c_trabajadoresresponsables " +
                          "where c_trabajadoresresponsables.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                            "and c_trabajadoresresponsables.trab_id in (select p_trabajadores.trab_id from p_trabajadores " +
                                                                        "where p_trabajadores.instalacion_id = c_trabajadoresresponsables.instalacion_id and " +
                                                                              "p_trabajadores.trab_id = c_TrabajadoresResponsables.trab_id and trat<> 0) ";
                conSlg.Open();
                EstaInstE = new SqlCommand(Comando, conSlg);
                EstaInstE.ExecuteNonQuery();
                conSlg.Close();
            }
            /////////////////////////////////

            _texto = "";
            try
            {
                if (_mn.login_datos.maestroparamgen.Find(x => x.Nombre == "MENU_RESP") != null)
                {
                    _texto = _mn.login_datos.maestroparamgen.Find(x => x.Nombre == "MENU_RESP").Valor.ToString();
                }
            }
            catch { }
            if (_texto.ToUpper().Contains("UPDATE"))
            {
                SqlConnection conSlg = new SqlConnection(_mn.login_datos.instalacion_datos.Conexion);
                SqlCommand EstaInstE = new SqlCommand();
                Comando = _texto;
                conSlg.Open();
                EstaInstE = new SqlCommand(Comando, conSlg);
                EstaInstE.ExecuteNonQuery();
                conSlg.Close();
            }

            ///////////////////////

            this.ActualizarBajaEnNomina_PTrabajadores_y_ALogines(_mn);
            this.CargaMaestro_EmpresasAdmin(_mn);
            this.CargaMaestro_Grupos(_mn);

            string _calendariosdenomina = "N";
            try
            {
                _calendariosdenomina = Convert.ToString(new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'CALENDARIOS_DE_NOMINA' ")[0].Valor);
            }
            catch { _calendariosdenomina = "N"; }
            if (_calendariosdenomina == "S" && _mn.login_datos.instalacion_datos.IdInstalacion != 134) // no hacer para Amenabar (solo Irizar, que si que usa los calendarios de nuestra nomina)
            {
                this.ActualizarCalendariosMaestros(_mn, _mn.login_datos.instalacion_datos.ConexionNomina);
                this.ActualizarCalendariosMeses(_mn, _mn.login_datos.instalacion_datos.ConexionNomina);
                this.ActualizarCalendariosEnp_Trabajadores(_mn, _mn.login_datos.instalacion_datos.ConexionNomina);
            }

            // Guardar los idiomas de la instalacion
            Idiomas _estosi = new Idiomas();
            _mn.login_datos.idiomasdellogin = _estosi.GetIdiomas(_mn, "", null, -1);

            // Guardar las empresas que van a mostrarse en el drop de arriba a la
            // derecha segun el usuario logeado
            LoginesEmpresas _estas = new LoginesEmpresas();
            _mn.login_datos.empresasdellogin = _estas.ListaMaestroLoginesEmpresas(_mn,
                                                                                  _mn.login_datos.instalacion_datos.Conexion,
                                                                                  _mn.login_datos.instalacion_datos.IdInstalacion,
                                                                                  _mn.login_datos.Trab_id,
                                                                                  _mn.login_datos.PerfilGestionId);

            // Guardar los datos de a_perfilesprograma para el tipo de perfil
            // del usuario logeado
            PerfilesPrograma _accesopp = new PerfilesPrograma();
            List<PerfilesPrograma> _estospp = _accesopp.ListaMaestroPerfilesPrograma(
                                     _mn.login_datos.instalacion_datos.Conexion,
                                     _mn.login_datos.instalacion_datos.IdInstalacion,
                                     " and a_perfilesprograma.perfilaccesos_id = '" + _mn.login_datos.PerfilAccesosId + "'");
            if (_estospp != null)
            {
                _mn.login_datos.PerfilProgramas = _estospp;
            }
            else
            {
                _mn.login_datos.PerfilProgramas = null;
            }

            // Cargar en memoria datos de ficheros maestros (PORTAL -previamnete
            // han sido cargados con datos de Nomina-)
            if (_mn.login_datos.instalacion_datos.TieneCP == "S")
            {
                this.CargaMaestro_EmpresasLupaCP(_mn);
                this.CargaMaestro_Terminales(_mn);
                this.CargaMaestro_Turnos(_mn);
                this.CargaMaestro_TurnosMeses(_mn);
                this.CargaMaestro_Horarios(_mn);
                this.CargaMaestro_HorariosLupa(_mn);
                this.CargaMaestro_ParametrosCP(_mn);
                this.CargaMaestro_DistintosAnos(_mn);
                this.CargaMaestro_EmpresasCierres(_mn);
                this.CargaMaestro_TrabajadoresMautom(_mn);
                this.CargaMaestro_TrabajadoresSituaciones(_mn);
                this.CargaMaestro_TrabajadoresIncPermitidas(_mn);
                this.CargaMaestro_HorariosGruposCab(_mn);
                this.CargaMaestro_HorariosGruposLin(_mn);
                this.CargaMaestro_TerminalesGruposCab(_mn);
                this.CargaMaestro_TerminalesGruposLin(_mn);

            }
            this.CargaMaestro_Incidencias(_mn);
            //if (_mn.login_datos.instalacion_datos.TieneNO == "S")
            //{
            this.CargaMaestro_Localidades(_mn);
            this.CargaMaestro_Calles(_mn);
            this.CargaMaestro_Provincias(_mn);
            this.CargaMaestro_Paises(_mn);
            this.CargaMaestro_EmpresasAreas(_mn);
            this.CargaMaestro_EmpresasDuraciones(_mn);
            this.CargaMaestro_EmpresasLugares(_mn);
            this.CargaMaestro_EmpresasObjetos(_mn);
            this.CargaMaestro_Escalas(_mn);
            this.CargaMaestro_EvalAyudas(_mn);
            this.CargaMaestro_Areas(_mn);
            this.CargaMaestro_Organismos(_mn);
            this.CargaMaestro_Proveedores(_mn);
            this.CargaMaestro_Estados(_mn);
            this.CargaMaestro_Titulaciones(_mn);
            //// Actualiza tabla Sliga.c_trabajadores con datos de Nomina.Trabajadores
            //this.ActualizarTrabajadores();
            //this.ActualizarEmpresas();
            //}
        }

        public void CargaMaestro_Localidades(ManagerNomina _mn)
        {
            _mn.login_datos.maestrolocalidades = new Localidades().ListaPoblacionesSoloEstas(_mn);
        }
        public void CargaMaestro_Calles(ManagerNomina _mn)
        {
            _mn.login_datos.maestrocalles = new Calles().ListaMaestroCalles(_mn);
        }
        public void CargaMaestro_Provincias(ManagerNomina _mn)
        {
            _mn.login_datos.maestroprovincias = new Provincias().ListaProvincias(_mn);
        }
        public void CargaMaestro_Incidencias(ManagerNomina _mn)
        {
            _mn.login_datos.maestroincidencias = new Incidencias().Get_ListaIncidencias(_mn, -1, -1);
        }
        public void CargaMaestro_Horarios(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_HorariosLupa(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_Paises(ManagerNomina _mn)
        {
            _mn.login_datos.maestropaises = new Paises().ListaMaestroPaisSoloEstos(_mn);
        }
        public void CargaMaestro_Turnos(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_TurnosMeses(ManagerNomina _mn)
        {
       }

        public void CargaMaestro_Traducciones(ManagerNomina _mn)
        {
            ManagerNomina.maestrotraducciones = new Traduccion().GetListaTraducciones(_mn, "", -1);
        }

        public void CargaMaestro_ParametrosCP(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_Terminales(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_DistintosAnos(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_Menus(ManagerNomina _mn)
        {
            _mn.login_datos.maestromenus = new Menus().ListaMenus(_mn, -1, -1, "N", "");
        }
        public void CargaMaestro_ParametrosGenericos(ManagerNomina _mn)
        {
            _mn.login_datos.maestroparamgen = new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, "");
        }
        public void CargaMaestro_EmpresasAdmin(ManagerNomina _mn)
        {
            _mn.login_datos.maestroempresasadmin = new EmpresasAdmin().Get_ListaEmpresasAdmin(_mn, "");
        }
        public void CargaMaestro_EmpresasLupaCP(ManagerNomina _mn)
        {
            _mn.login_datos.maestroempresaslupacp = new EmpresasCP().ListaEmpresas(_mn);
        }
        public void CargaMaestro_Grupos(ManagerNomina _mn)
        {
            _mn.login_datos.maestrogrupos = new Grupos().ListaMaestroGrupos(_mn, "N");
        }
        public void CargaMaestro_EmpresasCierres(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_TrabajadoresMautom(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_TrabajadoresSituaciones(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_TrabajadoresIncPermitidas(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_EmpresasAreas(ManagerNomina _mn)
        {
            _mn.login_datos.maestroempresasareas = new EmpresasAreas().ListaEmpresasAreas(_mn, -1, "");
        }
        public void CargaMaestro_EmpresasDuraciones(ManagerNomina _mn)
        {
            _mn.login_datos.maestroempresasduraciones = new EmpresasDuraciones().ListaEmpresasDuraciones(_mn, -1, "");
        }
        public void CargaMaestro_EmpresasLugares(ManagerNomina _mn)
        {
            _mn.login_datos.maestroempresaslugares = new EmpresasLugares().ListaEmpresasLugares(_mn, -1, "");
        }
        public void CargaMaestro_EmpresasObjetos(ManagerNomina _mn)
        {
            _mn.login_datos.maestroempresasobjetos = new EmpresasObjetos().ListaEmpresasObjetos(_mn, -1, "");
        }
        public void CargaMaestro_Escalas(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_EvalAyudas(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_Areas(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_Organismos(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_Proveedores(ManagerNomina _mn)
        {
       }
        public void CargaMaestro_Estados(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_Titulaciones(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_Grados(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_HorariosGruposCab(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_HorariosGruposLin(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_TerminalesGruposCab(ManagerNomina _mn)
        {
        }
        public void CargaMaestro_TerminalesGruposLin(ManagerNomina _mn)
        {
        }

        public void ActualizarBajaEnNomina_PTrabajadores_y_ALogines(ManagerNomina _mn)
        {
            string _estamosenberba = "N"; string _actualizaP_Trabajadores = ""; string _actualizaA_Logines = "";
            try
            {
                _estamosenberba = System.Configuration.ConfigurationManager.AppSettings["EstamosEnBerba"] ?? "N";
            }
            catch { _estamosenberba = "N"; }


            if (_estamosenberba == "N")
            {
                try
                {
                    _actualizaP_Trabajadores = Convert.ToString(new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'ACT_TRAT_PTRABAJADORES' ")[0].Valor);
                    _actualizaA_Logines = Convert.ToString(new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'ACT_ACTI_ALOGINES' ")[0].Valor);
                }
                catch { _actualizaP_Trabajadores = ""; _actualizaA_Logines = ""; }
            }
            if (_estamosenberba == "S")
            {
                try
                {
                    _actualizaP_Trabajadores = Convert.ToString(new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'ACT_TRAT_PTRABAJADORES_EN_BERBA' ")[0].Valor);
                    _actualizaA_Logines = Convert.ToString(new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'ACT_ACTI_ALOGINES_EN_BERBA' ")[0].Valor);
                }
                catch { _actualizaP_Trabajadores = ""; _actualizaA_Logines = ""; }
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            if (string.IsNullOrEmpty(_actualizaP_Trabajadores) == false)
            {
                SqlCommand EstaInst = new SqlCommand(_actualizaP_Trabajadores, Conexion);
                EstaInst.ExecuteNonQuery();
            }
            if (string.IsNullOrEmpty(_actualizaA_Logines) == false)
            {
                SqlCommand EstaInst = new SqlCommand(_actualizaA_Logines, Conexion);
                EstaInst.ExecuteNonQuery();
            }
            Conexion.Close();
        }

        public void IrizarFotos()
        {
            string sourceDirectory = @"\\10.0.0.2\datosirizarnet\personasdni";
            string destinationDirectory = @"C:\inetpub\wwwroot\portalirizar\Carpetas\TrabFotos\133";

            // Get the files in the source directory
            string[] files = Directory.GetFiles(sourceDirectory);

            // Copy each file to the destination directory
            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                string destinationPath = Path.Combine(destinationDirectory, fileName);
                File.Copy(file, destinationPath, true);
            }
        }

        public MaestrosEnMemoria()
        {
        }
    }
}