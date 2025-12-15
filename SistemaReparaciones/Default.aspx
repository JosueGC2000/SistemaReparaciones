<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="SistemaReparaciones.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Inicio - Sistema de Reparaciones</title>
    
    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    
    <!-- Font Awesome -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css" />
    
    <style>
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #f8f9fa;
        }
        .navbar-custom {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        .dashboard-card {
            border-radius: 15px;
            border: none;
            box-shadow: 0 6px 12px rgba(0,0,0,0.1);
            transition: all 0.3s ease;
            height: 100%;
            overflow: hidden;
        }
        .dashboard-card:hover {
            transform: translateY(-10px);
            box-shadow: 0 12px 20px rgba(0,0,0,0.15);
        }
        .footer {
            background-color: #343a40;
            color: white;
            padding: 25px 0;
            margin-top: 60px;
        }
        .hero-section {
            background: linear-gradient(135deg, rgba(102, 126, 234, 0.1) 0%, rgba(118, 75, 162, 0.1) 100%);
            border-radius: 20px;
            padding: 40px;
            margin-bottom: 40px;
            border-left: 5px solid #667eea;
        }
        .info-section {
            background: white;
            border-radius: 15px;
            padding: 30px;
            box-shadow: 0 4px 6px rgba(0,0,0,0.05);
            margin-top: 30px;
        }
        .card-icon {
            font-size: 3rem;
            margin-bottom: 20px;
            opacity: 0.9;
        }
        .btn-admin {
            padding: 10px 25px;
            border-radius: 8px;
            font-weight: 600;
            transition: all 0.3s;
        }
        .btn-admin:hover {
            transform: scale(1.05);
        }
        .welcome-text {
            color: #495057;
            line-height: 1.8;
            font-size: 1.1rem;
        }
        .system-title {
            color: #667eea;
            font-weight: 700;
            margin-bottom: 10px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Navbar -->
        <nav class="navbar navbar-expand-lg navbar-dark navbar-custom">
            <div class="container">
                <a class="navbar-brand" href="Default.aspx">
                    <i class="fas fa-tools me-2"></i>Sistema de Reparaciones
                </a>
                <div class="d-flex">
                    <span class="text-white me-3">
                        <i class="fas fa-user me-1"></i>
                        <asp:Literal ID="litUsuario" runat="server" Text="Administrador"></asp:Literal>
                    </span>
                    <asp:Button ID="btnCerrarSesion" runat="server" 
                              Text="Cerrar Sesión" 
                              CssClass="btn btn-outline-light btn-sm"
                              OnClick="btnCerrarSesion_Click" />
                </div>
            </div>
        </nav>

        <!-- Main Content -->
        <div class="container mt-5">
            <!-- Hero Section -->
            <div class="hero-section">
                <h1 class="display-4 mb-3 system-title">Bienvenido al Sistema de Reparaciones</h1>
                <p class="lead mb-4 welcome-text">
                    Sistema completo para gestión de equipos, usuarios, técnicos y reparaciones. 
                    Selecciona una de las opciones del menú principal para comenzar a administrar.
                </p>
            </div>

            <!-- Menu Cards -->
            <div class="row g-4">
                <div class="col-md-3 col-sm-6">
                    <div class="card dashboard-card text-white bg-primary">
                        <div class="card-body text-center p-4">
                            <div class="card-icon">
                                <i class="fas fa-users"></i>
                            </div>
                            <h4 class="card-title mb-3">Usuarios</h4>
                            <p class="card-text mb-4">Gestión completa de usuarios del sistema</p>
                            <a href="GestionUsuarios.aspx" class="btn btn-light btn-admin">
                                <i class="fas fa-cog me-2"></i>Administrar
                            </a>
                        </div>
                    </div>
                </div>
                
                <div class="col-md-3 col-sm-6">
                    <div class="card dashboard-card text-white bg-success">
                        <div class="card-body text-center p-4">
                            <div class="card-icon">
                                <i class="fas fa-tools"></i>
                            </div>
                            <h4 class="card-title mb-3">Técnicos</h4>
                            <p class="card-text mb-4">Gestión de técnicos especializados</p>
                            <a href="GestionTecnicos.aspx" class="btn btn-light btn-admin">
                                <i class="fas fa-cog me-2"></i>Administrar
                            </a>
                        </div>
                    </div>
                </div>
                
                <div class="col-md-3 col-sm-6">
                    <div class="card dashboard-card text-white bg-warning">
                        <div class="card-body text-center p-4">
                            <div class="card-icon">
                                <i class="fas fa-desktop"></i>
                            </div>
                            <h4 class="card-title mb-3">Equipos</h4>
                            <p class="card-text mb-4">Gestión de equipos a reparar</p>
                            <a href="GestionEquipos.aspx" class="btn btn-light btn-admin">
                                <i class="fas fa-cog me-2"></i>Administrar
                            </a>
                        </div>
                    </div>
                </div>
                
                <div class="col-md-3 col-sm-6">
                    <div class="card dashboard-card text-white bg-danger">
                        <div class="card-body text-center p-4">
                            <div class="card-icon">
                                <i class="fas fa-wrench"></i>
                            </div>
                            <h4 class="card-title mb-3">Reparaciones</h4>
                            <p class="card-text mb-4">Seguimiento de reparaciones</p>
                            <a href="GestionReparaciones.aspx" class="btn btn-light btn-admin">
                                <i class="fas fa-cog me-2"></i>Administrar
                            </a>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Single Info Section (Centered) -->
            <div class="info-section mt-5">
                <div class="row">
                    <div class="col-12">
                        <h3 class="mb-4 text-center" style="color: #667eea;">
                            <i class="fas fa-info-circle me-2"></i>Acerca del Sistema
                        </h3>
                        <p class="welcome-text text-center mb-4">
                            Este sistema permite gestionar de manera eficiente todos los aspectos relacionados 
                            con reparaciones de equipos tecnológicos, desde el registro hasta el seguimiento completo.
                        </p>
                        
                        <div class="row mt-4">
                            <div class="col-md-4">
                                <div class="text-center mb-4">
                                    <i class="fas fa-database fa-2x mb-3" style="color: #667eea;"></i>
                                    <h5>Base de Datos SQL</h5>
                                    <p class="text-muted">Gestión centralizada de información</p>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="text-center mb-4">
                                    <i class="fas fa-shield-alt fa-2x mb-3" style="color: #28a745;"></i>
                                    <h5>Autenticación Segura</h5>
                                    <p class="text-muted">Acceso controlado al sistema</p>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="text-center mb-4">
                                    <i class="fas fa-mobile-alt fa-2x mb-3" style="color: #ffc107;"></i>
                                    <h5>Diseño Responsivo</h5>
                                    <p class="text-muted">Accesible desde cualquier dispositivo</p>
                                </div>
                            </div>
                        </div>
                        
                        <div class="mt-4">
                            <h5 class="mb-3">Funcionalidades Principales:</h5>
                            <div class="row">
                                <div class="col-md-6">
                                    <ul class="list-group list-group-flush">
                                        <li class="list-group-item">
                                            <i class="fas fa-check text-success me-2"></i>Registro de usuarios y técnicos
                                        </li>
                                        <li class="list-group-item">
                                            <i class="fas fa-check text-success me-2"></i>Control de equipos tecnológicos
                                        </li>
                                        <li class="list-group-item">
                                            <i class="fas fa-check text-success me-2"></i>Solicitud de reparaciones
                                        </li>
                                    </ul>
                                </div>
                                <div class="col-md-6">
                                    <ul class="list-group list-group-flush">
                                        <li class="list-group-item">
                                            <i class="fas fa-check text-success me-2"></i>Asignación de técnicos
                                        </li>
                                        <li class="list-group-item">
                                            <i class="fas fa-check text-success me-2"></i>Seguimiento de estado
                                        </li>
                                        <li class="list-group-item">
                                            <i class="fas fa-check text-success me-2"></i>Historial completo
                                        </li>
                                    </ul>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Footer -->
        <footer class="footer mt-5">
            <div class="container text-center">
                <h5 class="mb-3">Sistema de Gestión de Reparaciones</h5>
                <p class="mb-2">&copy; 2025 - Universidad</p>
                <small>Programación II - Proyecto Final</small>
            </div>
        </footer>
    </form>

    <!-- Bootstrap JS -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>