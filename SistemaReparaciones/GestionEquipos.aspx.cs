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
    public partial class GestionEquipos : System.Web.UI.Page
    {
        private EquipoBLL equipoBLL = new EquipoBLL();
        private UsuarioBLL usuarioBLL = new UsuarioBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Verificar sesión
                if (Session["Usuario"] == null)
                {
                    Response.Redirect("Login.aspx");
                }

                CargarUsuarios();
                CargarEquipos();
            }
        }

        private void CargarUsuarios()
        {
            var usuarios = usuarioBLL.ListarUsuarios();
            ddlUsuario.DataSource = usuarios;
            ddlUsuario.DataTextField = "Nombre";
            ddlUsuario.DataValueField = "UsuarioID";
            ddlUsuario.DataBind();
            ddlUsuario.Items.Insert(0, new ListItem("Seleccione usuario", ""));
        }

        private void CargarEquipos()
        {
            var equipos = equipoBLL.ListarEquipos();
            gvEquipos.DataSource = equipos;
            gvEquipos.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var equipo = new Equipo
                {
                    TipoEquipo = ddlTipoEquipo.SelectedValue,
                    Modelo = txtModelo.Text,
                    UsuarioID = Convert.ToInt32(ddlUsuario.SelectedValue)
                };

                
                if (!string.IsNullOrEmpty(hdnEquipoID.Value))
                {
                    equipo.EquipoID = Convert.ToInt32(hdnEquipoID.Value);
                    equipoBLL.ActualizarEquipo(equipo);
                    lblMensaje.Text = "Equipo actualizado correctamente";
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    equipoBLL.AgregarEquipo(equipo);
                    lblMensaje.Text = "Equipo agregado correctamente";
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                }

                LimpiarFormulario();
                CargarEquipos();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void gvEquipos_RowEditing(object sender, GridViewEditEventArgs e)
        {
            // Obtener el ID del equipo a editar
            int equipoID = Convert.ToInt32(gvEquipos.DataKeys[e.NewEditIndex].Value);
            var equipo = equipoBLL.ObtenerEquipoPorID(equipoID);

            if (equipo != null)
            {
                hdnEquipoID.Value = equipo.EquipoID.ToString();
                ddlTipoEquipo.SelectedValue = equipo.TipoEquipo;
                txtModelo.Text = equipo.Modelo;
                ddlUsuario.SelectedValue = equipo.UsuarioID.ToString();

                lblMensaje.Text = "Editando equipo: " + equipo.Modelo;
                lblMensaje.ForeColor = System.Drawing.Color.Blue;
            }
        }

        protected void gvEquipos_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int equipoID = Convert.ToInt32(gvEquipos.DataKeys[e.RowIndex].Value);
                equipoBLL.EliminarEquipo(equipoID);
                lblMensaje.Text = "Equipo eliminado correctamente";
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                CargarEquipos();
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
            hdnEquipoID.Value = "";
            ddlTipoEquipo.SelectedIndex = 0;
            txtModelo.Text = "";
            ddlUsuario.SelectedIndex = 0;
        }
    }
}
