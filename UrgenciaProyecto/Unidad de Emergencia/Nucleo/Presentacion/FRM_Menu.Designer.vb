<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_Menu
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_Menu))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.SalasToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.op_admisionUrg = New System.Windows.Forms.ToolStripMenuItem()
        Me.op_CambioDauURG = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripSeparator()
        Me.CategorizaciónToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem2 = New System.Windows.Forms.ToolStripSeparator()
        Me.op_regAtencion = New System.Windows.Forms.ToolStripMenuItem()
        Me.AnularAltaUrgenciasToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ArchivarDAURechazadosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RevisarDAURechazadosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TrasladoLugarURGToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CambiarPantallaAtenciónToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.VisualizadorToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LlamadaDemandaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LlamadaPorBoxToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PacientesEsperaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PacienteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ReportesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ImpDauToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BuscarFoliosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.InformesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.InformesMaternalToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ImpPacientesBoxsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AyudaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ManualToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AcercaDeUrgenciaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SalirToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.lblLugarAtencion = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.TXT_Hora = New System.Windows.Forms.Label()
        Me.TXT_Fecha = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.TXT_Servidor = New System.Windows.Forms.Label()
        Me.TXT_Usuario = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.TXT_Version = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.TXT_VersionSol = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.MenuStrip1.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SalasToolStripMenuItem, Me.VisualizadorToolStripMenuItem, Me.ReportesToolStripMenuItem, Me.AyudaToolStripMenuItem, Me.SalirToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(761, 24)
        Me.MenuStrip1.TabIndex = 10
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'SalasToolStripMenuItem
        '
        Me.SalasToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.op_admisionUrg, Me.op_CambioDauURG, Me.ToolStripMenuItem1, Me.CategorizaciónToolStripMenuItem, Me.ToolStripMenuItem2, Me.op_regAtencion, Me.AnularAltaUrgenciasToolStripMenuItem, Me.ArchivarDAURechazadosToolStripMenuItem, Me.RevisarDAURechazadosToolStripMenuItem, Me.TrasladoLugarURGToolStripMenuItem, Me.CambiarPantallaAtenciónToolStripMenuItem})
        Me.SalasToolStripMenuItem.Name = "SalasToolStripMenuItem"
        Me.SalasToolStripMenuItem.Size = New System.Drawing.Size(59, 20)
        Me.SalasToolStripMenuItem.Text = "Tópicos"
        '
        'op_admisionUrg
        '
        Me.op_admisionUrg.Name = "op_admisionUrg"
        Me.op_admisionUrg.Size = New System.Drawing.Size(215, 22)
        Me.op_admisionUrg.Text = "Admisión de Urgencia"
        '
        'op_CambioDauURG
        '
        Me.op_CambioDauURG.Name = "op_CambioDauURG"
        Me.op_CambioDauURG.Size = New System.Drawing.Size(215, 22)
        Me.op_CambioDauURG.Text = "Cambiar Correlativo DAU"
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(212, 6)
        '
        'CategorizaciónToolStripMenuItem
        '
        Me.CategorizaciónToolStripMenuItem.Name = "CategorizaciónToolStripMenuItem"
        Me.CategorizaciónToolStripMenuItem.Size = New System.Drawing.Size(215, 22)
        Me.CategorizaciónToolStripMenuItem.Text = "Categorización"
        Me.CategorizaciónToolStripMenuItem.Visible = False
        '
        'ToolStripMenuItem2
        '
        Me.ToolStripMenuItem2.Name = "ToolStripMenuItem2"
        Me.ToolStripMenuItem2.Size = New System.Drawing.Size(212, 6)
        Me.ToolStripMenuItem2.Visible = False
        '
        'op_regAtencion
        '
        Me.op_regAtencion.Name = "op_regAtencion"
        Me.op_regAtencion.Size = New System.Drawing.Size(215, 22)
        Me.op_regAtencion.Text = "Registro de Atención"
        '
        'AnularAltaUrgenciasToolStripMenuItem
        '
        Me.AnularAltaUrgenciasToolStripMenuItem.Name = "AnularAltaUrgenciasToolStripMenuItem"
        Me.AnularAltaUrgenciasToolStripMenuItem.Size = New System.Drawing.Size(215, 22)
        Me.AnularAltaUrgenciasToolStripMenuItem.Text = "Anular Egreso Urgencias"
        '
        'ArchivarDAURechazadosToolStripMenuItem
        '
        Me.ArchivarDAURechazadosToolStripMenuItem.Name = "ArchivarDAURechazadosToolStripMenuItem"
        Me.ArchivarDAURechazadosToolStripMenuItem.Size = New System.Drawing.Size(215, 22)
        Me.ArchivarDAURechazadosToolStripMenuItem.Text = "Archivar DAU Rechazados"
        Me.ArchivarDAURechazadosToolStripMenuItem.Visible = False

        '
        'RevisarDAURechazadosToolStripMenuItem
        '
        Me.RevisarDAURechazadosToolStripMenuItem.Name = "RevisarDAURechazadosToolStripMenuItem"
        Me.RevisarDAURechazadosToolStripMenuItem.Size = New System.Drawing.Size(215, 22)
        Me.RevisarDAURechazadosToolStripMenuItem.Text = "Revisar DAU Rechazados"
        Me.RevisarDAURechazadosToolStripMenuItem.Visible = False
        '
        'TrasladoLugarURGToolStripMenuItem
        '
        Me.TrasladoLugarURGToolStripMenuItem.Name = "TrasladoLugarURGToolStripMenuItem"
        Me.TrasladoLugarURGToolStripMenuItem.Size = New System.Drawing.Size(215, 22)
        Me.TrasladoLugarURGToolStripMenuItem.Text = "Traslado Entre Urgencias"
        Me.TrasladoLugarURGToolStripMenuItem.Visible = False
        '
        'CambiarPantallaAtenciónToolStripMenuItem
        '
        Me.CambiarPantallaAtenciónToolStripMenuItem.Name = "CambiarPantallaAtenciónToolStripMenuItem"
        Me.CambiarPantallaAtenciónToolStripMenuItem.Size = New System.Drawing.Size(215, 22)
        Me.CambiarPantallaAtenciónToolStripMenuItem.Text = "Cambiar Pantalla Atención"
        Me.CambiarPantallaAtenciónToolStripMenuItem.Visible = False
        '
        'VisualizadorToolStripMenuItem
        '
        Me.VisualizadorToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LlamadaDemandaToolStripMenuItem, Me.LlamadaPorBoxToolStripMenuItem, Me.PacientesEsperaToolStripMenuItem, Me.PacienteToolStripMenuItem})
        Me.VisualizadorToolStripMenuItem.Name = "VisualizadorToolStripMenuItem"
        Me.VisualizadorToolStripMenuItem.Size = New System.Drawing.Size(82, 20)
        Me.VisualizadorToolStripMenuItem.Text = "Visualizador"
        '
        'LlamadaDemandaToolStripMenuItem
        '
        Me.LlamadaDemandaToolStripMenuItem.Name = "LlamadaDemandaToolStripMenuItem"
        Me.LlamadaDemandaToolStripMenuItem.Size = New System.Drawing.Size(212, 22)
        Me.LlamadaDemandaToolStripMenuItem.Text = "Llamada Demanda"
        'Me.LlamadaDemandaToolStripMenuItem.Visible = False
        '
        'LlamadaPorBoxToolStripMenuItem
        '
        Me.LlamadaPorBoxToolStripMenuItem.Name = "LlamadaPorBoxToolStripMenuItem"
        Me.LlamadaPorBoxToolStripMenuItem.Size = New System.Drawing.Size(212, 22)
        Me.LlamadaPorBoxToolStripMenuItem.Text = "Llamada Por Box"
        '
        'PacientesEsperaToolStripMenuItem
        '
        Me.PacientesEsperaToolStripMenuItem.Name = "PacientesEsperaToolStripMenuItem"
        Me.PacientesEsperaToolStripMenuItem.Size = New System.Drawing.Size(212, 22)
        Me.PacientesEsperaToolStripMenuItem.Text = "Pacientes - Espera"
        '
        'PacienteToolStripMenuItem
        '
        Me.PacienteToolStripMenuItem.Name = "PacienteToolStripMenuItem"
        Me.PacienteToolStripMenuItem.Size = New System.Drawing.Size(212, 22)
        Me.PacienteToolStripMenuItem.Text = "Asistente Social - Paciente"
        Me.PacienteToolStripMenuItem.Visible = False
        '
        'ReportesToolStripMenuItem
        '
        Me.ReportesToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ImpDauToolStripMenuItem, Me.BuscarFoliosToolStripMenuItem, Me.InformesToolStripMenuItem, Me.InformesMaternalToolStripMenuItem, Me.ImpPacientesBoxsToolStripMenuItem})
        Me.ReportesToolStripMenuItem.Name = "ReportesToolStripMenuItem"
        Me.ReportesToolStripMenuItem.Size = New System.Drawing.Size(65, 20)
        Me.ReportesToolStripMenuItem.Text = "Reportes"
        '
        'ImpDauToolStripMenuItem
        '
        Me.ImpDauToolStripMenuItem.Name = "ImpDauToolStripMenuItem"
        Me.ImpDauToolStripMenuItem.Size = New System.Drawing.Size(179, 22)
        Me.ImpDauToolStripMenuItem.Text = "Imp Dau"
        '
        'BuscarFoliosToolStripMenuItem
        '
        Me.BuscarFoliosToolStripMenuItem.Name = "BuscarFoliosToolStripMenuItem"
        Me.BuscarFoliosToolStripMenuItem.Size = New System.Drawing.Size(179, 22)
        Me.BuscarFoliosToolStripMenuItem.Text = "Buscar Folios"
        '
        'InformesToolStripMenuItem
        '
        Me.InformesToolStripMenuItem.Name = "InformesToolStripMenuItem"
        Me.InformesToolStripMenuItem.Size = New System.Drawing.Size(179, 22)
        Me.InformesToolStripMenuItem.Text = "Informes"
        '
        'InformesMaternalToolStripMenuItem
        '
        Me.InformesMaternalToolStripMenuItem.Name = "InformesMaternalToolStripMenuItem"
        Me.InformesMaternalToolStripMenuItem.Size = New System.Drawing.Size(179, 22)
        Me.InformesMaternalToolStripMenuItem.Text = "Informes Maternal"
        '
        'ImpPacientesBoxsToolStripMenuItem
        '
        Me.ImpPacientesBoxsToolStripMenuItem.Name = "ImpPacientesBoxsToolStripMenuItem"
        Me.ImpPacientesBoxsToolStripMenuItem.Size = New System.Drawing.Size(179, 22)
        Me.ImpPacientesBoxsToolStripMenuItem.Text = "Imp Pacientes Box's"
        '
        'AyudaToolStripMenuItem
        '
        Me.AyudaToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ManualToolStripMenuItem, Me.AcercaDeUrgenciaToolStripMenuItem})
        Me.AyudaToolStripMenuItem.Name = "AyudaToolStripMenuItem"
        Me.AyudaToolStripMenuItem.Size = New System.Drawing.Size(53, 20)
        Me.AyudaToolStripMenuItem.Text = "Ayuda"
        '
        'ManualToolStripMenuItem
        '
        Me.ManualToolStripMenuItem.Name = "ManualToolStripMenuItem"
        Me.ManualToolStripMenuItem.Size = New System.Drawing.Size(176, 22)
        Me.ManualToolStripMenuItem.Text = "Manual"
        '
        'AcercaDeUrgenciaToolStripMenuItem
        '
        Me.AcercaDeUrgenciaToolStripMenuItem.Name = "AcercaDeUrgenciaToolStripMenuItem"
        Me.AcercaDeUrgenciaToolStripMenuItem.Size = New System.Drawing.Size(176, 22)
        Me.AcercaDeUrgenciaToolStripMenuItem.Text = "Acerca de Urgencia"
        '
        'SalirToolStripMenuItem
        '
        Me.SalirToolStripMenuItem.Name = "SalirToolStripMenuItem"
        Me.SalirToolStripMenuItem.Size = New System.Drawing.Size(41, 20)
        Me.SalirToolStripMenuItem.Text = "Salir"
        '
        'GroupBox4
        '
        Me.GroupBox4.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox4.Controls.Add(Me.lblLugarAtencion)
        Me.GroupBox4.Controls.Add(Me.Label2)
        Me.GroupBox4.Controls.Add(Me.Label10)
        Me.GroupBox4.Controls.Add(Me.Label9)
        Me.GroupBox4.Controls.Add(Me.TXT_Hora)
        Me.GroupBox4.Controls.Add(Me.TXT_Fecha)
        Me.GroupBox4.Location = New System.Drawing.Point(319, 13)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(235, 91)
        Me.GroupBox4.TabIndex = 13
        Me.GroupBox4.TabStop = False
        '
        'lblLugarAtencion
        '
        Me.lblLugarAtencion.AutoSize = True
        Me.lblLugarAtencion.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLugarAtencion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblLugarAtencion.Location = New System.Drawing.Point(55, 63)
        Me.lblLugarAtencion.Name = "lblLugarAtencion"
        Me.lblLugarAtencion.Size = New System.Drawing.Size(28, 12)
        Me.lblLugarAtencion.TabIndex = 5
        Me.lblLugarAtencion.Text = "Lugar"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(10, 63)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 13)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "LUGAR"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(10, 40)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(38, 13)
        Me.Label10.TabIndex = 3
        Me.Label10.Text = "HORA"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(10, 17)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(42, 13)
        Me.Label9.TabIndex = 2
        Me.Label9.Text = "FECHA"
        '
        'TXT_Hora
        '
        Me.TXT_Hora.AutoSize = True
        Me.TXT_Hora.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TXT_Hora.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.TXT_Hora.Location = New System.Drawing.Point(55, 40)
        Me.TXT_Hora.Name = "TXT_Hora"
        Me.TXT_Hora.Size = New System.Drawing.Size(25, 12)
        Me.TXT_Hora.TabIndex = 1
        Me.TXT_Hora.Text = "Hora"
        '
        'TXT_Fecha
        '
        Me.TXT_Fecha.AutoSize = True
        Me.TXT_Fecha.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TXT_Fecha.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.TXT_Fecha.Location = New System.Drawing.Point(55, 17)
        Me.TXT_Fecha.Name = "TXT_Fecha"
        Me.TXT_Fecha.Size = New System.Drawing.Size(31, 12)
        Me.TXT_Fecha.TabIndex = 0
        Me.TXT_Fecha.Text = "Fecha"
        '
        'GroupBox3
        '
        Me.GroupBox3.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox3.Controls.Add(Me.TXT_Servidor)
        Me.GroupBox3.Controls.Add(Me.TXT_Usuario)
        Me.GroupBox3.Controls.Add(Me.Label8)
        Me.GroupBox3.Controls.Add(Me.Label7)
        Me.GroupBox3.Location = New System.Drawing.Point(155, 13)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(168, 91)
        Me.GroupBox3.TabIndex = 12
        Me.GroupBox3.TabStop = False
        '
        'TXT_Servidor
        '
        Me.TXT_Servidor.AutoSize = True
        Me.TXT_Servidor.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.TXT_Servidor.Location = New System.Drawing.Point(10, 72)
        Me.TXT_Servidor.Name = "TXT_Servidor"
        Me.TXT_Servidor.Size = New System.Drawing.Size(46, 13)
        Me.TXT_Servidor.TabIndex = 3
        Me.TXT_Servidor.Text = "Servidor"
        '
        'TXT_Usuario
        '
        Me.TXT_Usuario.AutoSize = True
        Me.TXT_Usuario.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.TXT_Usuario.Location = New System.Drawing.Point(10, 34)
        Me.TXT_Usuario.Name = "TXT_Usuario"
        Me.TXT_Usuario.Size = New System.Drawing.Size(43, 13)
        Me.TXT_Usuario.TabIndex = 2
        Me.TXT_Usuario.Text = "Usuario"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(10, 55)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(63, 13)
        Me.Label8.TabIndex = 1
        Me.Label8.Text = "SERVIDOR"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(10, 17)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(56, 13)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "USUARIO"
        '
        'TXT_Version
        '
        Me.TXT_Version.AutoSize = True
        Me.TXT_Version.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.TXT_Version.Location = New System.Drawing.Point(6, 34)
        Me.TXT_Version.Name = "TXT_Version"
        Me.TXT_Version.Size = New System.Drawing.Size(42, 13)
        Me.TXT_Version.TabIndex = 7
        Me.TXT_Version.Text = "Version"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(5, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(55, 13)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "VERSIÓN"
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox2.Controls.Add(Me.PictureBox3)
        Me.GroupBox2.Controls.Add(Me.PictureBox1)
        Me.GroupBox2.Controls.Add(Me.PictureBox2)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Location = New System.Drawing.Point(549, 13)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(175, 91)
        Me.GroupBox2.TabIndex = 11
        Me.GroupBox2.TabStop = False
        '
        'PictureBox3
        '
        Me.PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), System.Drawing.Image)
        Me.PictureBox3.Location = New System.Drawing.Point(125, 15)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(44, 46)
        Me.PictureBox3.TabIndex = 17
        Me.PictureBox3.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(65, 15)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(52, 48)
        Me.PictureBox1.TabIndex = 16
        Me.PictureBox1.TabStop = False
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.InitialImage = CType(resources.GetObject("PictureBox2.InitialImage"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(11, 16)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(46, 47)
        Me.PictureBox2.TabIndex = 15
        Me.PictureBox2.TabStop = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(134, 69)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(27, 13)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "Salir"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(70, 69)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(42, 13)
        Me.Label5.TabIndex = 1
        Me.Label5.Text = "Manual"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(3, 69)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(65, 13)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Acerca de..."
        '
        'Timer1
        '
        Me.Timer1.Interval = 3000
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.Window
        Me.GroupBox1.Controls.Add(Me.GroupBox5)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Controls.Add(Me.GroupBox4)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 415)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(733, 115)
        Me.GroupBox1.TabIndex = 14
        Me.GroupBox1.TabStop = False
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.TXT_VersionSol)
        Me.GroupBox5.Controls.Add(Me.Label3)
        Me.GroupBox5.Controls.Add(Me.TXT_Version)
        Me.GroupBox5.Controls.Add(Me.Label1)
        Me.GroupBox5.Location = New System.Drawing.Point(6, 13)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(153, 91)
        Me.GroupBox5.TabIndex = 14
        Me.GroupBox5.TabStop = False
        '
        'TXT_VersionSol
        '
        Me.TXT_VersionSol.AutoSize = True
        Me.TXT_VersionSol.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.TXT_VersionSol.Location = New System.Drawing.Point(6, 72)
        Me.TXT_VersionSol.Name = "TXT_VersionSol"
        Me.TXT_VersionSol.Size = New System.Drawing.Size(56, 13)
        Me.TXT_VersionSol.TabIndex = 9
        Me.TXT_VersionSol.Text = "versionSol"
        '
        'Label3
        '
        Me.Label3.CausesValidation = False
        Me.Label3.Location = New System.Drawing.Point(6, 55)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(128, 17)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "VERSIÓN SOLICITARIO:"
        '
        'FRM_Menu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.ClientSize = New System.Drawing.Size(761, 535)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_Menu"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistema de Unidad de Emergencia"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents SalasToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents SalirToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents TXT_Hora As System.Windows.Forms.Label
    Friend WithEvents TXT_Fecha As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents TXT_Servidor As System.Windows.Forms.Label
    Friend WithEvents TXT_Usuario As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents op_admisionUrg As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents op_regAtencion As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents AyudaToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ManualToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox3 As System.Windows.Forms.PictureBox
    Friend WithEvents AcercaDeUrgenciaToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ReportesToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ImpDauToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents BuscarFoliosToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents InformesToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents VisualizadorToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents LlamadaDemandaToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents LlamadaPorBoxToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents PacientesEsperaToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ImpPacientesBoxsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents InformesMaternalToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CategorizaciónToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents TXT_Version As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents op_CambioDauURG As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents AnularAltaUrgenciasToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ArchivarDAURechazadosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RevisarDAURechazadosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lblLugarAtencion As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TrasladoLugarURGToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CambiarPantallaAtenciónToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PacienteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents TXT_VersionSol As Label
    Friend WithEvents Label3 As Label
End Class
