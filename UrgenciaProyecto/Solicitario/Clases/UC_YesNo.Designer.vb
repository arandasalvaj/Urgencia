<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_YesNo
    Inherits System.Windows.Forms.UserControl

    'UserControl reemplaza a Dispose para limpiar la lista de componentes.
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
        Me.gbSiNo = New System.Windows.Forms.GroupBox()
        Me.rbSi = New System.Windows.Forms.RadioButton()
        Me.rbNo = New System.Windows.Forms.RadioButton()
        Me.gbSiNo.SuspendLayout()
        Me.SuspendLayout()
        '
        'gbSiNo
        '
        Me.gbSiNo.Controls.Add(Me.rbNo)
        Me.gbSiNo.Controls.Add(Me.rbSi)
        Me.gbSiNo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbSiNo.Location = New System.Drawing.Point(0, 0)
        Me.gbSiNo.Name = "gbSiNo"
        Me.gbSiNo.Size = New System.Drawing.Size(99, 72)
        Me.gbSiNo.TabIndex = 0
        Me.gbSiNo.TabStop = False
        Me.gbSiNo.Text = "GroupBox1"
        '
        'rbSi
        '
        Me.rbSi.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.rbSi.AutoSize = True
        Me.rbSi.Location = New System.Drawing.Point(6, 25)
        Me.rbSi.Name = "rbSi"
        Me.rbSi.Size = New System.Drawing.Size(36, 17)
        Me.rbSi.TabIndex = 0
        Me.rbSi.TabStop = True
        Me.rbSi.Text = "Sí"
        Me.rbSi.UseVisualStyleBackColor = True
        '
        'rbNo
        '
        Me.rbNo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.rbNo.AutoSize = True
        Me.rbNo.Location = New System.Drawing.Point(6, 48)
        Me.rbNo.Name = "rbNo"
        Me.rbNo.Size = New System.Drawing.Size(39, 17)
        Me.rbNo.TabIndex = 1
        Me.rbNo.TabStop = True
        Me.rbNo.Text = "No"
        Me.rbNo.UseVisualStyleBackColor = True
        '
        'UC_YesNo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.gbSiNo)
        Me.Name = "UC_YesNo"
        Me.Size = New System.Drawing.Size(99, 72)
        Me.gbSiNo.ResumeLayout(False)
        Me.gbSiNo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents gbSiNo As System.Windows.Forms.GroupBox
    Friend WithEvents rbNo As System.Windows.Forms.RadioButton
    Friend WithEvents rbSi As System.Windows.Forms.RadioButton

End Class
