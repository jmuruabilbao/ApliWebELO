using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


/// <summary>
/// Summary description for CoreList
/// </summary>
public class CoreList : CoreAspBase
{
    #region Propiedades y variables
    protected GridView ElGrid; 
    #endregion

    #region Methods    
    /// <summary>
    /// Inicializar página
    /// </summary>
    /// <param name="ElGridView">El GridView</param>
    protected void InicializarLista(GridView ElGridView)
    {
        InicializarBase();
        this.ElGrid = ElGridView;
        this.ElGrid.AutoGenerateColumns = false;
        this.ElGrid.AllowPaging = true;
        this.ElGrid.PagerSettings.Mode = PagerButtons.NumericFirstLast;

        //Tamaño del grid (en filas)
        int NumeroFilas = 10;
        //try
        //{
        //    string GRIDSIZE = this.MiManager.GetParametroValor("GRIDSIZE");
        //    if (string.IsNullOrEmpty(GRIDSIZE) == false) 
        //    { 
        //        NumeroFilas = Convert.ToInt32(GRIDSIZE);
        //        if (NumeroFilas <= 5)
        //        {
        //            NumeroFilas = 5;
        //        }
        //    }
        //}
        //catch
        //{
        //    NumeroFilas = 10;
        //}
        this.ElGrid.PageSize = NumeroFilas;

    }
        
    /// <summary>
    /// Cambio de página en el grid
    /// </summary>
    /// <param name="e">e</param>
    /// <param name="MiLista">La Lista</param>
    protected void CambioIndice(GridViewPageEventArgs e, Object MiLista)
    {
        this.ElGrid.PageIndex = e.NewPageIndex;
        this.ElGrid.DataSource = MiLista;
        this.ElGrid.DataBind();
    }
           
    /// <summary>
    /// Borrar Marcados
    /// </summary>
    protected void BorrarMarcados()
    {

        for (int i = 0; i < this.ElGrid.Rows.Count; i++)
        {
            CheckBox MiCheck = (CheckBox)this.ElGrid.Rows[i].Cells[0].Controls[1];
            if (MiCheck.Checked == true)
            {

                int ElId = Convert.ToInt32(this.ElGrid.DataKeys[i].Value.ToString());
                this.BorrarElemento(ElId);
            }

        }

    }

    /// <summary>
    /// Virtual Borrar elemento
    /// </summary>
    /// <param name="IdElemento"></param>
    virtual protected void BorrarElemento(int IdElemento)
    {
    }
        
    /// <summary>
    /// Modificar/Detalle
    /// </summary>
    /// <param name="e"></param>
    /// <returns></returns>
    protected int DetalleFila(GridViewCommandEventArgs e)
    {
        

        int RowIdx = Convert.ToInt32(e.CommandArgument);
        int ElId = Convert.ToInt32(this.ElGrid.DataKeys[RowIdx].Value.ToString());
        return ElId;
    }

    /// <summary>
    /// Selecciona todos los elementos de un gridview. Sólo los que sean visibles.
    /// </summary>
    /// <param name="sender">sender</param>
    /// <param name="e">e</param>
    protected void SeleccionarTodos(object sender, EventArgs e)
    {
        CheckBox cbSelectedHeader = (CheckBox)this.ElGrid.HeaderRow.FindControl("ChkSeleccionarTodos");        

        for (int i = 0; i < this.ElGrid.Rows.Count; i++)
        {
            CheckBox MiCheck = (CheckBox)this.ElGrid.Rows[i].Cells[0].Controls[1];
            if (MiCheck != null && MiCheck.Visible == true)
            {
                MiCheck.Checked = cbSelectedHeader.Checked;
            }
        }
    }

    #endregion
}
