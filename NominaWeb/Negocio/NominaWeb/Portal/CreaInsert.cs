using NominaWeb;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class CreaInsert
    {
        #region get/set

        public int Valor { get; set; }
        public int Valormaximo { get; set; }
        public int Pto1 { get; set; }
        public string Txt1 { get; set; }
        public int Pto2 { get; set; }
        public string Txt2 { get; set; }
        public int Pto3 { get; set; }
        public string Txt3 { get; set; }
        public int Pto4 { get; set; }
        public string Txt4 { get; set; }
        public int Pto5 { get; set; }
        public string Txt5 { get; set; }
        public int Pto6 { get; set; }
        public string Txt6 { get; set; }
        public int Pto7 { get; set; }
        public string Txt7 { get; set; }
        public int Pto8 { get; set; }
        public string Txt8 { get; set; }
        public int Pto9 { get; set; }
        public string Txt9 { get; set; }
        public int Pto10 { get; set; }
        public string Txt10 { get; set; }
        public int Pto11 { get; set; }
        public string Txt11 { get; set; }
        public int Pto12 { get; set; }
        public string Txt12 { get; set; }
        public int Pto13 { get; set; }
        public string Txt13 { get; set; }
        public int Pto14 { get; set; }
        public string Txt14 { get; set; }
        public int Pto15 { get; set; }
        public string Txt15 { get; set; }
        public int Pto16 { get; set; }
        public string Txt16 { get; set; }
        public int Pto17 { get; set; }
        public string Txt17 { get; set; }
        public int Pto18 { get; set; }
        public string Txt18 { get; set; }
        public int Pto19 { get; set; }
        public string Txt19 { get; set; }
        public int Pto20 { get; set; }
        public string Txt20 { get; set; }
        public int Pto21 { get; set; }
        public string Txt21 { get; set; }
        public int Pto22 { get; set; }
        public string Txt22 { get; set; }
        public int Pto23 { get; set; }
        public string Txt23 { get; set; }
        public int Pto24 { get; set; }
        public string Txt24 { get; set; }
        public int Pto25 { get; set; }
		public string NombrePuesto { get; set; }
        public string Txt25 { get; set; }

        private int id;
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        private string nombre;
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        private int identificador;
        public int Identificador
        {
            get { return identificador; }
            set { identificador = value; }
        }
        private int idescala;
        public int IdEscala
        {
            get { return idescala; }
            set { idescala = value; }
        }
        private string nombreEscala;
        public string NombreEscala
        {
            get { return nombreEscala; }
            set { nombreEscala = value; }
        }
        private int instalacion_id;
        public int Instalacion_id
        {
            get { return instalacion_id; }
            set { instalacion_id = value; }
        }
        private int instalacionEmp;
        public int InstalacionEmp
        {
            get { return instalacionEmp; }
            set { instalacionEmp = value; }
        }
        private int instalacionCent;
        public int InstalacionCent
        {
            get { return instalacionCent; }
            set { instalacionCent = value; }
        }
        private int instalacionGrup;
        public int InstalacionGrup
        {
            get { return instalacionGrup; }
            set { instalacionGrup = value; }
        }
        #endregion

        public List<string> CargarTablas(ManagerNomina _mn)
        {
            List<string> nombres = new List<string>();
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = @" SELECT 
                                    t.name AS Tabla
                                FROM sys.tables t
                                ORDER BY t.name;";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            SqlDataReader data = EstaInst.ExecuteReader();
            if (data.HasRows) {
                while (data.Read())
                {
                    nombres.Add(Convert.ToString(data["Tabla"]));
                }
            }
            Conexion.Close();
            return nombres;
        }

        public List<string> CargarCamposPorTabla(ManagerNomina _mn, string nombreTabla)
        {
            List<String> nombres = new List<String>();
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = @" SELECT
                                    c.name as Columna,
                                    ty.name AS TipoDato
                                FROM sys.tables t
                                JOIN sys.columns c ON t.object_id = c.object_id
                                JOIN sys.types ty ON c.user_type_id = ty.user_type_id
                                WHERE t.name = '" + nombreTabla + @"'
                                ORDER BY t.name, c.column_id;";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            SqlDataReader data = EstaInst.ExecuteReader();
            if (data.HasRows)
            {
                while (data.Read())
                {
                    nombres.Add(Convert.ToString(data["Columna"]) + "." + Convert.ToString(data["TipoDato"]));
                }
            }
            Conexion.Close();
            return nombres;
        }

        public List<Dictionary<string, object>> whereSeleccionado(ManagerNomina _mn, string nombreTabla, string where)
        {
            List<Dictionary<string, object>> datos = new List<Dictionary<string, object>>();
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = Comando = $"SELECT * FROM {nombreTabla} WHERE {where};";

            if (where == "")
            {
                Comando = $"SELECT * FROM {nombreTabla};";
            }

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            SqlDataReader data = EstaInst.ExecuteReader();
            if (data.HasRows)
            {
                while (data.Read())
                {
                    var fila = new Dictionary<string, object>();
                    for (int i = 0; i < data.FieldCount; i++)
                    {
                        fila[data.GetName(i)] = data[i];
                    }
                    datos.Add(fila);
                }
            }
            Conexion.Close();
            return datos;
        }

        public List<Dictionary<string, object>> selectSeleccionado(ManagerNomina _mn, string nombreTabla, string select, string where)
        {
            List<Dictionary<string, object>> datos = new List<Dictionary<string, object>>();
            List<RelaTab> relaciones = new RelaTab().GetRelaciones(_mn);
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "";

            foreach (var relacion in relaciones)
            {
                if (select.Contains(relacion.buscar))
                {
                    select = select.Replace(relacion.buscar, relacion.sustituir);
                    nombreTabla += "\n" + relacion.relacion + "\n";
                }
            }

            if (select == "")
            {
                select = "*";
            }
            if (where == "")
            {
                Comando = $"SELECT {select} FROM {nombreTabla};";
            }
            else
            {
                Comando = $"SELECT {select} FROM {nombreTabla} WHERE {where};";
            }


            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            SqlDataReader data = EstaInst.ExecuteReader();
            if (data.HasRows)
            {
                while (data.Read())
                {
                    var fila = new Dictionary<string, object>();
                    for (int i = 0; i < data.FieldCount; i++)
                    {
                        fila[data.GetName(i)] = data[i];
                    }
                    datos.Add(fila);
                }
            }
            Conexion.Close();
            return datos;
        }

        public List<Dictionary<string, object>> selectPersonalizado(ManagerNomina _mn, string contenido)
        {
            List<Dictionary<string, object>> datos = new List<Dictionary<string, object>>();
            List<RelaTab> relaciones = new RelaTab().GetRelaciones(_mn);
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            

            foreach (var relacion in relaciones)
            {
                if (contenido.Contains(relacion.buscar))
                {
                    contenido = contenido.Replace(relacion.buscar, relacion.sustituir);
                    if (contenido.Contains("where"))
                    {
                        contenido = contenido.Replace("where", relacion.relacion + "\nwhere");
                    }
                    else if (contenido.Contains("order by"))
                    {
                        contenido = contenido.Replace("order by", relacion.relacion + "\norder by");
                    }
                    else
                    {
                        contenido += "\n" + relacion.relacion;
                    }
                }
            }
            
            string Comando = contenido;

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            SqlDataReader data = EstaInst.ExecuteReader();
            if (data.HasRows)
            {
                while (data.Read())
                {
                    var fila = new Dictionary<string, object>();
                    for (int i = 0; i < data.FieldCount; i++)
                    {
                        fila[data.GetName(i)] = data[i];
                    }
                    datos.Add(fila);
                }
            }
            Conexion.Close();
            return datos;
        }
    }
}
