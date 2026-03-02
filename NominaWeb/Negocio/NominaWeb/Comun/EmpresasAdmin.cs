using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace NominaWeb
{
    public class EmpresasAdmin
    {
        #region get/set
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string RazonSocial { get; set; }
        public string TipoCif { get; set; }
        public string Cif { get; set; }
        public int ClaveDomicilio { get; set; }
        public string Domicilio { get; set; }
        public string Numero { get; set; }
        public string Piso { get; set; }
        public string Letra { get; set; }
        public string Mano { get; set; }
        public string CPostal { get; set; }
        public string Poblacion { get; set; }
        public int Provincia { get; set; }
        public int Instalacion { get; set; }
        public int InstalacionEmp { get; set; }
        public int InstalacionCent { get; set; }
        public int InstalacionGrup { get; set; }
        public string CodigoYNombre { get; set; }
        public int AreaId { get; set; }
        public int ObjetoId { get; set; }
        public int DuracionId { get; set; }
        public int LugarId { get; set; }
        public int Area2Id { get; set; }
        public int Objeto2Id { get; set; }
        public int Duracion2Id { get; set; }
        public int Lugar2Id { get; set; }
        public int Area3Id { get; set; }
        public int Objeto3Id { get; set; }
        public int Duracion3Id { get; set; }
        public int Lugar3Id { get; set; }
        public string PestaInci { get; set; }
        public string PestaSaldo { get; set; }

        #endregion

        private string comandoselect =
                             "select c_empresas.id,c_empresas.empresa,c_empresas.razonsocial," +
                             "c_empresas.identificacion_id,c_empresas.cif, " +
                             "c_empresas.clavedomi_id,c_empresas.domicilio,c_empresas.numero," +
                             "c_empresas.letra,c_empresas.piso,c_empresas.mano,c_empresas.cpostal," +
                             "c_empresas.poblacion,c_empresas.provincia_id,c_empresas.instalacion_id,  " +
                             "c_empresas.instalacionemp_id,c_empresas.instalacioncent_id,c_empresas.instalaciongrup_id, " +
                             "isnull(c_empresas.area_id,-1) area_id,isnull(c_empresas.obje_id,-1) obje_id," +
                             "isnull(c_empresas.dura_id,-1) dura_id,isnull(c_empresas.luga_id,-1) luga_id," +
                             "isnull(c_empresas.area2_id,-1) area2_id,isnull(c_empresas.obje2_id,-1) obje2_id," +
                             "isnull(c_empresas.dura2_id,-1) dura2_id,isnull(c_empresas.luga2_id,-1) luga2_id," +
                             "isnull(c_empresas.area3_id,-1) area3_id,isnull(c_empresas.obje3_id,-1) obje3_id," +
                             "isnull(c_empresas.dura3_id,-1) dura3_id,isnull(c_empresas.luga3_id,-1) luga3_id, " +
                             "isnull(p_empresas.pestainci,'N') pestainci, isnull(p_empresas.pestasaldo,'N') pestasaldo " +
                             "from c_empresas " +
                             "left join p_empresas on p_empresas.empresa_id = c_empresas.id ";

        public EmpresasAdmin Get_EmpresaAdmin(ManagerNomina _mn, int Identificador, string Codigo)
        {
            if (_mn.login_datos.maestroempresasadmin != null && _mn.login_datos.maestroempresasadmin.Count > 0)
            {
                if (Identificador > 0)
                {
                    return _mn.login_datos.maestroempresasadmin.Find(x => x.Id == Identificador);
                }
                if (string.IsNullOrEmpty(Codigo) == false)
                {
                    return _mn.login_datos.maestroempresasadmin.Find(x => x.Codigo == Codigo);
                }
            }

            string litwhere = "";
            if (Identificador == -1)
            {
                litwhere = " and c_empresas.empresa = '" + Codigo + "' ";
            }
            else
            {
                litwhere = " and c_empresas.id = '" + Identificador + "' ";
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = comandoselect + " " +
                             "where c_empresas.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             litwhere + " " +
                             "and c_empresas.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_empresas.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_empresas.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";


            EmpresasAdmin R = new EmpresasAdmin();

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        R = this.MoverReaderAClase(reader);
                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return R;
        }

        public EmpresasAdmin MoverReaderAClase(SqlDataReader reader)
        {
            string _s = "";

            EmpresasAdmin R = new EmpresasAdmin();

            R.Id = Convert.ToInt32(reader["id"]);
            R.Codigo = Convert.ToString(reader["empresa"]);
            R.RazonSocial = Convert.ToString(reader["razonsocial"]);
            R.CodigoYNombre = R.Codigo + " - " + R.RazonSocial;
            R.TipoCif = Convert.ToString(reader["identificacion_id"]);
            R.Cif = Convert.ToString(reader["cif"]);
            R.AreaId = Convert.ToInt32(reader["area_id"]);
            R.ObjetoId = Convert.ToInt32(reader["obje_id"]);
            R.LugarId = Convert.ToInt32(reader["luga_id"]);
            R.DuracionId = Convert.ToInt32(reader["dura_id"]);
            R.Area2Id = Convert.ToInt32(reader["area2_id"]);
            R.Objeto2Id = Convert.ToInt32(reader["obje2_id"]);
            R.Lugar2Id = Convert.ToInt32(reader["luga2_id"]);
            R.Duracion2Id = Convert.ToInt32(reader["dura2_id"]);
            R.Area3Id = Convert.ToInt32(reader["area3_id"]);
            R.Objeto3Id = Convert.ToInt32(reader["obje3_id"]);
            R.Lugar3Id = Convert.ToInt32(reader["luga3_id"]);
            R.Duracion3Id = Convert.ToInt32(reader["dura3_id"]);

            _s = Convert.ToString(reader["clavedomi_id"]);
            if (string.IsNullOrEmpty(_s))
            {
                R.ClaveDomicilio = -1;
            }
            else { R.ClaveDomicilio = Convert.ToInt32(_s); }

            R.Domicilio = Convert.ToString(reader["domicilio"]);
            R.Numero = Convert.ToString(reader["numero"]);
            R.Letra = Convert.ToString(reader["letra"]);
            R.Piso = Convert.ToString(reader["piso"]);
            R.Mano = Convert.ToString(reader["mano"]);
            R.CPostal = Convert.ToString(reader["cpostal"]);
            R.Poblacion = Convert.ToString(reader["poblacion"]);
            

            _s = Convert.ToString(reader["provincia_id"]);
            if (string.IsNullOrEmpty(_s))
            {
                R.Provincia = -1;
            }
            else { R.Provincia = Convert.ToInt32(_s); }

            R.PestaInci = Convert.ToString(reader["pestainci"]);
            R.PestaSaldo = Convert.ToString(reader["pestasaldo"]);

            R.Instalacion = Convert.ToInt32(reader["instalacion_id"]);
            R.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
            R.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
            R.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);

            return R;
        }

        public List<EmpresasAdmin> Get_ListaEmpresasAdmin(ManagerNomina _mn, string codigo)
        {
            if (_mn.login_datos.maestroempresasadmin != null && _mn.login_datos.maestroempresasadmin.Count > 0)
            {
                if (string.IsNullOrEmpty(codigo) == false)
                {
                    return _mn.login_datos.maestroempresasadmin.FindAll(x => x.Codigo == codigo);
                }
                return _mn.login_datos.maestroempresasadmin;
            }

            string litwheremontado = "where c_empresas.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                                     "and c_empresas.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                                     "and c_empresas.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                                     "and c_empresas.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            if (string.IsNullOrEmpty(codigo) == false)
            {
                litwheremontado = "where c_empresas.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                                  " and c_empresas.empresa = '" + codigo + "' "+
                                  "and c_empresas.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                                  "and c_empresas.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                                  "and c_empresas.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            }

            List<EmpresasAdmin> listaempresas = new List<EmpresasAdmin>();
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = comandoselect + " " +
                             litwheremontado;

            EmpresasAdmin R = new EmpresasAdmin();
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        EmpresasAdmin _este = this.MoverReaderAClase(reader);
                        if (_este != null)
                        {
                            listaempresas.Add(_este);
                        }
                    }
                    reader.Close();
                }
                connection.Close();
            }
            return listaempresas;
        }

        public EmpresasAdmin()
        {

        }
    }

}
