using SistemaReparaciones.BLL;
using SistemaReparaciones.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemaReparaciones
{
    public partial class GestionTecnicos : System.Web.UI.Page
    {
        private TecnicoBLL tecnicoBLL = new TecnicoBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Verificar sesión
                if (Session["Usuario"] == null)
                {
                    Response.Redirect("Login.aspx");
                }

                CargarTecnicos();
            }
        }

        private void CargarTecnicos()
        {
            var tecnicos = tecnicoBLL.ListarTecnicos();
            gvTecnicos.DataSource = tecnicos;
            gvTecnicos.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var tecnico = new Tecnico
                {
                    Nombre = txtNombre.Text,
                    Especialidad = ddlEspecialidad.SelectedValue
                };

                // Si hay un ID oculto, es edición
                if (!string.IsNullOrEmpty(hdnTecnicoID.Value))
                {
                    tecnico.TecnicoID = Convert.ToInt32(hdnTecnicoID.Value);
                    tecnicoBLL.ActualizarTecnico(tecnico);
                    lblMensaje.Text = "Técnico actualizado correctamente";
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    tecnicoBLL.AgregarTecnico(tecnico);
                    lblMensaje.Text = "Técnico agregado correctamente";
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                }

                LimpiarFormulario();
                CargarTecnicos();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void gvTecnicos_RowEditing(object sender, GridViewEditEventArgs e)
        {
            // Obtener el ID del técnico a editar
            int tecnicoID = Convert.ToInt32(gvTecnicos.DataKeys[e.NewEditIndex].Value);
            var tecnico = tecnicoBLL.ObtenerTecnicoPorID(tecnicoID);

            if (tecnico != null)
            {
                hdnTecnicoID.Value = tecnico.TecnicoID.ToString();
                txtNombre.Text = tecnico.Nombre;
                ddlEspecialidad.SelectedValue = tecnico.Especialidad;
                lblMensaje.Text = "Editando técnico: " + tecnico.Nombre;
                lblMensaje.ForeColor = System.Drawing.Color.Blue;
            }
        }

        protected void gvTecnicos_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int tecnicoID = Convert.ToInt32(gvTecnicos.DataKeys[e.RowIndex].Value);
                tecnicoBLL.EliminarTecnico(tecnicoID);
                lblMensaje.Text = "Técnico eliminado correctamente";
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                CargarTecnicos();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblMensaje.Text = "";
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }

        private void LimpiarFormulario()
        {
            hdnTecnicoID.Value = "";
            txtNombre.Text = "";
            ddlEspecialidad.SelectedIndex = 0;
        }
    }
}