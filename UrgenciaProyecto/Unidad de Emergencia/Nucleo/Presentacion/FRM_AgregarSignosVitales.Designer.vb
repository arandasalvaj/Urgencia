<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_AgregarSignosVitales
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_AgregarSignosVitales))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txt_hora = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txt_pam = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txt_eva = New System.Windows.Forms.TextBox()
        Me.txt_sat02 = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txt_glasgow = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txt_hgt = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txt_fio2 = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txt_temp = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txt_fr = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txt_fc = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txt_pa = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Cmd_Cerrar = New System.Windows.Forms.Button()
        Me.Cmd_Agregar = New System.Windows.Forms.Button()
        Me.txt_fecha = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(108, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(30, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Hora"
        '
        'txt_hora
        '
        Me.txt_hora.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_hora.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_hora.Enabled = False
        Me.txt_hora.Location = New System.Drawing.Point(111, 25)
        Me.txt_hora.Name = "txt_hora"
        Me.txt_hora.Size = New System.Drawing.Size(73, 20)
        Me.txt_hora.TabIndex = 1
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txt_pam)
        Me.GroupBox1.Controls.Add(Me.Label12)
        Me.GroupBox1.Controls.Add(Me.txt_eva)
        Me.GroupBox1.Controls.Add(Me.txt_sat02)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.txt_glasgow)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.txt_hgt)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.txt_fio2)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.txt_temp)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.txt_fr)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.txt_fc)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.txt_pa)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Location = New System.Drawing.Point(15, 51)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(356, 170)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Signos Vitales"
        '
        'txt_pam
        '
        Me.txt_pam.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_pam.Location = New System.Drawing.Point(186, 139)
        Me.txt_pam.MaxLength = 8
        Me.txt_pam.Name = "txt_pam"
        Me.txt_pam.Size = New System.Drawing.Size(73, 20)
        Me.txt_pam.TabIndex = 21
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(185, 122)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(30, 13)
        Me.Label12.TabIndex = 20
        Me.Label12.Text = "PAM"
        '
        'txt_eva
        '
        Me.txt_eva.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_eva.Location = New System.Drawing.Point(96, 139)
        Me.txt_eva.MaxLength = 8
        Me.txt_eva.Name = "txt_eva"
        Me.txt_eva.Size = New System.Drawing.Size(73, 20)
        Me.txt_eva.TabIndex = 19
        '
        'txt_sat02
        '
        Me.txt_sat02.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_sat02.Location = New System.Drawing.Point(6, 139)
        Me.txt_sat02.MaxLength = 8
        Me.txt_sat02.Name = "txt_sat02"
        Me.txt_sat02.Size = New System.Drawing.Size(73, 20)
        Me.txt_sat02.TabIndex = 18
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(93, 122)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(28, 13)
        Me.Label11.TabIndex = 17
        Me.Label11.Text = "EVA"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(6, 122)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(35, 13)
        Me.Label10.TabIndex = 16
        Me.Label10.Text = "Sat02"
        '
        'txt_glasgow
        '
        Me.txt_glasgow.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_glasgow.Location = New System.Drawing.Point(6, 89)
        Me.txt_glasgow.MaxLength = 8
        Me.txt_glasgow.Name = "txt_glasgow"
        Me.txt_glasgow.Size = New System.Drawing.Size(73, 20)
        Me.txt_glasgow.TabIndex = 15
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(3, 73)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(48, 13)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "Glasgow"
        '
        'txt_hgt
        '
        Me.txt_hgt.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_hgt.Location = New System.Drawing.Point(186, 89)
        Me.txt_hgt.MaxLength = 8
        Me.txt_hgt.Name = "txt_hgt"
        Me.txt_hgt.Size = New System.Drawing.Size(73, 20)
        Me.txt_hgt.TabIndex = 13
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(183, 73)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(30, 13)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "HGT"
        '
        'txt_fio2
        '
        Me.txt_fio2.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_fio2.Location = New System.Drawing.Point(96, 89)
        Me.txt_fio2.MaxLength = 10
        Me.txt_fio2.Name = "txt_fio2"
        Me.txt_fio2.Size = New System.Drawing.Size(73, 20)
        Me.txt_fio2.TabIndex = 11
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(93, 73)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(30, 13)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "FIO2"
        '
        'txt_temp
        '
        Me.txt_temp.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_temp.Location = New System.Drawing.Point(274, 41)
        Me.txt_temp.MaxLength = 8
        Me.txt_temp.Name = "txt_temp"
        Me.txt_temp.Size = New System.Drawing.Size(73, 20)
        Me.txt_temp.TabIndex = 9
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(271, 25)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(18, 13)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "T°"
        '
        'txt_fr
        '
        Me.txt_fr.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_fr.Location = New System.Drawing.Point(185, 41)
        Me.txt_fr.MaxLength = 8
        Me.txt_fr.Name = "txt_fr"
        Me.txt_fr.Size = New System.Drawing.Size(73, 20)
        Me.txt_fr.TabIndex = 7
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(182, 25)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(21, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "FR"
        '
        'txt_fc
        '
        Me.txt_fc.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_fc.Location = New System.Drawing.Point(96, 41)
        Me.txt_fc.MaxLength = 8
        Me.txt_fc.Name = "txt_fc"
        Me.txt_fc.Size = New System.Drawing.Size(73, 20)
        Me.txt_fc.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(93, 25)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(20, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "FC"
        '
        'txt_pa
        '
        Me.txt_pa.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_pa.Location = New System.Drawing.Point(6, 41)
        Me.txt_pa.MaxLength = 8
        Me.txt_pa.Name = "txt_pa"
        Me.txt_pa.Size = New System.Drawing.Size(73, 20)
        Me.txt_pa.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(3, 25)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(61, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Presión Art."
        '
        'Cmd_Cerrar
        '
        Me.Cmd_Cerrar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Delete
        Me.Cmd_Cerrar.Location = New System.Drawing.Point(296, 227)
        Me.Cmd_Cerrar.Name = "Cmd_Cerrar"
        Me.Cmd_Cerrar.Size = New System.Drawing.Size(75, 57)
        Me.Cmd_Cerrar.TabIndex = 10
        Me.Cmd_Cerrar.Text = "Salir"
        Me.Cmd_Cerrar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Cerrar.UseVisualStyleBackColor = True
        '
        'Cmd_Agregar
        '
        Me.Cmd_Agregar.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.aceptar1
        Me.Cmd_Agregar.Location = New System.Drawing.Point(201, 227)
        Me.Cmd_Agregar.Name = "Cmd_Agregar"
        Me.Cmd_Agregar.Size = New System.Drawing.Size(75, 57)
        Me.Cmd_Agregar.TabIndex = 11
        Me.Cmd_Agregar.Text = "Agregar"
        Me.Cmd_Agregar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Agregar.UseVisualStyleBackColor = True
        '
        'txt_fecha
        '
        Me.txt_fecha.BackColor = System.Drawing.Color.LightSteelBlue
        Me.txt_fecha.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_fecha.Enabled = False
        Me.txt_fecha.Location = New System.Drawing.Point(21, 25)
        Me.txt_fecha.Name = "txt_fecha"
        Me.txt_fecha.Size = New System.Drawing.Size(73, 20)
        Me.txt_fecha.TabIndex = 13
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(18, 9)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(37, 13)
        Me.Label9.TabIndex = 12
        Me.Label9.Text = "Fecha"
        '
        'FRM_AgregarSignosVitales
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(388, 292)
        Me.Controls.Add(Me.txt_fecha)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Cmd_Cerrar)
        Me.Controls.Add(Me.Cmd_Agregar)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txt_hora)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FRM_AgregarSignosVitales"
        Me.Opacity = 0.96R
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Agregar Signos Vitales"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txt_hora As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txt_pa As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txt_fc As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txt_fr As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txt_temp As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txt_fio2 As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txt_hgt As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txt_glasgow As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Cmd_Cerrar As System.Windows.Forms.Button
    Friend WithEvents Cmd_Agregar As System.Windows.Forms.Button
    Friend WithEvents txt_fecha As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txt_eva As System.Windows.Forms.TextBox
    Friend WithEvents txt_sat02 As System.Windows.Forms.TextBox
    Friend WithEvents txt_pam As TextBox
    Friend WithEvents Label12 As Label
End Class
