using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


/// <summary>
/// Summary description for CoreDet
/// </summary>
public class CoreDet : CoreAspBase
{
#region Methods

    //---------------------------------------------
    // BASE: INICIALIZAR PAGINA
    //---------------------------------------------
    protected void InicializarDet()
    {
        InicializarBase();
    }

    //-----------------------------------------------------------------------------------
    // Metodo que pasa los valores seleccionados del LstDesde al LstHasta y los quita 
    // del LstDesde dependiendo del parametro borrar
    // Tiene una sobrecarga en la que no se pasa el parametro borrar y que por defecto
    // lo borra.
    //-----------------------------------------------------------------------------------
    protected void PasarItemsListBox(ListBox LstDesde, ListBox LstHasta)
    {
        this.PasarItemsListBox(LstDesde, LstHasta, true);
    }

    protected void PasarItemsListBox(ListBox LstDesde, ListBox LstHasta, bool Borrar)
    {
        ListItem MiItem;

        for (int i = LstDesde.Items.Count - 1; i >= 0; i--)
        {
            MiItem = LstDesde.Items[i];
            if (MiItem.Selected == true)
            {
                LstHasta.Items.Add(MiItem);
                if (Borrar)
                {
                    LstDesde.Items.Remove(MiItem);
                }
            }
        }
    }
 
#endregion
}
