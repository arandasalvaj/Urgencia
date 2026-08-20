<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_MotivoDauSinRut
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_MotivoDauSinRut))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.LB_NDau = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.TXT_Motivo_Obs = New System.Windows.Forms.RichTextBox()
        Me.Cmd_Limpiar = New System.Windows.Forms.Button()
        Me.Cmd_Grabar = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.LB_NDau)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(354, 56)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Nombre"
        '
        'LB_NDau
        '
        Me.LB_NDau.AutoSize = True
        Me.LB_NDau.Location = New System.Drawing.Point(59, 25)
        Me.LB_NDau.Name = "LB_NDau"
        Me.LB_NDau.Size = New System.Drawing.Size(13, 13)
        Me.LB_NDau.TabIndex = 1
        Me.LB_NDau.Text = "_"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 25)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Nombre:"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.TXT_Motivo_Obs)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 74)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(354, 146)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Motivo - Observación"
        '
        'TXT_Motivo_Obs
        '
        Me.TXT_Motivo_Obs.BackColor = System.Drawing.Color.LightSteelBlue
        Me.TXT_Motivo_Obs.Location = New System.Drawing.Point(9, 19)
        Me.TXT_Motivo_Obs.Name = "TXT_Motivo_Obs"
        Me.TXT_Motivo_Obs.Size = New System.Drawing.Size(331, 112)
        Me.TXT_Motivo_Obs.TabIndex = 0
        Me.TXT_Motivo_Obs.Text = ""
        '
        'Cmd_Limpiar
        '
        Me.Cmd_Limpiar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.new1
        Me.Cmd_Limpiar.Location = New System.Drawing.Point(305, 226)
        Me.Cmd_Limpiar.Name = "Cmd_Limpiar"
        Me.Cmd_Limpiar.Size = New System.Drawing.Size(61, 59)
        Me.Cmd_Limpiar.TabIndex = 55
        Me.Cmd_Limpiar.Text = "Limpiar"
        Me.Cmd_Limpiar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Limpiar.UseVisualStyleBackColor = True
        '
        'Cmd_Grabar
        '
        Me.Cmd_Grabar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Save
        Me.Cmd_Grabar.Location = New System.Drawing.Point(235, 226)
        Me.Cmd_Grabar.Name = "Cmd_Grabar"
        Me.Cmd_Grabar.Size = New System.Drawing.Size(64, 59)
        Me.Cmd_Grabar.TabIndex = 54
        Me.Cmd_Grabar.Text = "Grabar"
        Me.Cmd_Grabar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Grabar.UseVisualStyleBackColor = True
        '
        'FRM_MotivoDauSinRut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(382, 294)
        Me.Controls.Add(Me.Cmd_Limpiar)
        Me.Controls.Add(Me.Cmd_Grabar)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_MotivoDauSinRut"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ingreso Motivo Dau Sin Rut"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents LB_NDau As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents TXT_Motivo_Obs As System.Windows.Forms.RichTextBox
    Friend WithEvents Cmd_Limpiar As System.Windows.Forms.Button
    Friend WithEvents Cmd_Grabar As System.Windows.Forms.Button
End Class
