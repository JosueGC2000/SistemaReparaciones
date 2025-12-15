<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GestionTecnicos.aspx.cs" Inherits="SistemaReparaciones.GestionTecnicos" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Gestión de Técnicos</title>
    
    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    
    <style>
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #f8f9fa;
        }
        .navbar-custom {
            background: linear-gradient(135deg, #28a745 0%, #20c997 100%);
        }
        .container-main {
            margin-top: 20px;
        }
        .form-container, .table-container {
            background: white;
            padding: 25px;
            border-radius: 10px;
            box-shadow: 0 4px 6px rgba(0,0,0,0.1);
            margin-bottom: 30px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Navbar -->
        <nav class="navbar navbar-dark navbar-custom">
            <div class="container">
                <a class="navbar-brand" href="Default.aspx">
                    <i class="fas fa-tools me-2"></i>Sistema de Reparaciones
                </a>
                <div>
                    <a href="Default.aspx" class="btn btn-outline-light btn-sm me-2">Inicio</a>
                    <a href="GestionUsuarios.aspx" class="btn btn-outline-light btn-sm me-2">Usuarios</a>
                    <asp:Button ID="btnCerrarSesion" runat="server" 
                              Text="Cerrar Sesión" 
                              CssClass="btn btn-outline-light btn-sm"
                              OnClick="btnCerrarSesion_Click" />
                </div>
            </div>
        </nav>

        <!-- Main Content -->
        <div class="container container-main">
            <h2 class="mb-4"><i class="fas fa-tools me-2"></i>Gestión de Técnicos</h2>
            
            <!-- Formulario -->
            <div class="form-container">
                <h4 class="mb-4">Datos del Técnico</h4>
                <asp:HiddenField ID="hdnTecnicoID" runat="server" />
                
                <div class="row">
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Nombre:</label>
                            <asp:TextBox ID="txtNombre" runat="server" 
                                       CssClass="form-control" 
                                       required="true"></asp:TextBox>
                        </div>
                    </div>
                    
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Especialidad:</label>
                            <asp:DropDownList ID="ddlEspecialidad" runat="server" 
                                           CssClass="form-select" 
                                           required="true">
                                <asp:ListItem Value="">Seleccione especialidad</asp:ListItem>
                                <asp:ListItem Value="Hardware">Hardware</asp:ListItem>
                                <asp:ListItem Value="Software">Software</asp:ListItem>
                                <asp:ListItem Value="Redes">Redes</asp:ListItem>
                                <asp:ListItem Value="Electrónica">Electrónica</asp:ListItem>
                                <asp:ListItem Value="General">General</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                
                <div class="mt-3">
                    <asp:Button ID="btnGuardar" runat="server" 
                              Text="Guardar Técnico" 
                              CssClass="btn btn-success"
                              OnClick="btnGuardar_Click" />
                    <asp:Button ID="btnCancelar" runat="server" 
                              Text="Cancelar" 
                              CssClass="btn btn-secondary"
                              OnClick="btnCancelar_Click" />
                    <asp:Label ID="lblMensaje" runat="server" 
                              CssClass="ms-3"></asp:Label>
                </div>
            </div>
            
            <!-- Tabla de Técnicos -->
            <div class="table-container">
                <h4 class="mb-4">Lista de Técnicos</h4>
                
                <asp:GridView ID="gvTecnicos" runat="server"
                          CssClass="table table-striped table-hover"
                          AutoGenerateColumns="false"
                          DataKeyNames="TecnicoID"
                          OnRowEditing="gvTecnicos_RowEditing"
                          OnRowDeleting="gvTecnicos_RowDeleting">
                    <Columns>
                        <asp:BoundField DataField="TecnicoID" HeaderText="ID" />
                        <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                        <asp:BoundField DataField="Especialidad" HeaderText="Especialidad" />
                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>
                                <asp:Button ID="btnEditar" runat="server" 
                                          Text="Editar" 
                                          CssClass="btn btn-warning btn-sm"
                                          CommandName="Edit" />
                                <asp:Button ID="btnEliminar" runat="server" 
                                          Text="Eliminar" 
                                          CssClass="btn btn-danger btn-sm ms-1"
                                          CommandName="Delete" 
                                          OnClientClick="return confirm('¿Está seguro de eliminar este técnico?');" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <!-- Bootstrap JS -->
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
        <!-- Font Awesome -->
        <script src="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/js/all.min.js"></script>
    </form>
</body>
</html>
