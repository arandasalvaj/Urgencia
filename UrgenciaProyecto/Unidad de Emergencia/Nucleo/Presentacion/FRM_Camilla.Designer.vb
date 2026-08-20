<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_Camilla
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_Camilla))
        Me.cmbLugarCamillas = New System.Windows.Forms.ComboBox()
        Me.ElementHost1 = New System.Windows.Forms.Integration.ElementHost()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.BTN_AltaR = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.BTN_Cancelar = New System.Windows.Forms.Button()
        Me.CMB_CamillaAlta = New System.Windows.Forms.ComboBox()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.BTN_TrasladarR = New System.Windows.Forms.Button()
        Me.LBL_BoxLugar = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.CMB_CamillaTraslado = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.CMB_LugarTraslado = New System.Windows.Forms.ComboBox()
        Me.BTN_CancelarTraslado = New System.Windows.Forms.Button()
        Me.BTN_Cancelar2 = New System.Windows.Forms.Button()
        Me.BTN_AsignarR = New System.Windows.Forms.Button()
        Me.lblNombreCompleto = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.grupo_numfolio = New System.Windows.Forms.GroupBox()
        Me.Btn_BuscarDau = New System.Windows.Forms.Button()
        Me.RPA_FOR_NumerFormu = New System.Windows.Forms.TextBox()
        Me.CMB_CamillaDisponible = New System.Windows.Forms.ComboBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.BTN_Trasladar = New System.Windows.Forms.Button()
        Me.BTN_Alta = New System.Windows.Forms.Button()
        Me.BTN_Asignar = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.Panel4.SuspendLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.grupo_numfolio.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.SuspendLayout()
        '
        'cmbLugarCamillas
        '
        Me.cmbLugarCamillas.FormattingEnabled = True
        Me.cmbLugarCamillas.Location = New System.Drawing.Point(51, 36)
        Me.cmbLugarCamillas.Name = "cmbLugarCamillas"
        Me.cmbLugarCamillas.Size = New System.Drawing.Size(195, 21)
        Me.cmbLugarCamillas.TabIndex = 1
        '
        'ElementHost1
        '
        Me.ElementHost1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ElementHost1.Location = New System.Drawing.Point(0, 0)
        Me.ElementHost1.Name = "ElementHost1"
        Me.ElementHost1.Size = New System.Drawing.Size(825, 501)
        Me.ElementHost1.TabIndex = 0
        Me.ElementHost1.Text = "ElementHost1"
        Me.ElementHost1.Child = Nothing
        '
        'Button1
        '
        Me.Button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Image = CType(resources.GetObject("Button1.Image"), System.Drawing.Image)
        Me.Button1.Location = New System.Drawing.Point(220, 0)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(32, 32)
        Me.Button1.TabIndex = 1
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(66, 8)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(93, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Herramientas"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.SplitContainer1)
        Me.Panel4.Controls.Add(Me.GroupBox1)
        Me.Panel4.Controls.Add(Me.Label2)
        Me.Panel4.Controls.Add(Me.cmbLugarCamillas)
        Me.Panel4.Location = New System.Drawing.Point(0, 0)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(255, 188)
        Me.Panel4.TabIndex = 5
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 27)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.BTN_AltaR)
        Me.SplitContainer1.Panel1.Controls.Add(Me.Label3)
        Me.SplitContainer1.Panel1.Controls.Add(Me.BTN_Cancelar)
        Me.SplitContainer1.Panel1.Controls.Add(Me.CMB_CamillaAlta)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Panel2Collapsed = True
        Me.SplitContainer1.Size = New System.Drawing.Size(255, 161)
        Me.SplitContainer1.SplitterDistance = 133
        Me.SplitContainer1.TabIndex = 6
        Me.SplitContainer1.Visible = False
        '
        'BTN_AltaR
        '
        Me.BTN_AltaR.Location = New System.Drawing.Point(21, 127)
        Me.BTN_AltaR.Name = "BTN_AltaR"
        Me.BTN_AltaR.Size = New System.Drawing.Size(75, 23)
        Me.BTN_AltaR.TabIndex = 6
        Me.BTN_AltaR.Text = "Alta"
        Me.BTN_AltaR.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(4, 22)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(40, 13)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Camilla"
        '
        'BTN_Cancelar
        '
        Me.BTN_Cancelar.Location = New System.Drawing.Point(165, 127)
        Me.BTN_Cancelar.Name = "BTN_Cancelar"
        Me.BTN_Cancelar.Size = New System.Drawing.Size(75, 23)
        Me.BTN_Cancelar.TabIndex = 1
        Me.BTN_Cancelar.Text = "Cancelar"
        Me.BTN_Cancelar.UseVisualStyleBackColor = True
        '
        'CMB_CamillaAlta
        '
        Me.CMB_CamillaAlta.FormattingEnabled = True
        Me.CMB_CamillaAlta.Location = New System.Drawing.Point(51, 19)
        Me.CMB_CamillaAlta.Name = "CMB_CamillaAlta"
        Me.CMB_CamillaAlta.Size = New System.Drawing.Size(195, 21)
        Me.CMB_CamillaAlta.TabIndex = 0
        '
        'SplitContainer2
        '
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(Me.BTN_TrasladarR)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LBL_BoxLugar)
        Me.SplitContainer2.Panel1.Controls.Add(Me.Label8)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CMB_CamillaTraslado)
        Me.SplitContainer2.Panel1.Controls.Add(Me.Label7)
        Me.SplitContainer2.Panel1.Controls.Add(Me.Label6)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CMB_LugarTraslado)
        Me.SplitContainer2.Panel1.Controls.Add(Me.BTN_CancelarTraslado)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.BTN_Cancelar2)
        Me.SplitContainer2.Panel2.Controls.Add(Me.BTN_AsignarR)
        Me.SplitContainer2.Panel2.Controls.Add(Me.lblNombreCompleto)
        Me.SplitContainer2.Panel2.Controls.Add(Me.Label4)
        Me.SplitContainer2.Panel2.Controls.Add(Me.Label5)
        Me.SplitContainer2.Panel2.Controls.Add(Me.grupo_numfolio)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CMB_CamillaDisponible)
        Me.SplitContainer2.Panel2Collapsed = True
        Me.SplitContainer2.Size = New System.Drawing.Size(96, 100)
        Me.SplitContainer2.SplitterDistance = 84
        Me.SplitContainer2.TabIndex = 7
        '
        'BTN_TrasladarR
        '
        Me.BTN_TrasladarR.Location = New System.Drawing.Point(26, 127)
        Me.BTN_TrasladarR.Name = "BTN_TrasladarR"
        Me.BTN_TrasladarR.Size = New System.Drawing.Size(75, 23)
        Me.BTN_TrasladarR.TabIndex = 6
        Me.BTN_TrasladarR.Text = "Trasladar"
        Me.BTN_TrasladarR.UseVisualStyleBackColor = True
        '
        'LBL_BoxLugar
        '
        Me.LBL_BoxLugar.AutoSize = True
        Me.LBL_BoxLugar.ForeColor = System.Drawing.Color.Maroon
        Me.LBL_BoxLugar.Location = New System.Drawing.Point(86, 33)
        Me.LBL_BoxLugar.Name = "LBL_BoxLugar"
        Me.LBL_BoxLugar.Size = New System.Drawing.Size(46, 13)
        Me.LBL_BoxLugar.TabIndex = 6
        Me.LBL_BoxLugar.Text = "lbl_lugar"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(12, 57)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(40, 13)
        Me.Label8.TabIndex = 6
        Me.Label8.Text = "Camilla"
        '
        'CMB_CamillaTraslado
        '
        Me.CMB_CamillaTraslado.FormattingEnabled = True
        Me.CMB_CamillaTraslado.Location = New System.Drawing.Point(89, 54)
        Me.CMB_CamillaTraslado.Name = "CMB_CamillaTraslado"
        Me.CMB_CamillaTraslado.Size = New System.Drawing.Size(157, 21)
        Me.CMB_CamillaTraslado.TabIndex = 6
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(99, 9)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(48, 13)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "Traslado"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(12, 92)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(60, 13)
        Me.Label6.TabIndex = 6
        Me.Label6.Text = "Trasladar a"
        '
        'CMB_LugarTraslado
        '
        Me.CMB_LugarTraslado.FormattingEnabled = True
        Me.CMB_LugarTraslado.Location = New System.Drawing.Point(89, 89)
        Me.CMB_LugarTraslado.Name = "CMB_LugarTraslado"
        Me.CMB_LugarTraslado.Size = New System.Drawing.Size(157, 21)
        Me.CMB_LugarTraslado.TabIndex = 6
        '
        'BTN_CancelarTraslado
        '
        Me.BTN_CancelarTraslado.Location = New System.Drawing.Point(156, 127)
        Me.BTN_CancelarTraslado.Name = "BTN_CancelarTraslado"
        Me.BTN_CancelarTraslado.Size = New System.Drawing.Size(75, 23)
        Me.BTN_CancelarTraslado.TabIndex = 6
        Me.BTN_CancelarTraslado.Text = "Cancelar"
        Me.BTN_CancelarTraslado.UseVisualStyleBackColor = True
        '
        'BTN_Cancelar2
        '
        Me.BTN_Cancelar2.Location = New System.Drawing.Point(163, 130)
        Me.BTN_Cancelar2.Name = "BTN_Cancelar2"
        Me.BTN_Cancelar2.Size = New System.Drawing.Size(75, 23)
        Me.BTN_Cancelar2.TabIndex = 2
        Me.BTN_Cancelar2.Text = "Cancelar"
        Me.BTN_Cancelar2.UseVisualStyleBackColor = True
        '
        'BTN_AsignarR
        '
        Me.BTN_AsignarR.Enabled = False
        Me.BTN_AsignarR.Location = New System.Drawing.Point(21, 130)
        Me.BTN_AsignarR.Name = "BTN_AsignarR"
        Me.BTN_AsignarR.Size = New System.Drawing.Size(75, 23)
        Me.BTN_AsignarR.TabIndex = 6
        Me.BTN_AsignarR.Text = "Asignar"
        Me.BTN_AsignarR.UseVisualStyleBackColor = True
        '
        'lblNombreCompleto
        '
        Me.lblNombreCompleto.AutoSize = True
        Me.lblNombreCompleto.Location = New System.Drawing.Point(3, 114)
        Me.lblNombreCompleto.Name = "lblNombreCompleto"
        Me.lblNombreCompleto.Size = New System.Drawing.Size(39, 13)
        Me.lblNombreCompleto.TabIndex = 6
        Me.lblNombreCompleto.Text = "Label6"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(84, 2)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(78, 13)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Asignar Camilla"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(3, 22)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(40, 13)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "Camilla"
        '
        'grupo_numfolio
        '
        Me.grupo_numfolio.Controls.Add(Me.Btn_BuscarDau)
        Me.grupo_numfolio.Controls.Add(Me.RPA_FOR_NumerFormu)
        Me.grupo_numfolio.Location = New System.Drawing.Point(5, 56)
        Me.grupo_numfolio.Name = "grupo_numfolio"
        Me.grupo_numfolio.Size = New System.Drawing.Size(233, 46)
        Me.grupo_numfolio.TabIndex = 53
        Me.grupo_numfolio.TabStop = False
        Me.grupo_numfolio.Text = "Número de Folio"
        '
        'Btn_BuscarDau
        '
        Me.Btn_BuscarDau.BackgroundImage = Global.Unidad_de_Emergencia.My.Resources.Resources.search1
        Me.Btn_BuscarDau.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Btn_BuscarDau.Location = New System.Drawing.Point(182, 14)
        Me.Btn_BuscarDau.Name = "Btn_BuscarDau"
        Me.Btn_BuscarDau.Size = New System.Drawing.Size(34, 29)
        Me.Btn_BuscarDau.TabIndex = 51
        Me.Btn_BuscarDau.UseVisualStyleBackColor = True
        '
        'RPA_FOR_NumerFormu
        '
        Me.RPA_FOR_NumerFormu.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.RPA_FOR_NumerFormu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RPA_FOR_NumerFormu.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RPA_FOR_NumerFormu.ForeColor = System.Drawing.Color.Red
        Me.RPA_FOR_NumerFormu.Location = New System.Drawing.Point(6, 15)
        Me.RPA_FOR_NumerFormu.Name = "RPA_FOR_NumerFormu"
        Me.RPA_FOR_NumerFormu.Size = New System.Drawing.Size(170, 26)
        Me.RPA_FOR_NumerFormu.TabIndex = 50
        '
        'CMB_CamillaDisponible
        '
        Me.CMB_CamillaDisponible.FormattingEnabled = True
        Me.CMB_CamillaDisponible.Location = New System.Drawing.Point(49, 22)
        Me.CMB_CamillaDisponible.Name = "CMB_CamillaDisponible"
        Me.CMB_CamillaDisponible.Size = New System.Drawing.Size(189, 21)
        Me.CMB_CamillaDisponible.TabIndex = 6
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.BTN_Trasladar)
        Me.GroupBox1.Controls.Add(Me.BTN_Alta)
        Me.GroupBox1.Controls.Add(Me.BTN_Asignar)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 74)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(240, 74)
        Me.GroupBox1.TabIndex = 6
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Gestión de Camillas"
        '
        'BTN_Trasladar
        '
        Me.BTN_Trasladar.BackColor = System.Drawing.Color.LightGray
        Me.BTN_Trasladar.Location = New System.Drawing.Point(163, 25)
        Me.BTN_Trasladar.Name = "BTN_Trasladar"
        Me.BTN_Trasladar.Size = New System.Drawing.Size(75, 23)
        Me.BTN_Trasladar.TabIndex = 6
        Me.BTN_Trasladar.Text = "Traslado"
        Me.BTN_Trasladar.UseVisualStyleBackColor = False
        '
        'BTN_Alta
        '
        Me.BTN_Alta.BackColor = System.Drawing.Color.LightSteelBlue
        Me.BTN_Alta.Location = New System.Drawing.Point(83, 25)
        Me.BTN_Alta.Name = "BTN_Alta"
        Me.BTN_Alta.Size = New System.Drawing.Size(75, 23)
        Me.BTN_Alta.TabIndex = 6
        Me.BTN_Alta.Text = "Alta"
        Me.BTN_Alta.UseVisualStyleBackColor = False
        '
        'BTN_Asignar
        '
        Me.BTN_Asignar.BackColor = System.Drawing.Color.LightCoral
        Me.BTN_Asignar.Location = New System.Drawing.Point(2, 25)
        Me.BTN_Asignar.Name = "BTN_Asignar"
        Me.BTN_Asignar.Size = New System.Drawing.Size(75, 23)
        Me.BTN_Asignar.TabIndex = 6
        Me.BTN_Asignar.Text = "Asignar"
        Me.BTN_Asignar.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(3, 39)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(34, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Lugar"
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.SystemColors.ControlDark
        Me.Panel5.Controls.Add(Me.Button1)
        Me.Panel5.Controls.Add(Me.Label1)
        Me.Panel5.Location = New System.Drawing.Point(0, 0)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(255, 30)
        Me.Panel5.TabIndex = 0
        '
        'FRM_Camilla
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(825, 501)
        Me.Controls.Add(Me.Panel5)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.ElementHost1)
        Me.Name = "FRM_Camilla"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FRM_Camilla"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.ResumeLayout(False)
        Me.grupo_numfolio.ResumeLayout(False)
        Me.grupo_numfolio.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ElementHost1 As System.Windows.Forms.Integration.ElementHost
    Friend UserControl11 As Unidad_de_Emergencia.UserControl1
    Friend WithEvents cmbLugarCamillas As System.Windows.Forms.ComboBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents BTN_Alta As System.Windows.Forms.Button
    Friend WithEvents BTN_Asignar As System.Windows.Forms.Button
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents BTN_Cancelar As System.Windows.Forms.Button
    Friend WithEvents CMB_CamillaAlta As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents BTN_Cancelar2 As System.Windows.Forms.Button
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents CMB_CamillaDisponible As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents grupo_numfolio As System.Windows.Forms.GroupBox
    Friend WithEvents Btn_BuscarDau As System.Windows.Forms.Button
    Friend WithEvents RPA_FOR_NumerFormu As System.Windows.Forms.TextBox
    Friend WithEvents BTN_AsignarR As System.Windows.Forms.Button
    Friend WithEvents lblNombreCompleto As System.Windows.Forms.Label
    Friend WithEvents BTN_AltaR As System.Windows.Forms.Button
    Friend WithEvents BTN_Trasladar As System.Windows.Forms.Button
    Friend WithEvents BTN_CancelarTraslado As System.Windows.Forms.Button
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents LBL_BoxLugar As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents CMB_CamillaTraslado As System.Windows.Forms.ComboBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents CMB_LugarTraslado As System.Windows.Forms.ComboBox
    Friend WithEvents BTN_TrasladarR As System.Windows.Forms.Button
End Class
