<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_BloqueoDesbloqueoCam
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_BloqueoDesbloqueoCam))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblCamilla = New System.Windows.Forms.Label()
        Me.cbCausaBD = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.rbDesbloqueo = New System.Windows.Forms.RadioButton()
        Me.rbBloqueo = New System.Windows.Forms.RadioButton()
        Me.btGuardar = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblCamilla)
        Me.GroupBox1.Controls.Add(Me.cbCausaBD)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(13, 13)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(380, 100)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Causa No Disponibilidad de Cama"
        '
        'lblCamilla
        '
        Me.lblCamilla.AutoSize = True
        Me.lblCamilla.Location = New System.Drawing.Point(110, 33)
        Me.lblCamilla.Name = "lblCamilla"
        Me.lblCamilla.Size = New System.Drawing.Size(13, 13)
        Me.lblCamilla.TabIndex = 3
        Me.lblCamilla.Text = "_"
        '
        'cbCausaBD
        '
        Me.cbCausaBD.FormattingEnabled = True
        Me.cbCausaBD.Location = New System.Drawing.Point(110, 59)
        Me.cbCausaBD.Name = "cbCausaBD"
        Me.cbCausaBD.Size = New System.Drawing.Size(246, 21)
        Me.cbCausaBD.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(10, 62)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(96, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Seleccione Causa:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(27, 33)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(79, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Código Camilla:"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.rbDesbloqueo)
        Me.GroupBox2.Controls.Add(Me.rbBloqueo)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 119)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(160, 49)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Cambio Estado"
        '
        'rbDesbloqueo
        '
        Me.rbDesbloqueo.AutoSize = True
        Me.rbDesbloqueo.Location = New System.Drawing.Point(77, 20)
        Me.rbDesbloqueo.Name = "rbDesbloqueo"
        Me.rbDesbloqueo.Size = New System.Drawing.Size(82, 17)
        Me.rbDesbloqueo.TabIndex = 1
        Me.rbDesbloqueo.TabStop = True
        Me.rbDesbloqueo.Text = "Desbloqueo"
        Me.rbDesbloqueo.UseVisualStyleBackColor = True
        '
        'rbBloqueo
        '
        Me.rbBloqueo.AutoSize = True
        Me.rbBloqueo.Location = New System.Drawing.Point(7, 20)
        Me.rbBloqueo.Name = "rbBloqueo"
        Me.rbBloqueo.Size = New System.Drawing.Size(64, 17)
        Me.rbBloqueo.TabIndex = 0
        Me.rbBloqueo.TabStop = True
        Me.rbBloqueo.Text = "Bloqueo"
        Me.rbBloqueo.UseVisualStyleBackColor = True
        '
        'btGuardar
        '
        Me.btGuardar.Image = CType(resources.GetObject("btGuardar.Image"), System.Drawing.Image)
        Me.btGuardar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btGuardar.Location = New System.Drawing.Point(178, 138)
        Me.btGuardar.Name = "btGuardar"
        Me.btGuardar.Size = New System.Drawing.Size(119, 30)
        Me.btGuardar.TabIndex = 2
        Me.btGuardar.Text = "Cambiar Estado"
        Me.btGuardar.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Image = CType(resources.GetObject("Button2.Image"), System.Drawing.Image)
        Me.Button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Button2.Location = New System.Drawing.Point(303, 138)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(90, 30)
        Me.Button2.TabIndex = 3
        Me.Button2.Text = "Cerrar"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'FRM_BloqueoDesbloqueoCam
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(405, 180)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.btGuardar)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_BloqueoDesbloqueoCam"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Bloqueo / Desbloqueo"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cbCausaBD As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lblCamilla As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents rbBloqueo As System.Windows.Forms.RadioButton
    Friend WithEvents rbDesbloqueo As System.Windows.Forms.RadioButton
    Friend WithEvents btGuardar As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
End Class
