using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;

namespace NominaWeb
{
    public class Tabla
    {
        public string TableName { get; set; }
        public string ColumnName { get; set; }
        public string DateType { get; set; }
        public int MaxLenght { get; set; }
        public int Precision { get; set; }
        public int Scale { get; set; }
        public int IsNullable { get; set; }
        public int PrimaryKey { get; set; }
    }
    public class TablaIndices
    {
        public string TableName { get; set; }
        public string IndexName { get; set; }
        public string IndexType { get; set; }
        public int ColumnOrdinal { get; set; }
        public string ColumnName { get; set; }
        public string ColumnType { get; set; }
    }

    public class Actuvers
    {
        #region Propiedades
        private ManagerNomina MNom = new ManagerNomina();
        public List<Tabla> ColumnasTabla = new List<Tabla>();
        public List<TablaIndices> IndicesTabla = new List<TablaIndices>();
        private string Instruccion;
        private DateTime UltimaFechaActualizada = new DateTime();
        private DateTime CambiosAEstaFecha = new DateTime();
        #endregion

        #region Metodos

        public void ActualizarCP(Logines EsteLogin)
        {
            this.ObtenerUltimaFecha(EsteLogin);
        }

        #region Bloques de Cambios en BD, por fechas.
        public void Actualizar_001(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_TrabajadoresAvisosCab".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_TrabajadoresAvisosCab".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_TrabajadoresAvisosCab".ToUpper() &&
                                                 x.ColumnName == "desdeprevias_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_TrabajadoresAvisosCab add desdeprevias_id int";
                    this.Ejecutar(EsteLogin);
                }
            }
        }
        public void Actualizar_002(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_maestrocursosLN".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE [dbo].[t_maestrocursosLN]( " +
                            "[id] [int] IDENTITY(1,1) NOT NULL, " +
                            "[descripcion] [varchar](50) NULL, " +
                            "[area_id] [int] NULL, " +
                            "[fecha_inicio] [datetime] NULL, " +
                            "[fecha_fin] [datetime] NULL, " +
                            "[proveedor_id] [int] NULL, " +
                            "[lugar] [varchar](50) NULL, " +
                            "[numerohoras] [decimal](10, 2) NULL, " +
                            "[horario] [varchar](50) NULL, " +
                            "[plazas] [int] NULL, " +
                            "[plazasocupadas] [int] NULL, " +
                            "[estado_id] [int] NULL, " +
                            "[f_inicioinscripcion] [datetime] NULL, " +
                            "[f_fininscripcion] [datetime] NULL, " +
                            "[observaciones] [varchar](300) NULL, " +
                            "[horasprevistas] [decimal](10, 2) NULL, " +
                            "[horasreales] [decimal](10, 2) NULL, " +
                            "[asistentesprevistos] [int] NULL, " +
                            "[asistentesreales] [int] NULL, " +
                            "[costeprevisto] [decimal](10, 2) NULL, " +
                            "[costereal] [decimal](10, 2) NULL, " +
                            "[contenido] [int] NULL, " +
                            "[aplicabilidad] [int] NULL, " +
                            "[profesor] [int] NULL, " +
                            "[organizacion] [int] NULL, " +
                            "[implementacion] [int] NULL, " +
                            "[global] [int] NULL, " +
                            "[costeinternoprevisto] [decimal](10, 2) NULL, " +
                            "[costeinternoreal] [decimal](10, 2) NULL, " +
                            "[organosub_1_id] [int] NULL, " +
                            "[organosub_2_id] [int] NULL, " +
                            "[organosub_3_id] [int] NULL, " +
                            "[importeorganismo1] [decimal](10, 2) NULL, " +
                            "[importeorganismo2] [decimal](10, 2) NULL, " +
                            "[importeorganismo3] [decimal](10, 2) NULL, " +
                            "[diasavisar] [int] NULL, " +
                            "[cod_curso] [varchar](20) NULL, " +
                            "[instalacion_id] [int] NULL, " +
                            "[instalacionemp_id] [int] NULL, " +
                            "[instalacioncent_id] [int] NULL, " +
                            "[instalaciongrup_id] [int] NULL) " +
                            "ALTER TABLE t_maestrocursosLN ADD CONSTRAINT PK_t_maestrocursosLN PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_t_maestrocursosLN ON dbo.t_maestrocursosLN(instalacion_id ASC) ";
                this.Ejecutar(EsteLogin);
            }
        }
        public void Actualizar_003(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_trabajadores".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_trabajadores".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_trabajadores".ToUpper() &&
                                                 x.ColumnName == "ajustarplan".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_trabajadores add ajustarplan varchar(1) ";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_trabajadores set ajustarplan = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }
        public void Actualizar_004(Logines EsteLogin)
        {
            // Aumentar de30 a 50 descr
            this.CargaInformacionTabla(EsteLogin, "p_HorariosGruposCab".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_HorariosGruposCab".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_HorariosGruposCab".ToUpper() &&
                                                 x.ColumnName == "descr".ToUpper()) != null)
                {
                    this.Instruccion = "alter table p_HorariosGruposCab alter column descr varchar(50)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }
        public void Actualizar_005(Logines EsteLogin)
        {
            // Cambiar dc01 a dc012 de int a char
            this.CargaInformacionTabla(EsteLogin, "p_EmpresasCierres".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_EmpresasCierres".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_EmpresasCierres".ToUpper() &&
                                                 x.ColumnName == "dc01".ToUpper() &&
                                                 x.DateType == "int".ToUpper()) != null)
                {
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc01 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc02 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc03 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc04 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc05 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc06 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc07 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc08 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc09 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc10 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc11 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc12 varchar(30)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }
        public void Actualizar_006(Logines EsteLogin)
        {
            // Cambiar dc01 a dc012 de int a char
            this.CargaInformacionTabla(EsteLogin, "p_Empresas".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_Empresas".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_Empresas".ToUpper() &&
                                                 x.ColumnName == "dc01".ToUpper()) != null)
                {
                    this.Instruccion = "ALTER TABLE p_empresas DROP COLUMN dc01";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresas DROP COLUMN dc02";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresas DROP COLUMN dc03";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresas DROP COLUMN dc04";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresas DROP COLUMN dc05";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresas DROP COLUMN dc06";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresas DROP COLUMN dc07";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresas DROP COLUMN dc08";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresas DROP COLUMN dc09";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresas DROP COLUMN dc10";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresas DROP COLUMN dc11";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresas DROP COLUMN dc12";
                    this.Ejecutar(EsteLogin);
                }
            }
        }
        public void Actualizar_007(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "a_notificacionesEdificiosCab".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "a_notificacionesEdificiosCab".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE a_notificacionesEdificiosCab( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "codi int NOT NULL, " +
                            "descr varchar(30) NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE a_notificacionesEdificiosCab ADD CONSTRAINT PK_a_notificacionesEdificiosCab PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_a_notificacionesEdificiosCab ON a_notificacionesEdificiosCab(instalacion_id ASC, codi ASC) ";
                this.Ejecutar(EsteLogin);
            }

            this.CargaInformacionTabla(EsteLogin, "a_notificacionesEdificiosLin".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "a_notificacionesEdificiosLin".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE a_notificacionesEdificiosLin( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "codi_id int NOT NULL, " +
                            "udg varchar(10) NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE a_notificacionesEdificiosLin ADD CONSTRAINT PK_a_notificacionesEdificiosLin PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_a_notificacionesEdificiosLin ON a_notificacionesEdificiosLin(instalacion_id ASC, codi_id ASC) ";
                this.Ejecutar(EsteLogin);
            }
        }
        public void Actualizar_008(Logines EsteLogin)
        {
            // Cambiar dc01 a dc012 de int a char
            this.CargaInformacionTabla(EsteLogin, "p_EmpresasCierres".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_EmpresasCierres".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_EmpresasCierres".ToUpper() &&
                                                 x.ColumnName == "dc01".ToUpper() &&
                                                 x.DateType == "int".ToUpper()) != null)
                {
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc01 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc02 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc03 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc04 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc05 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc06 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc07 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc08 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc09 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc10 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc11 varchar(30)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE p_empresascierres ALTER COLUMN dc12 varchar(30)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }
        public void Actualizar_009(Logines Estelogin)
        {
            // Añadir AsignarHorario0 a c_incidencias
            this.CargaInformacionTabla(Estelogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "AsignarHorario0".ToUpper()) == null)
                {
                    this.Instruccion = "ALTER TABLE c_incidencias ADD AsignarHorario0 varchar(1)";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "UPDATE c_incidencias SET AsignarHorario0 = 'N'";
                    this.Ejecutar(Estelogin);
                }
            }
        }
        public void Actualizar_010(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_trabajadorpuestosHco".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorpuestosHco".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE [dbo].[t_trabajadorpuestosHco]( " +
                            "[id] [int] IDENTITY(1,1) NOT NULL, " +
                            "[trab_id] [int] NULL," +
                            "[desf] [datetime]  NOT NULL," +
                            "[hasf] [datetime] NULL," +
                            "[puesto_id] [int] NOT NULL," +
                            "[instalacion_id] [int] NULL," +
                            "[instalacionemp_id] [int] NULL," +
                            "[instalacioncent_id] [int] NULL," +
                            "[instalaciongrup_id] [int] NULL," +
                            "[valor] [decimal](5, 2) NULL," +
                            "[Razon] [varchar](500) NULL,) " +
                            "ALTER TABLE t_trabajadorpuestosHco ADD CONSTRAINT PK_t_trabajadorpuestosHco PRIMARY KEY CLUSTERED (id) ";
                this.Ejecutar(EsteLogin);
            }

            this.CargaInformacionIndicesTabla(EsteLogin, "t_trabajadorpuestosHco".ToUpper());
            if (this.IndicesTabla.Find(x => x.TableName == "t_trabajadorpuestosHco".ToUpper() &&
                                            x.IndexName == "i01_t_trabajadorpuestosHco".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE NONCLUSTERED INDEX i01_t_trabajadorpuestosHco ON dbo.t_trabajadorpuestosHco(instalacion_id ASC, trab_id ASC, puesto_id ASC) ";
                this.Ejecutar(EsteLogin);
            }

            this.CargaInformacionIndicesTabla(EsteLogin, "t_trabajadorpuestosHco".ToUpper());
            if (this.IndicesTabla.Find(x => x.TableName == "t_trabajadorpuestosHco".ToUpper() &&
                                            x.IndexName == "i02_t_trabajadorpuestosHco".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE NONCLUSTERED INDEX i02_t_trabajadorpuestosHco ON dbo.t_trabajadorpuestosHco(instalacion_id ASC, puesto_id ASC, trab_id ASC) ";
                this.Ejecutar(EsteLogin);
            }
        }
        public void Actualizar_011(Logines Estelogin)
        {
            // Añadir colot a c_incidencias
            this.CargaInformacionTabla(Estelogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "colorh".ToUpper()) == null)
                {
                    this.Instruccion = "ALTER TABLE c_incidencias ADD colorh varchar(30)";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "UPDATE c_incidencias SET colorh = '#ffffff'";
                    this.Ejecutar(Estelogin);
                }
            }
        }
        public void Actualizar_012(Logines EsteLogin)
        {
            // Cambiar dc01 a dc012 de int a char
            this.CargaInformacionTabla(EsteLogin, "c_Incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_Incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_Incidencias".ToUpper() &&
                                                 x.ColumnName == "miho".ToUpper() &&
                                                 x.DateType == "decimal".ToUpper() &&
                                                 x.Precision == 4 &&
                                                 x.Scale == 2) != null)
                {
                    this.Instruccion = "ALTER TABLE c_Incidencias ALTER COLUMN miho decimal(6,2)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }
        public void Actualizar_013(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "impedirfichaje".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add impedirfichaje varchar(1)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_014(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "resl_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add resl_id int";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "UPDATE c_incidencias SET resl_id = -1";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_015(Logines EsteLogin)
        {
            // Aumentar de 1000 a 2000 cuerpo
            this.CargaInformacionTabla(EsteLogin, "a_comunicautomplantillas".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "a_comunicautomplantillas".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "a_comunicautomplantillas".ToUpper() &&
                                                 x.ColumnName == "cuerpo".ToUpper()) != null)
                {
                    this.Instruccion = "alter table a_comunicautomplantillas alter column cuerpo varchar(2000)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_016(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "regsireloj".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add regsireloj varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update c_Incidencias set regsireloj = 'S'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_017(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_horarios".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_horarios".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_horarios".ToUpper() &&
                                                 x.ColumnName == "conservarmfj".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_horarios add conservarmfj varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_horarios set conservarmfj = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_018(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_trabajadores".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadores".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadores".ToUpper() &&
                                                 x.ColumnName == "unionentxt".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_trabajadores add unionentxt varchar(100)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_019(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_Trabajadores".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_Trabajadores".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_Trabajadores".ToUpper() &&
                                                 x.ColumnName == "unionentxt".ToUpper()) != null)
                {
                    this.Instruccion = "ALTER TABLE c_Trabajadores DROP COLUMN unionentxt";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_020(Logines EsteLogin)
        {
            // Aumentar de30 a 50 descr
            this.CargaInformacionTabla(EsteLogin, "c_trabajadores".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadores".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadores".ToUpper() &&
                                                 x.ColumnName == "contrasenapdf".ToUpper()) != null)
                {
                    this.Instruccion = "alter table c_trabajadores alter column contrasenapdf varchar(300)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_021(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "a_instalaciones".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "a_instalaciones".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "a_instalaciones".ToUpper() &&
                                                 x.ColumnName == "fabricadopc_carpeta".ToUpper()) == null)
                {
                    this.Instruccion = "alter table a_instalaciones add fabricadopc_carpeta varchar(500)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "alter table a_instalaciones add fabricadoof_carpeta varchar(500)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "alter table a_instalaciones add fabricadoart_carpeta varchar(500)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "alter table a_instalaciones add fabricadoalb_carpeta varchar(500)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "alter table a_instalaciones add fabricadoloc_carpeta varchar(500)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_022(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_Documentos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_Documentos".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_Documentos".ToUpper() &&
                                                 x.ColumnName == "codigopedidocompra".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_Documentos add codigopedidocompra varchar(50)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_023(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "a_registro".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "a_registro".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE [dbo].[a_registro]( " +
                            "[id]      [int]          IDENTITY(1,1) NOT NULL, " +
                            "[user_id] [int]          NOT NULL," +
                            "[fecha]   [datetime]     NOT NULL," +
                            "[url]     [varchar](200) NULL," +
                            "[instalacion_id] [int] NULL," +
                            "[instalacionemp_id] [int] NULL," +
                            "[instalacioncent_id] [int] NULL," +
                            "[instalaciongrup_id] [int] NULL) " +
                            "ALTER TABLE a_registro ADD CONSTRAINT PK_a_registro PRIMARY KEY CLUSTERED (id) ";
                this.Ejecutar(EsteLogin);
            }
        }

        public void Actualizar_024(Logines Estelogin)
        {
            // Añadir colot a c_incidencias
            this.CargaInformacionTabla(Estelogin, "c_documentos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_documentos".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_documentos".ToUpper() &&
                                                 x.ColumnName == "fecha_subida".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_documentos add fecha_subida datetime";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_025(Logines Estelogin)
        {

            //this.Instruccion = "" +
            //    "
            //    "CREATE TABLE [dbo].[t_maestrocursosLNfechastrabs](
            //    "	[id] [int] IDENTITY(1,1) NOT NULL,
            //    "	[cursolnfecha_id] [int] NULL,
            //    "	[trab_id] [int] NULL,
            //    "	[instalacion_id] [int] NULL,
            //    "	[instalacionemp_id] [int] NULL,
            //    "	[instalacioncent_id] [int] NULL,
            //    "	[instalaciongrup_id] [int] NULL)
            this.CargaInformacionTabla(Estelogin, "t_maestrocursosLNexitoformacion".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLNexitoformacion".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE [dbo].[t_maestrocursosLNexitoformacion]( " +
                            "[id]    [int] IDENTITY(1,1) NOT NULL, " +
                            "[fecha] [datetime] NOT NULL," +
                            "[formaciontotal]         [varchar](200) NULL, " +
                            "[formacionplanificada]   [varchar](200) NULL, " +
                            "[formacionnoplanificada] [varchar](200) NULL, " +
                            "[observaciones]          [varchar](500) NULL," +
                            "[instalacion_id]     [int] NULL," +
                            "[instalacionemp_id]  [int] NULL," +
                            "[instalacioncent_id] [int] NULL," +
                            "[instalaciongrup_id] [int] NULL) " +
                            "ALTER TABLE t_maestrocursosLNexitoformacion ADD CONSTRAINT PK_t_maestrocursosLNexitoformacion PRIMARY KEY CLUSTERED (id) ";
                this.Ejecutar(Estelogin);
            }
        }

        public void Actualizar_026(Logines Estelogin)
        {
            // Añadir colot a c_incidencias
            this.CargaInformacionTabla(Estelogin, "c_grupos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_grupos".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_grupos".ToUpper() &&
                                                 x.ColumnName == "email".ToUpper() &&
                                                 x.DateType == "varchar".ToUpper() &&
                                                 x.Precision != 200) == null)
                {
                    this.Instruccion = "alter table c_grupos add email varchar(200)";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_027(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_trabajadorseccionHco".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorseccionHco".ToUpper()) == null)
            {
                this.Instruccion = "CREATE TABLE[dbo].[t_trabajadorseccionHco]( " +
                                   "[id][int] IDENTITY(1, 1) NOT NULL, " +
                                   "[trab_id] [int] NULL, " +
                                   "[desf] [datetime] NOT NULL, " +
                                   "[hasf] [datetime] NULL, " +
                                   "[grupo_id] [int] NOT NULL, " +
                                   "[instalacion_id] [int] NULL, " +
                                   "[instalacionemp_id] [int] NULL, " +
                                   "[instalacioncent_id] [int] NULL, " +
                                   "[instalaciongrup_id] [int] NULL,) " +
                                   "ALTER TABLE t_trabajadorseccionHco ADD CONSTRAINT PK_t_trabajadorseccionHco PRIMARY KEY CLUSTERED (id) " +
                                   "CREATE NONCLUSTERED INDEX i01_t_trabajadorseccionHco ON t_trabajadorseccionHco(instalacion_id ASC, trab_id ASC) ";
                this.Ejecutar(EsteLogin);
            }
        }

        public void Actualizar_028(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_maestrocursosLNfechastrabs".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLNfechastrabs".ToUpper()) == null)
            {
                this.Instruccion = "CREATE TABLE [dbo].[t_maestrocursosLNfechastrabs]( " +
                                   "[id][int] IDENTITY(1, 1) NOT NULL, " +
                                   "[cursolnfecha_id] [int] NULL, " +
                                   "[trab_id] [int] NULL, " +
                                   "[instalacion_id] [int] NULL, " +
                                   "[instalacionemp_id] [int] NULL, " +
                                   "[instalacioncent_id] [int] NULL, " +
                                   "[instalaciongrup_id] [int] NULL,) " +
                                   "ALTER TABLE t_maestrocursosLNfechastrabs ADD CONSTRAINT PK_t_maestrocursosLNfechastrabs PRIMARY KEY CLUSTERED (id) " +
                                   "CREATE NONCLUSTERED INDEX i01_t_maestrocursosLNfechastrabs ON t_maestrocursosLNfechastrabs(instalacion_id ASC, trab_id ASC) ";
                this.Ejecutar(EsteLogin);
            }
        }

        public void Actualizar_029(Logines EsteLogin)
        {
            // Aumentar de50 a 200 descr
            this.CargaInformacionTabla(EsteLogin, "t_maestrocursosLN".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper() &&
                                                 x.ColumnName == "descripcion".ToUpper()) != null)
                {
                    this.Instruccion = "alter table t_maestrocursosLN alter column descripcion varchar(200)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_030(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_maestrocursosLN".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper() &&
                                                 x.ColumnName == "fecha_aviso".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_maestrocursosLN add fecha_aviso datetime";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_031(Logines EsteLogin)
        {
            // Cambiar dc01 a dc012 de int a char
            this.CargaInformacionTabla(EsteLogin, "t_maestrocursosLN".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper() &&
                                                 x.ColumnName == "descripcion".ToUpper() &&
                                                 x.DateType == "varchar".ToUpper() &&
                                                 x.Precision != 500) != null)
                {
                    this.Instruccion = "ALTER TABLE t_maestrocursosLN ALTER COLUMN descripcion varchar(500)";
                    this.Ejecutar(EsteLogin);
                }
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper() &&
                                               x.ColumnName == "cod_curso".ToUpper() &&
                                               x.DateType == "varchar".ToUpper() &&
                                               x.Precision != 500) != null)
                {
                    this.Instruccion = "ALTER TABLE t_maestrocursosLN ALTER COLUMN cod_curso varchar(500)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_032(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "p_Parametros".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_Parametros".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_Parametros".ToUpper() &&
                                                 x.ColumnName == "minutosruta".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_Parametros add minutosruta int";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update p_Parametros set minutosruta = '0'";
                    this.Ejecutar(Estelogin);

                }
            }
        }

        public void Actualizar_033(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_TrabajadoresRutas".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_TrabajadoresRutas".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE p_TrabajadoresRutas( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "trab_id int NOT NULL, " +
                            "hora datetime NULL, " +
                            "latitud varchar(50) NULL, " +
                            "longitud varchar(50) NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE p_TrabajadoresRutas ADD CONSTRAINT PK_p_TrabajadoresRutas PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_p_TrabajadoresRutas ON p_TrabajadoresRutas(instalacion_id ASC, trab_id ASC) ";
                this.Ejecutar(EsteLogin);
            }
        }

        public void Actualizar_034(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "c_trabajadoresavisoscab".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadoresavisoscab".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadoresavisoscab".ToUpper() &&
                                                 x.ColumnName == "inci_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_trabajadoresavisoscab add inci_id int";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update c_trabajadoresavisoscab set inci_id = 1 where inci_id is null";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update c_trabajadoresavisoscab " +
                                       "set inci_id = (select top 1 CL.inci_id " +
                                                      "from c_trabajadoresavisoslin CL " +
                                                      "where CL.instalacion_id = c_trabajadoresavisoscab.instalacion_id and " +
                                                            "CL.trab_id = c_trabajadoresavisoscab.trab_id and " +
                                                            "CL.fdes = c_trabajadoresavisoscab.fdes and " +
                                                            "CL.fhas = c_trabajadoresavisoscab.fhas)";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update c_trabajadoresavisoscab set inci_id = 1 where inci_id is null";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_035(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "mofi".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add mofi varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update c_incidencias set mofi = pore";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_036(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "unli_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add unli_id int";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update c_incidencias set unli_id = 1";
                    this.Ejecutar(EsteLogin);
                }
            }
        }
        public void Actualizar_037(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "p_TrabajadoresNominas".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_TrabajadoresNominas".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_TrabajadoresNominas".ToUpper() &&
                                                 x.ColumnName == "gendesde".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_TrabajadoresNominas add gendesde datetime";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "alter table p_TrabajadoresNominas add genhasta datetime";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_038(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "a_menus".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "a_menus".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "a_menus".ToUpper() &&
                                                 x.ColumnName == "colorM01".ToUpper()) == null)
                {
                    this.Instruccion = "alter table a_menus add colorM01 varchar(30)";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "alter table a_menus add colorM02 varchar(30)";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "alter table a_menus add colorM03 varchar(30)";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "alter table a_menus add colorM04 varchar(30)";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "alter table a_menus add colorM05 varchar(30)";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "alter table a_menus add colorM06 varchar(30)";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "alter table a_menus add colorM07 varchar(30)";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "alter table a_menus add colorM08 varchar(30)";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "alter table a_menus add colorM09 varchar(30)";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "alter table a_menus add colorM10 varchar(30)";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update a_menus set colorM01 = '#228b22'";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update a_menus set colorM02 = '#000080'";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update a_menus set colorM03 = '#ff6347'";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update a_menus set colorM04 = '#ff1493'";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update a_menus set colorM05 = '#8b008b'";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update a_menus set colorM06 = '#a52a2a'";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update a_menus set colorM07 = '#db7093'";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update a_menus set colorM08 = '#6495ed'";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update a_menus set colorM09 = '#ff6347'";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update a_menus set colorM10 = '#8b008b'";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_039(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "p_TrabajadoresMAutom".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_TrabajadoresMAutom".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_TrabajadoresMAutom".ToUpper() &&
                                                 x.ColumnName == "obse".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_TrabajadoresMAutom add obse varchar(500)";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_040(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "p_parametros".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_parametros".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_parametros".ToUpper() &&
                                                 x.ColumnName == "ultfechor".ToUpper()) == null)
                {
                    this.Instruccion = "ALTER TABLE p_parametros ADD ultfechor datetime";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_041(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_liquiunegocio".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_liquiunegocio".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_liquiunegocio".ToUpper() &&
                                                 x.ColumnName == "codigo".ToUpper()) == null)
                {
                    this.Instruccion = "ALTER TABLE t_liquiunegocio ADD codigo int";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update t_liquiunegocio set codigo = id";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_042(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "gviaje".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add gviaje varchar(1) ";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update c_incidencias set gviaje = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_043(Logines EsteLogin)
        {
            // Aumentar de30 a 50 descr
            this.CargaInformacionTabla(EsteLogin, "p_Horarios".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_Horarios".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_Horarios".ToUpper() &&
                                                 x.ColumnName == "nomb".ToUpper()) != null)
                {
                    this.Instruccion = "alter table p_Horarios alter column nomb varchar(100)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_044(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_horarios".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_horarios".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_horarios".ToUpper() &&
                                                 x.ColumnName == "marmas".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_horarios add marmas int";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "alter table p_horarios add marsum decimal(6,2)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_horarios set marmas = 0, marsum = 0";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_045(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_trabajadoresresponsables".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadoresresponsables".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadoresresponsables".ToUpper() &&
                                                 x.ColumnName == "cons".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_trabajadoresresponsables add cons varchar(1)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_046(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_horarios".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_horarios".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_horarios".ToUpper() &&
                                                 x.ColumnName == "compre".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_horarios add compre decimal(6,2)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_horarios set compre = 0";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_047(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "p_Trabajadores".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_Trabajadores".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_Trabajadores".ToUpper() &&
                                                 x.ColumnName == "foma".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_Trabajadores add foma varchar(1)";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update p_Trabajadores set foma = 'N'";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_048(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "factor".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add factor decimal(6,2)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update c_incidencias set factor = 0";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_049(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_trabajadores".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadores".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadores".ToUpper() &&
                                                 x.ColumnName == "director".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_trabajadores add director varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update c_trabajadores set director = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_050(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_horarios".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_horarios".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_horarios".ToUpper() &&
                                                 x.ColumnName == "noav".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_horarios add noav varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_horarios set noav = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_051(Logines EsteLogin)
        {
            //this.CargaInformacionTabla(EsteLogin, "p_TrabajadoresIncContrato".ToUpper());
            //if (this.ColumnasTabla.Find(x => x.TableName == "p_TrabajadoresIncContrato".ToUpper()) == null)
            //{
            //    this.Instruccion =
            //                "CREATE TABLE p_TrabajadoresIncContrato( " +
            //                "id int IDENTITY(1,1) NOT NULL, " +
            //                "Obse varchar(500) NULL, " +
            //                "DptoIncluidos varchar(500) NULL, " +
            //                "DptoExcluidos varchar(500) NULL, " +
            //                "Contratos varchar(500) NULL, " +
            //                "Incidencias varchar(500) NULL, " +
            //                "Horarios varchar(500) NULL, " +
            //                "instalacion_id int NULL, " +
            //                "instalacionemp_id int NULL, " +
            //                "instalacioncent_id int NULL, " +
            //                "instalaciongrup_id int NULL) " +
            //                "ALTER TABLE p_TrabajadoresIncContrato ADD CONSTRAINT PK_p_TrabajadoresIncContrato PRIMARY KEY CLUSTERED (id) " +
            //                "CREATE NONCLUSTERED INDEX i01_p_TrabajadoresIncContrato ON p_TrabajadoresIncContrato(instalacion_id ASC) ";
            //    this.Ejecutar(EsteLogin);
            //    this.Instruccion = "insert into p_TrabajadoresIncContrato values('concepto 232', '', '46,68', '100,150,189,410', '91,92', '1,2,3', 136, 0, 0, 0)"; this.Ejecutar(EsteLogin);
            //    this.Instruccion = "insert into p_TrabajadoresIncContrato values('concepto 139_1','','46,68','200,402,510','93,94','1,2,3',136,0,0,0)"; this.Ejecutar(EsteLogin);
            //    this.Instruccion = "insert into p_TrabajadoresIncContrato values('concepto 139_2','','46,68','502','42,43','1,2,3',136,0,0,0)"; this.Ejecutar(EsteLogin);
            //    this.Instruccion = "insert into p_TrabajadoresIncContrato values('concepto 140','46','','100,150,189','95,96','1,2,3',136,0,0,0)"; this.Ejecutar(EsteLogin);
            //    this.Instruccion = "insert into p_TrabajadoresIncContrato values('concepto 140 (200)','46','','200','97,98','1,2,3',136,0,0,0)"; this.Ejecutar(EsteLogin);
            //    this.Instruccion = "insert into p_TrabajadoresIncContrato values('concepto 141','68','','100,150,189','99','1,2,3',136,0,0,0)"; this.Ejecutar(EsteLogin);
            //    this.Instruccion = "insert into p_TrabajadoresIncContrato values('concepto 262 (volunt)','','46,68','100,150,189','89,90','1,2,3',136,0,0,0)"; this.Ejecutar(EsteLogin);
            //}
        }

        public void Actualizar_052(Logines EsteLogin)
        {
            // Aumentar de20 a 100 descr
            this.CargaInformacionTabla(EsteLogin, "p_TurnosMaestros".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_TurnosMaestros".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_TurnosMaestros".ToUpper() &&
                                                 x.ColumnName == "nombre".ToUpper()) != null)
                {
                    this.Instruccion = "alter table p_TurnosMaestros alter column nombre varchar(100)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_053(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_festivos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_festivos".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_festivos".ToUpper() &&
                                                 x.ColumnName == "espe".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_festivos add espe varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_festivos set espe = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_054(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "c_Incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_Incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_Incidencias".ToUpper() &&
                                                 x.ColumnName == "espe".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_Incidencias add espe varchar(1)";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "alter table c_Incidencias add espevispera varchar(1)";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "alter table c_Incidencias add foespe varchar(30)";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "alter table c_Incidencias add foespevispera varchar(30)";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update c_Incidencias set espe = 'N', espevispera = 'N'";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_055(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_TrabajadoresIncContrato".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_TrabajadoresIncContrato".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE p_TrabajadoresIncContrato( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "Obse varchar(500) NULL, " +
                            "DptoIncluidos varchar(500) NULL, " +
                            "DptoExcluidos varchar(500) NULL, " +
                            "Contratos varchar(500) NULL, " +
                            "Incidencias varchar(500) NULL, " +
                            "Horarios varchar(500) NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE p_TrabajadoresIncContrato ADD CONSTRAINT PK_p_TrabajadoresIncContrato PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_p_TrabajadoresIncContrato ON p_TrabajadoresIncContrato(instalacion_id ASC) ";
                this.Ejecutar(EsteLogin);
            }
        }

        public void Actualizar_056(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "negp".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add negp varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update c_incidencias set negp = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_057(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_turnosmeses".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_turnosmeses".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_turnosmeses".ToUpper() &&
                                                 x.ColumnName == "espe".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_turnosmeses add espe varchar(100)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_058(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "c_Incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_Incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_Incidencias".ToUpper() &&
                                                 x.ColumnName == "foespes".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_Incidencias add foespes varchar(30)";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "alter table c_Incidencias add foespevisperas varchar(30)";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update c_Incidencias set foespes = '', foespevisperas = ''";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_059(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_Incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_Incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_Incidencias".ToUpper() &&
                                                 x.ColumnName == "noge".ToUpper()) != null)
                {
                    this.Instruccion = "alter table c_Incidencias alter column noge varchar(500)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_060(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_TrabajadoresNominas".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_TrabajadoresNominas".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_TrabajadoresNominas".ToUpper() &&
                                                 x.ColumnName == "descr".ToUpper()) != null)
                {
                    this.Instruccion = "alter table p_TrabajadoresNominas alter column descr varchar(100)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_061(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "p_Parametros".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_Parametros".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_Parametros".ToUpper() &&
                                                 x.ColumnName == "desactpausa".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_Parametros add desactpausa varchar(1)";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update p_Parametros set desactpausa = 'N'";
                    this.Ejecutar(Estelogin);

                }
            }
        }

        public void Actualizar_062(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "p_Parametros".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_Parametros".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_Parametros".ToUpper() &&
                                                 x.ColumnName == "ruzfpam".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_Parametros add ruzfpam varchar(500)";
                    this.Ejecutar(Estelogin);
                }
            }
        }
        public void Actualizar_063(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_trabajadores".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadores".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadores".ToUpper() &&
                                                 x.ColumnName == "telf1".ToUpper()) != null)
                {
                    this.Instruccion = "alter table c_trabajadores alter column telf1 varchar(100)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "alter table c_trabajadores alter column telf2 varchar(100)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_064(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_puestoformacion".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_puestoformacion".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE t_puestoformacion( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "puesto_id int NULL, " +
                            "forma_id int NULL, " +
                            "valorminimo int NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE t_puestoformacion ADD CONSTRAINT PK_t_puestoformacion PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_t_puestoformacion ON t_puestoformacion(instalacion_id ASC) ";
                this.Ejecutar(EsteLogin);
            }
        }

        public void Actualizar_065(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_maestroevaluacionestipos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestroevaluacionestipos".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestroevaluacionestipos".ToUpper() &&
                                                 x.ColumnName == "aplicarapuesto".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_maestroevaluacionestipos add aplicarapuesto int";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update t_maestroevaluacionestipos set aplicarapuesto = '1'";
                    this.Ejecutar(Estelogin);

                }
            }
        }

        public void Actualizar_066(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_maestropuestos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestropuestos".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestropuestos".ToUpper() &&
                                                 x.ColumnName == "tipopuesto".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_maestropuestos add tipopuesto int";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update t_maestropuestos set tipopuesto = '1'";
                    this.Ejecutar(Estelogin);

                }
            }
        }

        public void Actualizar_067(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_trabajadorrecomed".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorrecomed".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE t_trabajadorrecomed( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "trab_id int NULL, " +
                            "pues_id int NULL, " +
                            "periodicidad_id int NULL, " +
                            "fcita datetime NOT NULL," +
                            "freco datetime NULL," +
                            "fcadu datetime NULL," +
                            "frevi datetime NULL," +
                            "rdo_id int NULL, " +
                            "Obse varchar(500) NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE t_trabajadorrecomed ADD CONSTRAINT PK_t_trabajadorrecomed PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_t_trabajadorrecomed ON t_trabajadorrecomed(instalacion_id ASC, trab_id ASC) ";
                this.Ejecutar(EsteLogin);
            }
        }

        public void Actualizar_068(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "p_MotivoSancion".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_MotivoSancion".ToUpper()) != null)
            {
                this.Instruccion = "EXEC sp_rename 'p_MotivoSancion', 't_maestrosancionesmotivos', 'OBJECT'";
                this.Ejecutar(Estelogin);
            }

            this.CargaInformacionTabla(Estelogin, "t_trabajadorsancion".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorsancion".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE t_trabajadorsancion( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "trab_id int NOT NULL, " +
                            "fech datetime NOT NULL," +
                            "moti_id int NULL, " +
                            "sanc_id int NULL, " +
                            "Obse varchar(500) NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE t_trabajadorsancion ADD CONSTRAINT PK_t_trabajadorsancion PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_t_trabajadorsancion ON t_trabajadorsancion(instalacion_id ASC, trab_id ASC) ";
                this.Ejecutar(Estelogin);
            }

            this.CargaInformacionTabla(Estelogin, "t_maestrosancionescasti".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrosancionescasti".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE t_maestrosancionescasti( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "nombre varchar(500) NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE t_maestrosancionescasti ADD CONSTRAINT PK_t_maestrosancionescasti PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_t_maestrosancionescasti ON t_maestrosancionescasti(instalacion_id ASC) ";
                this.Ejecutar(Estelogin);
            }

            this.CargaInformacionTabla(Estelogin, "t_maestromedicoperiodicidad".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestromedicoperiodicidad".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE t_maestromedicoperiodicidad( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "nombre varchar(500) NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE t_maestromedicoperiodicidad ADD CONSTRAINT PK_t_maestromedicoperiodicidad PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_t_maestromedicoperiodicidad ON t_maestromedicoperiodicidad(instalacion_id ASC) ";
                this.Ejecutar(Estelogin);
            }

            this.CargaInformacionTabla(Estelogin, "t_maestromedicoresultado".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestromedicoresultado".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE t_maestromedicoresultado( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "nombre varchar(500) NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE t_maestromedicoresultado ADD CONSTRAINT PK_t_maestromedicoresultado PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_t_maestromedicoresultado ON t_maestromedicoresultado(instalacion_id ASC) ";
                this.Ejecutar(Estelogin);
            }
        }
        public void Actualizar_069(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "a_comunicautomtipos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "a_comunicautomtipos".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "a_comunicautomtipos".ToUpper() &&
                                                 x.ColumnName == "tipo".ToUpper()) == null)
                {
                    this.Instruccion = "alter table a_comunicautomtipos add tipo int";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update a_comunicautomtipos set tipo = '0'";
                    this.Ejecutar(Estelogin);

                }
            }
        }
        public void Actualizar_070(Logines EsteLogin)
        {
            // Aumentar de500 a 2000 descr
            this.CargaInformacionTabla(EsteLogin, "a_notificaciones".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "a_notificaciones".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "a_notificaciones".ToUpper() &&
                                                 x.ColumnName == "cuerpo".ToUpper()) != null)
                {
                    this.Instruccion = "alter table a_notificaciones alter column cuerpo varchar(2000)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_071(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_maestroevaluacionesplanLin".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestroevaluacionesplanLin".ToUpper()) != null)
            {
                this.Instruccion = "drop index i01_t_maestroevaluacionesplanlin ON t_maestroevaluacionesplanlin";
                this.Ejecutar(EsteLogin);

                this.Instruccion = "CREATE NONCLUSTERED INDEX i01_t_maestroevaluacionesplanlin ON dbo.t_maestroevaluacionesplanlin(instalacion_id ASC, codi_id ASC) ";
                this.Ejecutar(EsteLogin);
            }
        }

        public void Actualizar_072(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "sxe6".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add sxe6 decimal(6,2)";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update c_incidencias set sxe6 = 0";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_073(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "calfesnoche_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add calfesnoche_id int";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update c_incidencias set calfesnoche_id = (select id from p_turnosmaestros where codigo = 0)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "alter table c_incidencias add forcalfesnoche  varchar(30)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_074(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_trabajadorcursos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcursos".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcursos".ToUpper() &&
                                                 x.ColumnName == "fini".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_trabajadorcursos add fini datetime";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "alter table t_trabajadorcursos add ffin datetime";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_075(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_maestrocursosLN".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper() &&
                                                 x.ColumnName == "extint".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_maestrocursosLN add extint varchar(1)";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update t_maestrocursosLN set extint = '0'";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_076(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_maestroestados".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestroestados".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestroestados".ToUpper() &&
                                                 x.ColumnName == "acti".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_maestroestados add acti varchar(1)";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update t_maestroestados set acti = 'N'";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_077(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_maestroevaluacionestipos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestroevaluacionestipos".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestroevaluacionestipos".ToUpper() &&
                                                 x.ColumnName == "aplicarapuesto".ToUpper()) != null)
                {
                    this.Instruccion = "ALTER TABLE t_maestroevaluacionestipos DROP COLUMN aplicarapuesto";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_078(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_maestroevaluacionesplanCab".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestroevaluacionesplanCab".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestroevaluacionesplanCab".ToUpper() &&
                                                 x.ColumnName == "puesto_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_maestroevaluacionesplanCab add puesto_id int";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update t_maestroevaluacionesplanCab set puesto_id = (select id from t_maestropuestos where codigo = 0)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_079(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_maestroevaluacionesplanLin".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestroevaluacionesplanLin".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestroevaluacionesplanLin".ToUpper() &&
                                                 x.ColumnName == "opcional".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_maestroevaluacionesplanLin add opcional varchar(1)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_080(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "c_EmpresasArea".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_EmpresasArea".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE c_EmpresasArea( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "nombre varchar(500) NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE c_EmpresasArea ADD CONSTRAINT PK_c_EmpresasArea PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_c_EmpresasArea ON c_EmpresasArea(instalacion_id ASC) ";
                this.Ejecutar(Estelogin);
            }

            this.CargaInformacionTabla(Estelogin, "c_EmpresasObjeto".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_EmpresasObjeto".ToUpper()) == null)
            {
                this.Instruccion =
                           "CREATE TABLE c_EmpresasObjeto( " +
                           "id int IDENTITY(1,1) NOT NULL, " +
                           "nombre varchar(500) NULL, " +
                           "instalacion_id int NULL, " +
                           "instalacionemp_id int NULL, " +
                           "instalacioncent_id int NULL, " +
                           "instalaciongrup_id int NULL) " +
                           "ALTER TABLE c_EmpresasObjeto ADD CONSTRAINT PK_c_EmpresasObjeto PRIMARY KEY CLUSTERED (id) " +
                           "CREATE NONCLUSTERED INDEX i01_c_EmpresasObjeto ON c_EmpresasObjeto(instalacion_id ASC) ";
                this.Ejecutar(Estelogin);
            }

            this.CargaInformacionTabla(Estelogin, "c_EmpresasDuracion".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_EmpresasDuracion".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE c_EmpresasDuracion( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "nombre varchar(500) NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE c_EmpresasDuracion ADD CONSTRAINT PK_c_EmpresasDuracion PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_c_EmpresasDuracion ON c_EmpresasDuracion(instalacion_id ASC) ";
                this.Ejecutar(Estelogin);
            }

            this.CargaInformacionTabla(Estelogin, "c_EmpresasLugar".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_EmpresasLugar".ToUpper()) == null)
            {
                this.Instruccion =
                           "CREATE TABLE c_EmpresasLugar( " +
                           "id int IDENTITY(1,1) NOT NULL, " +
                           "nombre varchar(500) NULL, " +
                           "instalacion_id int NULL, " +
                           "instalacionemp_id int NULL, " +
                           "instalacioncent_id int NULL, " +
                           "instalaciongrup_id int NULL) " +
                           "ALTER TABLE c_EmpresasLugar ADD CONSTRAINT PK_c_EmpresasLugar PRIMARY KEY CLUSTERED (id) " +
                           "CREATE NONCLUSTERED INDEX i01_c_EmpresasLugar ON c_EmpresasLugar(instalacion_id ASC) ";
                this.Ejecutar(Estelogin);
            }
        }

        public void Actualizar_081(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_empresas".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_empresas".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_empresas".ToUpper() &&
                                                 x.ColumnName == "area_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_empresas add area_id int , obje_id int , dura_id int  , luga_id int, " +
                                                                  "area2_id int, obje2_id int, dura2_id int , luga2_id int, " +
                                                                  "area3_id int, obje3_id int, dura3_id int , luga3_id int ";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update c_empresas set area_id = -1, obje_id = -1, dura_id = -1, luga_id = -1, " +
                                                             "area2_id = -1, obje2_id = -1, dura2_id = -1, luga2_id = -1, " +
                                                             "area3_id = -1, obje3_id = -1, dura3_id = -1, luga3_id = -1";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_082(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "c_Grado".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_Grado".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE c_Grado( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "codgrado varchar(4) NULL, " +
                            "descgrado varchar(500) NULL, " +
                            "equ1_id int NULL, " +
                            "equ2_id int NULL, " +
                            "equ3_id int NULL, " +
                            "equ4_id int NULL, " +
                            "equ5_id int NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE c_Grado ADD CONSTRAINT PK_c_Grado PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_c_Grado ON c_Grado(instalacion_id ASC) ";
                this.Ejecutar(Estelogin);
            }
        }

        public void Actualizar_083(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_trabajadores".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadores".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadores".ToUpper() &&
                                                 x.ColumnName == "tit1_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_trabajadores add tit1_id int, tit2_id int, tit3_id int, tit4_id int," +
                                                                      "tia1 int, tia2 int, tia3 int, tia4 int, " +
                                                                      "grt1_id int, grt2_id int, grt3_id int, grt4_id int," +
                                                                      "gra1 int, gra2 int, gra3 int, gra4 int";
                    this.Ejecutar(EsteLogin);

                    this.Instruccion = "alter table c_trabajadores add expt_id int, exti int, exfd datetime, exfh datetime, exfb datetime, exco decimal(12,2)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_084(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_titulacion".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_titulacion".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_titulacion".ToUpper() &&
                                                 x.ColumnName == "equ1_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_titulacion add equ1_id int, equ2_id int, equ3_id int, equ4_id int, equ5_id int";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_085(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_hcocab".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_hcocab".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_hcocab".ToUpper() &&
                                                 x.ColumnName == "rep1_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_hcocab add rep1_id int, rep2_id int, rep3_id int, rep4_id int, rep5_id int," +
                                                                 "ret1 decimal(6,2), ret2 decimal(6,2), ret3 decimal(6,2), ret4 decimal(6,2),ret5 decimal(6,2) ";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_hcocab set rep1_id = -1, rep2_id = -1, rep3_id = -1, rep4_id = -1, rep5_id = -1, ret1 = 0, ret2 = 0,ret3 = 0,ret4 = 0,ret5 = 0";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_086(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_hcocab".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_hcocab".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_hcocab".ToUpper() &&
                                                 x.ColumnName == "repv".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_hcocab add repv varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_hcocab set repv = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_087(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_maestrocapacidades".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocapacidades".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocapacidades".ToUpper() &&
                                                 x.ColumnName == "tipo".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_maestrocapacidades add tipo int, observaciones varchar(500), riesgoele int, equ1_id int, equ2_id int, equ3_id int, equ4_id int";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update t_maestrocapacidades set tipo = -1, riesgoele = -1, equ1_id = -1, equ2_id = -1, equ3_id = -1, equ4_id = -1";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_088(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_maestrocursosLN".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper() &&
                                                 x.ColumnName == "objetivo".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_maestrocursosLN add objetivo varchar(500), dirigidoa varchar(500), responsable varchar(500), fprevista datetime, freal datetime, eficaz varchar(1), faccionfor datetime";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_089(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_partestareas".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_partestareas".ToUpper()) != null)
            {
                this.Instruccion = "EXEC sp_rename 't_partestareas', 't_trabajadorpartes', 'OBJECT'";
                this.Ejecutar(Estelogin);
            }

            this.CargaInformacionTabla(Estelogin, "t_partestareasinicios".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_partestareasinicios".ToUpper()) != null)
            {
                this.Instruccion = "EXEC sp_rename 't_partestareasinicios', 't_trabajadorpartesinicios', 'OBJECT'";
                this.Ejecutar(Estelogin);
            }

            this.CargaInformacionTabla(Estelogin, "t_partesproyectos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_partesproyectos".ToUpper()) != null)
            {
                this.Instruccion = "EXEC sp_rename 't_partesproyectos', 't_partesclientesobras', 'OBJECT'";
                this.Ejecutar(Estelogin);
            }

            this.CargaInformacionTabla(Estelogin, "t_partestiposllamadas".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_partestiposllamadas".ToUpper()) != null)
            {
                this.Instruccion = "EXEC sp_rename 't_partestiposllamadas', 't_partestrabajosarealizar', 'OBJECT'";
                this.Ejecutar(Estelogin);
            }

            this.CargaInformacionTabla(Estelogin, "t_trabajadorpartesIE".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorpartesIE".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE t_trabajadorpartesIE( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "trab_id int NULL, " +
                            "fecha datetime NOT NULL, " +
                            "clienteobra_id int NULL, " +
                            "trabajorealizado_id int NULL, " +
                            "inci_id int NULL, " +

                            "valor decimal(10, 2) NULL, " +
                            "obse varchar(500) NULL, " +
                            "resp_id int NULL, " +
                            "fecharesp datetime NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE t_trabajadorpartesIE ADD CONSTRAINT PK_t_trabajadorpartesIE PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_t_trabajadorpartesIE ON t_trabajadorpartesIE(instalacion_id ASC, trab_id ASC, fecha ASC, clienteobra_id, trabajorealizado_id) ";
                this.Ejecutar(Estelogin);
            }
        }

        public void Actualizar_090(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "partes".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add partes varchar(1)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_091(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_trabajadorpartesIE".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorpartesIE".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorpartesIE".ToUpper() &&
                                                 x.ColumnName == "parv".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_trabajadorpartesIE add parv varchar(1)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_092(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "a_auditoria".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "a_auditoria".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE a_auditoria( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "login_id int NOT NULL, " +
                            "fecha datetime NOT NULL, " +
                            "tabla varchar(100) NOT NULL, " +
                            "accion varchar(100) NOT NULL, " +
                            "contenido varchar(1000) NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE a_auditoria ADD CONSTRAINT PK_a_auditoria PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_a_auditoria ON a_auditoria(instalacion_id ASC, login_id ASC) ";
                this.Ejecutar(Estelogin);
            }
        }

        public void Actualizar_093(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_documentos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_documentos".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_documentos".ToUpper() &&
                                                 x.ColumnName == "requierefirma".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_documentos add requierefirma varchar(1), fecfirma datetime, dispositivo varchar(1000), consentimiento varchar(1)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_094(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_maestrocodigosfor".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocodigosfor".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE t_maestrocodigosfor( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "area_id int NOT NULL, " +
                            "codigo varchar(10) NOT NULL, " +
                            "nombre varchar(1000) NULL, " +
                            "bonificable varchar(1) NULL, " +
                            "caducameses int NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE t_maestrocodigosfor ADD CONSTRAINT PK_t_maestrocodigosfor PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_t_maestrocodigosfora ON t_maestrocodigosfor(instalacion_id ASC, area_id ASC, codigo ASC) ";
                this.Ejecutar(Estelogin);
            }
        }
        public void Actualizar_095(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "c_documentosfirmas".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_documentosfirmas".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE c_documentosfirmas( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "codigo varchar(10) NULL, " +
                            "ejex int NULL, " +
                            "ejey int NULL, " +
                            "ancho int NULL, " +
                            "alto int NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE c_documentosfirmas ADD CONSTRAINT PK_c_documentosfirmas PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_c_documentosfirmasa ON c_documentosfirmas(instalacion_id ASC) ";
                this.Ejecutar(Estelogin);
            }
        }

        public void Actualizar_096(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_maestrocursosLN".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper() &&
                                                 x.ColumnName == "codigoforma_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_maestrocursosLN add codigoforma_id int";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update t_maestrocursosLN set codigoforma_id = '0'";
                    this.Ejecutar(Estelogin);
                }
            }
        }
        public void Actualizar_097(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_maestrocodigosgrado".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocodigosgrado".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE t_maestrocodigosgrado( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "tipo int NOT NULL, " +
                            "codigo varchar(10) NOT NULL, " +
                            "nombre varchar(1000) NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE t_maestrocodigosgrado ADD CONSTRAINT PK_t_maestrocodigosgrado PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_t_maestrocodigosgrado ON t_maestrocodigosgrado(instalacion_id ASC, tipo ASC, codigo ASC) ";
                this.Ejecutar(Estelogin);
            }
        }
        public void Actualizar_098(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_maestrocapacidades".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocapacidades".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocapacidades".ToUpper() &&
                                                 x.ColumnName == "equ1_id".ToUpper()) != null)
                {
                    this.Instruccion = "ALTER TABLE t_maestrocapacidades DROP COLUMN tipo, observaciones, equ1_id, equ2_id, equ3_id, equ4_id";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "ALTER TABLE t_maestrocapacidades add codgrado_id int, codforma_id int";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update t_maestrocapacidades set codgrado_id = -1, codforma_id = -1";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_099(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_maestrocapacidades".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocapacidades".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocapacidades".ToUpper() &&
                                                 x.ColumnName == "riesgoele".ToUpper()) != null)
                {
                    this.Instruccion = "ALTER TABLE t_maestrocapacidades DROP COLUMN riesgoele";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_100(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_maestrocursosLN".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper() &&
                                                 x.ColumnName == "fprevista".ToUpper()) != null)
                {
                    this.Instruccion = "ALTER TABLE t_maestrocursosLN DROP COLUMN fprevista, freal, faccionfor";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_101(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_maestrocursosLN".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper() &&
                                                 x.ColumnName == "bonif".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_maestrocursosLN add bonif varchar(1),grupofor_id int, fefecto datetime, caduca varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update t_maestrocursosLN set bonif = 'N', grupofor_id = -1, caduca ='N'";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion =
                           "CREATE TABLE t_maestrogruposfor( " +
                           "id int IDENTITY(1,1) NOT NULL, " +
                           "nombre varchar(100) NULL, " +
                           "instalacion_id int NULL, " +
                           "instalacionemp_id int NULL, " +
                           "instalacioncent_id int NULL, " +
                           "instalaciongrup_id int NULL) " +
                           "ALTER TABLE t_maestrogruposfor ADD CONSTRAINT PK_t_maestrogruposfor PRIMARY KEY CLUSTERED (id) " +
                           "CREATE NONCLUSTERED INDEX i01_t_maestrogruposfor ON t_maestrogruposfor(instalacion_id ASC) ";
                    this.Ejecutar(EsteLogin);

                }
            }
        }

        public void Actualizar_102(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_trabajadorcursos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcursos".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcursos".ToUpper() &&
                                                 x.ColumnName == "fini".ToUpper()) != null)
                {
                    this.Instruccion = "ALTER TABLE t_trabajadorcursos DROP COLUMN fini, ffin";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_103(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "p_DefinicionListadosLin".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_DefinicionListadosLin".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_DefinicionListadosLin".ToUpper() &&
                                                 x.ColumnName == "inci_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_DefinicionListadosLin add inci_id int";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update p_DefinicionListadosLin set inci_id = (select id from c_incidencias where codigo = 0)";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_104(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "c_documentosfirmas".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_documentosfirmas".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_documentosfirmas".ToUpper() &&
                                                x.ColumnName == "ejex".ToUpper()) != null)
                {
                    this.Instruccion = "EXEC sp_RENAME 'c_documentosfirmas.ejex', 'horiz', 'COLUMN'";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "EXEC sp_RENAME 'c_documentosfirmas.ejey', 'verti', 'COLUMN'";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_105(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "c_documentos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_documentos".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_documentos".ToUpper() &&
                                                 x.ColumnName == "acuserecibo".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_documentos add acuserecibo varchar(1)";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_106(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_maestrotiposgrado".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrotiposgrado".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE t_maestrotiposgrado( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "nombre varchar(1000) NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE t_maestrotiposgrado ADD CONSTRAINT PK_t_maestrotiposgrado PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_t_maestrotiposgrado ON t_maestrotiposgrado(instalacion_id ASC) ";
                this.Ejecutar(Estelogin);
            }
        }

        public void Actualizar_107(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_maestrocodigosgrado".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocodigosgrado".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocodigosgrado".ToUpper() &&
                                                x.ColumnName == "tipo".ToUpper()) != null)
                {
                    this.Instruccion = "EXEC sp_RENAME 't_maestrocodigosgrado.tipo', 'tipo_id', 'COLUMN'";
                    this.Ejecutar(EsteLogin);
                }
            }

        }

        public void Actualizar_108(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_agrupacionespuestosCB".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_agrupacionespuestosCB".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_agrupacionespuestosCB".ToUpper() &&
                                                 x.ColumnName == "instalacion_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_agrupacionespuestosCB add instalacion_id int";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update t_agrupacionespuestosCB set instalacion_id = (select id_instalacion from a_Instalaciones)";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "alter table t_agrupacionespuestosLN add instalacion_id int";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update t_agrupacionespuestosLN set instalacion_id = (select id_instalacion from a_Instalaciones)";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "alter table t_hojaservicio add instalacion_id int";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update t_hojaservicio set instalacion_id = (select id_instalacion from a_Instalaciones)";
                    this.Ejecutar(Estelogin);
                }
            }

            this.CargaInformacionTabla(Estelogin, "_logAuditoria".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "_logAuditoria".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "_logAuditoria".ToUpper() &&
                                                 x.ColumnName == "instalacion_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table _logAuditoria add instalacion_id int";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update _logAuditoria set instalacion_id = (select id_instalacion from a_Instalaciones)";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_109(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "p_TurnosMaestros".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_TurnosMaestros".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_TurnosMaestros".ToUpper() &&
                                                 x.ColumnName == "finde".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_TurnosMaestros add finde varchar(1)";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update p_TurnosMaestros set finde = 'N'";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_110(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "a_parametros".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "a_parametros".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "a_parametros".ToUpper() &&
                                                 x.ColumnName == "valor".ToUpper()) != null)
                {
                    this.Instruccion = "alter table a_parametros alter column valor varchar(1000)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_111(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "p_horarios".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_horarios".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_horarios".ToUpper() &&
                                                 x.ColumnName == "reapa".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_horarios add reapa datetime";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_112(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "cpltarsim".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add cpltarsim varchar(1)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_113(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_trabajadores".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadores".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadores".ToUpper() &&
                                                 x.ColumnName == "tit1_id".ToUpper()) != null)
                {
                    this.Instruccion = "ALTER TABLE c_trabajadores DROP COLUMN tit1_id,tit2_id,tit3_id,tit4_id,tia1,tia2,tia3,tia4,grt1_id,grt2_id,grt3_id,grt4_id,gra1,gra2,gra3,gra4";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_114(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_Grado".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_Grado".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_Grado".ToUpper() &&
                                                 x.ColumnName == "equ1_id".ToUpper()) != null)
                {
                    this.Instruccion = "ALTER TABLE c_Grado DROP COLUMN equ1_id,equ2_id,equ3_id,equ4_id,equ5_id";
                    this.Ejecutar(EsteLogin);
                }
            }
            this.CargaInformacionTabla(EsteLogin, "c_Titulacion".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_Titulacion".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_Titulacion".ToUpper() &&
                                                 x.ColumnName == "equ1_id".ToUpper()) != null)
                {
                    this.Instruccion = "ALTER TABLE c_Titulacion DROP COLUMN equ1_id,equ2_id,equ3_id,equ4_id,equ5_id";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_115(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_horarios".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_horarios".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_horarios".ToUpper() &&
                                                 x.ColumnName == "noregulcom".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_horarios add noregulcom varchar(1), exa5 int, ex5m int";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_horarios set exa5 = 0, ex5m = 0, noregulcom = 'N'";
                }
            }
        }

        public void Actualizar_116(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_maestromedicoestado".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestromedicoestado".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE t_maestromedicoestado( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "nombre varchar(500) NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE t_maestromedicoestado ADD CONSTRAINT PK_t_maestromedicoestado PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_t_maestromedicoestado ON t_maestromedicoestado(instalacion_id ASC) ";
                this.Ejecutar(Estelogin);
            }

            this.CargaInformacionTabla(Estelogin, "t_maestromedicolugar".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestromedicolugar".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE t_maestromedicolugar( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "nombre varchar(500) NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE t_maestromedicolugar ADD CONSTRAINT PK_t_maestromedicolugar PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_t_maestromedicolugar ON t_maestromedicolugar(instalacion_id ASC) ";
                this.Ejecutar(Estelogin);
            }
        }

        public void Actualizar_117(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_trabajadorrecomed".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorrecomed".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorrecomed".ToUpper() &&
                                                 x.ColumnName == "fcita".ToUpper()) != null)
                {
                    this.Instruccion = "ALTER TABLE t_trabajadorrecomed DROP COLUMN fcita";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "alter table t_trabajadorrecomed add estado_id int, horarevi datetime, lugar_id int, acude varchar(1), punu_id int";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update t_trabajadorrecomed set estado_id = -1, lugar_id = -1, acude = 'P', punu_id = -1";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_118(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_trabajadores".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_trabajadores".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_trabajadores".ToUpper() &&
                                                 x.ColumnName == "canarias".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_trabajadores add canarias varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_trabajadores set canarias = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_119(Logines EsteLogin)
        {
            // Aumentar de 20 a 100 nombre
            this.CargaInformacionTabla(EsteLogin, "p_Terminales".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_Terminales".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_Terminales".ToUpper() &&
                                                 x.ColumnName == "nombre".ToUpper()) != null)
                {
                    this.Instruccion = "alter table p_Terminales alter column nombre varchar(100)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_120(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_Horarios".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_Horarios".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_Horarios".ToUpper() &&
                                                 x.ColumnName == "nosup".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_Horarios add nosup datetime, nosup_id int";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_Horarios set nosup_id = -1";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_121(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_trabajadorcursos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcursos".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcursos".ToUpper() &&
                                                 x.ColumnName == "fini".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_trabajadorcursos add fini datetime";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "alter table t_trabajadorcursos add ffin datetime";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_122(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_trabajadorcursos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcursos".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcursos".ToUpper() &&
                                                 x.ColumnName == "fecha_aviso".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_trabajadorcursos add fecha_aviso datetime";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_123(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_trabajadorcursos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcursos".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcursos".ToUpper() &&
                                                 x.ColumnName == "fefecto".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_trabajadorcursos add fefecto datetime";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_124(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_maestrocursosLN".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocursosLN".ToUpper() &&
                                                 x.ColumnName == "costesD".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_maestrocursosLN add costesd decimal(10,2), costesi decimal(10,2), satismedia decimal(6,2), transfmedia decimal(6,2), asistentesporc decimal(6,2)," +
                                       "capacitacion varchar(1), ambiental varchar(1), social varchar(1), gobernanza varchar(1) ";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update t_maestrocursosLN set costesd = 0, costesi = 0, satismedia = 0, transfmedia = 0, asistentesporc = 0";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_125(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "a_comunicautomplantillas".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "a_comunicautomplantillas".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "a_comunicautomplantillas".ToUpper() &&
                                                 x.ColumnName == "CodigosContratoPracticas".ToUpper()) == null)
                {
                    this.Instruccion = "alter table a_comunicautomplantillas add CodigosContratoPracticas varchar(500) ";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_126(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_hcocab".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_hcocab".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_hcocab".ToUpper() &&
                                                 x.ColumnName == "obsr".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_hcocab add obsr varchar(300)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }
        public void Actualizar_127(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_hcocab".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_hcocab".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_hcocab".ToUpper() &&
                                                 x.ColumnName == "valiresp".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_hcocab add valiresp varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_hcocab set valiresp = 'S'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_128(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_TrabajadoresVacaciones".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_TrabajadoresVacaciones".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_TrabajadoresVacaciones".ToUpper() &&
                                                 x.ColumnName == "valor".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_TrabajadoresVacaciones add valor decimal(10,2)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_TrabajadoresVacaciones set valor = 0";
                    this.Ejecutar(EsteLogin);
                }
            }

            this.CargaInformacionTabla(EsteLogin, "p_empresas".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_empresas".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_empresas".ToUpper() &&
                                                 x.ColumnName == "soloinci".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_empresas add soloinci varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_empresas set soloinci = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_129(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_horarios".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_horarios".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_horarios".ToUpper() &&
                                                 x.ColumnName == "exceptofin".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_horarios add exceptofin varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_horarios set exceptofin = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_130(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_trabajadorcapacidad".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcapacidad".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcapacidad".ToUpper() &&
                                                 x.ColumnName == "fhasta".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_trabajadorcapacidad add fhasta datetime";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_131(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_trabajadorcapacidad".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcapacidad".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcapacidad".ToUpper() &&
                                                 x.ColumnName == "proveedor_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_trabajadorcapacidad add proveedor_id int";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update t_trabajadorcapacidad set proveedor_id = -1";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_132(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_maestrocodigosgrado".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocodigosgrado".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocodigosgrado".ToUpper() &&
                                                 x.ColumnName == "tienequiv".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_maestrocodigosgrado add tienequiv varchar(1)";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update t_maestrocodigosgrado set tienequiv = 'N'";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_133(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_trabajadorrecomed".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorrecomed".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorrecomed".ToUpper() &&
                                                 x.ColumnName == "frevi2".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_trabajadorrecomed add frevi2 datetime, horarevi2 datetime, lugar2_id int, acude2 varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update t_trabajadorrecomed set lugar2_id = -1, acude2 = 'P'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_134(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_maestromedicoestado".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestromedicoestado".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestromedicoestado".ToUpper() &&
                                                 x.ColumnName == "comunica_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_maestromedicoestado add nuevoestado_id int, comunica_id int ";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update t_maestromedicoestado set nuevoestado_id = -1, comunica_id = -1";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_135(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_trabajadorrecomed".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorrecomed".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorrecomed".ToUpper() &&
                                                 x.ColumnName == "avisoantes_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_trabajadorrecomed add avisoantes_id int";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update t_trabajadorrecomed set avisoantes_id = -1";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_136(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_trabajadorevaluaciones".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorevaluaciones".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorevaluaciones".ToUpper() &&
                                                 x.ColumnName == "fechacreacion".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_trabajadorevaluaciones add fechacreacion datetime";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_137(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_horarios".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_horarios".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_horarios".ToUpper() &&
                                                 x.ColumnName == "soloenfin".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_horarios add soloenfin varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_horarios set soloenfin = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_138(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_trabajadorevaluaciones".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorevaluaciones".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorevaluaciones".ToUpper() &&
                                                 x.ColumnName == "valorador2_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_trabajadorevaluaciones add valorador2_id int,valorador3_id int,valorador4_id int, fecvalorador datetime,fecvalorador2 datetime,fecvalorador3 datetime,fecvalorador4 datetime";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update t_trabajadorevaluaciones set valorador2_id = -1,valorador3_id = -1,valorador4_id = -1";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_139(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "p_terminales".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_terminales".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_terminales".ToUpper() &&
                                                 x.ColumnName == "inci_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_terminales add inci_id int, valor decimal(6,2) ";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update p_terminales set valor = 0, inci_id = (select id from c_incidencias where codigo = 0)";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_140(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "p_TerminalesGruposCab".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_TerminalesGruposCab".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE dbo.p_TerminalesGruposCab( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "nombre varchar(500) NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE p_TerminalesGruposCab ADD CONSTRAINT PK_p_TerminalesGruposCab PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_p_TerminalesGruposCab ON p_TerminalesGruposCab(instalacion_id ASC) ";
                this.Ejecutar(Estelogin);
            }

            this.CargaInformacionTabla(Estelogin, "p_TerminalesGruposLin".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_TerminalesGruposLin".ToUpper()) == null)
            {
                this.Instruccion =
                            "CREATE TABLE dbo.p_TerminalesGruposLin( " +
                            "id int IDENTITY(1,1) NOT NULL, " +
                            "cabe_id int NOT NULL, " +
                            "term_id int NOT NULL, " +
                            "instalacion_id int NULL, " +
                            "instalacionemp_id int NULL, " +
                            "instalacioncent_id int NULL, " +
                            "instalaciongrup_id int NULL) " +
                            "ALTER TABLE p_TerminalesGruposLin ADD CONSTRAINT PK_p_TerminalesGruposLin PRIMARY KEY CLUSTERED (id) " +
                            "CREATE NONCLUSTERED INDEX i01_p_TerminalesGruposLin ON p_TerminalesGruposLin(instalacion_id ASC) ";
                this.Ejecutar(Estelogin);
            }

            this.CargaInformacionTabla(Estelogin, "p_trabajadores".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_trabajadores".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_trabajadores".ToUpper() &&
                                                 x.ColumnName == "tegr_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_trabajadores add tegr_id int";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update p_trabajadores set tegr_id = -1";
                    this.Ejecutar(Estelogin);
                }
            }

        }

        public void Actualizar_141(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_trabajadorcapacidad".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcapacidad".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcapacidad".ToUpper() &&
                                                 x.ColumnName == "fcadu".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_trabajadorcapacidad add fcadu datetime";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_142(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_maestrocodigosgrado".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocodigosgrado".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocodigosgrado".ToUpper() &&
                                                 x.ColumnName == "escala_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_maestrocodigosgrado add escala_id int";
                    this.Ejecutar(Estelogin);
                    this.Instruccion = "update t_maestrocodigosgrado set escala_id = -1";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_143(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_maestrocodigosgrado".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocodigosgrado".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestrocodigosgrado".ToUpper() &&
                                                 x.ColumnName == "tienequiv".ToUpper()) != null)
                {
                    this.Instruccion = "ALTER TABLE t_maestrocodigosgrado DROP COLUMN tienequiv";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_144(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "c_trabajadores".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadores".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadores".ToUpper() &&
                                                 x.ColumnName == "telfempr".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_trabajadores add telfempr varchar(100), telfemer varchar(100), carnet varchar(1), pasapo varchar(1), fechacarnet datetime, fechapasapo datetime";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_145(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_maestropuestos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_maestropuestos".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_maestropuestos".ToUpper() &&
                                                 x.ColumnName == "grado_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_maestropuestos add grado_id int";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update t_maestropuestos set grado_id = -1";
                    this.Ejecutar(Estelogin);

                }
            }
        }

        public void Actualizar_146(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_trabajadorpuestosHco".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorpuestosHco".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorpuestosHco".ToUpper() &&
                                                 x.ColumnName == "div1_id".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_trabajadorpuestosHco add div1_id int";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update t_trabajadorpuestosHco set div1_id = -1";
                    this.Ejecutar(Estelogin);

                }
            }
        }

        public void Actualizar_147(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "noelimsimar".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add noelimsimar varchar(1) ";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update c_incidencias set noelimsimar = 'N'";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_148(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "t_trabajadorcursos".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcursos".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcursos".ToUpper() &&
                                                 x.ColumnName == "forcertificada".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_trabajadorcursos add forcertificada varchar(1) ";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update t_trabajadorcursos set forcertificada = 'N'";
                    this.Ejecutar(Estelogin);
                }
            }

            this.CargaInformacionTabla(Estelogin, "t_trabajadorcapacidad".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcapacidad".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorcapacidad".ToUpper() &&
                                                 x.ColumnName == "forcertificada".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_trabajadorcapacidad add forcertificada varchar(1) ";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update t_trabajadorcapacidad set forcertificada = 'N'";
                    this.Ejecutar(Estelogin);
                }
            }

        }

        public void Actualizar_149(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "topehasta".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add topehasta varchar(5)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_150(Logines Estelogin)
        {
            this.Instruccion = "update a_logines set menurh_id = -1";
            this.Ejecutar(Estelogin);
        }

        public void Actualizar_151(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_trabajadorpartesIE".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorpartesIE".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorpartesIE".ToUpper() &&
                                                 x.ColumnName == "inci_id".ToUpper()) != null)
                {
                    this.Instruccion = "EXEC sp_RENAME 't_trabajadorpartesIE.inci_id', 'in01_id', 'COLUMN'";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "EXEC sp_RENAME 't_trabajadorpartesIE.valor', 'va01', 'COLUMN'";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "alter table t_trabajadorpartesIE add in02_id int, va02 decimal(10,2),in03_id int, va03 decimal(10,2),in04_id int, va04 decimal(10,2),in05_id int, va05 decimal(10,2)," +
                                                                            "in06_id int, va06 decimal(10,2),in07_id int, va07 decimal(10,2),in08_id int, va08 decimal(10,2),in09_id int, va09 decimal(10,2)," +
                                                                            "in10_id int, va10 decimal(10, 2)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update t_trabajadorpartesIE set in02_id = -1, va02 = 0,in03_id = -1, va03 = 0,in04_id = -1, va04 = 0, in05_id = -1, va05 = 0," +
                                                                       "in06_id = -1, va06 = 0,in07_id = -1, va07 = 0,in08_id = -1, va08 = 0, in09_id = -1, va09 = 0," +
                                                                       "in10_id = -1, va10 = 0";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_152(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_trabajadorpartesIE".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorpartesIE".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorpartesIE".ToUpper() &&
                                                 x.ColumnName == "fecharesp".ToUpper()) != null)
                {
                    this.Instruccion = "ALTER TABLE t_trabajadorpartesIE DROP COLUMN fecharesp";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "EXEC sp_RENAME 't_trabajadorpartesIE.parv', 'bloqueado', 'COLUMN'";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "EXEC sp_rename 't_trabajadorpartesIE', 't_trabajadorpartesWeb', 'OBJECT'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_153(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "posicionensaldo".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add posicionensaldo int ";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update c_incidencias set posicionensaldo = 0";
                    this.Ejecutar(Estelogin);
                }
            }
        }

        public void Actualizar_154(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "pet_fechasanterioresalta".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add pet_fechasanterioresalta varchar(1)";
                    this.Ejecutar(EsteLogin);

                    this.Instruccion = "update c_incidencias set pet_fechasanterioresalta = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_155(Logines Estelogin)
        {
            this.CargaInformacionTabla(Estelogin, "c_trabajadores".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadores".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_trabajadores".ToUpper() &&
                                                 x.ColumnName == "comoper".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_trabajadores add comoper varchar(1)";
                    this.Ejecutar(Estelogin);

                    this.Instruccion = "update c_trabajadores set comoper = 'N'";
                    this.Ejecutar(Estelogin);
                }
            }
        }
        public void Actualizar_156(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_empresas".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_empresas".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_empresas".ToUpper() &&
                                                 x.ColumnName == "pestainci".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_empresas add pestainci varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_empresas set pestainci = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_157(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "p_empresas".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "p_empresas".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "p_empresas".ToUpper() &&
                                                 x.ColumnName == "pestasaldo".ToUpper()) == null)
                {
                    this.Instruccion = "alter table p_empresas add pestasaldo varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update p_empresas set pestasaldo = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_158(Logines EsteLogin)
        {
            // Cambiar dc01 a dc012 de int a char
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "topehasta".ToUpper() &&
                                                 x.DateType == "varchar".ToUpper()) != null)
                {
                    this.Instruccion = "update c_incidencias set topehasta = ''";
                    this.Ejecutar(EsteLogin);

                    this.Instruccion = "ALTER TABLE c_incidencias ALTER COLUMN topehasta datetime";
                    this.Ejecutar(EsteLogin);

                    this.Instruccion = "update c_incidencias set topehasta = null";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_159(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "pet_cantrh".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add pet_cantrh varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update c_incidencias set pet_cantrh = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_160(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "tiposal".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add tiposal varchar(1), incluprev varchar(1)";
                    this.Ejecutar(EsteLogin);
                    this.Instruccion = "update c_incidencias set tiposal = 'N', incluprev = 'N' ";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_161(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "poresolorh".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add poresolorh varchar(1)";
                    this.Ejecutar(EsteLogin);

                    this.Instruccion = "update c_incidencias set poresolorh = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_162(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "a_menus".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "a_menus".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "a_menus".ToUpper() &&
                                                 x.ColumnName == "movilusu".ToUpper()) == null)
                {
                    this.Instruccion = "alter table a_menus add movilusu varchar(1), movilres varchar(1)";
                    this.Ejecutar(EsteLogin);

                    this.Instruccion = "update a_menus set movilusu = 'N', movilres = 'N'";
                    this.Ejecutar(EsteLogin);

                    this.Instruccion = "update a_menus set movilusu = 'S' where codigo = 900";
                    this.Ejecutar(EsteLogin);

                    this.Instruccion = "update a_menus set movilres = 'S' where codigo = 901";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_163(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "festivosrh".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add festivosrh varchar(1)";
                    this.Ejecutar(EsteLogin);

                    this.Instruccion = "update c_incidencias set festivosrh = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_164(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "modonegativo".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add modonegativo varchar(1)";
                    this.Ejecutar(EsteLogin);

                    this.Instruccion = "update c_incidencias set modonegativo = 'N'";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_165(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "partesorden".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add partesorden int";
                    this.Ejecutar(EsteLogin);

                    this.Instruccion = "update c_incidencias set partesorden = 0";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_166(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "t_trabajadorpartesWeb".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorpartesWeb".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "t_trabajadorpartesWeb".ToUpper() &&
                                                 x.ColumnName == "ano".ToUpper()) == null)
                {
                    this.Instruccion = "alter table t_trabajadorpartesWeb add ano int, mes int";
                    this.Ejecutar(EsteLogin);

                    this.Instruccion = "update t_trabajadorpartesWeb set ano = 0, mes = 0";
                    this.Ejecutar(EsteLogin);
                }
            }
        }

        public void Actualizar_167(Logines EsteLogin)
        {
            this.CargaInformacionTabla(EsteLogin, "c_incidencias".ToUpper());
            if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper()) != null)
            {
                if (this.ColumnasTabla.Find(x => x.TableName == "c_incidencias".ToUpper() &&
                                                 x.ColumnName == "textreloj".ToUpper()) == null)
                {
                    this.Instruccion = "alter table c_incidencias add textreloj varchar(100)";
                    this.Ejecutar(EsteLogin);
                }
            }
        }
        #endregion

        #region Sqls
        public void CargaInformacionTabla(Logines Estelogin, string _tabla)
        {
            string Conecta = "";

            string _litwheretabla = "";
            if (string.IsNullOrEmpty(_tabla) == false)
            {
                _litwheretabla = "WHERE c.object_id = OBJECT_ID('" + _tabla + "')";
            }
            this.ColumnasTabla = new List<Tabla>();

            if (Estelogin == null)
            {
                Conecta = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
                Conecta = this.MNom.CryptoAige("D", Conecta);
            }
            else
            {
                Conecta = Estelogin.Conexion;
            }
            string Comando = "select d.name TableName,c.name ColumnName,t.Name DataType,c.max_length MaxLength,c.precision,c.scale,c.is_nullable,ISNULL(i.is_primary_key, 0) PrimaryKey " +
                             "from sys.columns c " +
                             "INNER JOIN sysobjects d ON d.id = c.object_id " +
                             "INNER JOIN sys.types t ON c.user_type_id = t.user_type_id " +
                             "LEFT OUTER JOIN sys.index_columns ic ON ic.object_id = c.object_id AND ic.column_id = c.column_id " +
                             "LEFT OUTER JOIN sys.indexes i ON ic.object_id = i.object_id AND ic.index_id = i.index_id " +
                             _litwheretabla;
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Tabla ElDato = new Tabla();
                        ElDato.TableName = Convert.ToString(reader["TableName"]).ToUpper();
                        ElDato.ColumnName = Convert.ToString(reader["ColumnName"]).ToUpper();
                        ElDato.DateType = Convert.ToString(reader["DataType"]).ToUpper();
                        ElDato.MaxLenght = Convert.ToInt16(reader["MaxLength"]);
                        ElDato.Precision = Convert.ToInt16(reader["precision"]);
                        ElDato.Scale = Convert.ToInt16(reader["scale"]);
                        ElDato.IsNullable = Convert.ToInt16(reader["is_nullable"]);
                        ElDato.PrimaryKey = Convert.ToInt16(reader["PrimaryKey"]);
                        this.ColumnasTabla.Add(ElDato);
                    }
                    reader.Close();
                }
                connection.Close();
            }
        }

        public void CargaInformacionIndicesTabla(Logines Estelogin, string _tabla)
        {
            string _litwheretabla = "";
            if (string.IsNullOrEmpty(_tabla) == false)
            {
                _litwheretabla = "WHERE t.name ='" + _tabla + "' ";
            }
            this.ColumnasTabla = new List<Tabla>();

            string Conecta = Estelogin.Conexion;
            string Comando = "SELECT TableName = t.Name, IndexName = i.Name, IndexType = i.type_desc, " +
                                    "ColumnOrdinal = Ic.key_ordinal, ColumnName = c.name, ColumnType = ty.name " +
                             "FROM sys.indexes i " +
                             "INNER JOIN sys.tables t ON t.object_id = i.object_id " +
                             "INNER JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id " +
                             "INNER JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id " +
                             "INNER JOIN sys.types ty ON c.system_type_id = ty.system_type_id " +
                             _litwheretabla + " " +
                             "ORDER BY t.Name, i.name, ic.key_ordinal ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TablaIndices ElDato = new TablaIndices();
                        ElDato.TableName = Convert.ToString(reader["TableName"]).ToUpper();
                        ElDato.IndexName = Convert.ToString(reader["IndexName"]).ToUpper();
                        ElDato.IndexType = Convert.ToString(reader["IndexType"]).ToUpper();
                        ElDato.ColumnOrdinal = Convert.ToInt16(reader["ColumnOrdinal"]);
                        ElDato.ColumnName = Convert.ToString(reader["ColumnName"]);
                        ElDato.ColumnType = Convert.ToString(reader["ColumnType"]);
                        this.IndicesTabla.Add(ElDato);
                    }
                    reader.Close();
                }
                connection.Close();
            }
        }

        public void ObtenerUltimaFecha(Logines EsteLogin)
        {
            string _s = "";
            string Conecta = EsteLogin.Conexion;
            string Comando = "select top 1 fechaactuvers from a_instalaciones where id_instalacion = '" + EsteLogin.Instalacion + "' ";
            try
            {
                using (SqlConnection Conexion = new SqlConnection(Conecta))
                {
                    Conexion.Open();
                    SqlCommand select = new SqlCommand(Comando, Conexion);
                    SqlDataReader reader = select.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            _s = Convert.ToString(reader["fechaactuvers"]);
                            if (string.IsNullOrEmpty(_s)) { this.UltimaFechaActualizada = DateTime.MinValue; } else { this.UltimaFechaActualizada = Convert.ToDateTime(_s); }
                        }
                        reader.Close();
                    }
                    Conexion.Close();
                }
            }
            catch
            {
                this.Instruccion = "alter table a_instalaciones add fechaactuvers datetime";
                this.Ejecutar(EsteLogin);
                this.UltimaFechaActualizada = new DateTime(2020, 01, 01, 0, 0, 0);
            }


            //string Conecta = EsteLogin.Conexion;
            //    string Comando = "select top 1 fechaactuvers " +
            //                     "from a_instalaciones " +
            //                     "where id_instalacion = '" + EsteLogin.Instalacion + "' ";
            //    SqlConnection Conexion = new SqlConnection(Conecta);
            //    Conexion.Open();
            //    SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            //    this.UltimaFechaActualizada = (DateTime)EstaInst.ExecuteScalar();
            //    Conexion.Close();
            //}
            //catch
            //{
            //    this.Instruccion = "alter table a_instalaciones add fechaactuvers datetime";
            //    this.Ejecutar(EsteLogin);
            //    this.UltimaFechaActualizada = new DateTime(2020, 01, 01, 0, 0, 0);
            //}
        }

        public void ActualizarUltimafecha(Logines EsteLogin)
        {
            if (EsteLogin == null)
            {
                // Desde la pagina de inicio, antes de usuario y contrasela,
                // por si hay campos nuevos en a_instalaciones
                this.CargaInformacionTabla(EsteLogin, "a_Instalaciones".ToUpper());
                if (this.ColumnasTabla.Find(x => x.TableName == "a_Instalaciones".ToUpper()) != null)
                {
                    if (this.ColumnasTabla.Find(x => x.TableName == "a_Instalaciones".ToUpper() &&
                                                     x.ColumnName == "fabricadopc_carpeta".ToUpper()) == null)
                    {
                        this.Instruccion = "alter table a_instalaciones add fabricadopc_carpeta varchar(500)";
                        this.Ejecutar(EsteLogin);
                        this.Instruccion = "alter table a_instalaciones add fabricadoof_carpeta varchar(500)";
                        this.Ejecutar(EsteLogin);
                        this.Instruccion = "alter table a_instalaciones add fabricadoart_carpeta varchar(500)";
                        this.Ejecutar(EsteLogin);
                        this.Instruccion = "alter table a_instalaciones add fabricadoalb_carpeta varchar(500)";
                        this.Ejecutar(EsteLogin);
                        this.Instruccion = "alter table a_instalaciones add fabricadoloc_carpeta varchar(500)";
                        this.Ejecutar(EsteLogin);
                    }
                    if (this.ColumnasTabla.Find(x => x.TableName == "a_Instalaciones".ToUpper()) != null)
                    {
                        if (this.ColumnasTabla.Find(x => x.TableName == "a_Instalaciones".ToUpper() &&
                                                         x.ColumnName == "colorB01".ToUpper()) == null)
                        {
                            this.Instruccion = "alter table a_Instalaciones add colorB01 varchar(30)";
                            this.Ejecutar(EsteLogin);
                            this.Instruccion = "alter table a_Instalaciones add colorB02 varchar(30)";
                            this.Ejecutar(EsteLogin);
                            this.Instruccion = "update a_Instalaciones set colorB01 = '#808080'";
                            this.Ejecutar(EsteLogin);
                            this.Instruccion = "update a_Instalaciones set colorB02 = '#1b92a8'";
                            this.Ejecutar(EsteLogin);
                        }
                    }
                    if (this.ColumnasTabla.Find(x => x.TableName == "a_instalaciones".ToUpper() &&
                                                     x.ColumnName == "clientid".ToUpper()) == null)
                    {
                        this.Instruccion = "alter table a_instalaciones add clientid varchar(500)";
                        this.Ejecutar(EsteLogin);
                        this.Instruccion = "alter table a_instalaciones add projectid varchar(500)";
                        this.Ejecutar(EsteLogin);
                        this.Instruccion = "alter table a_instalaciones add clientsecret varchar(500)";
                        this.Ejecutar(EsteLogin);
                        this.Instruccion = "alter table a_instalaciones add oauth2carpeta varchar(500)";
                        this.Ejecutar(EsteLogin);
                    }
                    if (this.ColumnasTabla.Find(x => x.TableName == "a_instalaciones".ToUpper() &&
                                                    x.ColumnName == "titulos_carpeta".ToUpper()) == null)
                    {
                        this.Instruccion = "alter table a_instalaciones add titulos_carpeta varchar(500)";
                        this.Ejecutar(EsteLogin);
                    }
                    if (this.ColumnasTabla.Find(x => x.TableName == "a_instalaciones".ToUpper() &&
                                                    x.ColumnName == "correo_avisos".ToUpper()) == null)
                    {
                        this.Instruccion = "alter table a_instalaciones add correo_avisos varchar(500)";
                        this.Ejecutar(EsteLogin);
                    }
                    if (this.ColumnasTabla.Find(x => x.TableName == "a_instalaciones".ToUpper() &&
                                                    x.ColumnName == "smstfno".ToUpper()) == null)
                    {
                        this.Instruccion = "alter table a_instalaciones add smstfno varchar(50),smstfnodebug varchar(50),smssid varchar(200),smstoken varchar(200) ";
                        this.Ejecutar(EsteLogin);
                        this.Instruccion = "update a_instalaciones set smstfno = '', smstfnodebug = '', smssid = '', smstoken = ''";
                        this.Ejecutar(EsteLogin);
                    }
                    if (this.ColumnasTabla.Find(x => x.TableName == "a_instalaciones".ToUpper() &&
                                                    x.ColumnName == "muestradeta".ToUpper()) == null)
                    {
                        this.Instruccion = "alter table a_instalaciones add muestradeta varchar(1) ";
                        this.Ejecutar(EsteLogin);
                        this.Instruccion = "update a_instalaciones set muestradeta = 'N'";
                        this.Ejecutar(EsteLogin);
                    }
                    if (this.ColumnasTabla.Find(x => x.TableName == "a_instalaciones".ToUpper() &&
                                                    x.ColumnName == "usufoto".ToUpper()) == null)
                    {
                        this.Instruccion = "alter table a_instalaciones add usufoto varchar(1), usudocs varchar(1) ";
                        this.Ejecutar(EsteLogin);
                        this.Instruccion = "update a_instalaciones set usufoto = 'N', usudocs = 'N'";
                        this.Ejecutar(EsteLogin);
                    }
                    if (this.ColumnasTabla.Find(x => x.TableName == "a_instalaciones".ToUpper() &&
                                                     x.ColumnName == "nuevano".ToUpper()) == null)
                    {
                        this.Instruccion = "alter table a_instalaciones add nuevano varchar(1) ";
                        this.Ejecutar(EsteLogin);
                        this.Instruccion = "update a_instalaciones set nuevano = 'N'";
                        this.Ejecutar(EsteLogin);
                    }

                }
            }
            else
            {
                string connectionString = EsteLogin.Conexion;
                string query = "UPDATE a_instalaciones SET fechaactuvers = @fecha WHERE id_instalacion = @id";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Convertir la fecha correctamente
                        DateTime fecha = new DateTime(this.CambiosAEstaFecha.Year, this.CambiosAEstaFecha.Month, this.CambiosAEstaFecha.Day, this.CambiosAEstaFecha.Hour, this.CambiosAEstaFecha.Minute, this.CambiosAEstaFecha.Second);

                        // Agregar parámetros
                        cmd.Parameters.AddWithValue("@fecha", fecha);
                        cmd.Parameters.AddWithValue("@id", EsteLogin.Instalacion);  // Ajusta el ID según tu necesidad

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                    conn.Close();
                }


                //this.Instruccion = "update a_instalaciones " +
                //                   "set fechaactuvers = '" + this.CambiosAEstaFecha + "' " +
                //                   "where id_instalacion = '" + EsteLogin.Instalacion + "' ";
                //string Conecta = EsteLogin.Conexion;
                //SqlConnection Conexion = new SqlConnection(Conecta);
                //Conexion.Open();
                //SqlCommand EstaInst = new SqlCommand(this.Instruccion, Conexion);
                //EstaInst.ExecuteNonQuery();
                //Conexion.Close();
            }
        }

        public void Ejecutar(Logines Estelogin)
        {
            string Conecta = "";
            if (Estelogin == null)
            {
                Conecta = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
                Conecta = this.MNom.CryptoAige("D", Conecta);
            }
            else
            {
                Conecta = Estelogin.Conexion;
            }
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(this.Instruccion, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }
        #endregion

        #endregion
    }
}