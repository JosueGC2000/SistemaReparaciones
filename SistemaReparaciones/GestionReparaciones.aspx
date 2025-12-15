<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GestionReparaciones.aspx.cs" Inherits="SistemaReparaciones.GestionReparaciones" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Gestión de Reparaciones</title>
    
    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    
    <style>
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #f8f9fa;
        }
        .navbar-custom {
            background: linear-gradient(135deg, #dc3545 0%, #c82333 100%);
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
        .badge-estado {
            padding: 5px 10px;
            border-radius: 20px;
            font-weight: 500;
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
                    <asp:Button ID="btnCerrarSesion" runat="server" 
                              Text="Cerrar Sesión" 
                              CssClass="btn btn-outline-light btn-sm"
                              OnClick="btnCerrarSesion_Click" />
                </div>
            </div>
        </nav>

        <!-- Main Content -->
        <div class="container container-main">
            <h2 class="mb-4">Gestión de Reparaciones</h2>
            
            <!-- Información -->
            <div class="alert alert-info">
                <h5><i class="fas fa-info-circle"></i> Módulo de Reparaciones</h5>
                <p>Aquí puedes gestionar las reparaciones de equipos. Para usar este módulo completamente, necesitas tener los procedimientos almacenados en la base de datos.</p>
            </div>
            
            <!-- Formulario Simple -->
            <div class="form-container">
                <h4 class="mb-4">Datos de Reparación</h4>
                
                <div class="row">
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">Equipo:</label>
                            <asp:DropDownList ID="ddlEquipo" runat="server" CssClass="form-select">
                                <asp:ListItem Value="1">Laptop Dell Inspiron</asp:ListItem>
                                <asp:ListItem Value="2">Desktop HP</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">Fecha:</label>
                            <asp:TextBox ID="txtFecha" runat="server" 
                                       CssClass="form-control" 
                                       TextMode="Date"></asp:TextBox>
                        </div>
                    </div>
                    
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">Estado:</label>
                            <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-select">
                                <asp:ListItem>Pendiente</asp:ListItem>
                                <asp:ListItem>En Proceso</asp:ListItem>
                                <asp:ListItem>Completada</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                
                <div class="mt-3">
                    <asp:Button ID="btnGuardar" runat="server" 
                              Text="Guardar" 
                              CssClass="btn btn-primary"
                              OnClick="btnGuardar_Click" />
                    <asp:Label ID="lblMensaje" runat="server" CssClass="ms-3"></asp:Label>
                </div>
            </div>
            
            <!-- Tabla de Ejemplo -->
            <div class="table-container">
                <h4 class="mb-4">Reparaciones Registradas</h4>
                
                <table class="table table-striped">
                    <thead>
                        <tr>
                            <th>ID</th>
                            <th>Equipo</th>
                            <th>Fecha</th>
                            <th>Estado</th>
                            <th>Acciones</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>1</td>
                            <td>Laptop Dell</td>
                            <td>15/03/2024</td>
                            <td><span class="badge-estado" style="background-color:#ffc107;">Pendiente</span></td>
                            <td>
                                <button class="btn btn-warning btn-sm">Editar</button>
                                <button class="btn btn-danger btn-sm">Eliminar</button>
                            </td>
                        </tr>
                        <tr>
                            <td>2</td>
                            <td>Desktop HP</td>
                            <td>10/03/2024</td>
                            <td><span class="badge-estado" style="background-color:#28a745; color:white;">Completada</span></td>
                            <td>
                                <button class="btn btn-warning btn-sm">Editar</button>
                                <button class="btn btn-danger btn-sm">Eliminar</button>
                            </td>
                        </tr>
                    </tbody>
                </table>
                
                
            </div>
        </div>

        <!-- Bootstrap JS -->
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
        <!-- Font Awesome -->
        <script src="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/js/all.min.js"></script>
    </form>
</body>
</html>