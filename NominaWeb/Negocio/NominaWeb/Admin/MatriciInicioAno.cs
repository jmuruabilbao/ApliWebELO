using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using System.IO;
namespace NominaWeb
{
    public class MatriciInicioAno
    {
        public string InicioAno(ManagerNomina _mn, int Ano)
        {
            string Comando = "";
            string _litwhere = ""; decimal _rdo = 0; decimal _valor95 = 0; decimal _valor97 = 0;
            bool _algotratado = false;

            List<TrabajadoresCP> _lostrab = new TrabajadoresCP().Get_ListaTrabajadores(_mn, "");

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();

            TextWriter sw = new StreamWriter(@"E:\tmp\updatePTRA.txt");

            try
            {
                // Cabecera 1 de Enero
                _litwhere = " and p_hcocab.fech = '01/01/" + Ano + "' and c_trabajadores.codigo in " +
                               "('0390','0411','0412','0425','0448','0453','0458','0471','0472','0474','0477', " +
                               " '0479','0480','0482','0484','0487','0488','0490','0502','0504','0506','0510', " +
                               " '0511','0513','0520','0522','0531','0532','0537','0542','0556','0565','0569', " +
                               " '0578','0589','0594','0601','0605','0606','0608','0624','0635','0638','0639', " +
                               " '0640','0641','0642','0658','0659','0671','0678','0694','0703','0716','0738', " +
                               " '0743','0744','0746','0747','0750','0755','0756','0765','0768','0772','0794', " +
                               " '0797','0816','0827','2058','2059','2073','2097','2134','2146','2155','2157', " +
                               " '2158','2160','2167','2171','2260','2305','2347','2350') ";
                List<HcoCab> _listaHcoCab = new HcoCab().ListaTodoHcoCab(_mn, _litwhere, _lostrab);
                foreach (HcoCab _este in _listaHcoCab.OrderBy(x => x.CodigoEmpresa).ThenBy(x => x.CodTrab).ThenBy(x => x.Fech).ToList())
                {

                    TrabajadoresCP _tr = _lostrab.Find(x => x.Trab_id == _este.Trab);
                    if (_tr != null)
                    {
                        // Lineas 1 de Enero 
                        _litwhere = " and p_hcocab.trab_id = '" + _este.Trab + "' and p_hcolin.fech = '01/01/" + Ano + "' ";
                        List<HcoLin> _listaHcoLin = new HcoLin().Get_ListaHcoLin(_mn, _litwhere, _litwhere, null);

                        // Linea 1 de Enero incidencia Ajustes
                        HcoLin _incajus = _listaHcoLin.Find(x => x.CodigoIncidencia == 90);
                        if (_incajus == null) { continue; }

                        // Hallar saldo líneas
                        _rdo = new HcoLin().HallarSaldo(_mn, _listaHcoLin, _este.Hora, _este.Tota);
                        _algotratado = true;
                        if (_rdo == 0)
                        {
                            Comando = "delete from p_hcolin " +
                                      "where id = '" + _incajus.Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

                        }
                        else
                        {
                            Comando = "update p_hcolin " +
                                      "set time = '" + _rdo.ToString().Replace(",", ".") + "' " +
                                      "where id = '" + _incajus.Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
                        }
                        SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
                        EstaInst.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                sw.Close();
                return new Traduccion().Traduce(_mn, "Error en proceso");
            }
            sw.Close();

            Conexion.Close();

            if (_algotratado)
            {
                return new Traduccion().Traduce(_mn, "Proceso Ok. ");
            }
            else
            {
                return new Traduccion().Traduce(_mn, "No hay datos según la selección");
            }
        }


        //public string InicioAno(ManagerNomina _mn, int Ano)
        //{
        //    string Comando = "";
        //    string _litwhere = ""; decimal _rdo = 0; decimal _valor95 = 0; decimal _valor97 = 0;
        //    bool _algotratado = false;

        //    List<TrabajadoresCP> _lostrab = new TrabajadoresCP().Get_ListaTrabajadores(_mn, "");

        //    string Conecta = _mn.login_datos.instalacion_datos.Conexion;
        //    SqlConnection Conexion = new SqlConnection(Conecta);
        //    Conexion.Open();

        //    TextWriter sw = new StreamWriter(@"E:\tmp\updatePTRA.txt");

        //    try
        //    {
        //        // Cabecera 1 de Enero
        //        _litwhere = " and p_hcocab.fech = '01/01/" + Ano + "' and c_trabajadores.codigo in "+
        //                    "('0390','0392','0425','0429','0439','0443','0445','0471','0472','0473',"+
        //                    "'0479','0480','0481','0484','0487','0490','0491','0499','0507','0508'," +
        //                    "'0511','0519','0520','0522','0531','0541','0549','0555','0556','0564'," +
        //                    "'0583','0585','0588','0590','0600','0606','0608','0610','0613','0621'," +
        //                    "'0624','0627','0640','0642','0647','0650','0651','0658','0659','0671'," +
        //                    "'0673','0674','0675','0683','0693','0694','0696','0699','0703','0712'," +
        //                    "'0720','0727','0738','0743','0744','0750','0765','0772','0777','0802'," +
        //                    "'0803','0815','0816','0817','0821','0823','0827','0830','0831','2073'," +
        //                    "'2133','2146','2155','2157','2158','2165','2178','2186','2188','2191'," +
        //                    "'2199','2207','2209','2285','2301','2305','2332','2335','2350','2376'," +
        //                    "'2475','2476','2493','2507','2638','2642','2647','2658','9030','9031')";

        //        List<HcoCab> _listaHcoCab = new HcoCab().ListaTodoHcoCab(_mn, _litwhere, _lostrab);
        //        foreach (HcoCab _este in _listaHcoCab.OrderBy(x => x.CodigoEmpresa).ThenBy(x => x.CodTrab).ThenBy(x => x.Fech).ToList())
        //        {

        //            TrabajadoresCP _tr = _lostrab.Find(x => x.Trab_id == _este.Trab);
        //            if (_tr != null)
        //            {
        //                // Lineas 1 de Enero 
        //                _litwhere = " and p_hcocab.trab_id = '" + _este.Trab + "' and p_hcolin.fech = '01/01/" + Ano + "' ";
        //                List<HcoLin> _listaHcoLin = new HcoLin().Get_ListaHcoLin(_mn, _litwhere, _litwhere, null);

        //                //// Linea 1 de Enero incidencia Ajustes
        //                //HcoLin _incajus = _listaHcoLin.Find(x => x.CodigoIncidencia == 90);
        //                //if (_incajus == null) { continue; }

        //                //// Hallar saldo líneas
        //                //_rdo = new HcoLin().HallarSaldo(_mn, _listaHcoLin, _este.Hora, _este.Tota);
        //                //_algotratado = true;

        //                //if (_rdo == 0)
        //                //{
        //                //    Comando = "delete from p_hcolin " +
        //                //              "where id = '" + _incajus.Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

        //                //}
        //                //else
        //                //{
        //                //    Comando = "update p_hcolin " +
        //                //              "set time = '" + _rdo.ToString().Replace(",", ".") + "' " +
        //                //              "where id = '" + _incajus.Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                //}
        //                SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
        //                //EstaInst.ExecuteNonQuery();


        //                // Poner 97 en ficha trabajador
        //                // Linea 1 de Enero incidencia 95
        //                HcoLin _incajus97 = _listaHcoLin.Find(x => x.CodigoIncidencia == 97);
        //                if (_incajus97 == null) { continue; }

        //                if (_tr.Coi1 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci1 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi2 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci2 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi3 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci3 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi4 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci4 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi5 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci5 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi6 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci6 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi7 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci7 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi8 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci8 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi9 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci9 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi0 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci0 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //            }
        //        }
        //    }
        //    catch
        //    {
        //        sw.Close();
        //        return new Traduccion().Traduce(_mn, "Error en proceso");
        //    }
        //    sw.Close();

        //    Conexion.Close();

        //    if (_algotratado)
        //    {
        //        return new Traduccion().Traduce(_mn, "Proceso Ok. ");
        //    }
        //    else
        //    {
        //        return new Traduccion().Traduce(_mn, "No hay datos según la selección");
        //    }
        //}

        //public string InicioAno(ManagerNomina _mn, int Ano)
        //{
        //    string Comando = "";
        //    string _litwhere = ""; decimal _rdo = 0; decimal _valor95 = 0; decimal _valor97 = 0;
        //    bool _algotratado = false;

        //    List<TrabajadoresCP> _lostrab = new TrabajadoresCP().Get_ListaTrabajadores(_mn, "");

        //    string Conecta = _mn.login_datos.instalacion_datos.Conexion;
        //    SqlConnection Conexion = new SqlConnection(Conecta);
        //    Conexion.Open();

        //    TextWriter sw = new StreamWriter(@"E:\tmp\updatePTRA.txt");

        //    try
        //    {
        //        // Cabecera 1 de Enero
        //        _litwhere = " and p_hcocab.fech = '01/01/" + Ano + "' ";
        //        List<HcoCab> _listaHcoCab = new HcoCab().ListaTodoHcoCab(_mn, _litwhere, _lostrab);
        //        foreach (HcoCab _este in _listaHcoCab.OrderBy(x => x.CodigoEmpresa).ThenBy(x => x.CodTrab).ThenBy(x => x.Fech).ToList())
        //        {

        //            TrabajadoresCP _tr = _lostrab.Find(x => x.Trab_id == _este.Trab);
        //            if (_tr != null)
        //            {
        //                // Lineas 1 de Enero 
        //                _litwhere = " and p_hcocab.trab_id = '" + _este.Trab + "' and p_hcolin.fech = '01/01/" + Ano + "' ";
        //                List<HcoLin> _listaHcoLin = new HcoLin().Get_ListaHcoLin(_mn, _litwhere, _litwhere, null);

        //                // Linea 1 de Enero incidencia Ajustes
        //                HcoLin _incajus = _listaHcoLin.Find(x => x.CodigoIncidencia == 90);
        //                if (_incajus == null) { continue; }

        //                // Hallar saldo líneas
        //                _rdo = new HcoLin().HallarSaldo(_mn, _listaHcoLin, _este.Hora, _este.Tota);
        //                _algotratado = true;

        //                if (_rdo == 0)
        //                {
        //                    Comando = "delete from p_hcolin " +
        //                              "where id = '" + _incajus.Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

        //                }
        //                else
        //                {
        //                    Comando = "update p_hcolin " +
        //                              "set time = '" + _rdo.ToString().Replace(",", ".") + "' " +
        //                              "where id = '" + _incajus.Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                }
        //                SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
        //                EstaInst.ExecuteNonQuery();

        //                // Poner 95 en ficha trabajador
        //                // Linea 1 de Enero incidencia 95
        //                HcoLin _incajus95 = _listaHcoLin.Find(x => x.CodigoIncidencia == 95);
        //                if (_incajus95 == null) { continue; }

        //                if (_tr.Coi1 == _incajus95.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci1 = '" + _incajus95.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi2 == _incajus95.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci2 = '" + _incajus95.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi3 == _incajus95.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci3 = '" + _incajus95.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi4 == _incajus95.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci4 = '" + _incajus95.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi5 == _incajus95.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci5 = '" + _incajus95.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi6 == _incajus95.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci6 = '" + _incajus95.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi7 == _incajus95.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci7 = '" + _incajus95.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi8 == _incajus95.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci8 = '" + _incajus95.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi9 == _incajus95.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci9 = '" + _incajus95.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi0 == _incajus95.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci0 = '" + _incajus95.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                // Poner 97 en ficha trabajador
        //                // Linea 1 de Enero incidencia 95
        //                HcoLin _incajus97 = _listaHcoLin.Find(x => x.CodigoIncidencia == 97);
        //                if (_incajus97 == null) { continue; }

        //                if (_tr.Coi1 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci1 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi2 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci2 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi3 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci3 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi4 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci4 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi5 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci5 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi6 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci6 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi7 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci7 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi8 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci8 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi9 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci9 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //                if (_tr.Coi0 == _incajus97.Inci)
        //                {
        //                    Comando = "update p_trabajadores set aci0 = '" + _incajus97.Tiempo.ToString().Replace(",", ".") + "' where trab_id = '" + _tr.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
        //                    EstaInst = new SqlCommand(Comando, Conexion); EstaInst.ExecuteNonQuery();
        //                    sw.WriteLine(Comando);
        //                }
        //            }
        //        }
        //    }
        //    catch
        //    {
        //        sw.Close();
        //        return new Traduccion().Traduce(_mn, "Error en proceso");
        //    }
        //    sw.Close();

        //    Conexion.Close();

        //    if (_algotratado)
        //    {
        //        return new Traduccion().Traduce(_mn, "Proceso Ok. ");
        //    }
        //    else
        //    {
        //        return new Traduccion().Traduce(_mn, "No hay datos según la selección");
        //    }
        //}
        public MatriciInicioAno()
        {

        }
    }

}
