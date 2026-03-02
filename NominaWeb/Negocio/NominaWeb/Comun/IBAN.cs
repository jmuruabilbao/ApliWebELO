using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NominaWeb
{
    public class IBAN
    {
        public string DigitoControl(string banc, string sucu, string cuen)
        {
            int Suma = 0;
            string DC1 = "";
            string DC2 = "";
            Suma += Convert.ToInt32(sucu.Substring(3, 1)) * 6;
            Suma += Convert.ToInt32(sucu.Substring(2, 1)) * 3;
            Suma += Convert.ToInt32(sucu.Substring(1, 1)) * 7;
            Suma += Convert.ToInt32(sucu.Substring(0, 1)) * 9;
            Suma += Convert.ToInt32(banc.Substring(3, 1)) * 10;
            Suma += Convert.ToInt32(banc.Substring(2, 1)) * 5;
            Suma += Convert.ToInt32(banc.Substring(1, 1)) * 8;
            Suma += Convert.ToInt32(banc.Substring(0, 1)) * 4;
            Suma %= 11;
            Suma = 11 - Suma;
            if (Suma == 10)
            {
                Suma = 1;
            }
            else
            {
                if (Suma == 11)
                {
                    Suma = 0;
                }
            }
            DC1 = Suma.ToString();
            Suma = 0;
            Suma += Convert.ToInt32(cuen.Substring(9, 1)) * 6;
            Suma += Convert.ToInt32(cuen.Substring(8, 1)) * 3;
            Suma += Convert.ToInt32(cuen.Substring(7, 1)) * 7;
            Suma += Convert.ToInt32(cuen.Substring(6, 1)) * 9;
            Suma += Convert.ToInt32(cuen.Substring(5, 1)) * 10;
            Suma += Convert.ToInt32(cuen.Substring(4, 1)) * 5;
            Suma += Convert.ToInt32(cuen.Substring(3, 1)) * 8;
            Suma += Convert.ToInt32(cuen.Substring(2, 1)) * 4;
            Suma += Convert.ToInt32(cuen.Substring(1, 1)) * 2;
            Suma += Convert.ToInt32(cuen.Substring(0, 1)) * 1;
            Suma %= 11;
            Suma = 11 - Suma;
            if (Suma == 10)
            {
                Suma = 1;
            }
            else
            {
                if (Suma == 11)
                {
                    Suma = 0;
                }
            }
            DC2 = Suma.ToString();
            return DC1 + DC2;
        }

        public string DCIBAN(string banc, string sucu, string cuen, ref string dc)
        {
            //Cálculamos el DC
            dc = DigitoControl(banc, sucu, cuen);
            string ccc = banc + sucu + dc + cuen + "142800"; //E:14 S:28 + 00 a pelo
            Decimal r = 0;
            r = Convert.ToDecimal(ccc) % 97;
            return (98 - r).ToString("00");
        }
    }
}
