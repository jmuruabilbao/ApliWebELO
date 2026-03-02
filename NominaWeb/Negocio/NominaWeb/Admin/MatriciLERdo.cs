using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class MatriciLERdo
    {
        #region get/set
        public int Id { get; set; }
        public string Peri { get; set; }
        public int TrabId { get; set; }
        public string CodTrabajador { get; set; }
        public string Trabajador { get; set; }
        public int Pl1 { get; set; }
        public int Pl2 { get; set; }
        public int Pl3 { get; set; }
        public int Pl4 { get; set; }
        public int El1 { get; set; }
        public int El2 { get; set; }
        public int El3 { get; set; }
        public int El4 { get; set; }
        public int Rl1 { get; set; }
        public int Rl2 { get; set; }
        public int Rl3 { get; set; }
        public int Rl4 { get; set; }
        public int Pf1 { get; set; }
        public int Pf2 { get; set; }
        public int Pf3 { get; set; }
        public int Pf4 { get; set; }
        public int Ef1 { get; set; }
        public int Ef2 { get; set; }
        public int Ef3 { get; set; }
        public int Ef4 { get; set; }
        public int Rf1 { get; set; }
        public int Rf2 { get; set; }
        public int Rf3 { get; set; }
        public int Rf4 { get; set; }
        public decimal Impo { get; set; }
        public int Tl1 { get; set; }
        public int Tl2 { get; set; }
        public int Tl3 { get; set; }
        public int Tl4 { get; set; }
        public int El11 { get; set; }
        public int El22 { get; set; }
        public int El33 { get; set; }
        public int El44 { get; set; }
        public int Rl11 { get; set; }
        public int Rl22 { get; set; }
        public int Rl33 { get; set; }
        public int Rl44 { get; set; }
        public int Ef11 { get; set; }
        public int Ef22 { get; set; }
        public int Ef33 { get; set; }
        public int Ef44 { get; set; }
        public int Rf11 { get; set; }
        public int Rf22 { get; set; }
        public int Rf33 { get; set; }
        public int Rf44 { get; set; }
        public decimal Pls { get; set; }
        public decimal Pfs { get; set; }
        public decimal Els { get; set; }
        public decimal Eln { get; set; }
        public decimal Efs { get; set; }
        public decimal Efn { get; set; }
        public decimal Rls { get; set; }
        public decimal Rln { get; set; }
        public decimal Rfs { get; set; }
        public decimal Rfn { get; set; }
        public string Disp { get; set; }
        #endregion

        public void CrearLargaEstancia(ManagerNomina _mn, MatriciPleTmp R)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into p_LargaEstanciaRdo " +
                             "(peri,trab_id,pl1,pl2,pl3,pl4,el1,el2,el3,el4,"+
                             "rl1,rl2,rl3,rl4,pf1,pf2,pf3,pf4,ef1,ef2,ef3," +
                             "ef4,rf1,rf2,rf3,rf4,impo,tl1,tl2,tl3,tl4,el11," +
                             "el22,el33,el44,rl11,rl22,rl33,rl44,ef11,ef22," +
                             "ef33,ef44,rf11,rf22,rf33,rf44,pls,pfs,els," +
                             "eln,efs,efn,rls,rln,rfs,rfn,disp," +
                             "instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values ('" +
                              R.Peri + "','" +
                              R.TrabId + "','" +
                              R.Pl1.ToString().Replace(",",".") + "','" +
                              R.Pl2.ToString().Replace(",",".") + "','" +
                              R.Pl3.ToString().Replace(",",".") + "','" +
                              R.Pl4.ToString().Replace(",",".") + "','" +
                              R.El1.ToString().Replace(",",".") + "','" +
                              R.El2.ToString().Replace(",",".") + "','" +
                              R.El3.ToString().Replace(",",".") + "','" +
                              R.El4.ToString().Replace(",",".") + "','" +
                              R.Rl1.ToString().Replace(",",".") + "','" +
                              R.Rl2.ToString().Replace(",",".") + "','" +
                              R.Rl3.ToString().Replace(",",".") + "','" +
                              R.Rl4.ToString().Replace(",",".") + "','" +
                              R.Pf1.ToString().Replace(",",".") + "','" +
                              R.Pf2.ToString().Replace(",",".") + "','" +
                              R.Pf3.ToString().Replace(",",".") + "','" +
                              R.Pf4.ToString().Replace(",",".") + "','" +
                              R.Ef1.ToString().Replace(",",".") + "','" +
                              R.Ef2.ToString().Replace(",",".") + "','" +
                              R.Ef3.ToString().Replace(",",".") + "','" +
                              R.Ef4.ToString().Replace(",",".") + "','" +
                              R.Rf1.ToString().Replace(",",".") + "','" +
                              R.Rf2.ToString().Replace(",",".") + "','" +
                              R.Rf3.ToString().Replace(",",".") + "','" +
                              R.Rf4.ToString().Replace(",",".") + "','" +
                              R.Impo.ToString().Replace(",", ".") + "','" +
                              R.Tl1.ToString().Replace(",", ".") + "','" +
                              R.Tl2.ToString().Replace(",", ".") + "','" +
                              R.Tl3.ToString().Replace(",", ".") + "','" +
                              R.Tl4.ToString().Replace(",", ".") + "','" +
                              R.El11.ToString().Replace(",",".") + "','" +
                              R.El22.ToString().Replace(",",".") + "','" +
                              R.El33.ToString().Replace(",",".") + "','" +
                              R.El44.ToString().Replace(",",".") + "','" +
                              R.Rl11.ToString().Replace(",",".") + "','" +
                              R.Rl22.ToString().Replace(",",".") + "','" +
                              R.Rl33.ToString().Replace(",",".") + "','" +
                              R.Rl44.ToString().Replace(",",".") + "','" +
                              R.Ef11.ToString().Replace(",",".") + "','" +
                              R.Ef22.ToString().Replace(",",".") + "','" +
                              R.Ef33.ToString().Replace(",",".") + "','" +
                              R.Ef44.ToString().Replace(",",".") + "','" +
                              R.Rf11.ToString().Replace(",",".") + "','" +
                              R.Rf22.ToString().Replace(",",".") + "','" +
                              R.Rf33.ToString().Replace(",",".") + "','" +
                              R.Rf44.ToString().Replace(",",".") + "','" +
                              R.Pls.ToString().Replace(",",".") + "','" +
                              R.Pfs.ToString().Replace(",",".") + "','" +
                              R.Els.ToString().Replace(",",".") + "','" +
                              R.Eln.ToString().Replace(",",".") + "','" +
                              R.Efs.ToString().Replace(",",".") + "','" +
                              R.Efn.ToString().Replace(",",".") + "','" +
                              R.Rls.ToString().Replace(",",".") + "','" +
                              R.Rln.ToString().Replace(",",".") + "','" +
                              R.Rfs.ToString().Replace(",",".") + "','" +
                              R.Rfn.ToString().Replace(",",".") + "','" +
                              R.Disp + "','" +
                             _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                             _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                             _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                             _mn.login_datos.instalacion_datos.GrupoEstad + "') ";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public void Actualizar(ManagerNomina _mn, MatriciLERdo R)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update p_LargaEstanciaRdo set " +
                             "peri    = '" + R.Peri + "', " +
                             "trab_id = '" + R.TrabId + "', " +
                             "pl1     = '" + R.Pl1 + "', " +
                             "pl2     = '" + R.Pl2 + "', " +
                             "pl3     = '" + R.Pl3 + "', " +
                             "pl4     = '" + R.Pl4 + "', " +
                             "el1     = '" + R.El1 + "', " +
                             "el2     = '" + R.El2 + "', " +
                             "el3     = '" + R.El3 + "', " +
                             "el4     = '" + R.El4 + "', " +
                             "rl1     = '" + R.Rl1 + "', " +
                             "rl2     = '" + R.Rl2 + "', " +
                             "rl3     = '" + R.Rl3 + "', " +
                             "rl4     = '" + R.Rl4 + "', " +
                             "pf1     = '" + R.Pf1 + "', " +
                             "pf2     = '" + R.Pf2 + "', " +
                             "pf3     = '" + R.Pf3 + "', " +
                             "pf4     = '" + R.Pf4 + "', " +
                             "ef1     = '" + R.Ef1 + "', " +
                             "ef2     = '" + R.Ef2 + "', " +
                             "ef3     = '" + R.Ef3 + "', " +
                             "ef4     = '" + R.Ef4 + "', " +
                             "rf1     = '" + R.Rf1 + "', " +
                             "rf2     = '" + R.Rf2 + "', " +
                             "rf3     = '" + R.Rf3 + "', " +
                             "rf4     = '" + R.Rf4 + "', " +
                             "impo    = '" + R.Impo + "', " +
                             "tl1     = '" + R.Tl1 + "', " +
                             "tl2     = '" + R.Tl2 + "', " +
                             "tl3     = '" + R.Tl3 + "', " +
                             "tl4     = '" + R.Tl4 + "', " +
                             "el11    = '" + R.El11 + "', " +
                             "el22    = '" + R.El22 + "', " +
                             "el33    = '" + R.El33 + "', " +
                             "el44    = '" + R.El44 + "', " +
                             "rl11    = '" + R.Rl11 + "', " +
                             "rl22    = '" + R.Rl22 + "', " +
                             "rl33    = '" + R.Rl33 + "', " +
                             "rl44    = '" + R.Rl44 + "', " +
                             "ef11    = '" + R.Ef11 + "', " +
                             "ef22    = '" + R.Ef22 + "', " +
                             "ef33    = '" + R.Ef33 + "', " +
                             "ef44    = '" + R.Ef44 + "', " +
                             "rf11    = '" + R.Rf11 + "', " +
                             "rf22    = '" + R.Rf22 + "', " +
                             "rf33    = '" + R.Rf33 + "', " +
                             "rf44    = '" + R.Rf44 + "', " +
                             "pls     = '" + R.Pls + "', " +
                             "pfs     = '" + R.Pfs + "', " +
                             "els     = '" + R.Els + "', " +
                             "eln     = '" + R.Eln + "', " +
                             "efs     = '" + R.Efs + "', " +
                             "efn     = '" + R.Efn + "', " +
                             "rls     = '" + R.Rls + "', " +
                             "rln     = '" + R.Rln + "', " +
                             "rfs     = '" + R.Rfs + "', " +
                             "rfn     = '" + R.Rfn + "', " +
                             "disp    = '" + R.Disp + "', " +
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
        
        public List<MatriciLERdo> Lista(ManagerNomina _mn, string Condicion, int Id = -1)
        {
            List<MatriciLERdo> LosTopes = new List<MatriciLERdo>();
            List<TrabajadoresCP> ListaTrabajadores = new TrabajadoresCP().Get_ListaTrabajadores(_mn, "");

            string litwhere = (Id > -1 ? " and p_LargaEstanciaRdo.id = '" + Id + "' " : "");
                
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select p_LargaEstanciaRdo.id, " +
                             "p_LargaEstanciaRdo.peri, " +
                             "p_LargaEstanciaRdo.trab_id, " +
                             "p_LargaEstanciaRdo.pl1, " +
                             "p_LargaEstanciaRdo.pl2, " +
                             "p_LargaEstanciaRdo.pl3, " +
                             "p_LargaEstanciaRdo.pl4, " +
                             "p_LargaEstanciaRdo.el1, " +
                             "p_LargaEstanciaRdo.el2, " +
                             "p_LargaEstanciaRdo.el3, " +
                             "p_LargaEstanciaRdo.el4, " +
                             "p_LargaEstanciaRdo.rl1, " +
                             "p_LargaEstanciaRdo.rl2, " +
                             "p_LargaEstanciaRdo.rl3, " +
                             "p_LargaEstanciaRdo.rl4, " +
                             "p_LargaEstanciaRdo.pf1, " +
                             "p_LargaEstanciaRdo.pf2, " +
                             "p_LargaEstanciaRdo.pf3, " +
                             "p_LargaEstanciaRdo.pf4, " +
                             "p_LargaEstanciaRdo.ef1, " +
                             "p_LargaEstanciaRdo.ef2, " +
                             "p_LargaEstanciaRdo.ef3, " +
                             "p_LargaEstanciaRdo.ef4, " +
                             "p_LargaEstanciaRdo.rf1, " +
                             "p_LargaEstanciaRdo.rf2, " +
                             "p_LargaEstanciaRdo.rf3, " +
                             "p_LargaEstanciaRdo.rf4, " +
                             "p_LargaEstanciaRdo.impo, " +
                             "p_LargaEstanciaRdo.tl1, " +
                             "p_LargaEstanciaRdo.tl2, " +
                             "p_LargaEstanciaRdo.tl3, " +
                             "p_LargaEstanciaRdo.tl4, " +
                             "p_LargaEstanciaRdo.el11, " +
                             "p_LargaEstanciaRdo.el22, " +
                             "p_LargaEstanciaRdo.el33, " +
                             "p_LargaEstanciaRdo.el44, " +
                             "p_LargaEstanciaRdo.rl11, " +
                             "p_LargaEstanciaRdo.rl22, " +
                             "p_LargaEstanciaRdo.rl33, " +
                             "p_LargaEstanciaRdo.rl44, " +
                             "p_LargaEstanciaRdo.ef11, " +
                             "p_LargaEstanciaRdo.ef22, " +
                             "p_LargaEstanciaRdo.ef33, " +
                             "p_LargaEstanciaRdo.ef44, " +
                             "p_LargaEstanciaRdo.rf11, " +
                             "p_LargaEstanciaRdo.rf22, " +
                             "p_LargaEstanciaRdo.rf33, " +
                             "p_LargaEstanciaRdo.rf44, " +
                             "p_LargaEstanciaRdo.pls, " +
                             "p_LargaEstanciaRdo.pfs, " +
                             "p_LargaEstanciaRdo.els, " +
                             "p_LargaEstanciaRdo.eln, " +
                             "p_LargaEstanciaRdo.efs, " +
                             "p_LargaEstanciaRdo.efn, " +
                             "p_LargaEstanciaRdo.rls, " +
                             "p_LargaEstanciaRdo.rln, " +
                             "p_LargaEstanciaRdo.rfs, " +
                             "p_LargaEstanciaRdo.rfn, " +
                             "p_LargaEstanciaRdo.disp, " +
                             "c_empresas.empresa + c_trabajadores.codigo codtrab "+
                             "from p_LargaEstanciaRdo " +
                             "inner join c_trabajadores on c_trabajadores.id = p_LargaEstanciaRdo.trab_id " +
                             "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                             "where p_LargaEstanciaRdo.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             litwhere + " " + Condicion + " " +
                             "and p_LargaEstanciaRdo.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and p_LargaEstanciaRdo.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and p_LargaEstanciaRdo.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        MatriciLERdo ElTope = new MatriciLERdo();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Peri = Convert.ToString(reader["peri"]);
                        ElTope.TrabId = Convert.ToInt32(reader["trab_id"]);

                        TrabajadoresCP _esteTrab = ListaTrabajadores.Find(x => x.Trab_id == ElTope.TrabId);
                        if(_esteTrab != null)
                        {
                            ElTope.Trabajador = _esteTrab.Codigo + " - " + _esteTrab.ApellidosyNombre;
                        }

                        ElTope.CodTrabajador = Convert.ToString(reader["codtrab"]);

                        ElTope.Pl1 = Convert.ToInt32(reader["pl1"]);
                        ElTope.Pl2 = Convert.ToInt32(reader["pl2"]);
                        ElTope.Pl3 = Convert.ToInt32(reader["pl3"]);
                        ElTope.Pl4 = Convert.ToInt32(reader["pl4"]);
                        ElTope.El1 = Convert.ToInt32(reader["el1"]);
                        ElTope.El2 = Convert.ToInt32(reader["el2"]);
                        ElTope.El3 = Convert.ToInt32(reader["el3"]);
                        ElTope.El4 = Convert.ToInt32(reader["el4"]);
                        ElTope.Rl1 = Convert.ToInt32(reader["rl1"]);
                        ElTope.Rl2 = Convert.ToInt32(reader["rl2"]);
                        ElTope.Rl3 = Convert.ToInt32(reader["rl3"]);
                        ElTope.Rl4 = Convert.ToInt32(reader["rl4"]);
                        ElTope.Pf1 = Convert.ToInt32(reader["pf1"]);
                        ElTope.Pf2 = Convert.ToInt32(reader["pf2"]);
                        ElTope.Pf3 = Convert.ToInt32(reader["pf3"]);
                        ElTope.Pf4 = Convert.ToInt32(reader["pf4"]);
                        ElTope.Ef1 = Convert.ToInt32(reader["ef1"]);
                        ElTope.Ef2 = Convert.ToInt32(reader["ef2"]);
                        ElTope.Ef3 = Convert.ToInt32(reader["ef3"]);
                        ElTope.Ef4 = Convert.ToInt32(reader["ef4"]);
                        ElTope.Rf1 = Convert.ToInt32(reader["rf1"]);
                        ElTope.Rf2 = Convert.ToInt32(reader["rf2"]);
                        ElTope.Rf3 = Convert.ToInt32(reader["rf3"]);
                        ElTope.Rf4 = Convert.ToInt32(reader["rf4"]);
                        ElTope.Impo = Convert.ToDecimal(reader["impo"]);
                        ElTope.Tl1 = Convert.ToInt32(reader["tl1"]);
                        ElTope.Tl2 = Convert.ToInt32(reader["tl2"]);
                        ElTope.Tl3 = Convert.ToInt32(reader["tl3"]);
                        ElTope.Tl4 = Convert.ToInt32(reader["tl4"]);
                        ElTope.El11 = Convert.ToInt32(reader["el11"]);
                        ElTope.El22 = Convert.ToInt32(reader["el22"]);
                        ElTope.El33 = Convert.ToInt32(reader["el33"]);
                        ElTope.El44 = Convert.ToInt32(reader["el44"]);
                        ElTope.Rl11 = Convert.ToInt32(reader["rl11"]);
                        ElTope.Rl22 = Convert.ToInt32(reader["rl22"]);
                        ElTope.Rl33 = Convert.ToInt32(reader["rl33"]);
                        ElTope.Rl44 = Convert.ToInt32(reader["rl44"]);
                        ElTope.Ef11 = Convert.ToInt32(reader["ef11"]);
                        ElTope.Ef22 = Convert.ToInt32(reader["ef22"]);
                        ElTope.Ef33 = Convert.ToInt32(reader["ef33"]);
                        ElTope.Ef44 = Convert.ToInt32(reader["ef44"]);
                        ElTope.Rf11 = Convert.ToInt32(reader["rf11"]);
                        ElTope.Rf22 = Convert.ToInt32(reader["rf22"]);
                        ElTope.Rf33 = Convert.ToInt32(reader["rf33"]);
                        ElTope.Rf44 = Convert.ToInt32(reader["rf44"]);
                        ElTope.Pls = Convert.ToDecimal(reader["pls"]);
                        ElTope.Pfs = Convert.ToDecimal(reader["pfs"]);
                        ElTope.Els = Convert.ToDecimal(reader["els"]);
                        ElTope.Eln = Convert.ToDecimal(reader["eln"]);
                        ElTope.Efs = Convert.ToDecimal(reader["efs"]);
                        ElTope.Efn = Convert.ToDecimal(reader["efn"]);
                        ElTope.Rls = Convert.ToDecimal(reader["rls"]);
                        ElTope.Rln = Convert.ToDecimal(reader["rln"]);
                        ElTope.Rfs = Convert.ToDecimal(reader["rfs"]);
                        ElTope.Rfn = Convert.ToDecimal(reader["rfn"]);
                        ElTope.Disp = Convert.ToString(reader["disp"]);
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }


        public List<MatriciLERdo> ListaCabeceras(ManagerNomina _mn, string litwhere)
        {
            List<MatriciLERdo> LosTopes = new List<MatriciLERdo>();
            List<TrabajadoresCP> ListaTrabajadores = new TrabajadoresCP().Get_ListaTrabajadores(_mn, "");
            
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select p_LargaEstanciaRdo.id, " +
                             "p_LargaEstanciaRdo.peri, " +
                             "p_LargaEstanciaRdo.trab_id " +
                             "from p_LargaEstanciaRdo " +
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
                        MatriciLERdo ElTope = new MatriciLERdo();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Peri = Convert.ToString(reader["peri"]);
                        ElTope.TrabId = Convert.ToInt32(reader["trab_id"]);

                        TrabajadoresCP _esteTrab = ListaTrabajadores.Find(x => x.Trab_id == ElTope.TrabId);
                        if (_esteTrab != null)
                        {
                            ElTope.Trabajador = _esteTrab.Codigo + " - " + _esteTrab.ApellidosyNombre;
                        }
                        
                        LosTopes.Add(ElTope);
                    }
                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }


        public MatriciLERdo()
        {

        }
    }

}
