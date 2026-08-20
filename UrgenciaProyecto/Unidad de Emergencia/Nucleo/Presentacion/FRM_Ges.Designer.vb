<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FRM_Ges
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_Ges))
        Me.tabGes = New System.Windows.Forms.TabControl()
        Me.tbConstancia = New System.Windows.Forms.TabPage()
        Me.UC_ConstanciaGes1 = New Solicitario.UC_ConstanciaGes()
        Me.tbInformeGes = New System.Windows.Forms.TabPage()
        Me.UC_IPDGes1 = New Solicitario.UC_IPDGes()
        Me.tbExcepcionGes = New System.Windows.Forms.TabPage()
        Me.UC_GesExecpcion1 = New Solicitario.UC_GesExecpcion()
        Me.tbCierreGes = New System.Windows.Forms.TabPage()
        Me.UC_GesCierre1 = New Solicitario.UC_GesCierre()
        Me.btnSalir = New System.Windows.Forms.Button()
        Me.tabGes.SuspendLayout()
        Me.tbConstancia.SuspendLayout()
        Me.tbInformeGes.SuspendLayout()
        Me.tbExcepcionGes.SuspendLayout()
        Me.tbCierreGes.SuspendLayout()
        Me.SuspendLayout()
        '
        'tabGes
        '
        Me.tabGes.Controls.Add(Me.tbConstancia)
        Me.tabGes.Controls.Add(Me.tbInformeGes)
        Me.tabGes.Controls.Add(Me.tbExcepcionGes)
        Me.tabGes.Controls.Add(Me.tbCierreGes)
        Me.tabGes.Location = New System.Drawing.Point(7, 12)
        Me.tabGes.Name = "tabGes"
        Me.tabGes.SelectedIndex = 0
        Me.tabGes.Size = New System.Drawing.Size(682, 579)
        Me.tabGes.TabIndex = 0
        '
        'tbConstancia
        '
        Me.tbConstancia.Controls.Add(Me.UC_ConstanciaGes1)
        Me.tbConstancia.Location = New System.Drawing.Point(4, 22)
        Me.tbConstancia.Name = "tbConstancia"
        Me.tbConstancia.Padding = New System.Windows.Forms.Padding(3)
        Me.tbConstancia.Size = New System.Drawing.Size(674, 553)
        Me.tbConstancia.TabIndex = 0
        Me.tbConstancia.Text = "Constancia Información al Paciente"
        Me.tbConstancia.UseVisualStyleBackColor = True
        '
        'UC_ConstanciaGes1
        '
        Me.UC_ConstanciaGes1.AtencionNoPresencial = 0
        Me.UC_ConstanciaGes1.Cama = Nothing
        Me.UC_ConstanciaGes1.CodigoTipoGes = 0
        Me.UC_ConstanciaGes1.Debug = False
        Me.UC_ConstanciaGes1.Diagnostico = Nothing
        Me.UC_ConstanciaGes1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UC_ConstanciaGes1.FechaAtencion = New Date(CType(0, Long))
        Me.UC_ConstanciaGes1.GatillaConexionBaseDatos = False
        Me.UC_ConstanciaGes1.GatilloInicial = False
        Me.UC_ConstanciaGes1.IdActual = 0
        Me.UC_ConstanciaGes1.Location = New System.Drawing.Point(3, 3)
        Me.UC_ConstanciaGes1.MereceTimbre = Nothing
        Me.UC_ConstanciaGes1.Name = "UC_ConstanciaGes1"
        Me.UC_ConstanciaGes1.NumeroPaciente = 0R
        Me.UC_ConstanciaGes1.Password = Nothing
        Me.UC_ConstanciaGes1.ReferenciaEpisodio = Nothing
        Me.UC_ConstanciaGes1.Servicio = Nothing
        Me.UC_ConstanciaGes1.Servidor = Nothing
        Me.UC_ConstanciaGes1.Size = New System.Drawing.Size(668, 547)
        Me.UC_ConstanciaGes1.TabIndex = 0
        Me.UC_ConstanciaGes1.TipoAtencion = Nothing
        Me.UC_ConstanciaGes1.TipoDocumento = 1
        Me.UC_ConstanciaGes1.TipoServicio = ""
        Me.UC_ConstanciaGes1.Usuario = Nothing
        '
        'tbInformeGes
        '
        Me.tbInformeGes.Controls.Add(Me.UC_IPDGes1)
        Me.tbInformeGes.Location = New System.Drawing.Point(4, 22)
        Me.tbInformeGes.Name = "tbInformeGes"
        Me.tbInformeGes.Padding = New System.Windows.Forms.Padding(3)
        Me.tbInformeGes.Size = New System.Drawing.Size(674, 553)
        Me.tbInformeGes.TabIndex = 1
        Me.tbInformeGes.Text = "Informe del Proceso Diagnóstico"
        Me.tbInformeGes.UseVisualStyleBackColor = True
        '
        'UC_IPDGes1
        '
        Me.UC_IPDGes1._diagnosticoUrgencia = Nothing
        Me.UC_IPDGes1._GesUrgencia = Nothing
        Me.UC_IPDGes1._RutMedico = Nothing
        Me.UC_IPDGes1._tratamientoUrgencia = Nothing
        Me.UC_IPDGes1.Cama = Nothing
        Me.UC_IPDGes1.CodigoTipoGes = 0
        Me.UC_IPDGes1.Debug = False
        Me.UC_IPDGes1.Diagnostico = Nothing
        Me.UC_IPDGes1.DiagnosticoUrgencia = Nothing
        Me.UC_IPDGes1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UC_IPDGes1.FechaAtencion = New Date(CType(0, Long))
        Me.UC_IPDGes1.GatillaConexionBaseDatos = False
        Me.UC_IPDGes1.GatilloInicial = False
        Me.UC_IPDGes1.GesUrgencia = Nothing
        Me.UC_IPDGes1.IdActual = 0
        Me.UC_IPDGes1.Location = New System.Drawing.Point(3, 3)
        Me.UC_IPDGes1.MereceTimbre = Nothing
        Me.UC_IPDGes1.Name = "UC_IPDGes1"
        Me.UC_IPDGes1.NumeroPaciente = 0R
        Me.UC_IPDGes1.Password = Nothing
        Me.UC_IPDGes1.ReferenciaEpisodio = Nothing
        Me.UC_IPDGes1.RutMedico = Nothing
        Me.UC_IPDGes1.Servicio = Nothing
        Me.UC_IPDGes1.Servidor = Nothing
        Me.UC_IPDGes1.Size = New System.Drawing.Size(668, 547)
        Me.UC_IPDGes1.TabIndex = 0
        Me.UC_IPDGes1.TipoAtencion = Nothing
        Me.UC_IPDGes1.TipoDocumento = 1
        Me.UC_IPDGes1.TipoServicio = ""
        Me.UC_IPDGes1.TratamientoUrgencia = Nothing
        Me.UC_IPDGes1.Usuario = Nothing
        '
        'tbExcepcionGes
        '
        Me.tbExcepcionGes.Controls.Add(Me.UC_GesExecpcion1)
        Me.tbExcepcionGes.Location = New System.Drawing.Point(4, 22)
        Me.tbExcepcionGes.Name = "tbExcepcionGes"
        Me.tbExcepcionGes.Padding = New System.Windows.Forms.Padding(3)
        Me.tbExcepcionGes.Size = New System.Drawing.Size(674, 553)
        Me.tbExcepcionGes.TabIndex = 2
        Me.tbExcepcionGes.Text = "Excepción de Garantía"
        Me.tbExcepcionGes.UseVisualStyleBackColor = True
        '
        'UC_GesExecpcion1
        '
        Me.UC_GesExecpcion1.Cama = Nothing
        Me.UC_GesExecpcion1.Debug = False
        Me.UC_GesExecpcion1.Diagnostico = Nothing
        Me.UC_GesExecpcion1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UC_GesExecpcion1.FechaAtencion = New Date(CType(0, Long))
        Me.UC_GesExecpcion1.GatillaConexionBaseDatos = False
        Me.UC_GesExecpcion1.GatilloInicial = False
        Me.UC_GesExecpcion1.IdActual = 0
        Me.UC_GesExecpcion1.Location = New System.Drawing.Point(3, 3)
        Me.UC_GesExecpcion1.MereceTimbre = Nothing
        Me.UC_GesExecpcion1.Name = "UC_GesExecpcion1"
        Me.UC_GesExecpcion1.NumeroPaciente = 0R
        Me.UC_GesExecpcion1.Password = Nothing
        Me.UC_GesExecpcion1.ReferenciaEpisodio = Nothing
        Me.UC_GesExecpcion1.Servicio = Nothing
        Me.UC_GesExecpcion1.Servidor = Nothing
        Me.UC_GesExecpcion1.Size = New System.Drawing.Size(668, 547)
        Me.UC_GesExecpcion1.TabIndex = 0
        Me.UC_GesExecpcion1.TipoAtencion = Nothing
        Me.UC_GesExecpcion1.TipoDocumento = 1
        Me.UC_GesExecpcion1.TipoServicio = ""
        Me.UC_GesExecpcion1.Usuario = Nothing
        '
        'tbCierreGes
        '
        Me.tbCierreGes.Controls.Add(Me.UC_GesCierre1)
        Me.tbCierreGes.Location = New System.Drawing.Point(4, 22)
        Me.tbCierreGes.Name = "tbCierreGes"
        Me.tbCierreGes.Padding = New System.Windows.Forms.Padding(3)
        Me.tbCierreGes.Size = New System.Drawing.Size(674, 553)
        Me.tbCierreGes.TabIndex = 3
        Me.tbCierreGes.Text = "Cierre de Caso"
        Me.tbCierreGes.UseVisualStyleBackColor = True
        '
        'UC_GesCierre1
        '
        Me.UC_GesCierre1.Cama = Nothing
        Me.UC_GesCierre1.Debug = False
        Me.UC_GesCierre1.Diagnostico = Nothing
        Me.UC_GesCierre1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UC_GesCierre1.FechaAtencion = New Date(CType(0, Long))
        Me.UC_GesCierre1.GatillaConexionBaseDatos = False
        Me.UC_GesCierre1.GatilloInicial = False
        Me.UC_GesCierre1.IdActual = 0
        Me.UC_GesCierre1.Location = New System.Drawing.Point(3, 3)
        Me.UC_GesCierre1.MereceTimbre = Nothing
        Me.UC_GesCierre1.Name = "UC_GesCierre1"
        Me.UC_GesCierre1.NumeroPaciente = 0R
        Me.UC_GesCierre1.Password = Nothing
        Me.UC_GesCierre1.ReferenciaEpisodio = Nothing
        Me.UC_GesCierre1.Servicio = Nothing
        Me.UC_GesCierre1.Servidor = Nothing
        Me.UC_GesCierre1.Size = New System.Drawing.Size(668, 547)
        Me.UC_GesCierre1.TabIndex = 0
        Me.UC_GesCierre1.TipoAtencion = Nothing
        Me.UC_GesCierre1.TipoDocumento = 1
        Me.UC_GesCierre1.TipoServicio = ""
        Me.UC_GesCierre1.Usuario = Nothing
        '
        'btnSalir
        '
        Me.btnSalir.Image = CType(resources.GetObject("btnSalir.Image"), System.Drawing.Image)
        Me.btnSalir.Location = New System.Drawing.Point(575, 593)
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Size = New System.Drawing.Size(110, 45)
        Me.btnSalir.TabIndex = 1
        Me.btnSalir.Text = "Salir"
        Me.btnSalir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnSalir.UseVisualStyleBackColor = True
        '
        'FRM_Ges
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(693, 648)
        Me.ControlBox = False
        Me.Controls.Add(Me.btnSalir)
        Me.Controls.Add(Me.tabGes)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_Ges"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Garantías Explícitas en Salud (GES)"
        Me.tabGes.ResumeLayout(False)
        Me.tbConstancia.ResumeLayout(False)
        Me.tbInformeGes.ResumeLayout(False)
        Me.tbExcepcionGes.ResumeLayout(False)
        Me.tbCierreGes.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents tabGes As TabControl
    Friend WithEvents tbConstancia As TabPage
    Friend WithEvents tbInformeGes As TabPage
    Friend WithEvents tbExcepcionGes As TabPage
    Friend WithEvents tbCierreGes As TabPage
    Friend WithEvents btnSalir As Button
    Friend WithEvents UC_ConstanciaGes1 As Solicitario.UC_ConstanciaGes
    Friend WithEvents UC_IPDGes1 As Solicitario.UC_IPDGes
    Friend WithEvents UC_GesExecpcion1 As Solicitario.UC_GesExecpcion
    Friend WithEvents UC_GesCierre1 As Solicitario.UC_GesCierre
End Class
