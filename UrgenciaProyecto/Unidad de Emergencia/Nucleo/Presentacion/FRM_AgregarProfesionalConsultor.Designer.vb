<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_AgregarProfesionalConsultor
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_AgregarProfesionalConsultor))
        Me.btn_salir = New System.Windows.Forms.Button()
        Me.btn_grabar = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cbxProfesional = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TAB_BoxText = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'btn_salir
        '
        Me.btn_salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Delete
        Me.btn_salir.Location = New System.Drawing.Point(401, 103)
        Me.btn_salir.Name = "btn_salir"
        Me.btn_salir.Size = New System.Drawing.Size(61, 59)
        Me.btn_salir.TabIndex = 41
        Me.btn_salir.Text = "Salir"
        Me.btn_salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.btn_salir.UseVisualStyleBackColor = True
        '
        'btn_grabar
        '
        Me.btn_grabar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Save
        Me.btn_grabar.Location = New System.Drawing.Point(326, 103)
        Me.btn_grabar.Name = "btn_grabar"
        Me.btn_grabar.Size = New System.Drawing.Size(64, 59)
        Me.btn_grabar.TabIndex = 40
        Me.btn_grabar.Text = "Grabar"
        Me.btn_grabar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.btn_grabar.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(66, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(324, 20)
        Me.Label1.TabIndex = 42
        Me.Label1.Text = "Agregar Profesional Médico a Favoritos"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(160, 49)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(82, 13)
        Me.Label2.TabIndex = 43
        Me.Label2.Text = "Nombre Médico"
        '
        'cbxProfesional
        '
        Me.cbxProfesional.FormattingEnabled = True
        Me.cbxProfesional.Location = New System.Drawing.Point(163, 65)
        Me.cbxProfesional.Name = "cbxProfesional"
        Me.cbxProfesional.Size = New System.Drawing.Size(299, 21)
        Me.cbxProfesional.TabIndex = 44
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(13, 49)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(70, 13)
        Me.Label3.TabIndex = 45
        Me.Label3.Text = "Box Atención"
        '
        'TAB_BoxText
        '
        Me.TAB_BoxText.FormattingEnabled = True
        Me.TAB_BoxText.Location = New System.Drawing.Point(16, 65)
        Me.TAB_BoxText.Name = "TAB_BoxText"
        Me.TAB_BoxText.Size = New System.Drawing.Size(121, 21)
        Me.TAB_BoxText.TabIndex = 46
        '
        'FRM_AgregarProfesionalConsultor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(475, 173)
        Me.Controls.Add(Me.TAB_BoxText)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.cbxProfesional)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btn_salir)
        Me.Controls.Add(Me.btn_grabar)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_AgregarProfesionalConsultor"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Agregar a Favorito Profesional Consultor"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btn_salir As System.Windows.Forms.Button
    Friend WithEvents btn_grabar As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cbxProfesional As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents TAB_BoxText As System.Windows.Forms.ComboBox
End Class
