using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASPCONSOLJORGE
{
    public partial class CategoryUserArraySessionVariables : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Opcional: Inicializar el arreglo automáticamente la primera vez que carga la página
            if (!IsPostBack && Session["strCategoryArray"] == null)
            {
                CargarDatosEjemplo();
            }
        }

        protected void btnInit_Click(object sender, EventArgs e)
        {
            CargarDatosEjemplo();
            lblCategory.Text = "Datos de prueba cargados en la Sesión.";
        }

        private void CargarDatosEjemplo()
        {
            // Creamos un arreglo con datos de ejemplo
            string[] strCategoryArray = { "Electrónica", "Ropa", "Hogar", "Deportes", "Juguetes" };
            // Guardamos el arreglo en la variable de sesión
            Session["strCategoryArray"] = strCategoryArray;
        }

        protected void btnLookup_Click(object sender, EventArgs e)
        {
            // 1. Recuperar el arreglo de la sesión de forma segura
            string[] strCategoryArray = Session["strCategoryArray"] as string[];

            // 2. Validar que la sesión no sea nula
            if (strCategoryArray == null)
            {
                lblCategory.Text = "Error: No hay datos guardados en la sesión.";
                return;
            }

            // 3. Validar que el input sea un número
            int i32Index;
            if (int.TryParse(txtIndex.Text, out i32Index))
            {
                // 4. Validar que el índice esté dentro del rango del arreglo
                if (i32Index >= 0 && i32Index < strCategoryArray.Length)
                {
                    lblCategory.Text = "Categoría encontrada: " + strCategoryArray[i32Index];
                }
                else
                {
                    lblCategory.Text = "Error: El índice debe estar entre 0 y " + (strCategoryArray.Length - 1);
                }
            }
            else
            {
                lblCategory.Text = "Error: Por favor ingrese un número válido.";
            }
        }
    }
}