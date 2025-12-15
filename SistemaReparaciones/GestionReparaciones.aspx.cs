using System;
using System.Web.UI;

namespace SistemaReparaciones
{
    public partial class GestionReparaciones : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Verificar sesión
                if (Session["Usuario"] == null)
                {
                    Response.Redirect("Login.aspx");
                }

                // Establecer fecha actual
                txtFecha.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar datos
                if (string.IsNullOrEmpty(txtFecha.Text))
                {
                    lblMensaje.Text = "Debe seleccionar una fecha";
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                // Simular guardado (en un proyecto real, aquí iría a la BD)
                string equipo = ddlEquipo.SelectedItem.Text;
                string fecha = txtFecha.Text;
                string estado = ddlEstado.SelectedValue;

                lblMensaje.Text = $"Reparación guardada: {equipo} - {fecha} - {estado}";
                lblMensaje.ForeColor = System.Drawing.Color.Green;

                // Limpiar formulario
                txtFecha.Text = DateTime.Now.ToString("yyyy-MM-dd");
                ddlEstado.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}