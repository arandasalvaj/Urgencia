<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_CambiarCorrelativoDau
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_CambiarCorrelativoDau))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.grupo_numfolio = New System.Windows.Forms.GroupBox()
        Me.RPA_FOR_NumerFormu = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btn_grIngreso = New System.Windows.Forms.Button()
        Me.Cmd_Salir = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.grupo_numfolio.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.grupo_numfolio)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Location = New System.Drawing.Point(11, 19)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(357, 118)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Formulario para ingresar correlativo de DAU"
        '
        'grupo_numfolio
        '
        Me.grupo_numfolio.Controls.Add(Me.RPA_FOR_NumerFormu)
        Me.grupo_numfolio.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grupo_numfolio.ForeColor = System.Drawing.Color.DarkRed
        Me.grupo_numfolio.Location = New System.Drawing.Point(17, 31)
        Me.grupo_numfolio.Name = "grupo_numfolio"
        Me.grupo_numfolio.Size = New System.Drawing.Size(162, 52)
        Me.grupo_numfolio.TabIndex = 53
        Me.grupo_numfolio.TabStop = False
        Me.grupo_numfolio.Text = "Ingresar Correlativo que viene"
        '
        'RPA_FOR_NumerFormu
        '
        Me.RPA_FOR_NumerFormu.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.RPA_FOR_NumerFormu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RPA_FOR_NumerFormu.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RPA_FOR_NumerFormu.ForeColor = System.Drawing.Color.Red
        Me.RPA_FOR_NumerFormu.Location = New System.Drawing.Point(6, 16)
        Me.RPA_FOR_NumerFormu.Name = "RPA_FOR_NumerFormu"
        Me.RPA_FOR_NumerFormu.Size = New System.Drawing.Size(150, 29)
        Me.RPA_FOR_NumerFormu.TabIndex = 50
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.DarkRed
        Me.Label2.Location = New System.Drawing.Point(198, 47)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(134, 26)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Ejemplo de Correlativo" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "aammdd0001"
        '
        'btn_grIngreso
        '
        Me.btn_grIngreso.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Save
        Me.btn_grIngreso.Location = New System.Drawing.Point(182, 144)
        Me.btn_grIngreso.Name = "btn_grIngreso"
        Me.btn_grIngreso.Size = New System.Drawing.Size(90, 42)
        Me.btn_grIngreso.TabIndex = 57
        Me.btn_grIngreso.Text = "Grabar"
        Me.btn_grIngreso.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_grIngreso.UseVisualStyleBackColor = True
        '
        'Cmd_Salir
        '
        Me.Cmd_Salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.Cmd_Salir.Location = New System.Drawing.Point(278, 144)
        Me.Cmd_Salir.Name = "Cmd_Salir"
        Me.Cmd_Salir.Size = New System.Drawing.Size(90, 42)
        Me.Cmd_Salir.TabIndex = 58
        Me.Cmd_Salir.Text = "Cerrar"
        Me.Cmd_Salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Cmd_Salir.UseVisualStyleBackColor = True
        '
        'FRM_CambiarCorrelativoDau
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(377, 195)
        Me.Controls.Add(Me.Cmd_Salir)
        Me.Controls.Add(Me.btn_grIngreso)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_CambiarCorrelativoDau"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cambiar Correlativo Dau"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.grupo_numfolio.ResumeLayout(False)
        Me.grupo_numfolio.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents grupo_numfolio As System.Windows.Forms.GroupBox
    Friend WithEvents RPA_FOR_NumerFormu As System.Windows.Forms.TextBox
    Friend WithEvents btn_grIngreso As System.Windows.Forms.Button
    Friend WithEvents Cmd_Salir As System.Windows.Forms.Button
End Class
