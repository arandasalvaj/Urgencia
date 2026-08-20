<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_AccHog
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_AccHog))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Cmd_Cerrar = New System.Windows.Forms.Button()
        Me.Cmd_Limpiar = New System.Windows.Forms.Button()
        Me.Cmd_Grabar = New System.Windows.Forms.Button()
        Me.ACC_TipoAgresionAcc = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ACC_DescripcionAcc = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ACC_LugarAcc = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ACC_HoraAccidente = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.ACC_FechaAccidente = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.Window
        Me.GroupBox1.Controls.Add(Me.Cmd_Cerrar)
        Me.GroupBox1.Controls.Add(Me.Cmd_Limpiar)
        Me.GroupBox1.Controls.Add(Me.Cmd_Grabar)
        Me.GroupBox1.Controls.Add(Me.ACC_TipoAgresionAcc)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.ACC_DescripcionAcc)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.ACC_LugarAcc)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.ACC_HoraAccidente)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.ACC_FechaAccidente)
        Me.GroupBox1.Controls.Add(Me.Label12)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(461, 299)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'Cmd_Cerrar
        '
        Me.Cmd_Cerrar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Delete
        Me.Cmd_Cerrar.Location = New System.Drawing.Point(384, 229)
        Me.Cmd_Cerrar.Name = "Cmd_Cerrar"
        Me.Cmd_Cerrar.Size = New System.Drawing.Size(61, 59)
        Me.Cmd_Cerrar.TabIndex = 41
        Me.Cmd_Cerrar.Text = "Salir"
        Me.Cmd_Cerrar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Cerrar.UseVisualStyleBackColor = True
        '
        'Cmd_Limpiar
        '
        Me.Cmd_Limpiar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.new1
        Me.Cmd_Limpiar.Location = New System.Drawing.Point(317, 229)
        Me.Cmd_Limpiar.Name = "Cmd_Limpiar"
        Me.Cmd_Limpiar.Size = New System.Drawing.Size(61, 59)
        Me.Cmd_Limpiar.TabIndex = 40
        Me.Cmd_Limpiar.Text = "Limpiar"
        Me.Cmd_Limpiar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Limpiar.UseVisualStyleBackColor = True
        '
        'Cmd_Grabar
        '
        Me.Cmd_Grabar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Save
        Me.Cmd_Grabar.Location = New System.Drawing.Point(247, 229)
        Me.Cmd_Grabar.Name = "Cmd_Grabar"
        Me.Cmd_Grabar.Size = New System.Drawing.Size(64, 59)
        Me.Cmd_Grabar.TabIndex = 39
        Me.Cmd_Grabar.Text = "Grabar"
        Me.Cmd_Grabar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Grabar.UseVisualStyleBackColor = True
        '
        'ACC_TipoAgresionAcc
        '
        Me.ACC_TipoAgresionAcc.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_TipoAgresionAcc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_TipoAgresionAcc.Location = New System.Drawing.Point(9, 185)
        Me.ACC_TipoAgresionAcc.Name = "ACC_TipoAgresionAcc"
        Me.ACC_TipoAgresionAcc.Size = New System.Drawing.Size(436, 20)
        Me.ACC_TipoAgresionAcc.TabIndex = 37
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(6, 169)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(87, 13)
        Me.Label3.TabIndex = 36
        Me.Label3.Text = "Tipo de Agresión"
        '
        'ACC_DescripcionAcc
        '
        Me.ACC_DescripcionAcc.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_DescripcionAcc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_DescripcionAcc.Location = New System.Drawing.Point(9, 133)
        Me.ACC_DescripcionAcc.Name = "ACC_DescripcionAcc"
        Me.ACC_DescripcionAcc.Size = New System.Drawing.Size(436, 20)
        Me.ACC_DescripcionAcc.TabIndex = 35
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(6, 117)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(63, 13)
        Me.Label2.TabIndex = 34
        Me.Label2.Text = "Descripción"
        '
        'ACC_LugarAcc
        '
        Me.ACC_LugarAcc.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_LugarAcc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_LugarAcc.Location = New System.Drawing.Point(9, 85)
        Me.ACC_LugarAcc.Name = "ACC_LugarAcc"
        Me.ACC_LugarAcc.Size = New System.Drawing.Size(436, 20)
        Me.ACC_LugarAcc.TabIndex = 33
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 69)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(34, 13)
        Me.Label1.TabIndex = 32
        Me.Label1.Text = "Lugar"
        '
        'ACC_HoraAccidente
        '
        Me.ACC_HoraAccidente.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_HoraAccidente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_HoraAccidente.Location = New System.Drawing.Point(91, 32)
        Me.ACC_HoraAccidente.Name = "ACC_HoraAccidente"
        Me.ACC_HoraAccidente.Size = New System.Drawing.Size(66, 20)
        Me.ACC_HoraAccidente.TabIndex = 31
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(88, 16)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(52, 13)
        Me.Label13.TabIndex = 30
        Me.Label13.Text = "Hora Acc"
        '
        'ACC_FechaAccidente
        '
        Me.ACC_FechaAccidente.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ACC_FechaAccidente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ACC_FechaAccidente.Location = New System.Drawing.Point(9, 32)
        Me.ACC_FechaAccidente.Name = "ACC_FechaAccidente"
        Me.ACC_FechaAccidente.Size = New System.Drawing.Size(66, 20)
        Me.ACC_FechaAccidente.TabIndex = 29
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(6, 16)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(59, 13)
        Me.Label12.TabIndex = 28
        Me.Label12.Text = "Fecha Acc"
        '
        'FRM_AccHog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(486, 320)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_AccHog"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Accidente del Hogar"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents ACC_DescripcionAcc As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ACC_LugarAcc As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ACC_HoraAccidente As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents ACC_FechaAccidente As System.Windows.Forms.TextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents ACC_TipoAgresionAcc As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Cmd_Cerrar As System.Windows.Forms.Button
    Friend WithEvents Cmd_Limpiar As System.Windows.Forms.Button
    Friend WithEvents Cmd_Grabar As System.Windows.Forms.Button
End Class
