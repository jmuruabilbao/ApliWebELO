using System.Threading;

namespace NominaWeb
{

    /// <summary>
    /// Clase para trabajar con procesos multihilo de manera sencilla.
    /// </summary>
    public class ProcesoMultiHilo
    {

        #region Propiedades y variables

        /// <summary>
        /// Proceso activo
        /// </summary>
        public Thread Proceso { get; set; }
        /// <summary>
        /// Mensaje del estado actual del proceso
        /// </summary>
        public string Mensaje { get; set; }
        /// <summary>
        /// Indica si el proceso ha finalizado o sigue trabajando.
        /// </summary>
        public bool ProcesoCompleto { get; set; }
        public bool ProcesoError { get; set; }
        /// <summary>
        /// Indica si queremos que se muestre el progreso 
        /// del proceso en el Panel de Usuario
        /// </summary>
        public bool MostrarEnPanelUsuario { get; set; }
        /// <summary>
        /// Array de argumentos utilizados por el proceso.
        /// </summary>
        public string[] Argumentos { get; set; }

        #endregion        
        
        #region Constructor e inicialización

        /// <summary>
        /// 
        /// </summary>
        public ProcesoMultiHilo()
        {
            this.ProcesoCompleto = false;
            this.MostrarEnPanelUsuario = false;
        }
        
        #endregion

        #region Metodos

        /// <summary>
        /// Finaliza el proceso actual de manera controlada.
        /// </summary>
        public void Finalizar()
        {
            this.ProcesoCompleto = true;
        }
        /// <summary>
        /// Finaliza el proceso actual de manera NO controlada.
        /// Invoca el método Abort() del proceso.
        /// </summary>
        public void FinalizarForzado()
        {
            this.ProcesoCompleto = true;
            try
            {
                this.Proceso.Abort();
                return;
            }
            catch { }
        }
        
        #endregion
    }
}
