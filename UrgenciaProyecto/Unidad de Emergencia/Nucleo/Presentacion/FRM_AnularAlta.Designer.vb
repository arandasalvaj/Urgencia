<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_AnularAlta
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_AnularAlta))
        Me.grupo_numfolio = New System.Windows.Forms.GroupBox()
        Me.RPA_FOR_NumerFormu = New System.Windows.Forms.TextBox()
        Me.Cmd_Salir = New System.Windows.Forms.Button()
        Me.btn_grIngreso = New System.Windows.Forms.Button()
        Me.Cmb_CausaAnulacion = New System.Windows.Forms.ComboBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblUsuario = New System.Windows.Forms.Label()
        Me.grupo_numfolio.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'grupo_numfolio
        '
        Me.grupo_numfolio.Controls.Add(Me.RPA_FOR_NumerFormu)
        Me.grupo_numfolio.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grupo_numfolio.ForeColor = System.Drawing.Color.DarkRed
        Me.grupo_numfolio.Location = New System.Drawing.Point(12, 12)
        Me.grupo_numfolio.Name = "grupo_numfolio"
        Me.grupo_numfolio.Size = New System.Drawing.Size(162, 52)
        Me.grupo_numfolio.TabIndex = 54
        Me.grupo_numfolio.TabStop = False
        Me.grupo_numfolio.Text = "Ingrese Número de Formulario"
        '
        'RPA_FOR_NumerFormu
        '
        Me.RPA_FOR_NumerFormu.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.RPA_FOR_NumerFormu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RPA_FOR_NumerFormu.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RPA_FOR_NumerFormu.ForeColor = System.Drawing.Color.Red
        Me.RPA_FOR_NumerFormu.Location = New System.Drawing.Point(6, 16)
        Me.RPA_FOR_NumerFormu.MaxLength = 10
        Me.RPA_FOR_NumerFormu.Name = "RPA_FOR_NumerFormu"
        Me.RPA_FOR_NumerFormu.Size = New System.Drawing.Size(150, 29)
        Me.RPA_FOR_NumerFormu.TabIndex = 50
        '
        'Cmd_Salir
        '
        Me.Cmd_Salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.Cmd_Salir.Location = New System.Drawing.Point(361, 70)
        Me.Cmd_Salir.Name = "Cmd_Salir"
        Me.Cmd_Salir.Size = New System.Drawing.Size(90, 42)
        Me.Cmd_Salir.TabIndex = 62
        Me.Cmd_Salir.Text = "Cerrar"
        Me.Cmd_Salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Cmd_Salir.UseVisualStyleBackColor = True
        '
        'btn_grIngreso
        '
        Me.btn_grIngreso.Image = CType(resources.GetObject("btn_grIngreso.Image"), System.Drawing.Image)
        Me.btn_grIngreso.Location = New System.Drawing.Point(237, 70)
        Me.btn_grIngreso.Name = "btn_grIngreso"
        Me.btn_grIngreso.Size = New System.Drawing.Size(118, 42)
        Me.btn_grIngreso.TabIndex = 61
        Me.btn_grIngreso.Text = "Anular Egreso"
        Me.btn_grIngreso.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_grIngreso.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_grIngreso.UseVisualStyleBackColor = True
        '
        'Cmb_CausaAnulacion
        '
        Me.Cmb_CausaAnulacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_CausaAnulacion.FormattingEnabled = True
        Me.Cmb_CausaAnulacion.Location = New System.Drawing.Point(6, 19)
        Me.Cmb_CausaAnulacion.Name = "Cmb_CausaAnulacion"
        Me.Cmb_CausaAnulacion.Size = New System.Drawing.Size(251, 21)
        Me.Cmb_CausaAnulacion.TabIndex = 64
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Cmb_CausaAnulacion)
        Me.GroupBox1.Location = New System.Drawing.Point(180, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(270, 52)
        Me.GroupBox1.TabIndex = 65
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Seleccione Causa"
        '
        'lblUsuario
        '
        Me.lblUsuario.AutoSize = True
        Me.lblUsuario.Location = New System.Drawing.Point(32, 82)
        Me.lblUsuario.Name = "lblUsuario"
        Me.lblUsuario.Size = New System.Drawing.Size(53, 13)
        Me.lblUsuario.TabIndex = 66
        Me.lblUsuario.Text = "lblUsuario"
        Me.lblUsuario.Visible = False
        '
        'FRM_AnularAlta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(469, 125)
        Me.Controls.Add(Me.lblUsuario)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Cmd_Salir)
        Me.Controls.Add(Me.btn_grIngreso)
        Me.Controls.Add(Me.grupo_numfolio)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_AnularAlta"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Anular Egreso Urgencia"
        Me.grupo_numfolio.ResumeLayout(False)
        Me.grupo_numfolio.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents grupo_numfolio As GroupBox
    Friend WithEvents RPA_FOR_NumerFormu As TextBox
    Friend WithEvents Cmd_Salir As Button
    Friend WithEvents btn_grIngreso As Button
    Friend WithEvents Cmb_CausaAnulacion As ComboBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblUsuario As Label
End Class
