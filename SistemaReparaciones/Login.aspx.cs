using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemaReparaciones
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (Session["Usuario"] != null)
            {
                Response.Redirect("Default.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text.Trim();

            
            if (usuario == "admin" && password == "123")
            {
                // Crear sesión
                Session["Usuario"] = usuario;
                Session["NombreUsuario"] = "Administrador";

                // Redirigir a la página principal
                Response.Redirect("Default.aspx");
            }
            else
            {
                // Mostrar error
                lblError.Text = "Usuario o contraseña incorrectos. Intenta con: admin / 123";
                lblError.Visible = true;

                // Limpiar campos
                txtPassword.Text = "";
                txtPassword.Focus();
            }
        }
    }
}