using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Data;
namespace NominaWeb
{
    public class MatriciPijama
    {
        #region get/set
        public string Traba { get; set; }
        public int TrabId { get; set; }
        public string ApellidosyNombre { get; set; }
        public int Numli { get; set; }
        public string Tipol { get; set; }
        public string Cabe00 { get; set; }
        public string Cabe01 { get; set; }
        public string Cabe02 { get; set; }
        public string Cabe03 { get; set; }
        public string Cabe04 { get; set; }
        public string Cabe05 { get; set; }
        public string Cabe06 { get; set; }
        public string Cabe07 { get; set; }
        public string Cabe08 { get; set; }
        public string Cabe09 { get; set; }
        public string Cabe10 { get; set; }
        public string Cabe11 { get; set; }
        public string Cabe12 { get; set; }
        public string Cabe13 { get; set; }
        public string Cabe14 { get; set; }
        public string Cabe15 { get; set; }
        public string Cabe16 { get; set; }
        public string Cabe17 { get; set; }
        public string Cabe18 { get; set; }
        public string Cabe19 { get; set; }
        public string Cabe20 { get; set; }
        public string Cabe21 { get; set; }
        public string Cabe22 { get; set; }
        public string Cabe23 { get; set; }
        public string Cabe24 { get; set; }
        public string Cabe25 { get; set; }
        public string Cabe26 { get; set; }
        public string Titul { get; set; }
        public string Emple { get; set; }
        public string Fecha { get; set; }
        public string Dias1 { get; set; }
        public string Dias2 { get; set; }
        public string Minif { get; set; }
        public string Secci { get; set; }
        public string Calen { get; set; }
        public string Piep1 { get; set; }
        public string Piep2 { get; set; }
        public string Ccabe00 { get; set; }
        public string Ccabe01 { get; set; }
        public string Ccabe02 { get; set; }
        public string Ccabe03 { get; set; }
        public string Ccabe04 { get; set; }
        public string Ccabe05 { get; set; }
        public string Ccabe06 { get; set; }
        public string Ccabe07 { get; set; }
        public string Ccabe08 { get; set; }
        public string Ccabe09 { get; set; }
        public string Ccabe10 { get; set; }
        public string Ccabe11 { get; set; }
        public string Ccabe12 { get; set; }
        public string Ccabe13 { get; set; }
        public string Ccabe14 { get; set; }
        public string Ccabe15 { get; set; }
        public string Ccabe16 { get; set; }
        public string Ccabe17 { get; set; }
        public string Ccabe18 { get; set; }
        public string Ccabe19 { get; set; }
        public string Ccabe20 { get; set; }
        public string Ccabe21 { get; set; }
        public string Ccabe22 { get; set; }
        public string Ccabe23 { get; set; }
        public string Ccabe24 { get; set; }
        public string Ccabe25 { get; set; }
        public string Ccabe26 { get; set; }
        public string Tcabe01 { get; set; }
        public string Tcabe02 { get; set; }
        public string Tcabe03 { get; set; }
        public string Tcabe04 { get; set; }
        public string Tcabe05 { get; set; }
        public string Tcabe06 { get; set; }
        public string Tcabe07 { get; set; }
        public string Tcabe08 { get; set; }
        public string Tcabe09 { get; set; }
        public string Tcabe10 { get; set; }
        public string Tcabe11 { get; set; }
        public string Tcabe12 { get; set; }
        public string Tcabe13 { get; set; }
        public string Tcabe14 { get; set; }
        public string Tcabe15 { get; set; }
        public string Tcabe16 { get; set; }
        public string Tcabe17 { get; set; }
        public string Tcabe18 { get; set; }
        public string Tcabe19 { get; set; }
        public string Tcabe20 { get; set; }
        public string Tcabe21 { get; set; }
        public string Tcabe22 { get; set; }
        public string Tcabe23 { get; set; }
        public string Tcabe24 { get; set; }
        public string Tcabe25 { get; set; }
        public string Tcabe26 { get; set; }
        public string Compensa { get; set; }
        public string NoRetri { get; set; }
        public string Piep3 { get; set; }
        public DateTime FechaDia { get; set; }
        public decimal SFlexDiaPropio { get; set; }
        public decimal Sflexdiaanterior { get; set; }
        public decimal DtoNominaDiaPropio { get; set; }

        #endregion

        #region Leer datos de p_pijama
        public List<MatriciPijama> Listar(ManagerNomina _mn, string litwhere)
        {
            List<EmpresasAdmin> _lasE = new EmpresasAdmin().Get_ListaEmpresasAdmin(_mn, null);
            List<TrabajadoresAdmin> _losT = new TrabajadoresAdmin().Get_ListaTrabajadores(_mn, " and 1 = 1 ");

            string _s = ""; DateTime _sdate = DateTime.MinValue;
            List<MatriciPijama> LosTopes = new List<MatriciPijama>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select p_pijama.id,p_pijama.traba,p_pijama.numli,p_pijama.tipol,p_pijama.trab_id, " +
                                    "p_pijama.cabe00,p_pijama.cabe01,p_pijama.cabe02,p_pijama.cabe03," +
                                    "p_pijama.cabe04,p_pijama.cabe05,p_pijama.cabe06,p_pijama.cabe07," +
                                    "p_pijama.cabe08,p_pijama.cabe09,p_pijama.cabe10,p_pijama.cabe11," +
                                    "p_pijama.cabe12,p_pijama.cabe13,p_pijama.cabe14,p_pijama.cabe15," +
                                    "p_pijama.cabe16,p_pijama.cabe17,p_pijama.cabe18,p_pijama.cabe19," +
                                    "p_pijama.cabe20,p_pijama.cabe21,p_pijama.cabe22,p_pijama.cabe23," +
                                    "p_pijama.cabe24,p_pijama.cabe25,p_pijama.cabe26," +
                                    "p_pijama.titul,p_pijama.emple,p_pijama.fecha," +
                                    "p_pijama.vacacion,p_pijama.opcional,p_pijama.minif," +
                                    "p_pijama.secci,p_pijama.calen,p_pijama.piep1,p_pijama.piep2, " +
                                    "p_pijama.ccabe00,p_pijama.ccabe01,p_pijama.ccabe02,p_pijama.ccabe03," +
                                    "p_pijama.ccabe04,p_pijama.ccabe05,p_pijama.ccabe06,p_pijama.ccabe07," +
                                    "p_pijama.ccabe08,p_pijama.ccabe09,p_pijama.ccabe10,p_pijama.ccabe11," +
                                    "p_pijama.ccabe12,p_pijama.ccabe13,p_pijama.ccabe14,p_pijama.ccabe15," +
                                    "p_pijama.ccabe16,p_pijama.ccabe17,p_pijama.ccabe18,p_pijama.ccabe19," +
                                    "p_pijama.ccabe20,p_pijama.ccabe21,p_pijama.ccabe22,p_pijama.ccabe23," +
                                    "p_pijama.ccabe24,p_pijama.ccabe25,ccabe26," +
                                    "p_pijama.tcabe01,p_pijama.tcabe02,p_pijama.tcabe03," +
                                    "p_pijama.tcabe04,p_pijama.tcabe05,p_pijama.tcabe06," +
                                    "p_pijama.tcabe07,p_pijama.tcabe08,p_pijama.tcabe09," +
                                    "p_pijama.tcabe10,p_pijama.tcabe11,p_pijama.tcabe12," +
                                    "p_pijama.tcabe13,p_pijama.tcabe14,p_pijama.tcabe15," +
                                    "p_pijama.tcabe16,p_pijama.tcabe17,p_pijama.tcabe18," +
                                    "p_pijama.tcabe19,p_pijama.tcabe20,p_pijama.tcabe21," +
                                    "p_pijama.tcabe22,p_pijama.tcabe23,p_pijama.tcabe24," +
                                    "p_pijama.tcabe25,p_pijama.tcabe26," +
                                    "p_pijama.compensa,p_pijama.noretri,p_pijama.piep3," +
                                    "p_pijama.fechadia,p_pijama.sflexdiaanterior," +
                                    "p_pijama.dtonominadiapropio," +
                                    "p_pijama.instalacion_id,p_pijama.instalacionemp_id,p_pijama.instalacioncent_id,p_pijama.instalaciongrup_id " +
                             "from p_pijama " +
                             "inner join c_trabajadores on c_trabajadores.id = p_pijama.trab_id " +
                             "where p_pijama.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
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
                        MatriciPijama ElTope = new MatriciPijama();
                        ElTope.Traba = Convert.ToString(reader["traba"]);
                        ElTope.TrabId = Convert.ToInt32(reader["trab_id"]);
                        TrabajadoresAdmin _estetra = _losT.Find(x => x.Id == ElTope.TrabId);
                        if (_estetra != null)
                        {
                            ElTope.ApellidosyNombre = _estetra.ApellidosYNombre;
                        }
                        ElTope.Numli = Convert.ToInt32(reader["numli"]);
                        ElTope.Tipol = Convert.ToString(reader["tipol"]);
                        ElTope.Cabe00 = Convert.ToString(reader["cabe00"]);
                        _s = Convert.ToString(reader["cabe01"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe01 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe02"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe02 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe03"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe03 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe04"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe04 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe05"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe05 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe06"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe06 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe07"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe07 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe08"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe08 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe09"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe09 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe10"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe10 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe11"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe11 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe12"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe12 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe13"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe13 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe14"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe14 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe15"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe15 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe16"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe16 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe17"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe17 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe18"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe18 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe19"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe19 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe20"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe20 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe21"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe21 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe22"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe22 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe23"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe23 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe24"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe24 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe25"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe25 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["cabe26"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Cabe26 = Convert.ToString(_s); }

                        _s = Convert.ToString(reader["vacacion"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Dias1 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["opcional"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Dias2 = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["compensa"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.Compensa = Convert.ToString(_s); }
                        _s = Convert.ToString(reader["noretri"]);
                        if (string.IsNullOrEmpty(_s) == false) { ElTope.NoRetri = Convert.ToString(_s); }

                        //ElTope.Cabe01 = Convert.ToDecimal(reader["cabe01"]);
                        //ElTope.Cabe02 = Convert.ToDecimal(reader["cabe02"]);
                        //ElTope.Cabe03 = Convert.ToDecimal(reader["cabe03"]);
                        //ElTope.Cabe04 = Convert.ToDecimal(reader["cabe04"]);
                        //ElTope.Cabe05 = Convert.ToDecimal(reader["cabe05"]);
                        //ElTope.Cabe06 = Convert.ToDecimal(reader["cabe06"]);
                        //ElTope.Cabe07 = Convert.ToDecimal(reader["cabe07"]);
                        //ElTope.Cabe08 = Convert.ToDecimal(reader["cabe08"]);
                        //ElTope.Cabe09 = Convert.ToDecimal(reader["cabe09"]);
                        //ElTope.Cabe10 = Convert.ToDecimal(reader["cabe10"]);
                        //ElTope.Cabe11 = Convert.ToDecimal(reader["cabe11"]);
                        //ElTope.Cabe12 = Convert.ToDecimal(reader["cabe12"]);
                        //ElTope.Cabe13 = Convert.ToDecimal(reader["cabe13"]);
                        //ElTope.Cabe14 = Convert.ToDecimal(reader["cabe14"]);
                        //ElTope.Cabe15 = Convert.ToDecimal(reader["cabe15"]);
                        //ElTope.Cabe16 = Convert.ToDecimal(reader["cabe16"]);
                        //ElTope.Cabe17 = Convert.ToDecimal(reader["cabe17"]);
                        //ElTope.Cabe18 = Convert.ToDecimal(reader["cabe18"]);
                        //ElTope.Cabe19 = Convert.ToDecimal(reader["cabe19"]);
                        //ElTope.Cabe20 = Convert.ToDecimal(reader["cabe20"]);
                        //ElTope.Cabe21 = Convert.ToDecimal(reader["cabe21"]);
                        //ElTope.Cabe22 = Convert.ToDecimal(reader["cabe22"]);
                        //ElTope.Dias1 = Convert.ToString(reader["vacacion"]);
                        //ElTope.Dias2 = Convert.ToString(reader["opcional"]);
                        //ElTope.Compensa = Convert.ToString(reader["compensa"]);
                        //ElTope.NoRetri = Convert.ToString(reader["noretri"]);

                        ElTope.Titul = Convert.ToString(reader["titul"]);
                        ElTope.Emple = Convert.ToString(reader["emple"]);
                        ElTope.Fecha = Convert.ToString(reader["fecha"]);
                        ElTope.Minif = Convert.ToString(reader["minif"]);
                        ElTope.Secci = Convert.ToString(reader["secci"]);
                        ElTope.Calen = Convert.ToString(reader["calen"]);
                        ElTope.Piep1 = Convert.ToString(reader["piep1"]);
                        ElTope.Piep2 = Convert.ToString(reader["piep2"]);
                        ElTope.Ccabe00 = Convert.ToString(reader["ccabe00"]);
                        ElTope.Ccabe01 = Convert.ToString(reader["ccabe01"]);
                        ElTope.Ccabe02 = Convert.ToString(reader["ccabe02"]);
                        ElTope.Ccabe03 = Convert.ToString(reader["ccabe03"]);
                        ElTope.Ccabe04 = Convert.ToString(reader["ccabe04"]);
                        ElTope.Ccabe05 = Convert.ToString(reader["ccabe05"]);
                        ElTope.Ccabe06 = Convert.ToString(reader["ccabe06"]);
                        ElTope.Ccabe07 = Convert.ToString(reader["ccabe07"]);
                        ElTope.Ccabe08 = Convert.ToString(reader["ccabe08"]);
                        ElTope.Ccabe09 = Convert.ToString(reader["ccabe09"]);
                        ElTope.Ccabe10 = Convert.ToString(reader["ccabe10"]);
                        ElTope.Ccabe11 = Convert.ToString(reader["ccabe11"]);
                        ElTope.Ccabe12 = Convert.ToString(reader["ccabe12"]);
                        ElTope.Ccabe13 = Convert.ToString(reader["ccabe13"]);
                        ElTope.Ccabe14 = Convert.ToString(reader["ccabe14"]);
                        ElTope.Ccabe15 = Convert.ToString(reader["ccabe15"]);
                        ElTope.Ccabe16 = Convert.ToString(reader["ccabe16"]);
                        ElTope.Ccabe17 = Convert.ToString(reader["ccabe17"]);
                        ElTope.Ccabe18 = Convert.ToString(reader["ccabe18"]);
                        ElTope.Ccabe19 = Convert.ToString(reader["ccabe19"]);
                        ElTope.Ccabe20 = Convert.ToString(reader["ccabe20"]);
                        ElTope.Ccabe21 = Convert.ToString(reader["ccabe21"]);
                        ElTope.Ccabe22 = Convert.ToString(reader["ccabe22"]);
                        ElTope.Ccabe23 = Convert.ToString(reader["ccabe23"]);
                        ElTope.Ccabe24 = Convert.ToString(reader["ccabe24"]);
                        ElTope.Ccabe25 = Convert.ToString(reader["ccabe25"]);
                        ElTope.Ccabe26 = Convert.ToString(reader["ccabe26"]);

                        ElTope.Tcabe01 = Convert.ToString(reader["tcabe01"]);
                        ElTope.Tcabe02 = Convert.ToString(reader["tcabe02"]);
                        ElTope.Tcabe03 = Convert.ToString(reader["tcabe03"]);
                        ElTope.Tcabe04 = Convert.ToString(reader["tcabe04"]);
                        ElTope.Tcabe05 = Convert.ToString(reader["tcabe05"]);
                        ElTope.Tcabe06 = Convert.ToString(reader["tcabe06"]);
                        ElTope.Tcabe07 = Convert.ToString(reader["tcabe07"]);
                        ElTope.Tcabe08 = Convert.ToString(reader["tcabe08"]);
                        ElTope.Tcabe09 = Convert.ToString(reader["tcabe09"]);
                        ElTope.Tcabe10 = Convert.ToString(reader["tcabe10"]);
                        ElTope.Tcabe11 = Convert.ToString(reader["tcabe11"]);
                        ElTope.Tcabe12 = Convert.ToString(reader["tcabe12"]);
                        ElTope.Tcabe13 = Convert.ToString(reader["tcabe13"]);
                        ElTope.Tcabe14 = Convert.ToString(reader["tcabe14"]);
                        ElTope.Tcabe15 = Convert.ToString(reader["tcabe15"]);
                        ElTope.Tcabe16 = Convert.ToString(reader["tcabe16"]);
                        ElTope.Tcabe17 = Convert.ToString(reader["tcabe17"]);
                        ElTope.Tcabe18 = Convert.ToString(reader["tcabe18"]);
                        ElTope.Tcabe19 = Convert.ToString(reader["tcabe19"]);
                        ElTope.Tcabe20 = Convert.ToString(reader["tcabe20"]);
                        ElTope.Tcabe21 = Convert.ToString(reader["tcabe21"]);
                        ElTope.Tcabe22 = Convert.ToString(reader["tcabe22"]);
                        ElTope.Tcabe23 = Convert.ToString(reader["tcabe23"]);
                        ElTope.Tcabe24 = Convert.ToString(reader["tcabe24"]);
                        ElTope.Tcabe25 = Convert.ToString(reader["tcabe25"]);
                        ElTope.Tcabe26 = Convert.ToString(reader["tcabe26"]);

                        ElTope.Piep3 = Convert.ToString(reader["piep3"]);
                        _s = Convert.ToString(reader["fechadia"]);
                        if (string.IsNullOrEmpty(_s) == false)
                        {
                            _sdate = Convert.ToDateTime(_s);
                            if (_sdate != DateTime.MinValue)
                            {
                                ElTope.FechaDia = _sdate;
                            }
                        }

                        ElTope.Sflexdiaanterior = 0;
                        _s = Convert.ToString(reader["sflexdiaanterior"]);
                        if (string.IsNullOrEmpty(_s) == false)
                        {
                            ElTope.Sflexdiaanterior = Convert.ToDecimal(reader["sflexdiaanterior"]);
                        }

                        ElTope.DtoNominaDiaPropio = 0;
                        _s = Convert.ToString(reader["dtonominadiapropio"]);
                        if (string.IsNullOrEmpty(_s) == false)
                        {
                            ElTope.DtoNominaDiaPropio = Convert.ToDecimal(reader["dtonominadiapropio"]);
                        }

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes.OrderBy(x => x.Traba).ThenBy(x => x.Numli).ToList();
        }

        public List<MatriciPijama> ListarParaActDiaria(ManagerNomina _mn, int EmpresaId, int TrabId, DateTime Fecha)
        {

            string _s = ""; DateTime _sdate = DateTime.MinValue; string _litwhereempresa = ""; string _litwheretraba = "";
            List<MatriciPijama> LosTopes = new List<MatriciPijama>();

            if (EmpresaId > 0)
            {
                _litwhereempresa = " c_empresas.id = '" + EmpresaId + "' and ";
            }

            if (TrabId > 0)
            {
                _litwheretraba = " and p_pijama.trab_id = '" + TrabId + "' ";
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select traba,trab_id,fechadia,isnull(sflexdiaanterior,0) sflexdiaanterior," +
                                    "isnull(cabe14,0) sflexdiapropio, " +
                                    "isnull(dtonominadiapropio,0) dtonominadiapropio " +
                             "from p_pijama " +
                             "inner join c_trabajadores on c_trabajadores.id = p_pijama.trab_id " +
                             "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                             "where p_pijama.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' and " +
                             _litwhereempresa + " fechadia = '" + Fecha + "' " + _litwheretraba;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        MatriciPijama ElTope = new MatriciPijama();
                        ElTope.Traba = Convert.ToString(reader["traba"]);
                        ElTope.TrabId = Convert.ToInt32(reader["trab_id"]);
                        _s = Convert.ToString(reader["fechadia"]);
                        if (string.IsNullOrEmpty(_s) == false)
                        {
                            _sdate = Convert.ToDateTime(_s);
                            if (_sdate != DateTime.MinValue)
                            {
                                ElTope.FechaDia = _sdate;
                            }
                        }

                        ElTope.Sflexdiaanterior = Convert.ToDecimal(reader["sflexdiaanterior"]);
                        ElTope.SFlexDiaPropio = Convert.ToDecimal(reader["sflexdiapropio"]);
                        if (ElTope.SFlexDiaPropio == 0)
                        {
                            ElTope.SFlexDiaPropio = ElTope.Sflexdiaanterior;
                        }
                        ElTope.DtoNominaDiaPropio = Convert.ToDecimal(reader["dtonominadiapropio"]);
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes.OrderBy(x => x.Traba).ThenBy(x => x.Numli).ToList();
        }

        public TrabajadoresAdmin ObtenerTrabId(ManagerNomina _mn, string trabdediez, List<EmpresasAdmin> _lase, List<TrabajadoresAdmin> _lost)
        {
            if (string.IsNullOrEmpty(trabdediez.Trim()) == false)
            {
                // Buscar Empresa
                EmpresasAdmin _estaea = _lase.Find(x => x.Codigo == trabdediez.Substring(0, 6));
                if (_estaea != null)
                {
                    // Buscar Trabajador
                    TrabajadoresAdmin _estat = _lost.Find(x => x.Empresa == _estaea.Id
                                                            && x.Codigo == trabdediez.Substring(6, 4));
                    if (_estat != null)
                    {
                        return _estat;
                    }
                }
            }
            return null;
        }

        public List<MatriciPijama> ListaDistintosPijamaTrab(ManagerNomina _mn)
        {
            List<MatriciPijama> LosTopes = new List<MatriciPijama>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select distinct p_pijama.traba,p_pijama.trab_id " +
                             "from p_pijama " +
                             "where p_pijama.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        MatriciPijama ElTope = new MatriciPijama();
                        ElTope.Traba = Convert.ToString(reader["traba"]);
                        ElTope.TrabId = Convert.ToInt32(reader["trab_id"]);

                        LosTopes.Add(ElTope);
                    }
                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes.OrderBy(x => x.Traba).ThenBy(x => x.Numli).ToList();
        }
        #endregion

        #region Inserta en p_pijama
        public void CrearPijama(ManagerNomina _mn, List<CrystalImpimir> AIns)
        {
            string _liteains = ""; string _tipol = "";
            foreach (CrystalImpimir _cadalinea in AIns.OrderBy(x => x.Traba).ThenBy(x => x.Numli).ToList())
            {
                if (_cadalinea.Numli == 1)
                {
                    // El numero de linea 1 es a la vez cabecera y mes de enero
                    // Como cabecera le convierto el numli a cero
                    _liteains = "cabecera"; _tipol = "C";
                    this.InsertPijamaMeses(_mn, 0, _liteains, _cadalinea, _tipol);
                    // Ahora Enero
                    _liteains = "meses"; _tipol = "M";
                }
                else
                {
                    if (_cadalinea.Tipol == "S")
                    {
                        _liteains = "dias"; _tipol = "S";
                    }
                    else
                    {
                        if ((string.IsNullOrEmpty(_cadalinea.Cabe00) == false) &&
                            (_cadalinea.Cabe00.Contains("Ene") == true || _cadalinea.Cabe00.Contains("Feb") == true || _cadalinea.Cabe00.Contains("Mar") == true || _cadalinea.Cabe00.Contains("Abr") == true || _cadalinea.Cabe00.Contains("May") == true || _cadalinea.Cabe00.Contains("Jun") == true ||
                             _cadalinea.Cabe00.Contains("Jul") == true || _cadalinea.Cabe00.Contains("Ago") == true || _cadalinea.Cabe00.Contains("Sep") == true || _cadalinea.Cabe00.Contains("Oct") == true || _cadalinea.Cabe00.Contains("Nov") == true || _cadalinea.Cabe00.Contains("Dic") == true))
                        {
                            _liteains = "meses"; _tipol = "M";
                        }
                        else
                        {
                            if (_cadalinea.Tipol == "PP")
                            {
                                _liteains = _cadalinea.Piep1; _tipol = "PP";
                            }
                            else
                            {
                                if (_cadalinea.Cabe00 == "Raya")
                                {
                                    _liteains = "Raya"; _tipol = "-";
                                }
                                else
                                {
                                    if (_cadalinea.Cabe00 == "Acum")
                                    {
                                        _liteains = ""; _tipol = "MA";
                                    }
                                    else
                                    {
                                        if (_cadalinea.Cabe00 == "Tot.Sema")
                                        {
                                            _liteains = ""; _tipol = "SA";
                                        }
                                        else
                                        {
                                            if (_cadalinea.Cabe00 == "Total")
                                            {
                                                _liteains = ""; _tipol = "T";
                                            }
                                            else
                                            {
                                                if (_cadalinea.Cabe00 == "Final")
                                                {
                                                    _liteains = ""; _tipol = "F";
                                                }
                                                else
                                                {
                                                    _liteains = _cadalinea.Cabe00;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (_cadalinea.Numli > 1)
                {
                    this.InsertPijamaMeses(_mn, _cadalinea.Numli, _liteains, _cadalinea, _tipol);
                }
            }
        }

        public void BorradoPrevioPijama(ManagerNomina _mn, int EmpresaId, string Empleado)
        {
            List<EmpresasCP> _listaEmpresasCP = new EmpresasCP().ListaEmpresas(_mn);
            string _codigoempresa = "";

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "";

            // Todas las empresas
            if (EmpresaId == -1 && string.IsNullOrEmpty(Empleado))
            {
                Comando = "truncate table p_pijama";
            }
            // Una sola empresa
            if (EmpresaId > 0 && string.IsNullOrEmpty(Empleado))
            {
                _codigoempresa = _listaEmpresasCP.Find(x => x.Id == EmpresaId).Codigo;
                Comando = "delete from p_pijama " +
                          "where instalacion_id = ' " + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                          "and SUBSTRING(traba, 0, 7) = '" + _codigoempresa + "'";
            }
            // Un unico trabajador
            if (EmpresaId > 0 && string.IsNullOrEmpty(Empleado) == false)
            {
                Comando = "delete from p_pijama " +
                          "where instalacion_id = ' " + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                          "and SUBSTRING(traba, 7, 4)  = '" + Empleado + "'";
            }

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return;
        }

        public void InsertPijamaMeses(ManagerNomina _mn, int Numli, string tipo,
                                      CrystalImpimir AIns, string nuevotipol)
        {
            DateTime _fecha = new DateTime();
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "";
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();

            //if (tipo == "cabecera")
            //{
            //    // Borre previo de datos anteriores de Pijama del trabajador
            //    Comando = "delete from p_pijama " +
            //              "where instalacion_id = ' " + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
            //              "and traba = '" + AIns.Traba + "'";
            //    SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            //    EstaInst.ExecuteNonQuery();
            //}

            if (AIns.Cabe00 == "Tot.Sema")
            {
                AIns.Cabe00 = "";
            }
            AIns.Tipol = nuevotipol;
            _fecha = Convert.ToDateTime(AIns.Fecha);

            if (string.IsNullOrEmpty(AIns.Cabe01)) { AIns.Cabe01 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe02)) { AIns.Cabe02 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe03)) { AIns.Cabe03 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe04)) { AIns.Cabe04 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe05)) { AIns.Cabe05 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe06)) { AIns.Cabe06 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe07)) { AIns.Cabe07 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe08)) { AIns.Cabe08 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe09)) { AIns.Cabe09 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe10)) { AIns.Cabe10 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe11)) { AIns.Cabe11 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe12)) { AIns.Cabe12 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe13)) { AIns.Cabe13 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe14)) { AIns.Cabe14 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe15)) { AIns.Cabe15 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe16)) { AIns.Cabe16 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe17)) { AIns.Cabe17 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe18)) { AIns.Cabe18 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe19)) { AIns.Cabe19 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe20)) { AIns.Cabe20 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe21)) { AIns.Cabe21 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe22)) { AIns.Cabe22 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe23)) { AIns.Cabe23 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe24)) { AIns.Cabe24 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe25)) { AIns.Cabe25 = "null"; }
            if (string.IsNullOrEmpty(AIns.Cabe26)) { AIns.Cabe26 = "null"; }

            if (string.IsNullOrEmpty(AIns.Dias1)) { AIns.Dias1 = "null"; }
            if (string.IsNullOrEmpty(AIns.Dias2)) { AIns.Dias2 = "null"; }
            if (string.IsNullOrEmpty(AIns.Compensa)) { AIns.Compensa = "null"; }
            if (string.IsNullOrEmpty(AIns.NoRetri)) { AIns.NoRetri = "null"; }
            if (string.IsNullOrEmpty(AIns.Sflexdiaanterior)) { AIns.Sflexdiaanterior = "0"; }
            if (string.IsNullOrEmpty(AIns.DtoNominaDiaPropio)) { AIns.DtoNominaDiaPropio = "0"; }

            //try
            //{
            Comando = "insert into p_pijama " +
                      "(traba,numli,tipol,trab_id, " +
                      "cabe00,cabe01,cabe02,cabe03,cabe04,cabe05,cabe06,cabe07,cabe08,cabe09,cabe10,cabe11, " +
                      "cabe12,cabe13,cabe14,cabe15,cabe16,cabe17,cabe18,cabe19,cabe20,cabe21,cabe22, " +
                      "cabe23,cabe24,cabe25,cabe26, " +
                      "titul,emple,fecha,vacacion,opcional,minif,secci,calen,piep1,piep2, " +
                      "ccabe00,ccabe01,ccabe02,ccabe03,ccabe04,ccabe05,ccabe06,ccabe07,ccabe08,ccabe09,ccabe10,ccabe11, " +
                      "ccabe12,ccabe13,ccabe14,ccabe15,ccabe16,ccabe17,ccabe18,ccabe19,ccabe20,ccabe21,ccabe22, " +
                      "ccabe23,ccabe24,ccabe25,ccabe26, " +
                      "compensa,noretri,piep3,fechadia,sflexdiaanterior,dtonominadiapropio, " +
                      "instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                      "values ('" + AIns.Traba + "','" +
                      Numli + "','" +
                      AIns.Tipol + "','" +
                      AIns.TrabId + "','" +
                      AIns.Cabe00 + "','" +
                      AIns.Cabe01.Replace(",", ".") + "','" +
                      AIns.Cabe02.Replace(",", ".") + "','" +
                      AIns.Cabe03.Replace(",", ".") + "','" +
                      AIns.Cabe04.Replace(",", ".") + "','" +
                      AIns.Cabe05.Replace(",", ".") + "','" +
                      AIns.Cabe06.Replace(",", ".") + "','" +
                      AIns.Cabe07.Replace(",", ".") + "','" +
                      AIns.Cabe08.Replace(",", ".") + "','" +
                      AIns.Cabe09.Replace(",", ".") + "','" +
                      AIns.Cabe10.Replace(",", ".") + "','" +
                      AIns.Cabe11.Replace(",", ".") + "','" +
                      AIns.Cabe12.Replace(",", ".") + "','" +
                      AIns.Cabe13.Replace(",", ".") + "','" +
                      AIns.Cabe14.Replace(",", ".") + "','" +
                      AIns.Cabe15.Replace(",", ".") + "','" +
                      AIns.Cabe16.Replace(",", ".") + "','" +
                      AIns.Cabe17.Replace(",", ".") + "','" +
                      AIns.Cabe18.Replace(",", ".") + "','" +
                      AIns.Cabe19.Replace(",", ".") + "','" +
                      AIns.Cabe20.Replace(",", ".") + "','" +
                      AIns.Cabe21.Replace(",", ".") + "','" +
                      AIns.Cabe22.Replace(",", ".") + "','" +
                      AIns.Cabe23.Replace(",", ".") + "','" +
                      AIns.Cabe24.Replace(",", ".") + "','" +
                      AIns.Cabe25.Replace(",", ".") + "','" +
                      AIns.Cabe26.Replace(",", ".") + "','" +
                      AIns.Titul + "','" +
                      AIns.Emple + "','" +
                      AIns.Fecha + "','" +
                      AIns.Dias1.Replace(",", ".") + "','" +
                      AIns.Dias2.Replace(",", ".") + "','" +
                      AIns.Minif + "','" +
                      AIns.Secci + "','" +
                      AIns.Calen + "','" +
                      AIns.Piep1 + "','" +
                      AIns.Piep2 + "','" +
                      AIns.Ccabe00 + "','" +
                      AIns.Ccabe01 + "','" +
                      AIns.Ccabe02 + "','" +
                      AIns.Ccabe03 + "','" +
                      AIns.Ccabe04 + "','" +
                      AIns.Ccabe05 + "','" +
                      AIns.Ccabe06 + "','" +
                      AIns.Ccabe07 + "','" +
                      AIns.Ccabe08 + "','" +
                      AIns.Ccabe09 + "','" +
                      AIns.Ccabe10 + "','" +
                      AIns.Ccabe11 + "','" +
                      AIns.Ccabe12 + "','" +
                      AIns.Ccabe13 + "','" +
                      AIns.Ccabe14 + "','" +
                      AIns.Ccabe15 + "','" +
                      AIns.Ccabe16 + "','" +
                      AIns.Ccabe17 + "','" +
                      AIns.Ccabe18 + "','" +
                      AIns.Ccabe19 + "','" +
                      AIns.Ccabe20 + "','" +
                      AIns.Ccabe21 + "','" +
                      AIns.Ccabe22 + "','" +
                      AIns.Ccabe23 + "','" +
                      AIns.Ccabe24 + "','" +
                      AIns.Ccabe25 + "','" +
                      AIns.Ccabe26 + "','" +
                      AIns.Compensa.Replace(",", ".") + "','" +
                      AIns.NoRetri.Replace(",", ".") + "','" +
                      AIns.Piep3 + "','" +
                      _fecha + "','" +
                      AIns.Sflexdiaanterior.Replace(",", ".") + "','" +
                      AIns.DtoNominaDiaPropio.Replace(",", ".") + "','" +
                      _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                      _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                      _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                      _mn.login_datos.instalacion_datos.GrupoEstad + "')";
            Comando = Comando.Replace("'null'", "null");
            //}
            //catch
            //{

            //}
            Comando = Comando.Replace("'01/01/0001 0:00:00'", "null");
            SqlCommand EstaInst2 = new SqlCommand(Comando, Conexion);
            EstaInst2.ExecuteNonQuery();
            Conexion.Close();
            return;

        }
        #endregion

        #region generacion p_pijama
        public List<CrystalImpimir> GenerarPijama(ManagerNomina _mn,
                                                  int NumeroListado,
                                                  int EmpresaId,
                                                  string Emple,
                                                  string Ano,
                                                  string TipoMes, string DesdeMes, string HastaMes,
                                                  string DesdeF, string HastaF,
                                                  string[] Trabas,
                                                  DefinicionListadosCab _ElListadoCab,
                                                  List<DefinicionListadosLin> _ElListadoLin,
                                                  List<TrabajadoresCP> LosTrabajadoresCP,
                                                  List<PresenYPlanifCabecera> PresenciaYPlanificadoDelAno,
                                                  List<IncidenciaMesValor> LosDatosDePartida,
                                                  bool SoloBajas)
        {
            DefinicionListadosCab ElListadoCab = _ElListadoCab;
            List<DefinicionListadosLin> ElListadoLin = _ElListadoLin;

            List<EmpresasCP> ListaEmpresasCP = new EmpresasCP().ListaEmpresas(_mn);
            string _litwheretrabcp = "";
            //Emple = "0367";
            if (string.IsNullOrEmpty(Emple) == false)
            {
                _litwheretrabcp = " and c_trabajadores.empresa_id = '" + EmpresaId + "' " +
                                  " and c_trabajadores.codigo = RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + Emple + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") ";
            }
            List<TrabajadoresCP> ListaTrabajadoresCP = LosTrabajadoresCP; // new TrabajadoresCP().Get_ListaTrabajadores(_mn, _litwheretrabcp);
            List<Grupos> MaestroGrupos = new Grupos().ListaMaestroGrupos(_mn, "N");
            List<TurnosMaestros> MaestroTurnos = new TurnosMaestros().ListaTurnosMaestros(_mn, -1, "");
            List<LiquiUNegocio> MaestroUNegocio = new LiquiUNegocio().Listar(_mn, null);
            List<Incidencias> MaestroIncidencias = new Incidencias().Get_ListaIncidencias(_mn, -1, -1);
            List<Festivos> MaestroFestivos = new Festivos().ListaFestivos(_mn);

            // Obtener literal con las fechas y codigos de incidencia que no contabilizan
            // (ejemplo: Matrici 1a semana de enero -dia 1 entero y resto de la 1a semana la 41,43,81)
            string _litwherefechaexcluidas_codigos = new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'INCIDENCIAS_FECHASEXCLUIDAS_PIJAMA' ")[0].Valor;
            _litwherefechaexcluidas_codigos = _litwherefechaexcluidas_codigos.Replace("#", "'");

            HcoLin _accesohl = new HcoLin();
            MatriciPijama _accesopi = new MatriciPijama();
            int Pant_emp;
            string Pant_desdetra;
            string Pant_hastatra;
            string Pant_tipomes;
            string Pant_tipocale;
            int Pant_ano;
            int Pant_desdemes;
            int Pant_hastames;
            string Pant_desdefecha;
            string Pant_hastafecha;
            string Pant_historicooactual;
            bool Pant_soloactivos;
            bool Pant_solobajas;
            bool Pant_aplicarfechavalidez;
            string[] Pant_Trabas;

            Pant_emp = EmpresaId;
            Pant_tipomes = TipoMes;
            //Pant_tipocale = tipocale;
            Pant_ano = Convert.ToInt32(Ano);
            Pant_desdemes = Convert.ToInt32(DesdeMes);
            Pant_hastames = Convert.ToInt32(HastaMes);
            Pant_desdefecha = Convert.ToDateTime(DesdeF).ToShortDateString();
            Pant_hastafecha = Convert.ToDateTime(HastaF).ToShortDateString();
            Pant_historicooactual = "A";
            Pant_soloactivos = true;
            Pant_solobajas = false;
            if (SoloBajas)
            {
                Pant_soloactivos = false;
                Pant_solobajas = false;
            }

            Pant_aplicarfechavalidez = true;
            Pant_Trabas = Trabas;
            Pant_desdetra = "";
            Pant_hastatra = "";
            if (string.IsNullOrEmpty(Emple) == false)
            {
                Emple = Convert.ToInt32(Emple).ToString("D4");
                string TrabId = new TrabajadoresCP().GetIdTrabajador(_mn, EmpresaId, Emple).ToString();
                Pant_desdetra = TrabId;
                Pant_hastatra = TrabId;
            }
            else
            {
                Emple = "Todos";
            }

            int _mesCierreEmpresas = -1;
            DateTime _desdefecha = DateTime.MinValue;
            DateTime _hastafecha = DateTime.MinValue;
            DateTime _desdefechadiario = DateTime.MinValue;
            DateTime _hastafechadiario = DateTime.MinValue;
            DateTime _desdefechaeneroInicioAno = DateTime.MinValue;

            int _consecutivo = -1; int _semana = -1; string _diasem = ""; string _ultimonombredia = ""; int _contardias = 0;
            string _desgloseenlistado = "MT"; string _bazaerror = "";
            DateTime _inianocompensatorias = new DateTime(Pant_ano, 1, 1);
            string _ene = _mn.NombreMesCorto(_mn, 01);
            string _feb = _mn.NombreMesCorto(_mn, 02);
            string _mar = _mn.NombreMesCorto(_mn, 03);
            string _abr = _mn.NombreMesCorto(_mn, 04);
            string _may = _mn.NombreMesCorto(_mn, 05);
            string _jun = _mn.NombreMesCorto(_mn, 06);
            string _jul = _mn.NombreMesCorto(_mn, 07);
            string _ago = _mn.NombreMesCorto(_mn, 08);
            string _sep = _mn.NombreMesCorto(_mn, 09);
            string _oct = _mn.NombreMesCorto(_mn, 10);
            string _nov = _mn.NombreMesCorto(_mn, 11);
            string _dic = _mn.NombreMesCorto(_mn, 12);

            string _enel = _mn.NombreMes(_mn, 01);
            string _febl = _mn.NombreMes(_mn, 02);
            string _marl = _mn.NombreMes(_mn, 03);
            string _abrl = _mn.NombreMes(_mn, 04);
            string _mayl = _mn.NombreMes(_mn, 05);
            string _junl = _mn.NombreMes(_mn, 06);
            string _jull = _mn.NombreMes(_mn, 07);
            string _agol = _mn.NombreMes(_mn, 08);
            string _sepl = _mn.NombreMes(_mn, 09);
            string _octl = _mn.NombreMes(_mn, 10);
            string _novl = _mn.NombreMes(_mn, 11);
            string _dicl = _mn.NombreMes(_mn, 12);

            DateTime _hastaf = Convert.ToDateTime(Pant_hastafecha);

            string[] ArgsEne = _mn.MontaFechas(_mn, "C", _hastaf.Year, 01, 01, "N").Split(new Char[] { '|' });
            string[] ArgsFeb = _mn.MontaFechas(_mn, "C", _hastaf.Year, 02, 02, "N").Split(new Char[] { '|' });
            string[] ArgsMar = _mn.MontaFechas(_mn, "C", _hastaf.Year, 03, 03, "N").Split(new Char[] { '|' });
            string[] ArgsAbr = _mn.MontaFechas(_mn, "C", _hastaf.Year, 04, 04, "N").Split(new Char[] { '|' });
            string[] ArgsMay = _mn.MontaFechas(_mn, "C", _hastaf.Year, 05, 05, "N").Split(new Char[] { '|' });
            string[] ArgsJun = _mn.MontaFechas(_mn, "C", _hastaf.Year, 06, 06, "N").Split(new Char[] { '|' });
            string[] ArgsJul = _mn.MontaFechas(_mn, "C", _hastaf.Year, 07, 07, "N").Split(new Char[] { '|' });
            string[] ArgsAgo = _mn.MontaFechas(_mn, "C", _hastaf.Year, 08, 08, "N").Split(new Char[] { '|' });
            string[] ArgsSep = _mn.MontaFechas(_mn, "C", _hastaf.Year, 09, 09, "N").Split(new Char[] { '|' });
            string[] ArgsOct = _mn.MontaFechas(_mn, "C", _hastaf.Year, 10, 10, "N").Split(new Char[] { '|' });
            string[] ArgsNov = _mn.MontaFechas(_mn, "C", _hastaf.Year, 11, 11, "N").Split(new Char[] { '|' });
            string[] ArgsDic = _mn.MontaFechas(_mn, "C", _hastaf.Year, 12, 12, "N").Split(new Char[] { '|' });

            string[] ArgsDias = _mn.MontaFechas(_mn, "C", _hastaf.Year, _hastaf.Month, _hastaf.Month,"N").Split(new Char[] { '|' });
            _desdefechadiario = Convert.ToDateTime(ArgsDias[0]);
            _hastafechadiario = Convert.ToDateTime(ArgsDias[1]);
            _desdefechaeneroInicioAno = Convert.ToDateTime(ArgsEne[0]);

            DateTime _ultimaactualizada = ListaEmpresasCP[0].Fact;
            string[] _nuevovalorACFlex_y_DTOFlex;
            decimal acumACFlEXultimomes = 0; decimal acumACFLEXanter = 0;
            string _CabPijMiniF = "";
            string _CabPijSecc = ""; string _CabPijCalend = "";

            // por si enero empieza del 14/12 al 20/01 (perderia lo de arriba a la derecha)
            decimal _enero_MatriciSaldoIniOpcionales = 0;
            decimal _enero_MatriciSaldoIniVacaciones = 0;
            string _enero_MatriciCompensatorias = "";
            decimal _enero_MatriciNoRetribuidas = 0;
            string _enero_UnidadNegocioId = "";
            string _enero_CalendarioId = "";

            string _nombmestitulo = "";
            switch (_hastafechadiario.Month)
            {
                case 1: { _nombmestitulo = _enel; break; }
                case 2: { _nombmestitulo = _febl; break; }
                case 3: { _nombmestitulo = _marl; break; }
                case 4: { _nombmestitulo = _abrl; break; }
                case 5: { _nombmestitulo = _mayl; break; }
                case 6: { _nombmestitulo = _junl; break; }
                case 7: { _nombmestitulo = _jull; break; }
                case 8: { _nombmestitulo = _agol; break; }
                case 9: { _nombmestitulo = _sepl; break; }
                case 10: { _nombmestitulo = _octl; break; }
                case 11: { _nombmestitulo = _novl; break; }
                case 12: { _nombmestitulo = _dicl; break; }
            }
            string _CabPijTitulo = "Listado Resumen Mensual. " + _nombmestitulo.ToUpper() + ". Fechas: " + _desdefechadiario.ToShortDateString() + " al " + _hastafechadiario.ToShortDateString();

            decimal _AcumSFlexMes = 0; decimal _AcumSFlexMesTmp = 0; decimal _AcumSFlexIncioDias = 0;
            decimal _UltimoSFlexSemanal = 0; decimal _UltimoAcFlexDiario = 0;
            bool _primerdia = false;

            // Para no leer tantos datos de la select, se crea una lista
            // con las únicas incidencias que intervienen en el listado
            int _inc = 0;
            List<int> IncidenciasAListar = new List<int>();
            IncidenciasAListar.Add(51); // Añadir la 51, que no está como linea de listado definido
            foreach (DefinicionListadosLin _form in ElListadoLin)
            {
                //if (_form.Form != "I00")
                //{
                for (int i = 1; i < _form.Form.Length; i++)
                {
                    if (string.IsNullOrEmpty(_form.Form.Substring(i - 1, 1)))
                    {
                        break;
                    }
                    else
                    {
                        if (_form.Form.Substring(i - 1, 1) != "I" &&
                            _form.Form.Substring(i - 1, 1) != "N" &&
                            _form.Form.Substring(i - 1, 1) != "R" &&
                            _form.Form.Substring(i - 1, 1) != "Y")
                        {
                            continue;
                        }
                    }

                    if (_form.Form.Substring(i - 1, 1) == "I")
                    {
                        _inc = Convert.ToInt32(_form.Form.Substring(i, 2));
                        IncidenciasAListar.Add(_inc);
                    }
                }
                //}
            }

            DateTime _fechaapartirDtoFlx = new DateTime();
            try
            {
                _fechaapartirDtoFlx = Convert.ToDateTime(new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'PIJAMA_DTOFLEXIBLE' ")[0].Valor);
            }
            catch { _fechaapartirDtoFlx = DateTime.MinValue; }

            ///////////////////////////////////////////////////////////////////////////////////////////////////////////////
            // Obtener TODOS los datos del periodo de TODOS los trabajadores //////////////////////////////////////////////
            ///////////////////////////////////////////////////////////////////////////////////////////////////////////////
            int _meshastadatos = Convert.ToDateTime(Pant_hastafecha).Month;
            _meshastadatos = _meshastadatos - 1;
            List<IncidenciaMesValor> _losdatosano = new List<IncidenciaMesValor>();
            List<PersonalizadosRdo> _losrdosdespuesdeaplicarformulasmesesTODOS = new List<PersonalizadosRdo>();
            List<PersonalizadosRdo> _losrdosdespuesdeaplicarformulasdiasTODOS = new List<PersonalizadosRdo>();
            List<PersonalizadosRdoBIS> _losrdosMyD = new List<PersonalizadosRdoBIS>();
            List<PresenYPlanifCabecera> _lapresyplan = new List<PresenYPlanifCabecera>();

            _lapresyplan = PresenciaYPlanificadoDelAno;
            if (LosDatosDePartida == null)
            {
                _losdatosano = _accesohl.GetPersonalizadoDatosDePartida(_mn,
                             Pant_emp,                          // Desde-Hasta Empresa
                             Pant_desdetra, Pant_hastatra,      // Desde-Hasta Trabajador
                                                                //Pant_tipomes, Pant_ano, Pant_desdemes, Pant_hastames, // Tipo Mes DrpTiposMes.SelectedValue; Año Convert.ToInt32(DrpAnosArriba.SelectedValue); desde mes Convert.ToInt32(DrpDesdeMes.SelectedValue),; hasta mes Convert.ToInt32(DrpHastaMes.SelectedValue),
                                                                //Pant_desdefecha, Pant_hastafecha,  // Desde-Hasta Fecha

                             Pant_tipomes, Pant_ano, 1, 12, // Tipo Mes DrpTiposMes.SelectedValue; Año Convert.ToInt32(DrpAnosArriba.SelectedValue); desde mes Convert.ToInt32(DrpDesdeMes.SelectedValue),; hasta mes Convert.ToInt32(DrpHastaMes.SelectedValue),
                             //Para2019 "01/01/" + Pant_ano, _hastafechadiario.ToString(),  // Desde-Hasta Fecha
                             _desdefechaeneroInicioAno.ToString(),  _hastafechadiario.ToString(),
                             //Para2020 _desdefechadiario.ToString(), _hastafechadiario.ToString(),  // Desde-Hasta Fecha
                             Pant_historicooactual,             // Secciones Históricas ó Actuales
                             Pant_soloactivos,                  // Sólo activos
                             Pant_solobajas,                    // Sólo bajas
                             false,                             // Formato Plantilla (sólo ZFPamplona a true)
                             Pant_aplicarfechavalidez,          // Aplicar fecha de válidez en listados
                             Pant_Trabas,                       // Trabajadores
                             IncidenciasAListar,                // La select leera sólo las incidencias de esta lista (als que intervienen en el listado elejido)  
                             "TR-PijamaMatrici",                // TR=> el siguiente campo es un código de trabajador; S1-S2-S3-S4=> el siguiente campo es un código de grupo 1-2-3-4
                             Emple,                             // Vacío ó un código de Seccón ó un código de Trabajador 
                             ElListadoLin.Where(x => x.Form.Contains("Y")).Count(),
                             ListaTrabajadoresCP,
                             MaestroIncidencias,
                             //" and p_hcocab.stat <> 'X' and p_hcolin.vali in ('S','A') ");
                             "  and ((c_incidencias.codigo = 99) or " +
                                   "(c_incidencias.codigo <> 99 and p_hcolin.vali in ('S', 'A'))) " +
                             _litwherefechaexcluidas_codigos,
                             "N");
            }
            else
            {
                _losdatosano = LosDatosDePartida;
            }
            //// Borrar 81-Amortizadas, 41-Opcionales y 43-Vacaciones la 1ª semana del año
            //(from cadauno in _losdatosano.FindAll(x => ((x.Fech >= _fechadesdeexcluidaenero && 
            //                                             x.Fech <= _fechahastaexcluidaenero) &&
            //                                            (x.IncidenciaCodigo == 41 || x.IncidenciaCodigo == 43 || x.IncidenciaCodigo == 81)))
            // select cadauno).ToList().ForEach((cadauno) =>
            // {
            //     cadauno.Valor = 0; cadauno.ValorMinutos = 0;
            // });

            // Forzar a negativo la 55-Ausencia Lboral No Retibuida (columna DTOAUS) 
            (from cadauno in _losdatosano.FindAll(x => x.IncidenciaCodigo == 55)
             select cadauno).ToList().ForEach((cadauno) =>
             {
                 cadauno.Valor = cadauno.Valor * -1; cadauno.ValorMinutos = cadauno.ValorMinutos * -1;
             });

            // Forzar a negativo la 54-Descuento en nomina (columna DTOFLX)
            (from cadauno in _losdatosano.FindAll(x => x.IncidenciaCodigo == 54)
             select cadauno).ToList().ForEach((cadauno) =>
             {
                 cadauno.Valor = cadauno.Valor; cadauno.ValorMinutos = cadauno.ValorMinutos;
             });

            // Aprovechar esta lista y en el elemento 0 de cada trabajador poner
            // 95-Saldo Inicial de Vacaciones y 97-Saldo Inicial de Opcionales y 51-Compensacion de Jornada
            // 92-Saldo Inicial de Compensatorias año actual
            decimal _esteeselsaldo67 = -1; decimal _esteeselsaldo69 = -1; decimal _esteeselsaldo92 = -1;
            var lostrabP = _losdatosano.GroupBy(x => new { x.TrabajadorId }).Select(group => group.First()).ToList();
            foreach (IncidenciaMesValor _esta in lostrabP.OrderBy(x => x.TrabajadorId))
            {
                if (_esta.TrabajadorId == 636)
                {

                }

                TrabajadoresCP _enlafichadeltrab = ListaTrabajadoresCP.Find(X => X.Trab_id == _esta.TrabajadorId);
                // Id=67 es 95-Saldo Inicial de Vacaciones
                if (_enlafichadeltrab.Coi1 == 67) { _esteeselsaldo67 = _enlafichadeltrab.Aci1; }
                if (_enlafichadeltrab.Coi2 == 67) { _esteeselsaldo67 = _enlafichadeltrab.Aci2; }
                if (_enlafichadeltrab.Coi3 == 67) { _esteeselsaldo67 = _enlafichadeltrab.Aci3; }
                if (_enlafichadeltrab.Coi4 == 67) { _esteeselsaldo67 = _enlafichadeltrab.Aci4; }
                if (_enlafichadeltrab.Coi5 == 67) { _esteeselsaldo67 = _enlafichadeltrab.Aci5; }
                if (_enlafichadeltrab.Coi6 == 67) { _esteeselsaldo67 = _enlafichadeltrab.Aci6; }
                if (_enlafichadeltrab.Coi7 == 67) { _esteeselsaldo67 = _enlafichadeltrab.Aci7; }
                if (_enlafichadeltrab.Coi8 == 67) { _esteeselsaldo67 = _enlafichadeltrab.Aci8; }
                if (_enlafichadeltrab.Coi9 == 67) { _esteeselsaldo67 = _enlafichadeltrab.Aci9; }
                if (_enlafichadeltrab.Coi0 == 67) { _esteeselsaldo67 = _enlafichadeltrab.Aci0; }
                // Id=69 es 97-Saldo Inicial de Opcionales
                if (_enlafichadeltrab.Coi1 == 69) { _esteeselsaldo69 = _enlafichadeltrab.Aci1; }
                if (_enlafichadeltrab.Coi2 == 69) { _esteeselsaldo69 = _enlafichadeltrab.Aci2; }
                if (_enlafichadeltrab.Coi3 == 69) { _esteeselsaldo69 = _enlafichadeltrab.Aci3; }
                if (_enlafichadeltrab.Coi4 == 69) { _esteeselsaldo69 = _enlafichadeltrab.Aci4; }
                if (_enlafichadeltrab.Coi5 == 69) { _esteeselsaldo69 = _enlafichadeltrab.Aci5; }
                if (_enlafichadeltrab.Coi6 == 69) { _esteeselsaldo69 = _enlafichadeltrab.Aci6; }
                if (_enlafichadeltrab.Coi7 == 69) { _esteeselsaldo69 = _enlafichadeltrab.Aci7; }
                if (_enlafichadeltrab.Coi8 == 69) { _esteeselsaldo69 = _enlafichadeltrab.Aci8; }
                if (_enlafichadeltrab.Coi9 == 69) { _esteeselsaldo69 = _enlafichadeltrab.Aci9; }
                if (_enlafichadeltrab.Coi0 == 69) { _esteeselsaldo69 = _enlafichadeltrab.Aci0; }
                // Id=87 es 92-*** COMPENSAT. año actual
                if (_enlafichadeltrab.Coi1 == 87) { _esteeselsaldo92 = _enlafichadeltrab.Aci1; }
                if (_enlafichadeltrab.Coi2 == 87) { _esteeselsaldo92 = _enlafichadeltrab.Aci2; }
                if (_enlafichadeltrab.Coi3 == 87) { _esteeselsaldo92 = _enlafichadeltrab.Aci3; }
                if (_enlafichadeltrab.Coi4 == 87) { _esteeselsaldo92 = _enlafichadeltrab.Aci4; }
                if (_enlafichadeltrab.Coi5 == 87) { _esteeselsaldo92 = _enlafichadeltrab.Aci5; }
                if (_enlafichadeltrab.Coi6 == 87) { _esteeselsaldo92 = _enlafichadeltrab.Aci6; }
                if (_enlafichadeltrab.Coi7 == 87) { _esteeselsaldo92 = _enlafichadeltrab.Aci7; }
                if (_enlafichadeltrab.Coi8 == 87) { _esteeselsaldo92 = _enlafichadeltrab.Aci8; }
                if (_enlafichadeltrab.Coi9 == 87) { _esteeselsaldo92 = _enlafichadeltrab.Aci9; }
                if (_enlafichadeltrab.Coi0 == 87) { _esteeselsaldo92 = _enlafichadeltrab.Aci0; }

                _esta.MatriciSaldoInicialVacacionesFichaTranCodigo67 = _esteeselsaldo67;
                _esta.MatriciSaldoInicialOpcionalesFichaTranCodigo69 = _esteeselsaldo69;

                List<IncidenciaMesValor> _paraesto = _losdatosano.FindAll(x => x.TrabajadorId == _esta.TrabajadorId);

                // Id=31 es 51-Compensación de Jornada. Solo si saldo inicial es <> 0
                _esta.MatriciCompensatorias = "";
                if (_esteeselsaldo92 != 0)
                {
                    decimal _comp = _paraesto.Where(x => ((x.Fech >= _inianocompensatorias &&
                                                           x.Fech <= _hastafechadiario) &&
                                                           x.IncidenciaCodigo == 51)).Sum(x => x.Valor);
                    //_comp = Math.Round((_comp / 60 / 8), 2);
                    _esta.MatriciCompensatorias = _comp + " de " + _esteeselsaldo92; // + vmn.Convertir_MinutosDecAFormatoInt(_esta.MatriciCompensatorias);
                }

                // Id=30 es 50-Permiso No Retribuido
                _esta.MatriciNoRetribuidas = _paraesto.Where(x => ((x.Fech >= _desdefechadiario &&
                                                                    x.Fech <= _hastafechadiario) &&
                                                                    x.IncidenciaCodigo == 50)).Sum(x => x.Valor);
                _esta.MatriciNoRetribuidas = _mn.Convertir_MinutosIntAFormatoDecimal(_esta.MatriciNoRetribuidas);
            }

            //DateTime _ultimodomingo = new HcoCab().UltimaFechaActualizada(_mn, ListaEmpresasCP[0].Id, -1);

            ///////////////////////////////////////////////////////////////////////////////////////////////////////////////
            // Cada Trabajador 
            ///////////////////////////////////////////////////////////////////////////////////////////////////////////////
            List<IncidenciaMesValor> distintostrabas = new List<IncidenciaMesValor>();
            distintostrabas = _losdatosano.GroupBy(x => new { x.TrabajadorId }).Select(group => group.First()).ToList();
            //try
            //{
            //List<TrabajadoresCP> _estos = new TrabajadoresCP().Get_ListaTrabajadores(_mn, _litwhere);
            foreach (IncidenciaMesValor _trleido in distintostrabas)
            {
                TrabajadoresCP _tr = ListaTrabajadoresCP.Find(X => X.Trab_id == _trleido.TrabajadorId);

                _ultimaactualizada = ListaEmpresasCP.Find(x => x.Id == _tr.Empresa).Fact;

                _bazaerror = _tr.CodigoEmpresa + " " + _tr.CodigoTrabajador;
                if (_bazaerror == "001002 0367")
                {

                }

                List<IncidenciaMesValor> _soloestetrab = _losdatosano.FindAll(x => x.TrabajadorId == _tr.Trab_id);
                List<PresenYPlanifCabecera> _soloestetrabpresyplan = _lapresyplan.FindAll(x => x.Trab_Id == _tr.Trab_id).OrderBy(x => x.Fecha).ToList();
                _CabPijMiniF = MaestroUNegocio.Find(x => x.Id == _tr.Unli).Nombre;
                _CabPijSecc = MaestroGrupos.Find(x => x.Identificador == _tr.Div1).Codigo + " " +
                              MaestroGrupos.Find(x => x.Identificador == _tr.Div1).Nombre;
                _CabPijCalend = Convert.ToString(MaestroTurnos.Find(x => x.Id == _tr.Cale).Codigo) + " " +
                                MaestroTurnos.Find(x => x.Id == _tr.Cale).Nombre;
                _AcumSFlexMes = 0;
                _AcumSFlexMesTmp = 0;
                _UltimoSFlexSemanal = 0;
                _UltimoAcFlexDiario = 0;
                _consecutivo = 1;
                acumACFlEXultimomes = 0;
                ///////////////////////////////////////////////////////////////////////////////////////////////////////////////
                // Mes a mes
                ///////////////////////////////////////////////////////////////////////////////////////////////////////////////
                List<PersonalizadosRdo> _losrdosdespuesdeaplicarformulasmeses = new List<PersonalizadosRdo>();
                // Si ha elegido solo Enero no debe entrar aqui
                for (int _mes = 1; _mes <= (_hastafechadiario.Month - 1); _mes = _mes + 1)
                {
                    _bazaerror = _tr.CodigoEmpresa + " " + _tr.CodigoTrabajador + " Mes " + _mes;

                    switch (_mes)
                    {
                        case 01: { _desdefecha = Convert.ToDateTime(ArgsEne[0]); _hastafecha = Convert.ToDateTime(ArgsEne[1]); break; }
                        case 02: { _desdefecha = Convert.ToDateTime(ArgsFeb[0]); _hastafecha = Convert.ToDateTime(ArgsFeb[1]); break; }
                        case 03: { _desdefecha = Convert.ToDateTime(ArgsMar[0]); _hastafecha = Convert.ToDateTime(ArgsMar[1]); break; }
                        case 04: { _desdefecha = Convert.ToDateTime(ArgsAbr[0]); _hastafecha = Convert.ToDateTime(ArgsAbr[1]); break; }
                        case 05: { _desdefecha = Convert.ToDateTime(ArgsMay[0]); _hastafecha = Convert.ToDateTime(ArgsMay[1]); break; }
                        case 06: { _desdefecha = Convert.ToDateTime(ArgsJun[0]); _hastafecha = Convert.ToDateTime(ArgsJun[1]); break; }
                        case 07: { _desdefecha = Convert.ToDateTime(ArgsJul[0]); _hastafecha = Convert.ToDateTime(ArgsJul[1]); break; }
                        case 08: { _desdefecha = Convert.ToDateTime(ArgsAgo[0]); _hastafecha = Convert.ToDateTime(ArgsAgo[1]); break; }
                        case 09: { _desdefecha = Convert.ToDateTime(ArgsSep[0]); _hastafecha = Convert.ToDateTime(ArgsSep[1]); break; }
                        case 10: { _desdefecha = Convert.ToDateTime(ArgsOct[0]); _hastafecha = Convert.ToDateTime(ArgsOct[1]); break; }
                        case 11: { _desdefecha = Convert.ToDateTime(ArgsNov[0]); _hastafecha = Convert.ToDateTime(ArgsNov[1]); break; }
                        case 12: { _desdefecha = Convert.ToDateTime(ArgsDic[0]); _hastafecha = Convert.ToDateTime(ArgsDic[1]); break; }
                    }
                    _mesCierreEmpresas = _hastafecha.Month;

                    // 'Fabricar' las columnas del listado (acumula suma de incidencias por columnas)
                    // segun los datos leidos
                    _losrdosdespuesdeaplicarformulasmeses = _accesohl.GetPersonalizadosMontarResumen(_mn,
                                                                             _soloestetrab,
                                                                             _soloestetrabpresyplan,
                                                                             ElListadoCab,
                                                                             ElListadoLin,
                                                                             IncidenciasAListar,
                                                                             "S", // Sí agrupar por meses
                                                                             _desgloseenlistado, // Agrupar datos por trab o secc/mes
                                                                             null,  // No buaca ninguna seccion ni trabajador
                                                                             _desdefecha,
                                                                             _hastafecha,
                                                                             _mesCierreEmpresas,
                                                                             ListaTrabajadoresCP,
                                                                             null, false);
                    if (_losrdosdespuesdeaplicarformulasmeses.Count > 0)
                    {
                        // En este calculo mes a mes tambien hay que calcular Saldo Flexible por semana
                        _AcumSFlexMesTmp = _accesopi.SaldoFlexiblePorSemana(_mn, _desdefecha, _hastafecha, _soloestetrab.FindAll(x => x.IncidenciaCodigo == 99).ToList(), _AcumSFlexMes, _fechaapartirDtoFlx);
                        _AcumSFlexMes = _AcumSFlexMesTmp;
                        // Guardo el ultimo calculado. Los días mas adelante van a empezar por el valor de este ultimo mes, no por el sumatorio
                        _AcumSFlexIncioDias = _AcumSFlexMesTmp;
                        _losrdosdespuesdeaplicarformulasmeses[0].Valor13 = _AcumSFlexMesTmp;

                        //if (_AcumSFlexMes <= -240) // Si es menos de -4 horas poner este -4
                        //{
                        //    _losrdosdespuesdeaplicarformulasmeses[0].Valor13 = -240;
                        //    _AcumSFlexMes = -240;
                        //    _AcumSFlexIncioDias = -240;
                        //}

                        if (_AcumSFlexMes >= 240) // Si es más de 4 horas poner este 4
                        {
                            _losrdosdespuesdeaplicarformulasmeses[0].Valor13 = 240;
                            _AcumSFlexMes = 240;
                            _AcumSFlexIncioDias = 240;
                        }

                        acumACFlEXultimomes = _AcumSFlexIncioDias;

                        // Columna 10 (66-Horas Extras a Disfrutar) Empresa 3 pago por 1.25 o 1.75
                        if (_losrdosdespuesdeaplicarformulasmeses[0].Empresa == "001003" &&
                            _losrdosdespuesdeaplicarformulasmeses[0].Valor10 > 1)
                        {
                            _losrdosdespuesdeaplicarformulasmeses[0].Valor10 = _accesopi.RedondeoPara001003(_mn, _desdefecha, _hastafecha, _soloestetrab, MaestroFestivos);
                            _losrdosdespuesdeaplicarformulasmeses[0].Valor10 = _mn.Convertir_MinutosDecAFormatoInt(_losrdosdespuesdeaplicarformulasmeses[0].Valor10);
                        }

                        // Para cabecera Pijama
                        _losrdosdespuesdeaplicarformulasmeses[0].MatriciSaldoIniOpcionales = _soloestetrab[0].MatriciSaldoInicialOpcionalesFichaTranCodigo69;
                        _losrdosdespuesdeaplicarformulasmeses[0].MatriciSaldoIniVacaciones = _soloestetrab[0].MatriciSaldoInicialVacacionesFichaTranCodigo67;
                        _losrdosdespuesdeaplicarformulasmeses[0].MatriciCompensatorias = _soloestetrab[0].MatriciCompensatorias;
                        _losrdosdespuesdeaplicarformulasmeses[0].MatriciNoRetribuidas = _soloestetrab[0].MatriciNoRetribuidas;
                        _losrdosdespuesdeaplicarformulasmeses[0].Mes = _mes;
                        _losrdosdespuesdeaplicarformulasmeses[0].Consecutivo = _consecutivo;
                        _losrdosdespuesdeaplicarformulasmeses[0].UnidadNegocioId = _CabPijMiniF;
                        _losrdosdespuesdeaplicarformulasmeses[0].CalendarioId = _CabPijCalend;
                        _losrdosdespuesdeaplicarformulasmesesTODOS.Add(_losrdosdespuesdeaplicarformulasmeses[0]);
                    }
                    else
                    {
                        // Si no ha encontardo datos para este mes, crea uno vacio
                        PersonalizadosRdo _alta = new PersonalizadosRdo();
                        _alta.Trab_Id = _tr.Trab_id;
                        _alta.CodTrab = _tr.Codigo;
                        _alta.Mes = _mes;
                        _alta.Consecutivo = _consecutivo;
                        _alta.Empresa = _tr.CodigoEmpresa;
                        _alta.CodigoTrab = _tr.CodigoEmpresaYTrabajador;
                        _alta.NombreTrab = _tr.ApellidosyNombre;
                        _alta.DecimalHora = "S";

                        _alta.RazonSocial = _tr.RazonSocial;
                        _alta.Div1 = MaestroGrupos.Find(x => x.Identificador == _tr.Div1).Codigo;
                        _alta.NomDiv1 = MaestroGrupos.Find(x => x.Identificador == _tr.Div1).Nombre;
                        _alta.Div2 = "000000";
                        _alta.NomDiv2 = "";
                        _alta.Div3 = "000000";
                        _alta.NomDiv3 = "";
                        _alta.Div4 = "000000";
                        _alta.NomDiv4 = "";
                        _alta.Turno = Convert.ToString(MaestroTurnos.Find(x => x.Id == _tr.Cale).Codigo);
                        _alta.NomCale = MaestroTurnos.Find(x => x.Id == _tr.Cale).Nombre;
                        _alta.UnidadNegocioId = _CabPijMiniF;
                        _alta.CalendarioId = _CabPijCalend;

                        _alta.Valor01 = 0; _alta.Valor02 = 0; _alta.Valor03 = 0; _alta.Valor04 = 0;
                        _alta.Valor05 = 0; _alta.Valor06 = 0; _alta.Valor07 = 0; _alta.Valor08 = 0;
                        _alta.Valor09 = 0; _alta.Valor10 = 0; _alta.Valor11 = 0; _alta.Valor12 = 0;
                        _alta.Valor13 = 0; _alta.Valor14 = 0; _alta.Valor15 = 0; _alta.Valor16 = 0;
                        _alta.Valor17 = 0; _alta.Valor18 = 0; _alta.Valor19 = 0; _alta.Valor20 = 0;
                        _alta.Valor21 = 0; _alta.Valor22 = 0; _alta.Valor23 = 0; _alta.Valor24 = 0;
                        _alta.Valor25 = 0; _alta.Valor26 = 0; _alta.Valor27 = 0; _alta.Valor28 = 0;
                        _alta.Valor29 = 0; _alta.Valor30 = 0;

                        switch (_mes)
                        {
                            case 01: { _alta.NombMesCorto = _ene; break; }
                            case 02: { _alta.NombMesCorto = _feb; break; }
                            case 03: { _alta.NombMesCorto = _mar; break; }
                            case 04: { _alta.NombMesCorto = _abr; break; }
                            case 05: { _alta.NombMesCorto = _may; break; }
                            case 06: { _alta.NombMesCorto = _jun; break; }
                            case 07: { _alta.NombMesCorto = _jul; break; }
                            case 08: { _alta.NombMesCorto = _ago; break; }
                            case 09: { _alta.NombMesCorto = _sep; break; }
                            case 10: { _alta.NombMesCorto = _oct; break; }
                            case 11: { _alta.NombMesCorto = _nov; break; }
                            case 12: { _alta.NombMesCorto = _dic; break; }
                        }

                        //// Columna SFLEX. Si es menos de -4 horas poner este -4
                        //if (_AcumSFlexMes <= -240)
                        //{
                        //    _alta.Valor13 = -240;
                        //    _AcumSFlexMes = -240;
                        //    _AcumSFlexIncioDias = -240;
                        //}

                        // Columna ACFLEX Suma del periodo
                        _alta.Valor14 = _soloestetrab.FindAll(x => x.Mes == _mes &&
                                                                   x.IncidenciaCodigo == 99).Sum(x => x.Valor);
                        acumACFlEXultimomes = _alta.Valor14;

                        // Columna 10 (66-Horas Extras a Disfrutar) Empresa 3 pago por 1.25 o 1.75
                        if (_alta.Empresa == "001003" &&
                            _alta.Valor10 > 1)
                        {
                            _alta.Valor10 = _accesopi.RedondeoPara001003(_mn, Convert.ToDateTime(Pant_desdefecha), Convert.ToDateTime(Pant_hastafecha), _soloestetrab, MaestroFestivos);
                            _alta.Valor10 = _mn.Convertir_MinutosDecAFormatoInt(_losrdosdespuesdeaplicarformulasmeses[0].Valor10);
                        }

                        _alta.TipoLinea = "M";
                        // Para cabecera Pijama
                        _losrdosdespuesdeaplicarformulasmeses[0].MatriciSaldoIniOpcionales = _soloestetrab[0].MatriciSaldoInicialOpcionalesFichaTranCodigo69;
                        _losrdosdespuesdeaplicarformulasmeses[0].MatriciSaldoIniVacaciones = _soloestetrab[0].MatriciSaldoInicialVacacionesFichaTranCodigo67;
                        _losrdosdespuesdeaplicarformulasmeses[0].MatriciCompensatorias = _soloestetrab[0].MatriciCompensatorias;
                        _losrdosdespuesdeaplicarformulasmeses[0].MatriciNoRetribuidas = _soloestetrab[0].MatriciNoRetribuidas;
                        _losrdosdespuesdeaplicarformulasmeses[0].Mes = _mes;
                        _losrdosdespuesdeaplicarformulasmeses[0].Consecutivo = _consecutivo;
                        _losrdosdespuesdeaplicarformulasmeses[0].UnidadNegocioId = _CabPijMiniF;
                        _losrdosdespuesdeaplicarformulasmeses[0].CalendarioId = _CabPijCalend;
                        _losrdosdespuesdeaplicarformulasmesesTODOS.Add(_alta);
                    }
                    _consecutivo = _consecutivo + 1;
                } // fin de los meses
                _enero_MatriciSaldoIniOpcionales = _soloestetrab[0].MatriciSaldoInicialOpcionalesFichaTranCodigo69;
                _enero_MatriciSaldoIniVacaciones = _soloestetrab[0].MatriciSaldoInicialVacacionesFichaTranCodigo67;
                _enero_MatriciCompensatorias = _soloestetrab[0].MatriciCompensatorias;
                _enero_MatriciNoRetribuidas = _soloestetrab[0].MatriciNoRetribuidas;
                _enero_UnidadNegocioId = _CabPijMiniF;
                _enero_CalendarioId = _CabPijCalend;

                // Previo al proceso dia a dis, poner a todos mes 99 para que GetPersonalizadosMontarResumen 
                // haga tratamiento por dias en vez de meses
                (from cadauno in _soloestetrab select cadauno).ToList().ForEach((cadauno) =>
                {
                    cadauno.Mes = 99;
                });

                acumACFLEXanter = acumACFlEXultimomes;
                _primerdia = true;
                ///////////////////////////////////////////////////////////////////////////////////////////////////////////////
                // Ahora día a dia
                ///////////////////////////////////////////////////////////////////////////////////////////////////////////////
                List<PersonalizadosRdo> _losrdosdespuesdeaplicarformulasdiario = new List<PersonalizadosRdo>();
                //for (DateTime _fecha = _desdefechadiario; _fecha <= _hastafechadiario; _fecha = _fecha.AddDays(1.0))
                for (DateTime _fecha = Convert.ToDateTime(Pant_desdefecha); _fecha <= Convert.ToDateTime(Pant_hastafecha); _fecha = _fecha.AddDays(1.0))
                {
                    _bazaerror = _tr.CodigoEmpresa + " " + _tr.CodigoTrabajador + " Dia " + _fecha;
                    if (_fecha > _ultimaactualizada)
                    {
                        break;
                    }

                    // A fecha 1 de enero se inicializa el Ac.Flex
                    if (_fecha.Month == 1 && _fecha.Day == 1)
                    {
                        acumACFLEXanter = 0;
                    }

                    _semana = _mn.GetIso8601WeekOfYear(_fecha);
                    _diasem = _mn.NombreDiaCorto(_mn, Convert.ToInt32(_fecha.DayOfWeek));

                    // 'Fabricar' las columnas del listado (acumula suma de incidencias por columnas)
                    // segun los datos leidos
                    List<IncidenciaMesValor> _soloestetrabdiario = _soloestetrab.FindAll(x => x.TrabajadorId == _tr.Trab_id && x.Fech == _fecha);
                    List<PresenYPlanifCabecera> _soloestetrabdiariopresyplan = _soloestetrabpresyplan.FindAll(x => x.Trab_Id == _tr.Trab_id && x.Fecha == _fecha);
                    //List<PresenYPlanifCabecera> _soloestetrabdiariopresyplan = _lapresyplan.FindAll(x => x.Trab_Id == _tr.Trab_id && x.Fecha == _fecha);

                    if (_soloestetrabdiariopresyplan.Count > 0) // Si o tiene datos es que ese dia esta estatus X
                    {
                        List<PersonalizadosRdo> _este = _accesohl.GetPersonalizadosMontarResumen(_mn,
                                                                                     _soloestetrabdiario,
                                                                                     _soloestetrabdiariopresyplan,
                                                                                     ElListadoCab,
                                                                                     ElListadoLin,
                                                                                     IncidenciasAListar,
                                                                                     "N", // Sí agrupar por meses
                                                                                     _desgloseenlistado, // Agrupar datos por trab o secc/mes
                                                                                     null, // No busca ninguna seccion ni trabajador// Aunque no haya dato, se crea la línea vacía
                                                                                     _fecha,
                                                                                     _fecha, -1,
                                                                                     ListaTrabajadoresCP,
                                                                                     null, false);


                        if (_este.Count > 0)
                        {
                            _este[0].NombMesCorto = _semana + " " + _diasem + " " + _fecha.Day;
                            _este[0].NomDiv4 = _semana + " " + _diasem + " " + _fecha.Day;
                            _este[0].TipoLinea = "S";
                            _este[0].Consecutivo = _consecutivo;
                            _este[0].Mes = _consecutivo;
                            _este[0].NombreTrab = _este[0].NombreTrab.ToUpper();
                            _este[0].UnidadNegocioId = _CabPijMiniF;
                            _este[0].CalendarioId = _CabPijCalend;
                            _este[0].Fecha = _fecha;
                            _este[0].SFlexDiaAnterior = _mn.Convertir_MinutosIntAFormatoDecimal(acumACFLEXanter);

                            // Empresa 3 pago por 1.25 o 1.75 para la 66-Horas Extras a Disfrutar (columna 10)
                            if (_este[0].Empresa == "001003" &&
                                _este[0].Valor10 > 1)
                            {
                                _este[0].Valor10 = _accesopi.RedondeoPara001003(_mn, _fecha, _fecha, _soloestetrab, MaestroFestivos);
                                _este[0].Valor10 = _mn.Convertir_MinutosDecAFormatoInt(_este[0].Valor10);
                            }

                            // Columna ACFLEX es desde el 01 de Enero hasta el dia anterior
                            _este[0].Valor14 = _soloestetrab.FindAll(x => x.TrabajadorId == _tr.Trab_id &&
                                                                          x.IncidenciaCodigo == 99 &&
                                                                          x.Fech == _fecha.AddDays(-1)).Sum(x => x.Valor);

                            // Modificacion valores ACFLEX y DTOFLX
                            _nuevovalorACFlex_y_DTOFlex = CambiarValor_a_ACFLEX_y_NuevoValor_a_DTOFLEX(_mn,
                                                         _este[0].Valor13, // SFlex
                                                         _primerdia,
                                                         acumACFlEXultimomes,
                                                         acumACFLEXanter,
                                                         _fecha,
                                                         _fechaapartirDtoFlx).Split(new Char[] { '|' });
                            _este[0].Valor14 = Convert.ToDecimal(_nuevovalorACFlex_y_DTOFlex[0]);
                            _este[0].Valor15 = Convert.ToDecimal(_nuevovalorACFlex_y_DTOFlex[1]);
                            _este[0].DtoNominaDiaPropio = _este[0].Valor15;
                            acumACFLEXanter = Convert.ToDecimal(_nuevovalorACFlex_y_DTOFlex[2]);

                            // Si el dia es Domingo, columna SaldoFlexible solo los domingos
                            if (Convert.ToInt32(_fecha.DayOfWeek) == 0 || _fecha == _ultimaactualizada) // _ultimodomingo)
                            {
                                //_AcumSFlexMesTmp = _accesopi.SaldoFlexiblePorSemana(_mn, _fecha, _fecha, _soloestetrab.FindAll(x => x.IncidenciaCodigo == 99).ToList(), _AcumSFlexIncioDias);
                                //_AcumSFlexIncioDias = _AcumSFlexMesTmp;

                                _AcumSFlexMesTmp = acumACFLEXanter;
                                _AcumSFlexIncioDias = acumACFLEXanter;

                                _este[0].AcumuladoParaDomigoSoloMatrici = _AcumSFlexMesTmp;
                                //if (_este[0].AcumuladoParaDomigoSoloMatrici < -240)
                                //{
                                //    _este[0].AcumuladoParaDomigoSoloMatrici = -240;
                                //}
                                if (_este[0].AcumuladoParaDomigoSoloMatrici > 240)
                                {
                                    _este[0].AcumuladoParaDomigoSoloMatrici = 240;
                                }
                                acumACFLEXanter = _este[0].AcumuladoParaDomigoSoloMatrici;
                            }
                            _losrdosdespuesdeaplicarformulasdiario.Add(_este[0]);
                            _losrdosdespuesdeaplicarformulasdiasTODOS.Add(_este[0]);
                        }
                        else
                        {
                            PersonalizadosRdo _alta = new PersonalizadosRdo();
                            _alta.Trab_Id = _tr.Trab_id;
                            _alta.CodTrab = _tr.Codigo;
                            _alta.Mes = 99;
                            _alta.Consecutivo = _consecutivo;

                            _alta.Empresa = _tr.CodigoEmpresa;
                            _alta.CodigoTrab = _tr.CodigoEmpresaYTrabajador;
                            _alta.NombreTrab = _tr.ApellidosyNombre;
                            _alta.DecimalHora = "S";

                            _alta.RazonSocial = _tr.RazonSocial;
                            _alta.Div1 = MaestroGrupos.Find(x => x.Identificador == _tr.Div1).Codigo;
                            _alta.NomDiv1 = MaestroGrupos.Find(x => x.Identificador == _tr.Div1).Nombre;
                            _alta.Div2 = "000000";
                            _alta.NomDiv2 = "";
                            _alta.Div3 = "000000";
                            _alta.NomDiv3 = "";
                            _alta.Div4 = "000000";
                            _alta.NomDiv4 = "";
                            _alta.Turno = Convert.ToString(MaestroTurnos.Find(x => x.Id == _tr.Cale).Codigo);
                            _alta.NomCale = MaestroTurnos.Find(x => x.Id == _tr.Cale).Nombre;
                            _alta.Consecutivo = _consecutivo;
                            _alta.UnidadNegocioId = _CabPijMiniF;
                            _alta.CalendarioId = _CabPijCalend;
                            _alta.Fecha = _fecha;
                            _alta.SFlexDiaAnterior = _mn.Convertir_MinutosIntAFormatoDecimal(acumACFLEXanter);

                            _alta.Valor01 = 0;
                            _alta.Valor02 = 0;
                            if (_soloestetrabdiariopresyplan != null)
                            {
                                if (_soloestetrabdiariopresyplan.Count > 0)
                                {
                                    _alta.Valor01 = _soloestetrabdiariopresyplan[0].Planificado;
                                    _alta.Valor02 = _soloestetrabdiariopresyplan[0].Presencia;
                                }
                            }
                            _alta.Valor03 = 0; // 41-Horas Opcioneles
                            _alta.Valor04 = 0;
                            _alta.Valor05 = 0; _alta.Valor06 = 0; _alta.Valor07 = 0; _alta.Valor08 = 0;
                            _alta.Valor09 = 0; _alta.Valor10 = 0; _alta.Valor11 = 0; _alta.Valor12 = 0;
                            _alta.Valor13 = 0; _alta.Valor13 = 0;
                            _alta.Valor14 = _soloestetrab.FindAll(x => x.TrabajadorId == _tr.Trab_id &&
                                                                       x.IncidenciaCodigo == 99 &&
                                                                       x.Fech == _fecha.AddDays(-1)).Sum(x => x.Valor);
                            _alta.Valor15 = 0;
                            _alta.DtoNominaDiaPropio = _alta.Valor15;
                            _alta.Valor17 = 0; _alta.Valor18 = 0; _alta.Valor19 = 0; _alta.Valor20 = 0;
                            _alta.Valor21 = 0; _alta.Valor22 = 0; _alta.Valor23 = 0; _alta.Valor24 = 0;
                            _alta.Valor25 = 0; _alta.Valor26 = 0; _alta.Valor27 = 0; _alta.Valor28 = 0;
                            _alta.Valor29 = 0; _alta.Valor30 = 0;

                            _alta.NombMesCorto = _semana + " " + _diasem + " " + _fecha.Day;
                            _alta.NomDiv4 = _semana + " " + _diasem + " " + _fecha.Day;
                            _alta.TipoLinea = "S";
                            _alta.Mes = _consecutivo;

                            // Columna ACFLEX es desde el 01 de Enero hasta el dia anterior
                            _alta.Valor14 = _soloestetrab.FindAll(x => x.TrabajadorId == _tr.Trab_id &&
                                                                          x.IncidenciaCodigo == 99 &&
                                                                          x.Fech == _fecha.AddDays(-1)).Sum(x => x.Valor);

                            // Modificacion valores ACFLEX y DTOFLX
                            _nuevovalorACFlex_y_DTOFlex = CambiarValor_a_ACFLEX_y_NuevoValor_a_DTOFLEX(_mn,
                                                                              _alta.Valor13, // SFlex
                                                                              _primerdia,
                                                                              acumACFlEXultimomes,
                                                                              acumACFLEXanter,
                                                                              _fecha,
                                                                              _fechaapartirDtoFlx).Split(new Char[] { '|' });
                            _alta.Valor14 = Convert.ToDecimal(_nuevovalorACFlex_y_DTOFlex[0]);
                            _alta.Valor15 = Convert.ToDecimal(_nuevovalorACFlex_y_DTOFlex[1]);
                            acumACFLEXanter = Convert.ToDecimal(_nuevovalorACFlex_y_DTOFlex[2]);

                            // Si el dia es Domingo, columna SaldoFlexible solo los domingos
                            if (Convert.ToInt32(_fecha.DayOfWeek) == 0 || _fecha == _ultimaactualizada) //_ultimodomingo)
                            {
                                //_AcumSFlexMesTmp = _accesopi.SaldoFlexiblePorSemana(_mn, _fecha, _fecha, _soloestetrab.FindAll(x => x.IncidenciaCodigo == 99).ToList(), _AcumSFlexIncioDias);
                                //_AcumSFlexIncioDias = _AcumSFlexMesTmp;

                                _AcumSFlexMesTmp = acumACFLEXanter;
                                _AcumSFlexIncioDias = acumACFLEXanter;

                                _alta.AcumuladoParaDomigoSoloMatrici = _AcumSFlexMesTmp;
                                //if (_alta.AcumuladoParaDomigoSoloMatrici < -240)
                                //{
                                //    _alta.AcumuladoParaDomigoSoloMatrici = -240;
                                //}
                                if (_alta.AcumuladoParaDomigoSoloMatrici > 240)
                                {
                                    _alta.AcumuladoParaDomigoSoloMatrici = 240;
                                }
                                acumACFLEXanter = _alta.AcumuladoParaDomigoSoloMatrici;
                            }

                            _losrdosdespuesdeaplicarformulasdiario.Add(_alta);
                            _losrdosdespuesdeaplicarformulasdiasTODOS.Add(_alta);
                        }
                    }
                    _primerdia = false;
                    _consecutivo = _consecutivo + 1;
                } // fin de los dias
            } // fin de cada trab

            /////////////////////////////////////////
            // Montar la Lista que se va a mandar a la tabla (junta las listas de todos (meses y dias)
            ////////////////////////////////////////
            List<PersonalizadosRdoBIS> _losrdosdespuesdefiltroM = new List<PersonalizadosRdoBIS>();
            List<PersonalizadosRdoBIS> _losrdosdespuesdefiltroD = new List<PersonalizadosRdoBIS>();

            _losrdosdespuesdeaplicarformulasmesesTODOS = _losrdosdespuesdeaplicarformulasmesesTODOS.OrderBy(x => x.Trab_Id).ThenBy(x => x.Consecutivo).ToList();
            _losrdosdespuesdeaplicarformulasdiasTODOS = _losrdosdespuesdeaplicarformulasdiasTODOS.OrderBy(x => x.Trab_Id).ThenBy(x => x.Consecutivo).ToList();

            // MESES. Convertir a H y D
            if (_losrdosdespuesdeaplicarformulasmesesTODOS.Count > 0)
            {
                // MESES. La ruptura es por cada trabajador
                (from cadauno in _losrdosdespuesdeaplicarformulasmesesTODOS select cadauno).ToList().ForEach((cadauno) =>
                {
                    cadauno.NombreTrab = cadauno.NombreTrab;
                    cadauno.CodigoTrab = cadauno.CodigoTrab;
                    cadauno.SeccNombResumen = cadauno.NombreTrab;
                    cadauno.SeccResumen = cadauno.CodigoTrab;
                });

                // MESES. Elimina de los resultados loq que no pertenecen  a los drops elegidos
                // y convierte los H y D
                _losrdosdespuesdefiltroM = _accesohl.GetPersonalizadosDespuesDeFiltros(
                                         _mn,
                                         _losrdosdespuesdeaplicarformulasmesesTODOS,
                                         ElListadoLin,
                                         "-1", //this.DrpGrup1.SelectedValue,
                                         "-1", //this.DrpGrup2.SelectedValue,
                                         "-1", //this.DrpGrup3.SelectedValue,
                                         "-1", //this.DrpGrup4.SelectedValue,
                                         "-1", //this.DrpTurnos.SelectedValue,
                                         "-1", //this.DrpEmpresas.SelectedValue,
                                         "-1", //this.DrpTrabajadoresSeccion.SelectedValue,
                                         true,
                                         "S",
                                         _desgloseenlistado, // TR,S1,S2,S3,S4
                                         false);
            }
            // DIAS. Convertir a H y D
            if (_losrdosdespuesdeaplicarformulasdiasTODOS.Count > 0)
            {
                // DIAS. La ruptura es por cada trabajador
                (from cadauno in _losrdosdespuesdeaplicarformulasdiasTODOS select cadauno).ToList().ForEach((cadauno) =>
                {
                    cadauno.NombreTrab = cadauno.NombreTrab;
                    cadauno.CodigoTrab = cadauno.CodigoTrab;
                    cadauno.SeccNombResumen = cadauno.NombreTrab;
                    cadauno.SeccResumen = cadauno.CodigoTrab;
                });

                // DIAS. Elimina de los resultados loq que no pertenecen  a los drops elegidos
                // y convierte los H y D
                _losrdosdespuesdefiltroD = _accesohl.GetPersonalizadosDespuesDeFiltros(
                                         _mn,
                                         _losrdosdespuesdeaplicarformulasdiasTODOS,
                                         ElListadoLin,
                                         "-1", //this.DrpGrup1.SelectedValue,
                                         "-1", //this.DrpGrup2.SelectedValue,
                                         "-1", //this.DrpGrup3.SelectedValue,
                                         "-1", //this.DrpGrup4.SelectedValue,
                                         "-1", //this.DrpTurnos.SelectedValue,
                                         "-1", //this.DrpEmpresas.SelectedValue,
                                         "-1", //this.DrpTrabajadoresSeccion.SelectedValue,
                                         true,
                                         "S",
                                         _desgloseenlistado, // TR,S1,S2,S3,S4
                                         false);
            }

            ///////////////////////////////////////////////////////////////////////////////////////////////////////////////
            // Juntar meses y dias
            ///////////////////////////////////////////////////////////////////////////////////////////////////////////////
            var lostrab = _losrdosdespuesdefiltroD.GroupBy(x => new { x.Trab_Id }).Select(group => group.First()).ToList();
            foreach (PersonalizadosRdoBIS _cadatrab in lostrab.OrderBy(x => x.Trab_Id))
            {
                if (_cadatrab.CodigoTrab == "0694")
                {

                }


                _cadatrab.Consecutivo = 1;
                PersonalizadosRdoBIS _acummeses = new PersonalizadosRdoBIS();
                PersonalizadosRdoBIS _acumtotal = new PersonalizadosRdoBIS();
                PersonalizadosRdoBIS _acumfinal = new PersonalizadosRdoBIS();
                PersonalizadosRdoBIS _pintarRaya = new PersonalizadosRdoBIS();
                _acumtotal.Valor01 = 0; _acumtotal.Valor02 = 0; _acumtotal.Valor03 = 0; _acumtotal.Valor04 = 0; _acumtotal.Valor05 = 0;
                _acumtotal.Valor06 = 0; _acumtotal.Valor07 = 0; _acumtotal.Valor08 = 0; _acumtotal.Valor09 = 0; _acumtotal.Valor10 = 0;
                _acumtotal.Valor11 = 0; _acumtotal.Valor12 = 0; _acumtotal.Valor13 = 0; _acumtotal.Valor13 = 0; _acumtotal.Valor14 = 0;
                _acumtotal.Valor15 = 0; _acumtotal.Valor17 = 0; _acumtotal.Valor18 = 0; _acumtotal.Valor19 = 0; _acumtotal.Valor20 = 0;
                _acumtotal.Valor21 = 0; _acumtotal.Valor22 = 0; _acumtotal.Valor23 = 0; _acumtotal.Valor24 = 0; _acumtotal.Valor25 = 0;
                _acumtotal.Valor26 = 0; _acumtotal.Valor27 = 0; _acumtotal.Valor28 = 0; _acumtotal.Valor29 = 0; _acumtotal.Valor30 = 0;
                _acumfinal.Valor01 = 0; _acumfinal.Valor02 = 0; _acumfinal.Valor03 = 0; _acumfinal.Valor04 = 0; _acumfinal.Valor05 = 0;
                _acumfinal.Valor06 = 0; _acumfinal.Valor07 = 0; _acumfinal.Valor08 = 0; _acumfinal.Valor09 = 0; _acumfinal.Valor10 = 0;
                _acumfinal.Valor11 = 0; _acumfinal.Valor12 = 0; _acumfinal.Valor13 = 0; _acumfinal.Valor13 = 0; _acumfinal.Valor14 = 0;
                _acumfinal.Valor15 = 0; _acumfinal.Valor17 = 0; _acumfinal.Valor18 = 0; _acumfinal.Valor19 = 0; _acumfinal.Valor20 = 0;
                _acumfinal.Valor21 = 0; _acumfinal.Valor22 = 0; _acumfinal.Valor23 = 0; _acumfinal.Valor24 = 0; _acumfinal.Valor25 = 0;
                _acumfinal.Valor26 = 0; _acumfinal.Valor27 = 0; _acumfinal.Valor28 = 0; _acumfinal.Valor29 = 0; _acumfinal.Valor30 = 0;

                // Por cada trabajador  ////////////////////////
                List<PersonalizadosRdoBIS> _estosmese = _losrdosdespuesdefiltroM.FindAll(x => x.Trab_Id == _cadatrab.Trab_Id);
                if (_estosmese.Count > 0)
                {
                    // MESES por trabajador ////////////////////
                    foreach (PersonalizadosRdoBIS _este in _estosmese.OrderBy(x => x.Consecutivo))
                    {
                        // Pintar cada mes
                        PersonalizadosRdoBIS _pintarCadaMes = new PersonalizadosRdoBIS();
                        _pintarCadaMes.Trab_Id = _este.Trab_Id;
                        _pintarCadaMes.Consecutivo = _cadatrab.Consecutivo;
                        _pintarCadaMes.Mes = _este.Mes;
                        _pintarCadaMes.NombMesCorto = _este.NombMesCorto;
                        _pintarCadaMes.CodigoTrab = _este.CodigoTrab;
                        _pintarCadaMes.NombreTrab = _este.NombreTrab;
                        _pintarCadaMes.DecimalHora = _este.DecimalHora;
                        _pintarCadaMes.Valor01 = _este.Valor01;
                        _pintarCadaMes.Valor02 = _este.Valor02;
                        _pintarCadaMes.Valor03 = _este.Valor03;
                        _pintarCadaMes.Valor04 = _este.Valor04;
                        _pintarCadaMes.Valor05 = _este.Valor05;
                        _pintarCadaMes.Valor06 = _este.Valor06;
                        _pintarCadaMes.Valor07 = _este.Valor07;
                        _pintarCadaMes.Valor08 = _este.Valor08;
                        _pintarCadaMes.Valor09 = _este.Valor09;
                        _pintarCadaMes.Valor10 = _este.Valor10;
                        _pintarCadaMes.Valor11 = _este.Valor11;
                        _pintarCadaMes.Valor12 = _este.Valor12;

                        _pintarCadaMes.Valor14 = _este.Valor13;
                        _pintarCadaMes.Valor13 = 0;

                        _pintarCadaMes.Valor15 = _este.Valor15;
                        _pintarCadaMes.Valor16 = _este.Valor16;
                        _pintarCadaMes.Valor17 = _este.Valor17;
                        _pintarCadaMes.Valor18 = _este.Valor18;
                        _pintarCadaMes.Valor19 = _este.Valor19;
                        _pintarCadaMes.Valor20 = _este.Valor20;
                        _pintarCadaMes.Valor21 = _este.Valor21;
                        _pintarCadaMes.Valor22 = _este.Valor22;
                        _pintarCadaMes.Valor23 = _este.Valor23;
                        _pintarCadaMes.Valor24 = _este.Valor24;
                        _pintarCadaMes.Valor25 = _este.Valor25;
                        _pintarCadaMes.Valor26 = _este.Valor26;
                        _pintarCadaMes.Valor27 = _este.Valor27;
                        _pintarCadaMes.Valor28 = _este.Valor28;
                        _pintarCadaMes.Valor29 = _este.Valor29;
                        _pintarCadaMes.Valor30 = _este.Valor30;
                        _pintarCadaMes.Div1 = _este.Div1;
                        _pintarCadaMes.Empresa = _este.Empresa;
                        _pintarCadaMes.RazonSocial = _este.RazonSocial;
                        _pintarCadaMes.NomDiv1 = _este.NomDiv1;
                        _pintarCadaMes.Div2 = _este.Div2;
                        _pintarCadaMes.NomDiv2 = _este.NomDiv2;
                        _pintarCadaMes.Div3 = _este.Div3;
                        _pintarCadaMes.NomDiv3 = _este.NomDiv3;
                        _pintarCadaMes.Div4 = _este.Div4;
                        _pintarCadaMes.NomDiv4 = _este.NomDiv4;
                        _pintarCadaMes.Turno = _este.Turno;
                        _pintarCadaMes.NomCale = _este.NomCale;
                        _pintarCadaMes.TipoLinea = _este.TipoLinea;
                        _pintarCadaMes.TipoSeccion = _este.TipoSeccion;
                        _pintarCadaMes.SeccResumen = _este.SeccResumen;
                        _pintarCadaMes.SeccNombResumen = _este.SeccNombResumen;
                        _pintarCadaMes.UnidadNegocioId = _este.UnidadNegocioId;
                        _pintarCadaMes.CalendarioId = _este.CalendarioId;
                        _pintarCadaMes.MatriciSaldoIniOpcionales = _este.MatriciSaldoIniOpcionales;
                        _pintarCadaMes.MatriciSaldoIniVacaciones = _este.MatriciSaldoIniVacaciones;
                        _pintarCadaMes.MatriciCompensatorias = _este.MatriciCompensatorias;
                        _pintarCadaMes.MatriciNoRetribuidas = _este.MatriciNoRetribuidas;
                        _losrdosMyD.Add(_pintarCadaMes);
                        _cadatrab.Consecutivo = _cadatrab.Consecutivo + 1;

                        // Acumular en total meses
                        _acummeses.Trab_Id = _este.Trab_Id;
                        _acummeses.Consecutivo = 0;
                        _acummeses.Mes = 0;
                        _acummeses.NombMesCorto = _este.NombMesCorto;
                        _acummeses.CodigoTrab = _este.CodigoTrab;
                        _acummeses.NombreTrab = _este.NombreTrab;
                        _acummeses.DecimalHora = _este.DecimalHora;
                        _acummeses.Valor01 = _acummeses.Valor01 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor01);
                        _acummeses.Valor02 = _acummeses.Valor02 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor02);
                        _acummeses.Valor03 = _acummeses.Valor03 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor03);
                        _acummeses.Valor04 = _acummeses.Valor04 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor04);
                        _acummeses.Valor05 = _acummeses.Valor05 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor05);
                        _acummeses.Valor06 = _acummeses.Valor06 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor06);
                        _acummeses.Valor07 = _acummeses.Valor07 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor07);
                        _acummeses.Valor08 = _acummeses.Valor08 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor08);
                        _acummeses.Valor09 = _acummeses.Valor09 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor09);
                        _acummeses.Valor10 = _acummeses.Valor10 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor10);
                        _acummeses.Valor11 = _acummeses.Valor11 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor11);
                        _acummeses.Valor12 = _acummeses.Valor12 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor12);
                        _acummeses.Valor13 = 0; // Col. SFLEX no mostrar sumatorio en total meses
                        _acummeses.Valor14 = 0; // Col. ACFLEX no mostrar sumatorio en total meses
                        _acummeses.Valor15 = _acummeses.Valor15 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor15);
                        _acummeses.Valor16 = _acummeses.Valor16 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor16);
                        _acummeses.Valor17 = _acummeses.Valor17 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor17);
                        _acummeses.Valor18 = _acummeses.Valor18 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor18);
                        _acummeses.Valor19 = _acummeses.Valor19 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor19);
                        _acummeses.Valor20 = _acummeses.Valor20 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor20);
                        _acummeses.Valor21 = _acummeses.Valor21 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor21);
                        _acummeses.Valor22 = _acummeses.Valor22 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor22);
                        _acummeses.Valor23 = _acummeses.Valor23 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor23);
                        _acummeses.Valor24 = _acummeses.Valor24 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor24);
                        _acummeses.Valor25 = _acummeses.Valor25 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor25);
                        _acummeses.Valor26 = _acummeses.Valor26 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor26);
                        _acummeses.Valor27 = _acummeses.Valor27 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor27);
                        _acummeses.Valor28 = _acummeses.Valor28 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor28);
                        _acummeses.Valor29 = _acummeses.Valor29 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor29);
                        _acummeses.Valor30 = _acummeses.Valor30 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor30);
                        _acummeses.Div1 = _este.Div1;
                        _acummeses.Empresa = _este.Empresa;
                        _acummeses.RazonSocial = _este.RazonSocial;
                        _acummeses.NomDiv1 = _este.NomDiv1;
                        _acummeses.Div2 = _este.Div2;
                        _acummeses.NomDiv2 = _este.NomDiv2;
                        _acummeses.Div3 = _este.Div3;
                        _acummeses.NomDiv3 = _este.NomDiv3;
                        _acummeses.Div4 = _este.Div4;
                        _acummeses.NomDiv4 = _este.NomDiv4;
                        _acummeses.Turno = _este.Turno;
                        _acummeses.NomCale = _este.NomCale;
                        _acummeses.TipoLinea = _este.TipoLinea;
                        _acummeses.TipoSeccion = _este.TipoSeccion;
                        _acummeses.SeccResumen = _este.SeccResumen;
                        _acummeses.SeccNombResumen = _este.SeccNombResumen;
                        _acummeses.UnidadNegocioId = _este.UnidadNegocioId;
                        _acummeses.CalendarioId = _este.CalendarioId;
                        _acummeses.MatriciSaldoIniOpcionales = _este.MatriciSaldoIniOpcionales;
                        _acummeses.MatriciSaldoIniVacaciones = _este.MatriciSaldoIniVacaciones;
                        _acummeses.MatriciCompensatorias = _este.MatriciCompensatorias;
                        _acummeses.MatriciNoRetribuidas = _este.MatriciNoRetribuidas;
                    }
                    // Al finalizar los meses, raya 
                    _pintarRaya = new PersonalizadosRdoBIS();
                    _pintarRaya.Trab_Id = _cadatrab.Trab_Id;
                    _pintarRaya.CodigoTrab = _cadatrab.CodigoTrab;
                    _pintarRaya.Empresa = _cadatrab.Empresa;
                    _pintarRaya.NombreTrab = _cadatrab.NombreTrab;
                    _pintarRaya.Consecutivo = _cadatrab.Consecutivo;
                    _pintarRaya.Mes = -1;
                    _pintarRaya.NombMesCorto = "Raya";
                    _losrdosMyD.Add(_pintarRaya);
                    _cadatrab.Consecutivo = _cadatrab.Consecutivo + 1;

                    // Pintar el total meses
                    PersonalizadosRdoBIS _pintarTotalMeses = new PersonalizadosRdoBIS();
                    _pintarTotalMeses.Trab_Id = _cadatrab.Trab_Id;
                    _pintarTotalMeses.Consecutivo = _cadatrab.Consecutivo;
                    _pintarTotalMeses.Mes = 999;
                    _pintarTotalMeses.NombMesCorto = "Acum";
                    _pintarTotalMeses.CodigoTrab = _acummeses.CodigoTrab;
                    _pintarTotalMeses.NombreTrab = _acummeses.NombreTrab;
                    _pintarTotalMeses.DecimalHora = _acummeses.DecimalHora;
                    _pintarTotalMeses.Valor01 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor01);
                    _pintarTotalMeses.Valor02 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor02);
                    _pintarTotalMeses.Valor03 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor03);
                    _pintarTotalMeses.Valor04 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor04);
                    _pintarTotalMeses.Valor05 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor05);
                    _pintarTotalMeses.Valor06 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor06);
                    _pintarTotalMeses.Valor07 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor07);
                    _pintarTotalMeses.Valor08 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor08);
                    _pintarTotalMeses.Valor09 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor09);
                    _pintarTotalMeses.Valor10 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor10);
                    _pintarTotalMeses.Valor11 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor11);
                    _pintarTotalMeses.Valor12 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor12);
                    _pintarTotalMeses.Valor13 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor13);
                    _pintarTotalMeses.Valor14 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor14);
                    _pintarTotalMeses.Valor15 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor15);
                    _pintarTotalMeses.Valor16 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor16);
                    _pintarTotalMeses.Valor17 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor17);
                    _pintarTotalMeses.Valor18 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor18);
                    _pintarTotalMeses.Valor19 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor19);
                    _pintarTotalMeses.Valor20 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor20);
                    _pintarTotalMeses.Valor21 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor21);
                    _pintarTotalMeses.Valor22 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor22);
                    _pintarTotalMeses.Valor23 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor23);
                    _pintarTotalMeses.Valor24 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor24);
                    _pintarTotalMeses.Valor25 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor25);
                    _pintarTotalMeses.Valor26 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor26);
                    _pintarTotalMeses.Valor27 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor27);
                    _pintarTotalMeses.Valor28 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor28);
                    _pintarTotalMeses.Valor29 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor29);
                    _pintarTotalMeses.Valor30 = _mn.Convertir_MinutosIntAFormatoDecimal(_acummeses.Valor30);
                    _pintarTotalMeses.Div1 = _acummeses.Div1;
                    _pintarTotalMeses.Empresa = _acummeses.Empresa;
                    _pintarTotalMeses.RazonSocial = _acummeses.RazonSocial;
                    _pintarTotalMeses.NomDiv1 = _acummeses.NomDiv1;
                    _pintarTotalMeses.Div2 = _acummeses.Div2;
                    _pintarTotalMeses.NomDiv2 = _acummeses.NomDiv2;
                    _pintarTotalMeses.Div3 = _acummeses.Div3;
                    _pintarTotalMeses.NomDiv3 = _acummeses.NomDiv3;
                    _pintarTotalMeses.Div4 = _acummeses.Div4;
                    _pintarTotalMeses.NomDiv4 = _acummeses.NomDiv4;
                    _pintarTotalMeses.Turno = _acummeses.Turno;
                    _pintarTotalMeses.NomCale = _acummeses.NomCale;
                    _pintarTotalMeses.TipoLinea = _acummeses.TipoLinea;
                    _pintarTotalMeses.TipoSeccion = _acummeses.TipoSeccion;
                    _pintarTotalMeses.SeccResumen = _acummeses.SeccResumen;
                    _pintarTotalMeses.SeccNombResumen = _acummeses.SeccNombResumen;
                    _pintarTotalMeses.UnidadNegocioId = _acummeses.UnidadNegocioId;
                    _pintarTotalMeses.CalendarioId = _acummeses.CalendarioId;
                    _pintarTotalMeses.MatriciSaldoIniOpcionales = _acummeses.MatriciSaldoIniOpcionales;
                    _pintarTotalMeses.MatriciSaldoIniVacaciones = _acummeses.MatriciSaldoIniVacaciones;
                    _pintarTotalMeses.MatriciCompensatorias = _acummeses.MatriciCompensatorias;
                    _pintarTotalMeses.MatriciNoRetribuidas = _acummeses.MatriciNoRetribuidas;
                    _losrdosMyD.Add(_pintarTotalMeses);
                    _cadatrab.Consecutivo = _cadatrab.Consecutivo + 1;
                }

                // DIAS por trabajador ////////////////////
                _contardias = 0; _UltimoAcFlexDiario = 0;
                PersonalizadosRdoBIS _acumsema = new PersonalizadosRdoBIS();
                List<PersonalizadosRdoBIS> _estosdias = _losrdosdespuesdefiltroD.FindAll(x => x.Trab_Id == _cadatrab.Trab_Id).OrderBy(y => y.Fecha).ToList();
                if (_estosdias.Count > 0)
                {
                    // Por cada trabajador sus dias
                    foreach (PersonalizadosRdoBIS _este in _estosdias.OrderBy(x => x.Fecha))
                    {
                        _ultimonombredia = _este.NomDiv4;
                        _este.NomDiv4 = "";

                        // Pintar cada Dia
                        PersonalizadosRdoBIS _pintarDia = new PersonalizadosRdoBIS();
                        _pintarDia.Trab_Id = _este.Trab_Id;
                        _pintarDia.Mes = _este.Mes;
                        _pintarDia.Consecutivo = _cadatrab.Consecutivo;
                        _pintarDia.NombMesCorto = _ultimonombredia;
                        _pintarDia.CodigoTrab = _este.CodigoTrab;
                        _pintarDia.NombreTrab = _este.NombreTrab;
                        _pintarDia.DecimalHora = _este.DecimalHora;
                        _pintarDia.Fecha = _este.Fecha;
                        _pintarDia.Valor01 = _este.Valor01;
                        _pintarDia.Valor02 = _este.Valor02;
                        _pintarDia.Valor03 = _este.Valor03;
                        _pintarDia.Valor04 = _este.Valor04;
                        _pintarDia.Valor05 = _este.Valor05;
                        _pintarDia.Valor06 = _este.Valor06;
                        _pintarDia.Valor07 = _este.Valor07;
                        _pintarDia.Valor08 = _este.Valor08;
                        _pintarDia.Valor09 = _este.Valor09;
                        _pintarDia.Valor10 = _este.Valor10;
                        _pintarDia.Valor11 = _este.Valor11;
                        _pintarDia.Valor12 = _este.Valor12;
                        _pintarDia.Valor13 = _este.Valor13;
                        _pintarDia.Valor14 = _este.Valor14;
                        if (_este.Valor14 != 0 && _este.Valor13 != 0)
                        {
                            _UltimoAcFlexDiario = _este.Valor14;
                        }

                        // No pintar Col ACFLX si no hay Col SFLEX
                        if (_pintarDia.Valor13 == 0)
                        {
                            _pintarDia.Valor14 = 0;
                        }
                        _pintarDia.Valor15 = _este.Valor15;
                        _pintarDia.Valor16 = _este.Valor16;
                        _pintarDia.Valor17 = _este.Valor17;
                        _pintarDia.Valor18 = _este.Valor18;
                        _pintarDia.Valor19 = _este.Valor19;
                        _pintarDia.Valor20 = _este.Valor20;
                        _pintarDia.Valor21 = _este.Valor21;
                        _pintarDia.Valor22 = _este.Valor22;
                        _pintarDia.Valor23 = _este.Valor23;
                        _pintarDia.Valor24 = _este.Valor24;
                        _pintarDia.Valor25 = _este.Valor25;
                        _pintarDia.Valor26 = _este.Valor26;
                        _pintarDia.Valor27 = _este.Valor27;
                        _pintarDia.Valor28 = _este.Valor28;
                        _pintarDia.Valor29 = _este.Valor29;
                        _pintarDia.Valor30 = _este.Valor30;
                        _pintarDia.Div1 = _este.Div1;
                        _pintarDia.Empresa = _este.Empresa;
                        _pintarDia.RazonSocial = _este.RazonSocial;
                        _pintarDia.NomDiv1 = _este.NomDiv1;
                        _pintarDia.Div2 = _este.Div2;
                        _pintarDia.NomDiv2 = _este.NomDiv2;
                        _pintarDia.Div3 = _este.Div3;
                        _pintarDia.NomDiv3 = _este.NomDiv3;
                        _pintarDia.Div4 = _este.Div4;
                        _pintarDia.NomDiv4 = _este.NomDiv4;
                        _pintarDia.Turno = _este.Turno;
                        _pintarDia.NomCale = _este.NomCale;
                        _pintarDia.TipoLinea = "S";
                        _pintarDia.TipoSeccion = _este.TipoSeccion;
                        _pintarDia.SeccResumen = _este.SeccResumen;
                        _pintarDia.SeccNombResumen = _este.SeccNombResumen;
                        _pintarDia.AcumuladoParaDomigoSoloMatrici = _este.AcumuladoParaDomigoSoloMatrici;
                        _pintarDia.UnidadNegocioId = _este.UnidadNegocioId;
                        _pintarDia.CalendarioId = _este.CalendarioId;
                        _pintarDia.MatriciSaldoIniOpcionales = _este.MatriciSaldoIniOpcionales;
                        _pintarDia.MatriciSaldoIniVacaciones = _este.MatriciSaldoIniVacaciones;
                        _pintarDia.MatriciCompensatorias = _este.MatriciCompensatorias;
                        _pintarDia.MatriciNoRetribuidas = _este.MatriciNoRetribuidas;
                        _pintarDia.SFlexDiaAnterior = _este.SFlexDiaAnterior;
                        _pintarDia.DtoNominaDiaPropio = _este.Valor15;
                        _losrdosMyD.Add(_pintarDia);
                        _cadatrab.Consecutivo = _cadatrab.Consecutivo + 1;

                        // Acumular en total semana
                        _acumsema.Trab_Id = _este.Trab_Id;
                        _acumsema.Consecutivo = 0;
                        _acumsema.Mes = 0;
                        _acumsema.NombMesCorto = "acumulando seman";
                        _acumsema.CodigoTrab = _este.CodigoTrab;
                        _acumsema.NombreTrab = _este.NombreTrab;
                        _acumsema.DecimalHora = _este.DecimalHora;
                        _acumsema.Valor01 = _acumsema.Valor01 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor01);
                        _acumsema.Valor02 = _acumsema.Valor02 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor02);
                        _acumsema.Valor03 = _acumsema.Valor03 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor03);
                        _acumsema.Valor04 = _acumsema.Valor04 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor04);
                        _acumsema.Valor05 = _acumsema.Valor05 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor05);
                        _acumsema.Valor06 = _acumsema.Valor06 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor06);
                        _acumsema.Valor07 = _acumsema.Valor07 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor07);
                        _acumsema.Valor08 = _acumsema.Valor08 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor08);
                        _acumsema.Valor09 = _acumsema.Valor09 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor09);
                        _acumsema.Valor10 = _acumsema.Valor10 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor10);
                        _acumsema.Valor11 = _acumsema.Valor11 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor11);
                        _acumsema.Valor12 = _acumsema.Valor12 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor12);
                        _acumsema.Valor13 = _acumsema.Valor13 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor13);
                        _acumsema.Valor14 = _acumsema.Valor14 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor14);
                        _acumsema.Valor15 = _acumsema.Valor15 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor15);
                        _acumsema.Valor16 = _acumsema.Valor16 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor16);
                        _acumsema.Valor17 = _acumsema.Valor17 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor17);
                        _acumsema.Valor18 = _acumsema.Valor18 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor18);
                        _acumsema.Valor19 = _acumsema.Valor19 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor19);
                        _acumsema.Valor20 = _acumsema.Valor20 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor20);
                        _acumsema.Valor21 = _acumsema.Valor21 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor21);
                        _acumsema.Valor22 = _acumsema.Valor22 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor22);
                        _acumsema.Valor23 = _acumsema.Valor23 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor23);
                        _acumsema.Valor24 = _acumsema.Valor24 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor24);
                        _acumsema.Valor25 = _acumsema.Valor25 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor25);
                        _acumsema.Valor26 = _acumsema.Valor26 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor26);
                        _acumsema.Valor27 = _acumsema.Valor27 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor27);
                        _acumsema.Valor28 = _acumsema.Valor28 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor28);
                        _acumsema.Valor29 = _acumsema.Valor29 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor29);
                        _acumsema.Valor30 = _acumsema.Valor30 + _mn.Convertir_MinutosDecAFormatoInt(_este.Valor30);
                        _acumsema.Div1 = _este.Div1;
                        _acumsema.Empresa = _este.Empresa;
                        _acumsema.RazonSocial = _este.RazonSocial;
                        _acumsema.NomDiv1 = _este.NomDiv1;
                        _acumsema.Div2 = _este.Div2;
                        _acumsema.NomDiv2 = _este.NomDiv2;
                        _acumsema.Div3 = _este.Div3;
                        _acumsema.NomDiv3 = _este.NomDiv3;
                        _acumsema.Div4 = _este.Div4;
                        _acumsema.NomDiv4 = _este.NomDiv4;
                        _acumsema.Turno = _este.Turno;
                        _acumsema.NomCale = _este.NomCale;
                        _acumsema.TipoLinea = _este.TipoLinea;
                        _acumsema.TipoSeccion = _este.TipoSeccion;
                        _acumsema.SeccResumen = _este.SeccResumen;
                        _acumsema.SeccNombResumen = _este.SeccNombResumen;
                        _acumsema.UnidadNegocioId = _este.UnidadNegocioId;
                        _acumsema.CalendarioId = _este.CalendarioId;
                        _acumsema.MatriciSaldoIniOpcionales = _este.MatriciSaldoIniOpcionales;
                        _acumsema.MatriciSaldoIniVacaciones = _este.MatriciSaldoIniVacaciones;
                        _acumsema.MatriciCompensatorias = _este.MatriciCompensatorias;
                        _acumsema.MatriciNoRetribuidas = _este.MatriciNoRetribuidas;

                        // Si es domingo, raya y total semana
                        _contardias = _contardias + 1;
                        if (_ultimonombredia.Contains("Dom") || _contardias == _estosdias.Count())
                        {
                            // Pintar Raya
                            _pintarRaya = new PersonalizadosRdoBIS();
                            _pintarRaya.Trab_Id = _cadatrab.Trab_Id;
                            _pintarRaya.CodigoTrab = _cadatrab.CodigoTrab;
                            _pintarRaya.Empresa = _cadatrab.Empresa;
                            _pintarRaya.NombreTrab = _cadatrab.NombreTrab;
                            _pintarRaya.Consecutivo = _cadatrab.Consecutivo;
                            _pintarRaya.Mes = -1;
                            _pintarRaya.NombMesCorto = "Raya";
                            _losrdosMyD.Add(_pintarRaya);
                            _cadatrab.Consecutivo = _cadatrab.Consecutivo + 1;

                            // Pintar Total Semana
                            PersonalizadosRdoBIS _pintarTotSemana = new PersonalizadosRdoBIS();
                            _pintarTotSemana.Trab_Id = _cadatrab.Trab_Id;
                            _pintarTotSemana.CodigoTrab = _cadatrab.CodigoTrab;
                            _pintarTotSemana.Empresa = _cadatrab.Empresa;
                            _pintarTotSemana.NombreTrab = _cadatrab.NombreTrab;
                            _pintarTotSemana.Consecutivo = _cadatrab.Consecutivo;
                            _pintarTotSemana.Mes = 999;
                            _pintarTotSemana.NombMesCorto = "Tot.Sema";
                            _pintarTotSemana.DecimalHora = _acumsema.DecimalHora;
                            _pintarTotSemana.Valor01 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor01);
                            _pintarTotSemana.Valor02 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor02);
                            _pintarTotSemana.Valor03 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor03);
                            _pintarTotSemana.Valor04 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor04);
                            _pintarTotSemana.Valor05 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor05);
                            _pintarTotSemana.Valor06 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor06);
                            _pintarTotSemana.Valor07 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor07);
                            _pintarTotSemana.Valor08 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor08);
                            _pintarTotSemana.Valor09 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor09);
                            _pintarTotSemana.Valor10 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor10);
                            _pintarTotSemana.Valor11 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor11);
                            _pintarTotSemana.Valor12 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor12);
                            _pintarTotSemana.Valor13 = _mn.Convertir_MinutosIntAFormatoDecimal(_este.AcumuladoParaDomigoSoloMatrici); // _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor13);


                            _UltimoAcFlexDiario = _mn.Convertir_MinutosIntAFormatoDecimal(_este.AcumuladoParaDomigoSoloMatrici);

                            _pintarTotSemana.Valor13 = _UltimoAcFlexDiario;

                            _UltimoSFlexSemanal = _pintarTotSemana.Valor13;
                            _pintarTotSemana.Valor14 = 0; // No pintar en total semana el AC.Flx

                            // Col. SFlEX a 0 y pasar a ACFLEX
                            _pintarTotSemana.Valor14 = _pintarTotSemana.Valor13;
                            if (_pintarTotSemana.Valor14 > 4 && _ultimonombredia.Contains("Dom"))
                            {
                                _pintarTotSemana.Valor14 = 4;
                                _UltimoSFlexSemanal = 4;
                            }

                            // No pintar Col ACFLEX si no hay Col SFLEX
                            if (_pintarTotSemana.Valor13 == 0)
                            {
                                _pintarTotSemana.Valor14 = 0;
                            }
                            _pintarTotSemana.Valor13 = 0;

                            _pintarTotSemana.Valor15 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor15);
                            _pintarTotSemana.Valor16 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor16);
                            _pintarTotSemana.Valor17 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor17);
                            _pintarTotSemana.Valor18 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor18);
                            _pintarTotSemana.Valor19 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor19);
                            _pintarTotSemana.Valor20 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor20);
                            _pintarTotSemana.Valor21 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor21);
                            _pintarTotSemana.Valor22 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor22);
                            _pintarTotSemana.Valor23 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor23);
                            _pintarTotSemana.Valor24 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor24);
                            _pintarTotSemana.Valor25 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor25);
                            _pintarTotSemana.Valor26 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor26);
                            _pintarTotSemana.Valor27 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor27);
                            _pintarTotSemana.Valor28 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor28);
                            _pintarTotSemana.Valor29 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor29);
                            _pintarTotSemana.Valor30 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumsema.Valor30);
                            _pintarTotSemana.Div1 = _acumsema.Div1;
                            _pintarTotSemana.Empresa = _acumsema.Empresa;
                            _pintarTotSemana.RazonSocial = _acumsema.RazonSocial;
                            _pintarTotSemana.NomDiv1 = _acumsema.NomDiv1;
                            _pintarTotSemana.Div2 = _acumsema.Div2;
                            _pintarTotSemana.NomDiv2 = _acumsema.NomDiv2;
                            _pintarTotSemana.Div3 = _acumsema.Div3;
                            _pintarTotSemana.NomDiv3 = _acumsema.NomDiv3;
                            _pintarTotSemana.Div4 = _acumsema.Div4;
                            _pintarTotSemana.NomDiv4 = _acumsema.NomDiv4;
                            _pintarTotSemana.Turno = _acumsema.Turno;
                            _pintarTotSemana.NomCale = _acumsema.NomCale;
                            _pintarTotSemana.TipoLinea = _acumsema.TipoLinea;
                            _pintarTotSemana.TipoSeccion = _acumsema.TipoSeccion;
                            _pintarTotSemana.SeccResumen = _acumsema.SeccResumen;
                            _pintarTotSemana.SeccNombResumen = _acumsema.SeccNombResumen;
                            _pintarTotSemana.UnidadNegocioId = _acumsema.UnidadNegocioId;
                            _pintarTotSemana.CalendarioId = _acumsema.CalendarioId;
                            _pintarTotSemana.MatriciSaldoIniOpcionales = _acumsema.MatriciSaldoIniOpcionales;
                            _pintarTotSemana.MatriciSaldoIniVacaciones = _acumsema.MatriciSaldoIniVacaciones;
                            _pintarTotSemana.MatriciCompensatorias = _acumsema.MatriciCompensatorias;
                            _pintarTotSemana.MatriciNoRetribuidas = _acumsema.MatriciNoRetribuidas;
                            _losrdosMyD.Add(_pintarTotSemana);
                            _cadatrab.Consecutivo = _cadatrab.Consecutivo + 1;

                            // Acumular en Total
                            _acumtotal.Trab_Id = _cadatrab.Trab_Id;
                            _acumtotal.CodigoTrab = _cadatrab.CodigoTrab;
                            _acumtotal.Empresa = _cadatrab.Empresa;
                            _acumtotal.NombreTrab = _cadatrab.NombreTrab;
                            _acumtotal.Consecutivo = _cadatrab.Consecutivo;
                            _acumtotal.Mes = 999;
                            _acumtotal.NombMesCorto = "Total";
                            _acumtotal.DecimalHora = _acumsema.DecimalHora;
                            _acumtotal.Valor01 = _acumtotal.Valor01 + _acumsema.Valor01;
                            _acumtotal.Valor02 = _acumtotal.Valor02 + _acumsema.Valor02;
                            _acumtotal.Valor03 = _acumtotal.Valor03 + _acumsema.Valor03;
                            _acumtotal.Valor04 = _acumtotal.Valor04 + _acumsema.Valor04;
                            _acumtotal.Valor05 = _acumtotal.Valor05 + _acumsema.Valor05;
                            _acumtotal.Valor06 = _acumtotal.Valor06 + _acumsema.Valor06;
                            _acumtotal.Valor07 = _acumtotal.Valor07 + _acumsema.Valor07;
                            _acumtotal.Valor08 = _acumtotal.Valor08 + _acumsema.Valor08;
                            _acumtotal.Valor09 = _acumtotal.Valor09 + _acumsema.Valor09;
                            _acumtotal.Valor10 = _acumtotal.Valor10 + _acumsema.Valor10;
                            _acumtotal.Valor11 = _acumtotal.Valor11 + _acumsema.Valor11;
                            _acumtotal.Valor12 = _acumtotal.Valor12 + _acumsema.Valor12;
                            _acumtotal.Valor13 = 0; //SFlexible no acumular ni sacar en linea Total (solo en linea Final)
                            _acumtotal.Valor14 = 0; //AcFlexible no acumular ni sacar en linea Total (solo en linea Final)
                            _acumtotal.Valor15 = _acumtotal.Valor15 + _acumsema.Valor15;
                            _acumtotal.Valor16 = _acumtotal.Valor16 + _acumsema.Valor16;
                            _acumtotal.Valor17 = _acumtotal.Valor17 + _acumsema.Valor17;
                            _acumtotal.Valor18 = _acumtotal.Valor18 + _acumsema.Valor18;
                            _acumtotal.Valor19 = _acumtotal.Valor19 + _acumsema.Valor19;
                            _acumtotal.Valor20 = _acumtotal.Valor20 + _acumsema.Valor20;
                            _acumtotal.Valor21 = _acumtotal.Valor21 + _acumsema.Valor21;
                            _acumtotal.Valor22 = _acumtotal.Valor22 + _acumsema.Valor22;
                            _acumtotal.Valor23 = _acumtotal.Valor23 + _acumsema.Valor23;
                            _acumtotal.Valor24 = _acumtotal.Valor24 + _acumsema.Valor24;
                            _acumtotal.Valor25 = _acumtotal.Valor25 + _acumsema.Valor25;
                            _acumtotal.Valor26 = _acumtotal.Valor26 + _acumsema.Valor26;
                            _acumtotal.Valor27 = _acumtotal.Valor27 + _acumsema.Valor27;
                            _acumtotal.Valor28 = _acumtotal.Valor28 + _acumsema.Valor28;
                            _acumtotal.Valor29 = _acumtotal.Valor29 + _acumsema.Valor29;
                            _acumtotal.Valor30 = _acumtotal.Valor30 + _acumsema.Valor30;
                            _acumtotal.Div1 = _acumsema.Div1;
                            _acumtotal.RazonSocial = _acumsema.RazonSocial;
                            _acumtotal.NomDiv1 = _acumsema.NomDiv1;
                            _acumtotal.Div2 = _acumsema.Div2;
                            _acumtotal.NomDiv2 = _acumsema.NomDiv2;
                            _acumtotal.Div3 = _acumsema.Div3;
                            _acumtotal.NomDiv3 = _acumsema.NomDiv3;
                            _acumtotal.Div4 = _acumsema.Div4;
                            _acumtotal.NomDiv4 = _acumsema.NomDiv4;
                            _acumtotal.Turno = _acumsema.Turno;
                            _acumtotal.NomCale = _acumsema.NomCale;
                            _acumtotal.TipoLinea = _acumsema.TipoLinea;
                            _acumtotal.TipoSeccion = _acumsema.TipoSeccion;
                            _acumtotal.SeccResumen = _acumsema.SeccResumen;
                            _acumtotal.SeccNombResumen = _acumsema.SeccNombResumen;
                            _acumtotal.UnidadNegocioId = _acumsema.UnidadNegocioId;
                            _acumtotal.CalendarioId = _acumsema.CalendarioId;
                            _acumtotal.MatriciSaldoIniOpcionales = _acumsema.MatriciSaldoIniOpcionales;
                            _acumtotal.MatriciSaldoIniVacaciones = _acumsema.MatriciSaldoIniVacaciones;
                            _acumtotal.MatriciCompensatorias = _acumsema.MatriciCompensatorias;
                            _acumtotal.MatriciNoRetribuidas = _acumsema.MatriciNoRetribuidas;

                            // inicializar nueva semana
                            _acumsema = new PersonalizadosRdoBIS();
                        } // domingo
                    } // fin de los dias
                }  // si ha tenido datos en dias (siempre ha de tener)

                // Acumulados finales de abajo: Total y Acum final
                _pintarRaya = new PersonalizadosRdoBIS();
                _pintarRaya.Trab_Id = _cadatrab.Trab_Id;
                _pintarRaya.CodigoTrab = _cadatrab.CodigoTrab;
                _pintarRaya.Empresa = _cadatrab.Empresa;
                _pintarRaya.NombreTrab = _cadatrab.NombreTrab;
                _pintarRaya.Consecutivo = _cadatrab.Consecutivo;
                _pintarRaya.Mes = -1;
                _pintarRaya.NombMesCorto = "Raya";
                _losrdosMyD.Add(_pintarRaya);
                _cadatrab.Consecutivo = _cadatrab.Consecutivo + 1;

                // Añadir Total de abajo a lista resultado
                _acumtotal.Trab_Id = _cadatrab.Trab_Id;
                _acumtotal.Consecutivo = _cadatrab.Consecutivo;
                _acumtotal.Mes = 999;
                _acumtotal.NombMesCorto = "Total";
                _acumtotal.Empresa = _cadatrab.Empresa;
                _acumtotal.NombreTrab = _cadatrab.NombreTrab;
                _acumtotal.CodigoTrab = _cadatrab.CodigoTrab;
                _acumtotal.DecimalHora = _acumsema.DecimalHora;

                // inicio aprovecho aqui el final para no volver a pasar despues de dec a minutos ni perder el consecutivo
                _acumfinal.Valor01 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor01 + _acummeses.Valor01);
                _acumfinal.Valor02 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor02 + _acummeses.Valor02);
                _acumfinal.Valor03 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor03 + _acummeses.Valor03);
                _acumfinal.Valor04 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor04 + _acummeses.Valor04);
                _acumfinal.Valor05 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor05 + _acummeses.Valor05);
                _acumfinal.Valor06 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor06 + _acummeses.Valor06);
                _acumfinal.Valor07 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor07 + _acummeses.Valor07);
                _acumfinal.Valor08 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor08 + _acummeses.Valor08);
                _acumfinal.Valor09 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor09 + _acummeses.Valor09);
                _acumfinal.Valor10 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor10 + _acummeses.Valor10);
                _acumfinal.Valor11 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor11 + _acummeses.Valor11);
                _acumfinal.Valor12 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor12 + _acummeses.Valor12);

                _acumfinal.Valor13 = 0;
                _acumfinal.Valor14 = _UltimoSFlexSemanal;

                _acumfinal.Valor15 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor15 + _acummeses.Valor15);
                _acumfinal.Valor16 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor16 + _acummeses.Valor16);
                _acumfinal.Valor17 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor17 + _acummeses.Valor17);
                _acumfinal.Valor18 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor18 + _acummeses.Valor18);
                _acumfinal.Valor19 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor19 + _acummeses.Valor19);
                _acumfinal.Valor20 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor20 + _acummeses.Valor20);
                _acumfinal.Valor21 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor21 + _acummeses.Valor21);
                _acumfinal.Valor22 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor22 + _acummeses.Valor22);
                _acumfinal.Valor23 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor23 + _acummeses.Valor23);
                _acumfinal.Valor24 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor24 + _acummeses.Valor24);
                _acumfinal.Valor25 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor25 + _acummeses.Valor25);
                _acumfinal.Valor26 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor26 + _acummeses.Valor26);
                _acumfinal.Valor27 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor27 + _acummeses.Valor27);
                _acumfinal.Valor28 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor28 + _acummeses.Valor28);
                _acumfinal.Valor29 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor29 + _acummeses.Valor29);
                _acumfinal.Valor30 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor30 + _acummeses.Valor30);
                // fin aprovecho

                _acumtotal.Valor01 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor01);
                _acumtotal.Valor02 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor02);
                _acumtotal.Valor03 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor03);
                _acumtotal.Valor04 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor04);
                _acumtotal.Valor05 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor05);
                _acumtotal.Valor06 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor06);
                _acumtotal.Valor07 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor07);
                _acumtotal.Valor08 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor08);
                _acumtotal.Valor09 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor09);
                _acumtotal.Valor10 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor10);
                _acumtotal.Valor11 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor11);
                _acumtotal.Valor12 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor12);
                _acumtotal.Valor13 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor13);
                _acumtotal.Valor14 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor14);
                _acumtotal.Valor15 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor15);
                _acumtotal.Valor16 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor16);
                _acumtotal.Valor17 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor17);
                _acumtotal.Valor18 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor18);
                _acumtotal.Valor19 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor19);
                _acumtotal.Valor20 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor20);
                _acumtotal.Valor21 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor21);
                _acumtotal.Valor22 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor22);
                _acumtotal.Valor23 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor23);
                _acumtotal.Valor24 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor24);
                _acumtotal.Valor25 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor25);
                _acumtotal.Valor26 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor26);
                _acumtotal.Valor27 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor27);
                _acumtotal.Valor28 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor28);
                _acumtotal.Valor29 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor29);
                _acumtotal.Valor30 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumtotal.Valor30);
                _acumtotal.Div1 = _acumsema.Div1;
                _acumtotal.RazonSocial = _acumsema.RazonSocial;
                _acumtotal.NomDiv1 = _acumsema.NomDiv1;
                _acumtotal.Div2 = _acumsema.Div2;
                _acumtotal.NomDiv2 = _acumsema.NomDiv2;
                _acumtotal.Div3 = _acumsema.Div3;
                _acumtotal.NomDiv3 = _acumsema.NomDiv3;
                _acumtotal.Div4 = _acumsema.Div4;
                _acumtotal.NomDiv4 = _acumsema.NomDiv4;
                _acumtotal.Turno = _acumsema.Turno;
                _acumtotal.NomCale = _acumsema.NomCale;
                _acumtotal.TipoLinea = _acumsema.TipoLinea;
                _acumtotal.TipoSeccion = _acumsema.TipoSeccion;
                _acumtotal.SeccResumen = _acumsema.SeccResumen;
                _acumtotal.SeccNombResumen = _acumsema.SeccNombResumen;
                _acumtotal.UnidadNegocioId = _acumsema.UnidadNegocioId;
                _acumtotal.CalendarioId = _acumsema.CalendarioId;
                _acumtotal.MatriciSaldoIniOpcionales = _acumsema.MatriciSaldoIniOpcionales;
                _acumtotal.MatriciSaldoIniVacaciones = _acumsema.MatriciSaldoIniVacaciones;
                _acumtotal.MatriciCompensatorias = _acumsema.MatriciCompensatorias;
                _acumtotal.MatriciNoRetribuidas = _acumsema.MatriciNoRetribuidas;
                _losrdosMyD.Add(_acumtotal);
                _cadatrab.Consecutivo = _cadatrab.Consecutivo + 1;

                // Acumular a Final y ademas añadir a lista resultado
                _acumfinal.Trab_Id = _cadatrab.Trab_Id;
                _acumfinal.CodigoTrab = _cadatrab.CodigoTrab;
                _acumfinal.Empresa = _cadatrab.Empresa;
                _acumfinal.NombreTrab = _cadatrab.NombreTrab;
                _acumfinal.Consecutivo = _cadatrab.Consecutivo;
                _acumfinal.Consecutivo = _cadatrab.Consecutivo;
                _acumfinal.Mes = 999;
                _acumfinal.NombMesCorto = "Final";
                _acumfinal.DecimalHora = _acumsema.DecimalHora;
                _acumfinal.Div1 = _acumsema.Div1;
                _acumfinal.RazonSocial = _acumsema.RazonSocial;
                _acumfinal.NomDiv1 = _acumsema.NomDiv1;
                _acumfinal.Div2 = _acumsema.Div2;
                _acumfinal.NomDiv2 = _acumsema.NomDiv2;
                _acumfinal.Div3 = _acumsema.Div3;
                _acumfinal.NomDiv3 = _acumsema.NomDiv3;
                _acumfinal.Div4 = _acumsema.Div4;
                _acumfinal.NomDiv4 = _acumsema.NomDiv4;
                _acumfinal.Turno = _acumsema.Turno;
                _acumfinal.NomCale = _acumsema.NomCale;
                _acumfinal.TipoLinea = _acumsema.TipoLinea;
                _acumfinal.TipoSeccion = _acumsema.TipoSeccion;
                _acumfinal.SeccResumen = _acumsema.SeccResumen;
                _acumfinal.SeccNombResumen = _acumsema.SeccNombResumen;
                _acumfinal.UnidadNegocioId = _acumsema.UnidadNegocioId;
                _acumfinal.CalendarioId = _acumsema.CalendarioId;
                _acumfinal.MatriciSaldoIniOpcionales = _acumsema.MatriciSaldoIniOpcionales;
                _acumfinal.MatriciSaldoIniVacaciones = _acumsema.MatriciSaldoIniVacaciones;
                _acumfinal.MatriciCompensatorias = _acumsema.MatriciCompensatorias;
                _acumfinal.MatriciNoRetribuidas = _acumsema.MatriciNoRetribuidas;
                _losrdosMyD.Add(_acumfinal);
                _cadatrab.Consecutivo = _cadatrab.Consecutivo + 1;

                // Linea con el comentario Final PRIMERO
                PersonalizadosRdoBIS _pintarComentarioFinal = new PersonalizadosRdoBIS();
                _pintarComentarioFinal.Trab_Id = _cadatrab.Trab_Id;
                _pintarComentarioFinal.CodigoTrab = _cadatrab.CodigoTrab;
                _pintarComentarioFinal.Empresa = _cadatrab.Empresa;
                _pintarComentarioFinal.NombreTrab = _cadatrab.NombreTrab;
                _pintarComentarioFinal.Consecutivo = _cadatrab.Consecutivo;
                _pintarComentarioFinal.Consecutivo = _cadatrab.Consecutivo;
                _pintarComentarioFinal.Mes = 999;
                _pintarComentarioFinal.TipoLinea = "PP";
                _pintarComentarioFinal.Div4 = "Comentario";
                _pintarComentarioFinal.CometarioFinal = _accesopi.ComentarioFinalPijama(_mn, _acumfinal, ElListadoCab);
                _losrdosMyD.Add(_pintarComentarioFinal);

                // Poner comentario Final a todos los registros de esre trabajador

            }
            //} // fin de los trabajadores
            //catch
            //{
            //    _bazaerror = "JH";
            //}

            ///////////////////////////////////////////////////////////////////////////////////////////////////////////////
            // Ahora alta en p_pijama /////////////////////////////////////////////////////////////////////////////////////
            ///////////////////////////////////////////////////////////////////////////////////////////////////////////////
            List<CrystalImpimir> datos = new List<CrystalImpimir>();
            string _cofi = "";
            // Rellenar la lista que luego se mandará al Crystal 
            //try
            //{
            foreach (PersonalizadosRdoBIS este in _losrdosMyD.OrderBy(x => x.Trab_Id).ThenBy(x => x.Consecutivo).ToList())
            {
                CrystalImpimir MiFila = new CrystalImpimir();

                _cofi = _losrdosMyD.Find(x => x.Trab_Id == este.Trab_Id && x.Div4 == "Comentario").CometarioFinal;

                // Cabeceras del PDF
                MiFila.Ccabe00 = "Mes";
                if (ElListadoLin.Count > 00) { MiFila.Ccabe01 = ElListadoLin[00].Cabe; }
                if (ElListadoLin.Count > 01) { MiFila.Ccabe02 = ElListadoLin[01].Cabe; }
                if (ElListadoLin.Count > 02) { MiFila.Ccabe03 = ElListadoLin[02].Cabe; }
                if (ElListadoLin.Count > 03) { MiFila.Ccabe04 = ElListadoLin[03].Cabe; }
                if (ElListadoLin.Count > 04) { MiFila.Ccabe05 = ElListadoLin[04].Cabe; }
                if (ElListadoLin.Count > 05) { MiFila.Ccabe06 = ElListadoLin[05].Cabe; }
                if (ElListadoLin.Count > 06) { MiFila.Ccabe07 = ElListadoLin[06].Cabe; }
                if (ElListadoLin.Count > 07) { MiFila.Ccabe08 = ElListadoLin[07].Cabe; }
                if (ElListadoLin.Count > 08) { MiFila.Ccabe09 = ElListadoLin[08].Cabe; }
                if (ElListadoLin.Count > 09) { MiFila.Ccabe10 = ElListadoLin[09].Cabe; }
                if (ElListadoLin.Count > 10) { MiFila.Ccabe11 = ElListadoLin[10].Cabe; }
                if (ElListadoLin.Count > 11) { MiFila.Ccabe12 = ElListadoLin[11].Cabe; }
                if (ElListadoLin.Count > 12) { MiFila.Ccabe13 = ElListadoLin[12].Cabe; }
                if (ElListadoLin.Count > 13) { MiFila.Ccabe14 = ElListadoLin[13].Cabe; }
                if (ElListadoLin.Count > 14) { MiFila.Ccabe15 = ElListadoLin[14].Cabe; }
                if (ElListadoLin.Count > 15) { MiFila.Ccabe16 = ElListadoLin[15].Cabe; }
                if (ElListadoLin.Count > 16) { MiFila.Ccabe17 = ElListadoLin[16].Cabe; }
                if (ElListadoLin.Count > 17) { MiFila.Ccabe18 = ElListadoLin[17].Cabe; }
                if (ElListadoLin.Count > 18) { MiFila.Ccabe19 = ElListadoLin[18].Cabe; }
                if (ElListadoLin.Count > 19) { MiFila.Ccabe20 = ElListadoLin[19].Cabe; }
                if (ElListadoLin.Count > 20) { MiFila.Ccabe21 = ElListadoLin[20].Cabe; }
                if (ElListadoLin.Count > 21) { MiFila.Ccabe22 = ElListadoLin[21].Cabe; }
                if (ElListadoLin.Count > 22) { MiFila.Ccabe23 = ElListadoLin[22].Cabe; }
                if (ElListadoLin.Count > 23) { MiFila.Ccabe24 = ElListadoLin[23].Cabe; }
                if (ElListadoLin.Count > 24) { MiFila.Ccabe25 = ElListadoLin[24].Cabe; }
                if (ElListadoLin.Count > 25) { MiFila.Ccabe26 = ElListadoLin[25].Cabe; }
                if (ElListadoLin.Count > 26) { MiFila.Ccabe27 = ElListadoLin[26].Cabe; }
                if (ElListadoLin.Count > 27) { MiFila.Ccabe28 = ElListadoLin[27].Cabe; }
                if (ElListadoLin.Count > 28) { MiFila.Ccabe29 = ElListadoLin[28].Cabe; }
                if (ElListadoLin.Count > 29) { MiFila.Ccabe30 = ElListadoLin[29].Cabe; }

                MiFila.Emple = este.CodigoTrab + " " + este.NombreTrab;
                MiFila.Minif = este.UnidadNegocioId;
                MiFila.Secci = este.Div1 + " " + este.NomDiv1;
                MiFila.Calen = este.CalendarioId;

                // aqui jbaza

                
                //MiFila.Dias1 = _enero_MatriciSaldoIniVacaciones.ToString("N02");
                //MiFila.Dias2 = _enero_MatriciSaldoIniOpcionales.ToString("N02"); 
                //MiFila.Compensa = _enero_MatriciCompensatorias;
                //MiFila.NoRetri = _enero_MatriciNoRetribuidas.ToString("N02");


                MiFila.Compensa = este.MatriciCompensatorias; //.ToString("N02");
                MiFila.Dias1 = este.MatriciSaldoIniVacaciones.ToString("N02");
                MiFila.Dias2 = este.MatriciSaldoIniOpcionales.ToString("N02");
                MiFila.NoRetri = este.MatriciNoRetribuidas.ToString("N02");

                MiFila.Titul = _CabPijTitulo;
                MiFila.FechaIniCalculo = _desdefechadiario;
                MiFila.FechaFinCalculo = _hastafechadiario;
                MiFila.Piep1 = _cofi;
                // Lineas del PDF
                MiFila.Numli = este.Consecutivo;
                MiFila.Traba = este.Empresa + este.CodigoTrab;
                MiFila.TrabId = este.Trab_Id;
                MiFila.SeccResumen = este.CodigoTrab;
                MiFila.SeccNombResumen = este.NombreTrab;
                MiFila.Tipol = este.TipoLinea; // o blancos o RESUMEN_SECCION
                MiFila.Fecha = este.Fecha.ToShortDateString();
                MiFila.Sflexdiaanterior = este.SFlexDiaAnterior.ToString("N02");
                MiFila.DtoNominaDiaPropio = este.DtoNominaDiaPropio.ToString("N02");
                MiFila.Cabe00 = este.NombMesCorto;
                if (string.IsNullOrEmpty(este.NomDiv4) == false)
                {
                    MiFila.Cabe00 = este.NomDiv4;
                }

                if (ElListadoLin.Count > 00) { if (este.Valor01 != 0) { MiFila.Cabe01 = este.Valor01.ToString(); } }
                if (ElListadoLin.Count > 01) { if (este.Valor02 != 0) { MiFila.Cabe02 = este.Valor02.ToString(); } }
                if (ElListadoLin.Count > 02) { if (este.Valor03 != 0) { MiFila.Cabe03 = este.Valor03.ToString(); } }
                if (ElListadoLin.Count > 03) { if (este.Valor04 != 0) { MiFila.Cabe04 = este.Valor04.ToString(); } }
                if (ElListadoLin.Count > 04) { if (este.Valor05 != 0) { MiFila.Cabe05 = este.Valor05.ToString(); } }
                if (ElListadoLin.Count > 05) { if (este.Valor06 != 0) { MiFila.Cabe06 = este.Valor06.ToString(); } }
                if (ElListadoLin.Count > 06) { if (este.Valor07 != 0) { MiFila.Cabe07 = este.Valor07.ToString(); } }
                if (ElListadoLin.Count > 07) { if (este.Valor08 != 0) { MiFila.Cabe08 = este.Valor08.ToString(); } }
                if (ElListadoLin.Count > 08) { if (este.Valor09 != 0) { MiFila.Cabe09 = este.Valor09.ToString(); } }
                if (ElListadoLin.Count > 09) { if (este.Valor10 != 0) { MiFila.Cabe10 = este.Valor10.ToString(); } }
                if (ElListadoLin.Count > 10) { if (este.Valor11 != 0) { MiFila.Cabe11 = este.Valor11.ToString(); } }
                if (ElListadoLin.Count > 11) { if (este.Valor12 != 0) { MiFila.Cabe12 = este.Valor12.ToString(); } }
                if (ElListadoLin.Count > 12) { if (este.Valor13 != 0) { MiFila.Cabe13 = este.Valor13.ToString(); } }
                if (ElListadoLin.Count > 13) { if (este.Valor14 != 0) { MiFila.Cabe14 = este.Valor14.ToString(); } }
                if (ElListadoLin.Count > 14) { if (este.Valor15 != 0) { MiFila.Cabe15 = este.Valor15.ToString(); } }
                if (ElListadoLin.Count > 15) { if (este.Valor16 != 0) { MiFila.Cabe16 = este.Valor16.ToString(); } }
                if (ElListadoLin.Count > 16) { if (este.Valor17 != 0) { MiFila.Cabe17 = este.Valor17.ToString(); } }
                if (ElListadoLin.Count > 17) { if (este.Valor18 != 0) { MiFila.Cabe18 = este.Valor18.ToString(); } }
                if (ElListadoLin.Count > 18) { if (este.Valor19 != 0) { MiFila.Cabe19 = este.Valor19.ToString(); } }
                if (ElListadoLin.Count > 19) { if (este.Valor20 != 0) { MiFila.Cabe20 = este.Valor20.ToString(); } }
                if (ElListadoLin.Count > 20) { if (este.Valor21 != 0) { MiFila.Cabe21 = este.Valor21.ToString(); } }
                if (ElListadoLin.Count > 21) { if (este.Valor22 != 0) { MiFila.Cabe22 = este.Valor22.ToString(); } }
                if (ElListadoLin.Count > 22) { if (este.Valor23 != 0) { MiFila.Cabe23 = este.Valor23.ToString(); } }
                if (ElListadoLin.Count > 23) { if (este.Valor24 != 0) { MiFila.Cabe24 = este.Valor24.ToString(); } }
                if (ElListadoLin.Count > 24) { if (este.Valor25 != 0) { MiFila.Cabe25 = este.Valor25.ToString(); } }
                if (ElListadoLin.Count > 25) { if (este.Valor26 != 0) { MiFila.Cabe26 = este.Valor26.ToString(); } }
                if (ElListadoLin.Count > 26) { if (este.Valor27 != 0) { MiFila.Cabe27 = este.Valor27.ToString(); } }
                if (ElListadoLin.Count > 27) { if (este.Valor28 != 0) { MiFila.Cabe28 = este.Valor28.ToString(); } }
                if (ElListadoLin.Count > 28) { if (este.Valor29 != 0) { MiFila.Cabe29 = este.Valor29.ToString(); } }
                if (ElListadoLin.Count > 29) { if (este.Valor30 != 0) { MiFila.Cabe30 = este.Valor30.ToString(); } }

                datos.Add(MiFila);
            }
            //}
            //catch
            //{ }

            return datos;
        }

        public string CambiarValor_a_ACFLEX_y_NuevoValor_a_DTOFLEX(ManagerNomina _mn,
                                                                   decimal EsteDiaColSaldoFlexible,
                                                                   bool PrimerDia,
                                                                   decimal AcumuladoAcuFlxMesesAnteriores,
                                                                   decimal AnteriorOProximoColACFLX,
                                                                   DateTime FechaTratando,
                                                                   DateTime FechaAPArtirDE)
        {
            decimal NuevoValorColumnaACFLEX = 0;
            decimal NuevoValorColumnaDTOFLX = 0;
            decimal _calcularColumnaACFLX = 0;

            if (FechaTratando <= FechaAPArtirDE)
            {
                return (EsteDiaColSaldoFlexible + AnteriorOProximoColACFLX).ToString() + "|" +
                       "0" + "|" +
                       (EsteDiaColSaldoFlexible + AnteriorOProximoColACFLX).ToString();
            }


            // Inicializar variable operaciones (_calcularColumnaACFLX)
            // El primer dia se carga con el valor de ultimo mes.
            // El resto de días, con lo calculado para el dia anterior.
            if (PrimerDia)
            {
                AnteriorOProximoColACFLX = AcumuladoAcuFlxMesesAnteriores;
            }
            _calcularColumnaACFLX = AnteriorOProximoColACFLX;

            // Si de origen viene con mas de -4 horas, no puede ser superior a -4 horas
            if (_calcularColumnaACFLX <= -240) { _calcularColumnaACFLX = -240; }

            // Si ese dia mo ha hecho flexible, se queda con lo que estaba, bien con -4 horas como maximo
            // o bien con lo que ha venido del dia anterior,
            // y no se pone nada en la columna DTOFLX
            if (EsteDiaColSaldoFlexible == 0)
            {
                if (_calcularColumnaACFLX <= -240) { NuevoValorColumnaACFLEX = -240; }
                else { NuevoValorColumnaACFLEX = AnteriorOProximoColACFLX; }
                NuevoValorColumnaDTOFLX = 0;
            }
            else
            {
                // Si el FLex del dia + lo que ha venido del dia anterior no llega a las 4 horas negativas
                // pintamos la suma de los dos en la columna de ACFLEX
                // y actualizamos el valor del acumulado con el que va a venir para el calculo del siguiente dia
                if (EsteDiaColSaldoFlexible + _calcularColumnaACFLX > -240)
                {
                    NuevoValorColumnaACFLEX = EsteDiaColSaldoFlexible + _calcularColumnaACFLX;
                    NuevoValorColumnaDTOFLX = 0;
                    AnteriorOProximoColACFLX = EsteDiaColSaldoFlexible + _calcularColumnaACFLX;
                }
                else
                {
                    // Si el acumulado de partida +lo del día ha llegado a las 4 horas negativas, pintamos -4
                    // en la columna ACFLEX
                    // y actualizamos el valor del acumulado con el que va a venir para el calculo del siguiente dia
                    NuevoValorColumnaACFLEX = -240;
                    AnteriorOProximoColACFLX = -240;

                    // Dar valor a columna DTOFLX
                    // Si el acumulado de partida no llega a las 4 horas negativas
                    // el resultado es: (lo de partida +lo del dia) -4horas negativas -}
                    if (_calcularColumnaACFLX >= -240)
                    {
                        NuevoValorColumnaDTOFLX = (EsteDiaColSaldoFlexible + _calcularColumnaACFLX) - (-240);
                    }
                    else
                    {
                        // Si el acumulado de partida ya supera las 4 horas negativas
                        // el resultado es: las 4 hora menos lo del dia -}
                        if (EsteDiaColSaldoFlexible > 0)
                        {
                            NuevoValorColumnaDTOFLX = EsteDiaColSaldoFlexible + -240;
                        }
                        else
                        {
                            NuevoValorColumnaDTOFLX = -240 + EsteDiaColSaldoFlexible;
                        }
                    }
                }
            }

            return NuevoValorColumnaACFLEX.ToString() + "|" +
                   NuevoValorColumnaDTOFLX.ToString() + "|" +
                   AnteriorOProximoColACFLX.ToString();
        }


        public decimal SaldoFlexiblePorSemana(ManagerNomina _mn,
                                           DateTime diainiciomes, DateTime diafinmes,
                                           List<IncidenciaMesValor> losdatostrab,
                                           decimal vaacumulando,
                                           DateTime _fechaapartirDtoFlx)

        {
            decimal _deci = 0;
            DateTime desdesemana = new DateTime(); desdesemana = DateTime.MinValue;
            DateTime hastasemana = new DateTime(); hastasemana = DateTime.MinValue;

            while (diainiciomes <= diafinmes)
            {
                _deci = vaacumulando;
                switch (Convert.ToInt32(diainiciomes.DayOfWeek))
                {
                    case 01: { desdesemana = diainiciomes; hastasemana = diainiciomes.AddDays(6); break; }
                    case 02: { desdesemana = diainiciomes.AddDays(-1); hastasemana = diainiciomes.AddDays(5); break; }
                    case 03: { desdesemana = diainiciomes.AddDays(-2); hastasemana = diainiciomes.AddDays(4); break; }
                    case 04: { desdesemana = diainiciomes.AddDays(-3); hastasemana = diainiciomes.AddDays(3); break; }
                    case 05: { desdesemana = diainiciomes.AddDays(-4); hastasemana = diainiciomes.AddDays(2); break; }
                    case 06: { desdesemana = diainiciomes.AddDays(-5); hastasemana = diainiciomes.AddDays(1); break; }
                    case 00: { desdesemana = diainiciomes.AddDays(-6); hastasemana = diainiciomes.AddDays(0); break; }
                }
                diainiciomes = hastasemana.AddDays(1);

                //_deci = losdatostrab.FindAll(x => x.Fech >= desdesemana && x.Fech <= hastasemana).Sum(x => x.Valor);

                List<IncidenciaMesValor> _estasemana = losdatostrab.FindAll(x => x.Fech >= desdesemana &&
                                                                                 x.Fech <= hastasemana &&
                                                                                 x.Fech.Year == diafinmes.Year &&
                                                                                 x.Fech.Month >= 1 &&
                                                                                 x.IncidenciaCodigo == 99).OrderBy(x => x.Fech).ToList();
                foreach (IncidenciaMesValor _cada in _estasemana)
                {
                    _deci = _deci + _cada.Valor;
                    if (_deci <= -240 && _cada.Fech >= _fechaapartirDtoFlx)
                    {
                        _deci = -240;
                    }
                }
                if (_deci >= 240)
                {
                    _deci = 240;
                }
                vaacumulando = _deci;
            }

            return _deci;
        }
        public decimal RedondeoPara001003(ManagerNomina _mn,
                                          DateTime diainicio,
                                          DateTime diafin,
                                          List<IncidenciaMesValor> soloestetrab,
                                          List<Festivos> losfestivos)

        {
            decimal _deci = 0; decimal _tantashorasdemas = 0; int _laboralofestivo = 0;

            foreach (IncidenciaMesValor _esta in soloestetrab.FindAll(x => x.Fech >= diainicio && x.Fech <= diafin && x.IncidenciaCodigo == 66))
            {
                if (_esta.Valor >= 1)
                {
                    // Redondeao a medias horas                
                    _deci = _mn.Decimal_DecimalAMedias(_mn.Convertir_MinutosIntAFormatoDecimal(_esta.Valor));
                    _deci = _mn.Convertir_MinutosDecAFormatoInt(_deci);
                    _deci = (_deci / 60);

                    // Si la fecha es sabado considerarlo como laborable, pero mirar si es festivo
                    _laboralofestivo = _esta.HorarioCodigo;
                    if (Convert.ToInt32(_esta.Fech.DayOfWeek) == 6)
                    {
                        _laboralofestivo = 1;
                        //if (losfestivos.Find(x => x.Fecha == soloestetrab[0].Fech) != null)
                        if (losfestivos.Find(x => x.Fecha == soloestetrab[0].Fech) != null)
                        {
                            _laboralofestivo = 0;
                        }
                    }
                    if (_laboralofestivo == 0)
                    {
                        _tantashorasdemas = _tantashorasdemas + (_deci * Convert.ToDecimal(1.75));
                    }
                    else
                    {
                        _tantashorasdemas = _tantashorasdemas + (_deci * Convert.ToDecimal(1.50));
                    }
                }
            }
            return _tantashorasdemas;
        }

        public string ComentarioFinalPijama(ManagerNomina _mn, PersonalizadosRdoBIS _datostrabN, DefinicionListadosCab ElListadoCab)
        {
            string _pifo = ""; string _piex = "";

            // Saldo Disfrute: I66 - I81 (columnas 10 y 11)
            _pifo = "N10-N11";
            _piex = "Saldo Disfrute: " + this.CreaComentarioFinal(_mn, _datostrabN, _pifo);
            // Saldo Pulmón: I76 - I75 (columnas 18 y 18)
            _pifo = "N18-N19";
            _piex = _piex + "      Saldo Pulmón: " + this.CreaComentarioFinal(_mn, _datostrabN, _pifo);
            // Saldo Pulmón Oblig.: I78 - I77 (columnas 20 y 21)
            _pifo = "N20-N21";
            _piex = _piex + "      Saldo Pulmón Oblig.: " + this.CreaComentarioFinal(_mn, _datostrabN, _pifo);
            // Saldo Cal.Flex.: I52 - I53 (columnas 22 y 23)
            _pifo = "N22-N23";
            _piex = _piex + "      Saldo Cal.Flex.: " + this.CreaComentarioFinal(_mn, _datostrabN, _pifo);
            // Saldo Cal.Movil: I82 - I83 (columnas 24 y 25)
            _pifo = "N24-N25";
            _piex = _piex + "      Saldo Cal.Móvil: " + this.CreaComentarioFinal(_mn, _datostrabN, _pifo);

            return _piex;
        }

        public string CreaComentarioFinal(ManagerNomina _mn, PersonalizadosRdoBIS _datostrabN, string _pifo)
        {
            DataTable dtCalcular = new DataTable();
            string _rdo = ""; string _litslct = ""; decimal _abg = 0; int _col = 0;

            for (int i = 1; i <= _pifo.Length; i++)
            {
                if (string.IsNullOrEmpty(_pifo.Substring(i - 1, 1)))
                {
                    break;
                }
                else
                {
                    if (_pifo.Substring(i - 1, 1) != "N") // Regerecia a linea anterior
                    {
                        _litslct = _litslct + _pifo.Substring(i - 1, 1);
                        continue;
                    }

                    if (_pifo.Substring(i - 1, 1) == "N")
                    {
                        _col = Convert.ToInt32(_pifo.Substring(i, 2));
                        if (_datostrabN != null)
                        {
                            switch (_col)
                            {
                                case 01: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor01); break; }
                                case 02: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor02); break; }
                                case 03: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor03); break; }
                                case 04: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor04); break; }
                                case 05: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor05); break; }
                                case 06: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor06); break; }
                                case 07: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor07); break; }
                                case 08: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor08); break; }
                                case 09: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor09); break; }
                                case 10: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor10); break; }
                                case 11: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor11); break; }
                                case 12: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor12); break; }
                                case 13: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor13); break; }
                                case 14: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor14); break; }
                                case 15: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor15); break; }
                                case 16: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor16); break; }
                                case 17: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor17); break; }
                                case 18: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor18); break; }
                                case 19: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor19); break; }
                                case 20: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor20); break; }
                                case 21: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor21); break; }
                                case 22: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor22); break; }
                                case 23: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor23); break; }
                                case 24: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor24); break; }
                                case 25: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor25); break; }
                                case 26: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor26); break; }
                                case 27: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor27); break; }
                                case 28: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor28); break; }
                                case 29: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor29); break; }
                                case 30: { _abg = _mn.Convertir_MinutosDecAFormatoInt(_datostrabN.Valor30); break; }
                            }
                        }
                        _litslct = _litslct + _abg;
                        i += 2;
                    } // endfor de una formula columna
                      // Calculo del valor de la columna que acabamos de tratar
                    _litslct = _litslct.Replace(",", ".");
                    if (string.IsNullOrEmpty(_litslct.Trim()) == false)
                    {
                        try
                        {
                            var v = dtCalcular.Compute(_litslct, "");
                            _abg = Convert.ToDecimal(v);
                            _abg = Math.Round(_abg, 2);
                        }
                        catch { _abg = 0; }
                    }
                }
            }

            _rdo = _mn.Convertir_MinutosIntAFormatoDecimal(_abg).ToString("N02");
            return _rdo;
        }
        #endregion

        #region Si calcula el Pijama o ya esta calculado
        public string[] CalculaoNo(ManagerNomina _mn, DateTime DesdeFecha, DateTime HastaFecha)
        {
            string[] _rdo1;

            // Fechas cierre. Para calcular un Pijama atrasado o basta con leer el actual
            string _hacefaltacalcularPijama = "N";
            string[] ArgsEne = _mn.MontaFechas(_mn, "C", Convert.ToDateTime(HastaFecha).Year, 01, 01, "N").Split(new Char[] { '|' });
            string[] ArgsFeb = _mn.MontaFechas(_mn, "C", Convert.ToDateTime(HastaFecha).Year, 02, 02, "N").Split(new Char[] { '|' });
            string[] ArgsMar = _mn.MontaFechas(_mn, "C", Convert.ToDateTime(HastaFecha).Year, 03, 03, "N").Split(new Char[] { '|' });
            string[] ArgsAbr = _mn.MontaFechas(_mn, "C", Convert.ToDateTime(HastaFecha).Year, 04, 04, "N").Split(new Char[] { '|' });
            string[] ArgsMay = _mn.MontaFechas(_mn, "C", Convert.ToDateTime(HastaFecha).Year, 05, 05, "N").Split(new Char[] { '|' });
            string[] ArgsJun = _mn.MontaFechas(_mn, "C", Convert.ToDateTime(HastaFecha).Year, 06, 06, "N").Split(new Char[] { '|' });
            string[] ArgsJul = _mn.MontaFechas(_mn, "C", Convert.ToDateTime(HastaFecha).Year, 07, 07, "N").Split(new Char[] { '|' });
            string[] ArgsAgo = _mn.MontaFechas(_mn, "C", Convert.ToDateTime(HastaFecha).Year, 08, 08, "N").Split(new Char[] { '|' });
            string[] ArgsSep = _mn.MontaFechas(_mn, "C", Convert.ToDateTime(HastaFecha).Year, 09, 09, "N").Split(new Char[] { '|' });
            string[] ArgsOct = _mn.MontaFechas(_mn, "C", Convert.ToDateTime(HastaFecha).Year, 10, 10, "N").Split(new Char[] { '|' });
            string[] ArgsNov = _mn.MontaFechas(_mn, "C", Convert.ToDateTime(HastaFecha).Year, 11, 11, "N").Split(new Char[] { '|' });
            string[] ArgsDic = _mn.MontaFechas(_mn, "C", Convert.ToDateTime(HastaFecha).Year, 12, 12, "N").Split(new Char[] { '|' });
            string[] ArgsDicACaballo = _mn.MontaFechas(_mn, "C", Convert.ToDateTime(HastaFecha).Year + 1, 01, 01, "N").Split(new Char[] { '|' });

            //string[] ArgsPijamaActual = _mn.MontaFechas(_mn, "C", Convert.ToDateTime(DateTime.Today).Year, Convert.ToDateTime(DateTime.Today).Month, Convert.ToDateTime(DateTime.Today).Month).Split(new Char[] { '|' });
            //DateTime _desdefechadiario = Convert.ToDateTime(ArgsPijamaActual[0]);
            //DateTime _hastafechadiario = Convert.ToDateTime(ArgsPijamaActual[1]);
            //if (Convert.ToDateTime(DesdeFecha) >= _desdefechadiario)
            //{
            //    // No hace falta calcular. Las fechas a calcular son del periodo acual
            //    // y ya viene calculado
            //    _hacefaltacalcularPijama = "N"; DesdeFecha = _desdefechadiario; HastaFecha = _hastafechadiario;
            //}
            //else
            //{
            // Si hace falta calcular. Las fechas a calcular no son del periodo acual
            // Hace falta saber las fechas del Pijama que se ha de calcular
            if (Convert.ToDateTime(DesdeFecha) >= Convert.ToDateTime(ArgsEne[0]) &&
                Convert.ToDateTime(HastaFecha) <= Convert.ToDateTime(ArgsEne[1]))
            {
                _hacefaltacalcularPijama = "1"; DesdeFecha = Convert.ToDateTime(ArgsEne[0]); HastaFecha = Convert.ToDateTime(ArgsEne[1]);
            }
            else
            {
                if (Convert.ToDateTime(DesdeFecha) >= Convert.ToDateTime(ArgsFeb[0]) &&
                    Convert.ToDateTime(HastaFecha) <= Convert.ToDateTime(ArgsFeb[1]))
                {
                    _hacefaltacalcularPijama = "2"; DesdeFecha = Convert.ToDateTime(ArgsFeb[0]); HastaFecha = Convert.ToDateTime(ArgsFeb[1]);
                }
                else
                {
                    if (Convert.ToDateTime(DesdeFecha) >= Convert.ToDateTime(ArgsMar[0]) &&
                        Convert.ToDateTime(HastaFecha) <= Convert.ToDateTime(ArgsMar[1]))
                    {
                        _hacefaltacalcularPijama = "3"; DesdeFecha = Convert.ToDateTime(ArgsMar[0]); HastaFecha = Convert.ToDateTime(ArgsMar[1]);
                    }
                    else
                    {
                        if (Convert.ToDateTime(DesdeFecha) >= Convert.ToDateTime(ArgsAbr[0]) &&
                            Convert.ToDateTime(HastaFecha) <= Convert.ToDateTime(ArgsAbr[1]))
                        {
                            _hacefaltacalcularPijama = "4"; DesdeFecha = Convert.ToDateTime(ArgsAbr[0]); HastaFecha = Convert.ToDateTime(ArgsAbr[1]);
                        }
                        else
                        {
                            if (Convert.ToDateTime(DesdeFecha) >= Convert.ToDateTime(ArgsMay[0]) &&
                                Convert.ToDateTime(HastaFecha) <= Convert.ToDateTime(ArgsMay[1]))
                            {
                                _hacefaltacalcularPijama = "5"; DesdeFecha = Convert.ToDateTime(ArgsMay[0]); HastaFecha = Convert.ToDateTime(ArgsMay[1]);
                            }
                            else
                            {
                                if (Convert.ToDateTime(DesdeFecha) >= Convert.ToDateTime(ArgsJun[0]) &&
                                    Convert.ToDateTime(HastaFecha) <= Convert.ToDateTime(ArgsJun[1]))
                                {
                                    _hacefaltacalcularPijama = "6"; DesdeFecha = Convert.ToDateTime(ArgsJun[0]); HastaFecha = Convert.ToDateTime(ArgsJun[1]);
                                }
                                else
                                {
                                    if (Convert.ToDateTime(DesdeFecha) >= Convert.ToDateTime(ArgsJul[0]) &&
                                        Convert.ToDateTime(HastaFecha) <= Convert.ToDateTime(ArgsJul[1]))
                                    {
                                        _hacefaltacalcularPijama = "7"; DesdeFecha = Convert.ToDateTime(ArgsJul[0]); HastaFecha = Convert.ToDateTime(ArgsJul[1]);
                                    }
                                    else
                                    {
                                        if (Convert.ToDateTime(DesdeFecha) >= Convert.ToDateTime(ArgsAgo[0]) &&
                                            Convert.ToDateTime(HastaFecha) <= Convert.ToDateTime(ArgsAgo[1]))
                                        {
                                            _hacefaltacalcularPijama = "8"; DesdeFecha = Convert.ToDateTime(ArgsAgo[0]); HastaFecha = Convert.ToDateTime(ArgsAgo[1]);
                                        }
                                        else
                                        {
                                            if (Convert.ToDateTime(DesdeFecha) >= Convert.ToDateTime(ArgsSep[0]) &&
                                                Convert.ToDateTime(HastaFecha) <= Convert.ToDateTime(ArgsSep[1]))
                                            {
                                                _hacefaltacalcularPijama = "9"; DesdeFecha = Convert.ToDateTime(ArgsSep[0]); HastaFecha = Convert.ToDateTime(ArgsSep[1]);
                                            }
                                            else
                                            {
                                                if (Convert.ToDateTime(DesdeFecha) >= Convert.ToDateTime(ArgsOct[0]) &&
                                                    Convert.ToDateTime(HastaFecha) <= Convert.ToDateTime(ArgsOct[1]))
                                                {
                                                    _hacefaltacalcularPijama = "10"; DesdeFecha = Convert.ToDateTime(ArgsOct[0]); HastaFecha = Convert.ToDateTime(ArgsOct[1]);
                                                }
                                                else
                                                {
                                                    if (Convert.ToDateTime(DesdeFecha) >= Convert.ToDateTime(ArgsNov[0]) &&
                                                        Convert.ToDateTime(HastaFecha) <= Convert.ToDateTime(ArgsNov[1]))
                                                    {
                                                        _hacefaltacalcularPijama = "11"; DesdeFecha = Convert.ToDateTime(ArgsNov[0]); HastaFecha = Convert.ToDateTime(ArgsNov[1]);
                                                    }
                                                    else
                                                    {
                                                        if (Convert.ToDateTime(DesdeFecha) >= Convert.ToDateTime(ArgsDic[0]) &&
                                                            Convert.ToDateTime(HastaFecha) <= Convert.ToDateTime(ArgsDic[1]))
                                                        {
                                                            _hacefaltacalcularPijama = "12"; DesdeFecha = Convert.ToDateTime(ArgsDic[0]); HastaFecha = Convert.ToDateTime(ArgsDic[1]);
                                                            if (Convert.ToDateTime(ArgsDic[0]).Year < Convert.ToDateTime(ArgsDic[1]).Year)
                                                            {
                                                                _hacefaltacalcularPijama = "01";
                                                                DesdeFecha = Convert.ToDateTime(ArgsDicACaballo[0]); HastaFecha = Convert.ToDateTime(ArgsDicACaballo[1]);
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            //}

            //_rdo = _hacefaltacalcularPijama + "," + DesdeFecha + "|" + HastaFecha;
            _rdo1 = new string[] { _hacefaltacalcularPijama, DesdeFecha.ToShortDateString(), HastaFecha.ToShortDateString() };
            return _rdo1;
        }
        #endregion

        #region Calcular Pijama día actual
        // Se llama desde el final del Retroactivo y
        // desde el final de la Act. Dia
        public void PijamaDiaActual(ManagerNomina _mn, string condicionvuelta)
        {
            // Monta las fechas que necesita la llamada al Pijama (Today)
            string[] ArgsDiasDESDE = _mn.MontaFechas(_mn, "C", DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Month, "N").Split(new Char[] { '|' });
            DateTime _desdefechadiario = Convert.ToDateTime(ArgsDiasDESDE[0]);
            DateTime _hastafechadiario = Convert.ToDateTime(ArgsDiasDESDE[1]);

            List<TrabajadoresCP> LosTrabCP = new TrabajadoresCP().Get_ListaTrabajadores(_mn, "");
            List<Incidencias> LasInci = new Incidencias().Get_ListaIncidencias(_mn, -1, -1);

            DefinicionListadosCab _elListadoCab = new DefinicionListadosCab().ListaDefinicionListadosCab(_mn, " p_definicionlistadoscab.id = '" + 7 + "' ")[0];

            DefinicionListadosCab _lisCab = new DefinicionListadosCab().ListaDefinicionListadosCab(_mn, " p_definicionlistadoscab.id = '" + 7 + "' ")[0];
            List<DefinicionListadosLin> _lisLin = new DefinicionListadosLin().ListaDefinicionListadosLin(_mn, " p_definicionlistadoslin.codi_id = '" + _elListadoCab.Id + "' ");

            // Para no leer tantos datos de la select, se crea una lista
            // con las únicas incidencias que intervienen en el listado
            int _inc = 0;
            List<int> IncidenciasAListar = new List<int>();
            foreach (DefinicionListadosLin _form in _lisLin)
            {
                if (_form.Form != "I00")
                {
                    for (int i = 1; i < _form.Form.Length; i++)
                    {
                        if (string.IsNullOrEmpty(_form.Form.Substring(i - 1, 1)))
                        {
                            break;
                        }
                        else
                        {
                            if (_form.Form.Substring(i - 1, 1) != "I" &&
                                _form.Form.Substring(i - 1, 1) != "N" &&
                                _form.Form.Substring(i - 1, 1) != "R" &&
                                _form.Form.Substring(i - 1, 1) != "Y")
                            {
                                continue;
                            }
                        }

                        if (_form.Form.Substring(i - 1, 1) == "I")
                        {
                            _inc = Convert.ToInt32(_form.Form.Substring(i, 2));
                            IncidenciasAListar.Add(_inc);
                        }
                    }
                }
            }
            List<IncidenciaMesValor> LosDatosDePartida = new List<IncidenciaMesValor>();
            LosDatosDePartida = new HcoLin().GetPersonalizadoDatosDePartida(_mn,
                                      -1,                                // Desde-Hasta Empresa
                                      "", "",                            // Desde-Hasta Trabajador
                                      "C",                               // Pant_tipomes 
                                      _hastafechadiario.Year,                      // Pant_ano
                                       1, 12,                            // Pant_desdemes, Pant_hastames
                                      "01/01/" + _hastafechadiario.Year,            // Pant_desdefecha
                                      _hastafechadiario.ToShortDateString(),       // Pant_hastafecha
                                      "A",                               // Secciones Históricas ó Actuales
                                      false,                             // Sólo activos
                                      false,                             // Sólo bajas
                                      false,                             // Formato plantilla
                                      false,                             // Aplicar fecha de válidez en listados
                                      null,                              // Lista de solo estos Trabajadores
                                      IncidenciasAListar,                // La select leera sólo las incidencias de esta lista (als que intervienen en el listado elejido)  
                                      "TR-PijamaMatrici",                // TR=> el siguiente campo es un código de trabajador; S1-S2-S3-S4=> el siguiente campo es un código de grupo 1-2-3-4
                                      "Todos",                           // Vacío ó un código de Seccón ó un código de Trabajador 
                                      0,                                 // Cuantas lines de p_DefinicionListadLin tiene la casuistica de la Y
                                      LosTrabCP,                    // Maestro TrabajadoresCP
                                      LasInci,                      // Maestro de Incidencias
                                      condicionvuelta,                  // Otra condicion añadida
                                      "N");                              // Busca por lista de solo estas incidencias (no es un listado P00T00)

            List<PresenYPlanifCabecera> _lapresyplan = new HcoLin().PresenciaYPlanifDeCabecera(_mn,
                                                  "",
                                                  "C",
                                                  DateTime.Today.Year, 1, 12,
                                                  " and p_hcocab.stat <> 'X' ");

            List<CrystalImpimir> _datos = new MatriciPijama().GenerarPijama(_mn,
                                                  7,                                     // Id del Listado Pijama
                                                  -1,                                    // Empresa
                                                  "",                                    // Un solo trabajador
                                                  DateTime.Today.Year.ToString(),        // Año
                                                  "C",                                   // Usar Dias de Cierre 
                                                  "1".ToString(),                        // Desde Mes
                                                  _hastafechadiario.Month.ToString(),    // Hasta Mes
                                                  _desdefechadiario.ToShortDateString(), // Desde fecha
                                                  _hastafechadiario.ToShortDateString(), // Hasta Fecha
                                                  null,                              // Lista de solo estos trabajadores 
                                                  _lisCab,
                                                  _lisLin,
                                                  LosTrabCP,
                                                  _lapresyplan,
                                                  LosDatosDePartida,
                                                  false);                               //Bajas No
            if (_datos != null)
            {
                new MatriciPijama().BorradoPrevioPijama(_mn, -1, "");
                new MatriciPijama().CrearPijama(_mn, _datos.OrderBy(x => x.Emple).ThenBy(x => x.Numli).ToList());
            }

        }
        #endregion

        public MatriciPijama()
        {

        }
    }
}