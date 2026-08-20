<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormSubidaPdf
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormSubidaPdf))
        Me.gbImagenSeleccionada = New System.Windows.Forms.GroupBox()
        Me.wbPdf = New System.Windows.Forms.WebBrowser()
        Me.gbSubirImagen = New System.Windows.Forms.GroupBox()
        Me.btnSeleccionarImagen = New System.Windows.Forms.Button()
        Me.txtArchivo = New System.Windows.Forms.TextBox()
        Me.btnSubir = New System.Windows.Forms.Button()
        Me.ofdSeleccionarSubida = New System.Windows.Forms.OpenFileDialog()
        Me.txtNombre = New System.Windows.Forms.TextBox()
        Me.lblNombreDoc = New System.Windows.Forms.Label()
        Me.lblMedico = New System.Windows.Forms.Label()
        Me.lblServicio = New System.Windows.Forms.Label()
        Me.lblNumPac = New System.Windows.Forms.Label()
        Me.lblTipoArchivo = New System.Windows.Forms.Label()
        Me.lblNumFormulario = New System.Windows.Forms.Label()
        Me.lblFechaAdmision = New System.Windows.Forms.Label()
        Me.lblFechaEgreso = New System.Windows.Forms.Label()
        Me.gbImagenSeleccionada.SuspendLayout()
        Me.gbSubirImagen.SuspendLayout()
        Me.SuspendLayout()
        '
        'gbImagenSeleccionada
        '
        Me.gbImagenSeleccionada.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbImagenSeleccionada.Controls.Add(Me.wbPdf)
        Me.gbImagenSeleccionada.Location = New System.Drawing.Point(6, 74)
        Me.gbImagenSeleccionada.Name = "gbImagenSeleccionada"
        Me.gbImagenSeleccionada.Size = New System.Drawing.Size(989, 560)
        Me.gbImagenSeleccionada.TabIndex = 7
        Me.gbImagenSeleccionada.TabStop = False
        Me.gbImagenSeleccionada.Text = "PDF a subir"
        '
        'wbPdf
        '
        Me.wbPdf.Dock = System.Windows.Forms.DockStyle.Fill
        Me.wbPdf.Location = New System.Drawing.Point(3, 16)
        Me.wbPdf.MinimumSize = New System.Drawing.Size(20, 20)
        Me.wbPdf.Name = "wbPdf"
        Me.wbPdf.Size = New System.Drawing.Size(983, 541)
        Me.wbPdf.TabIndex = 1
        '
        'gbSubirImagen
        '
        Me.gbSubirImagen.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbSubirImagen.Controls.Add(Me.btnSeleccionarImagen)
        Me.gbSubirImagen.Controls.Add(Me.txtArchivo)
        Me.gbSubirImagen.Location = New System.Drawing.Point(6, 20)
        Me.gbSubirImagen.Name = "gbSubirImagen"
        Me.gbSubirImagen.Size = New System.Drawing.Size(989, 48)
        Me.gbSubirImagen.TabIndex = 6
        Me.gbSubirImagen.TabStop = False
        Me.gbSubirImagen.Text = "Seleccionar imagen"
        '
        'btnSeleccionarImagen
        '
        Me.btnSeleccionarImagen.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSeleccionarImagen.Location = New System.Drawing.Point(865, 17)
        Me.btnSeleccionarImagen.Name = "btnSeleccionarImagen"
        Me.btnSeleccionarImagen.Size = New System.Drawing.Size(118, 23)
        Me.btnSeleccionarImagen.TabIndex = 4
        Me.btnSeleccionarImagen.Text = "Seleccionar"
        Me.btnSeleccionarImagen.UseVisualStyleBackColor = True
        '
        'txtArchivo
        '
        Me.txtArchivo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtArchivo.Location = New System.Drawing.Point(6, 19)
        Me.txtArchivo.Name = "txtArchivo"
        Me.txtArchivo.ReadOnly = True
        Me.txtArchivo.Size = New System.Drawing.Size(853, 20)
        Me.txtArchivo.TabIndex = 1
        '
        'btnSubir
        '
        Me.btnSubir.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSubir.Location = New System.Drawing.Point(6, 664)
        Me.btnSubir.Name = "btnSubir"
        Me.btnSubir.Size = New System.Drawing.Size(989, 23)
        Me.btnSubir.TabIndex = 5
        Me.btnSubir.Text = "Subir"
        Me.btnSubir.UseVisualStyleBackColor = True
        '
        'ofdSeleccionarSubida
        '
        Me.ofdSeleccionarSubida.FileName = "OpenFileDialog1"
        Me.ofdSeleccionarSubida.ReadOnlyChecked = True
        '
        'txtNombre
        '
        Me.txtNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtNombre.Location = New System.Drawing.Point(128, 638)
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.Size = New System.Drawing.Size(867, 20)
        Me.txtNombre.TabIndex = 8
        '
        'lblNombreDoc
        '
        Me.lblNombreDoc.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblNombreDoc.AutoSize = True
        Me.lblNombreDoc.Location = New System.Drawing.Point(3, 641)
        Me.lblNombreDoc.Name = "lblNombreDoc"
        Me.lblNombreDoc.Size = New System.Drawing.Size(119, 13)
        Me.lblNombreDoc.TabIndex = 9
        Me.lblNombreDoc.Text = "Nombre del Documento"
        '
        'lblMedico
        '
        Me.lblMedico.AutoSize = True
        Me.lblMedico.Location = New System.Drawing.Point(483, 7)
        Me.lblMedico.Name = "lblMedico"
        Me.lblMedico.Size = New System.Drawing.Size(52, 13)
        Me.lblMedico.TabIndex = 10
        Me.lblMedico.Text = "lblMedico"
        Me.lblMedico.Visible = False
        '
        'lblServicio
        '
        Me.lblServicio.AutoSize = True
        Me.lblServicio.Location = New System.Drawing.Point(541, 7)
        Me.lblServicio.Name = "lblServicio"
        Me.lblServicio.Size = New System.Drawing.Size(55, 13)
        Me.lblServicio.TabIndex = 11
        Me.lblServicio.Text = "lblServicio"
        Me.lblServicio.Visible = False
        '
        'lblNumPac
        '
        Me.lblNumPac.AutoSize = True
        Me.lblNumPac.Location = New System.Drawing.Point(602, 7)
        Me.lblNumPac.Name = "lblNumPac"
        Me.lblNumPac.Size = New System.Drawing.Size(58, 13)
        Me.lblNumPac.TabIndex = 12
        Me.lblNumPac.Text = "lblNumPac"
        Me.lblNumPac.Visible = False
        '
        'lblTipoArchivo
        '
        Me.lblTipoArchivo.AutoSize = True
        Me.lblTipoArchivo.Location = New System.Drawing.Point(403, 7)
        Me.lblTipoArchivo.Name = "lblTipoArchivo"
        Me.lblTipoArchivo.Size = New System.Drawing.Size(74, 13)
        Me.lblTipoArchivo.TabIndex = 13
        Me.lblTipoArchivo.Text = "lblTipoArchivo"
        Me.lblTipoArchivo.Visible = False
        '
        'lblNumFormulario
        '
        Me.lblNumFormulario.AutoSize = True
        Me.lblNumFormulario.Location = New System.Drawing.Point(310, 7)
        Me.lblNumFormulario.Name = "lblNumFormulario"
        Me.lblNumFormulario.Size = New System.Drawing.Size(87, 13)
        Me.lblNumFormulario.TabIndex = 14
        Me.lblNumFormulario.Text = "lblNumFormulario"
        Me.lblNumFormulario.Visible = False
        '
        'lblFechaAdmision
        '
        Me.lblFechaAdmision.AutoSize = True
        Me.lblFechaAdmision.Location = New System.Drawing.Point(680, 7)
        Me.lblFechaAdmision.Name = "lblFechaAdmision"
        Me.lblFechaAdmision.Size = New System.Drawing.Size(89, 13)
        Me.lblFechaAdmision.TabIndex = 15
        Me.lblFechaAdmision.Text = "lblFechaAdmision"
        Me.lblFechaAdmision.Visible = False
        '
        'lblFechaEgreso
        '
        Me.lblFechaEgreso.AutoSize = True
        Me.lblFechaEgreso.Location = New System.Drawing.Point(780, 7)
        Me.lblFechaEgreso.Name = "lblFechaEgreso"
        Me.lblFechaEgreso.Size = New System.Drawing.Size(80, 13)
        Me.lblFechaEgreso.TabIndex = 16
        Me.lblFechaEgreso.Text = "lblFechaEgreso"
        '
        'FormSubidaPdf
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1001, 699)
        Me.Controls.Add(Me.lblFechaEgreso)
        Me.Controls.Add(Me.lblFechaAdmision)
        Me.Controls.Add(Me.lblNumFormulario)
        Me.Controls.Add(Me.lblTipoArchivo)
        Me.Controls.Add(Me.lblNumPac)
        Me.Controls.Add(Me.lblServicio)
        Me.Controls.Add(Me.lblMedico)
        Me.Controls.Add(Me.lblNombreDoc)
        Me.Controls.Add(Me.txtNombre)
        Me.Controls.Add(Me.gbImagenSeleccionada)
        Me.Controls.Add(Me.gbSubirImagen)
        Me.Controls.Add(Me.btnSubir)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FormSubidaPdf"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Subir Documento"
        Me.gbImagenSeleccionada.ResumeLayout(False)
        Me.gbSubirImagen.ResumeLayout(False)
        Me.gbSubirImagen.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents gbImagenSeleccionada As System.Windows.Forms.GroupBox
    Friend WithEvents gbSubirImagen As System.Windows.Forms.GroupBox
    Friend WithEvents btnSeleccionarImagen As System.Windows.Forms.Button
    Friend WithEvents txtArchivo As System.Windows.Forms.TextBox
    Friend WithEvents btnSubir As System.Windows.Forms.Button
    Friend WithEvents wbPdf As System.Windows.Forms.WebBrowser
    Friend WithEvents ofdSeleccionarSubida As System.Windows.Forms.OpenFileDialog
    Friend WithEvents txtNombre As System.Windows.Forms.TextBox
    Friend WithEvents lblNombreDoc As System.Windows.Forms.Label
    Friend WithEvents lblMedico As System.Windows.Forms.Label
    Friend WithEvents lblServicio As System.Windows.Forms.Label
    Friend WithEvents lblNumPac As System.Windows.Forms.Label
    Friend WithEvents lblTipoArchivo As Label
    Friend WithEvents lblNumFormulario As Label
    Friend WithEvents lblFechaAdmision As Label
    Friend WithEvents lblFechaEgreso As Label
End Class
