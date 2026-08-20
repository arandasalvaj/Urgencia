<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.tabPageLab = New System.Windows.Forms.TabPage()
        Me.btnListadoOpenlab = New System.Windows.Forms.Button()
        Me.btnVolverOpenlab = New System.Windows.Forms.Button()
        Me.wbGipi = New System.Windows.Forms.WebBrowser()
        Me.tabPageRisweb = New System.Windows.Forms.TabPage()
        Me.wbImagenologia = New System.Windows.Forms.WebBrowser()
        Me.tpLabBd = New System.Windows.Forms.TabPage()
        Me.dgvResultadosMicroBD = New System.Windows.Forms.DataGridView()
        Me.dgvResultadosMicroBD_File = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvResultadosMicroBDTipo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvResultadosMicroBDUbicacion = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvResultadosMicroBDMedico = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvResultadosMicroBDExamen = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvResultadosMicroBDMuestra = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvResultadosMicroBDFechaSolicitud = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvResultadosMicroBDFechaResultado = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvResultadosMicroBDFechaCarga = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Cmd_Salir = New System.Windows.Forms.Button()
        Me.TabControl1.SuspendLayout
        Me.tabPageLab.SuspendLayout
        Me.tabPageRisweb.SuspendLayout
        Me.tpLabBd.SuspendLayout
        CType(Me.dgvResultadosMicroBD,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'TabControl1
        '
        Me.TabControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.TabControl1.Controls.Add(Me.tabPageLab)
        Me.TabControl1.Controls.Add(Me.tabPageRisweb)
        Me.TabControl1.Controls.Add(Me.tpLabBd)
        Me.TabControl1.Location = New System.Drawing.Point(13, 13)
        Me.TabControl1.Multiline = true
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.RightToLeftLayout = true
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.ShowToolTips = true
        Me.TabControl1.Size = New System.Drawing.Size(993, 501)
        Me.TabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed
        Me.TabControl1.TabIndex = 0
        '
        'tabPageLab
        '
        Me.tabPageLab.Controls.Add(Me.btnListadoOpenlab)
        Me.tabPageLab.Controls.Add(Me.btnVolverOpenlab)
        Me.tabPageLab.Controls.Add(Me.wbGipi)
        Me.tabPageLab.Location = New System.Drawing.Point(4, 22)
        Me.tabPageLab.Name = "tabPageLab"
        Me.tabPageLab.Padding = New System.Windows.Forms.Padding(3)
        Me.tabPageLab.Size = New System.Drawing.Size(985, 475)
        Me.tabPageLab.TabIndex = 0
        Me.tabPageLab.Text = "GIPI"
        Me.tabPageLab.UseVisualStyleBackColor = true
        '
        'btnListadoOpenlab
        '
        Me.btnListadoOpenlab.Location = New System.Drawing.Point(84, 6)
        Me.btnListadoOpenlab.Name = "btnListadoOpenlab"
        Me.btnListadoOpenlab.Size = New System.Drawing.Size(75, 23)
        Me.btnListadoOpenlab.TabIndex = 69
        Me.btnListadoOpenlab.Text = "Listado"
        Me.btnListadoOpenlab.UseVisualStyleBackColor = true
        Me.btnListadoOpenlab.Visible = false
        '
        'btnVolverOpenlab
        '
        Me.btnVolverOpenlab.Location = New System.Drawing.Point(3, 6)
        Me.btnVolverOpenlab.Name = "btnVolverOpenlab"
        Me.btnVolverOpenlab.Size = New System.Drawing.Size(75, 23)
        Me.btnVolverOpenlab.TabIndex = 68
        Me.btnVolverOpenlab.Text = "Volver"
        Me.btnVolverOpenlab.UseVisualStyleBackColor = true
        Me.btnVolverOpenlab.Visible = false
        '
        'wbGipi
        '
        Me.wbGipi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.wbGipi.Location = New System.Drawing.Point(3, 3)
        Me.wbGipi.MinimumSize = New System.Drawing.Size(20, 20)
        Me.wbGipi.Name = "wbGipi"
        Me.wbGipi.ScriptErrorsSuppressed = true
        Me.wbGipi.Size = New System.Drawing.Size(979, 469)
        Me.wbGipi.TabIndex = 0
        Me.wbGipi.Url = New System.Uri("http://10.67.63.101/GIPI/Login.aspx", System.UriKind.Absolute)
        '
        'tabPageRisweb
        '
        Me.tabPageRisweb.Controls.Add(Me.wbImagenologia)
        Me.tabPageRisweb.Location = New System.Drawing.Point(4, 22)
        Me.tabPageRisweb.Name = "tabPageRisweb"
        Me.tabPageRisweb.Padding = New System.Windows.Forms.Padding(3)
        Me.tabPageRisweb.Size = New System.Drawing.Size(985, 475)
        Me.tabPageRisweb.TabIndex = 1
        Me.tabPageRisweb.Text = "RISWEB"
        Me.tabPageRisweb.UseVisualStyleBackColor = true
        '
        'wbImagenologia
        '
        Me.wbImagenologia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.wbImagenologia.Location = New System.Drawing.Point(3, 3)
        Me.wbImagenologia.MinimumSize = New System.Drawing.Size(20, 20)
        Me.wbImagenologia.Name = "wbImagenologia"
        Me.wbImagenologia.ScriptErrorsSuppressed = true
        Me.wbImagenologia.Size = New System.Drawing.Size(979, 469)
        Me.wbImagenologia.TabIndex = 0
        Me.wbImagenologia.Url = New System.Uri("http://200.29.6.146/Riswebtr/", System.UriKind.Absolute)
        '
        'tpLabBd
        '
        Me.tpLabBd.Controls.Add(Me.dgvResultadosMicroBD)
        Me.tpLabBd.Location = New System.Drawing.Point(4, 22)
        Me.tpLabBd.Name = "tpLabBd"
        Me.tpLabBd.Padding = New System.Windows.Forms.Padding(3)
        Me.tpLabBd.Size = New System.Drawing.Size(985, 475)
        Me.tpLabBd.TabIndex = 2
        Me.tpLabBd.Text = "Microbiologia"
        Me.tpLabBd.UseVisualStyleBackColor = true
        '
        'dgvResultadosMicroBD
        '
        Me.dgvResultadosMicroBD.AllowUserToAddRows = false
        Me.dgvResultadosMicroBD.AllowUserToDeleteRows = false
        Me.dgvResultadosMicroBD.AllowUserToOrderColumns = true
        Me.dgvResultadosMicroBD.BackgroundColor = System.Drawing.SystemColors.ControlLight
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvResultadosMicroBD.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvResultadosMicroBD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvResultadosMicroBD.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvResultadosMicroBD_File, Me.dgvResultadosMicroBDTipo, Me.dgvResultadosMicroBDUbicacion, Me.dgvResultadosMicroBDMedico, Me.dgvResultadosMicroBDExamen, Me.dgvResultadosMicroBDMuestra, Me.dgvResultadosMicroBDFechaSolicitud, Me.dgvResultadosMicroBDFechaResultado, Me.dgvResultadosMicroBDFechaCarga})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvResultadosMicroBD.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvResultadosMicroBD.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvResultadosMicroBD.Location = New System.Drawing.Point(3, 3)
        Me.dgvResultadosMicroBD.Name = "dgvResultadosMicroBD"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvResultadosMicroBD.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvResultadosMicroBD.RowHeadersVisible = false
        Me.dgvResultadosMicroBD.Size = New System.Drawing.Size(979, 469)
        Me.dgvResultadosMicroBD.TabIndex = 5
        '
        'dgvResultadosMicroBD_File
        '
        Me.dgvResultadosMicroBD_File.HeaderText = "Archivo"
        Me.dgvResultadosMicroBD_File.Name = "dgvResultadosMicroBD_File"
        Me.dgvResultadosMicroBD_File.ReadOnly = true
        Me.dgvResultadosMicroBD_File.Visible = false
        '
        'dgvResultadosMicroBDTipo
        '
        Me.dgvResultadosMicroBDTipo.HeaderText = "Tipo"
        Me.dgvResultadosMicroBDTipo.Name = "dgvResultadosMicroBDTipo"
        '
        'dgvResultadosMicroBDUbicacion
        '
        Me.dgvResultadosMicroBDUbicacion.HeaderText = "Ubicacion"
        Me.dgvResultadosMicroBDUbicacion.Name = "dgvResultadosMicroBDUbicacion"
        '
        'dgvResultadosMicroBDMedico
        '
        Me.dgvResultadosMicroBDMedico.HeaderText = "Medico"
        Me.dgvResultadosMicroBDMedico.Name = "dgvResultadosMicroBDMedico"
        Me.dgvResultadosMicroBDMedico.Width = 200
        '
        'dgvResultadosMicroBDExamen
        '
        Me.dgvResultadosMicroBDExamen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.dgvResultadosMicroBDExamen.HeaderText = "Examen"
        Me.dgvResultadosMicroBDExamen.Name = "dgvResultadosMicroBDExamen"
        '
        'dgvResultadosMicroBDMuestra
        '
        Me.dgvResultadosMicroBDMuestra.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.dgvResultadosMicroBDMuestra.HeaderText = "Muestra"
        Me.dgvResultadosMicroBDMuestra.Name = "dgvResultadosMicroBDMuestra"
        '
        'dgvResultadosMicroBDFechaSolicitud
        '
        Me.dgvResultadosMicroBDFechaSolicitud.HeaderText = "Fecha Solicitud"
        Me.dgvResultadosMicroBDFechaSolicitud.Name = "dgvResultadosMicroBDFechaSolicitud"
        '
        'dgvResultadosMicroBDFechaResultado
        '
        Me.dgvResultadosMicroBDFechaResultado.HeaderText = "Fecha Resultado"
        Me.dgvResultadosMicroBDFechaResultado.Name = "dgvResultadosMicroBDFechaResultado"
        '
        'dgvResultadosMicroBDFechaCarga
        '
        Me.dgvResultadosMicroBDFechaCarga.HeaderText = "FechaCarga"
        Me.dgvResultadosMicroBDFechaCarga.Name = "dgvResultadosMicroBDFechaCarga"
        '
        'Cmd_Salir
        '
        Me.Cmd_Salir.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Cmd_Salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.Cmd_Salir.Location = New System.Drawing.Point(914, 518)
        Me.Cmd_Salir.Name = "Cmd_Salir"
        Me.Cmd_Salir.Size = New System.Drawing.Size(88, 42)
        Me.Cmd_Salir.TabIndex = 105
        Me.Cmd_Salir.Text = "Cerrar"
        Me.Cmd_Salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Cmd_Salir.UseVisualStyleBackColor = true
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1018, 601)
        Me.Controls.Add(Me.Cmd_Salir)
        Me.Controls.Add(Me.TabControl1)
        Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
        Me.MaximizeBox = false
        Me.Name = "Form1"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form1"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.TabControl1.ResumeLayout(false)
        Me.tabPageLab.ResumeLayout(false)
        Me.tabPageRisweb.ResumeLayout(false)
        Me.tpLabBd.ResumeLayout(false)
        CType(Me.dgvResultadosMicroBD,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents tabPageLab As TabPage
    Friend WithEvents wbGipi As WebBrowser
    Friend WithEvents tabPageRisweb As TabPage
    Friend WithEvents wbImagenologia As WebBrowser
    Friend WithEvents Cmd_Salir As Button
    Friend WithEvents btnListadoOpenlab As Button
    Friend WithEvents btnVolverOpenlab As Button
    Friend WithEvents tpLabBd As TabPage
    Friend WithEvents dgvResultadosMicroBD As DataGridView
    Friend WithEvents dgvResultadosMicroBD_File As DataGridViewTextBoxColumn
    Friend WithEvents dgvResultadosMicroBDTipo As DataGridViewTextBoxColumn
    Friend WithEvents dgvResultadosMicroBDUbicacion As DataGridViewTextBoxColumn
    Friend WithEvents dgvResultadosMicroBDMedico As DataGridViewTextBoxColumn
    Friend WithEvents dgvResultadosMicroBDExamen As DataGridViewTextBoxColumn
    Friend WithEvents dgvResultadosMicroBDMuestra As DataGridViewTextBoxColumn
    Friend WithEvents dgvResultadosMicroBDFechaSolicitud As DataGridViewTextBoxColumn
    Friend WithEvents dgvResultadosMicroBDFechaResultado As DataGridViewTextBoxColumn
    Friend WithEvents dgvResultadosMicroBDFechaCarga As DataGridViewTextBoxColumn
End Class
