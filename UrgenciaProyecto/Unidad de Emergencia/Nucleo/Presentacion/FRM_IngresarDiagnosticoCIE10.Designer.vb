<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_IngresarDiagnosticoCIE10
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
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cbDiagCIE10 = New System.Windows.Forms.ComboBox()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.BtCerrarDiagCIE10 = New System.Windows.Forms.Button()
        Me.btn_grDiagCIE10 = New System.Windows.Forms.Button()
        Me.gbDiagnosCIE10Selecc = New System.Windows.Forms.GroupBox()
        Me.lblDiagnosticoCIE10Ingresado = New System.Windows.Forms.Label()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.TableLayoutPanel3.SuspendLayout()
        Me.gbDiagnosCIE10Selecc.SuspendLayout()
        Me.SuspendLayout()
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.TableLayoutPanel2, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.TableLayoutPanel3, 0, 1)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(-1, -1)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 4
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(906, 287)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 1
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel2.Controls.Add(Me.GroupBox1, 0, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.gbDiagnosCIE10Selecc, 0, 2)
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(3, 3)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 3
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(900, 123)
        Me.TableLayoutPanel2.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cbDiagCIE10)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 15)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(894, 46)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Ingreso de diagnóstico CIE10"
        '
        'cbDiagCIE10
        '
        Me.cbDiagCIE10.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbDiagCIE10.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbDiagCIE10.FormattingEnabled = True
        Me.cbDiagCIE10.Location = New System.Drawing.Point(7, 19)
        Me.cbDiagCIE10.Name = "cbDiagCIE10"
        Me.cbDiagCIE10.Size = New System.Drawing.Size(863, 21)
        Me.cbDiagCIE10.TabIndex = 0
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.ColumnCount = 3
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 84.0!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.0!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.0!))
        Me.TableLayoutPanel3.Controls.Add(Me.BtCerrarDiagCIE10, 1, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.btn_grDiagCIE10, 2, 0)
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(3, 132)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 1
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(900, 65)
        Me.TableLayoutPanel3.TabIndex = 1
        '
        'BtCerrarDiagCIE10
        '
        Me.BtCerrarDiagCIE10.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.BtCerrarDiagCIE10.Location = New System.Drawing.Point(759, 3)
        Me.BtCerrarDiagCIE10.Name = "BtCerrarDiagCIE10"
        Me.BtCerrarDiagCIE10.Size = New System.Drawing.Size(42, 42)
        Me.BtCerrarDiagCIE10.TabIndex = 60
        Me.BtCerrarDiagCIE10.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.BtCerrarDiagCIE10.UseVisualStyleBackColor = True
        '
        'btn_grDiagCIE10
        '
        Me.btn_grDiagCIE10.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.Save
        Me.btn_grDiagCIE10.Location = New System.Drawing.Point(831, 3)
        Me.btn_grDiagCIE10.Name = "btn_grDiagCIE10"
        Me.btn_grDiagCIE10.Size = New System.Drawing.Size(42, 42)
        Me.btn_grDiagCIE10.TabIndex = 59
        Me.btn_grDiagCIE10.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_grDiagCIE10.UseVisualStyleBackColor = True
        '
        'gbDiagnosCIE10Selecc
        '
        Me.gbDiagnosCIE10Selecc.Controls.Add(Me.lblDiagnosticoCIE10Ingresado)
        Me.gbDiagnosCIE10Selecc.Location = New System.Drawing.Point(3, 70)
        Me.gbDiagnosCIE10Selecc.Name = "gbDiagnosCIE10Selecc"
        Me.gbDiagnosCIE10Selecc.Size = New System.Drawing.Size(891, 50)
        Me.gbDiagnosCIE10Selecc.TabIndex = 1
        Me.gbDiagnosCIE10Selecc.TabStop = False
        Me.gbDiagnosCIE10Selecc.Text = "Diagnóstico seleccionado"
        '
        'lblDiagnosticoCIE10Ingresado
        '
        Me.lblDiagnosticoCIE10Ingresado.AutoSize = True
        Me.lblDiagnosticoCIE10Ingresado.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDiagnosticoCIE10Ingresado.Location = New System.Drawing.Point(4, 16)
        Me.lblDiagnosticoCIE10Ingresado.Name = "lblDiagnosticoCIE10Ingresado"
        Me.lblDiagnosticoCIE10Ingresado.Size = New System.Drawing.Size(196, 17)
        Me.lblDiagnosticoCIE10Ingresado.TabIndex = 0
        Me.lblDiagnosticoCIE10Ingresado.Text = "Sin diagnóstico ingresado"
        '
        'FRM_IngresarDiagnosticoCIE10
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(908, 288)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Name = "FRM_IngresarDiagnosticoCIE10"
        Me.Text = "Ingresar diagnóstico CIE10"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.TableLayoutPanel3.ResumeLayout(False)
        Me.gbDiagnosCIE10Selecc.ResumeLayout(False)
        Me.gbDiagnosCIE10Selecc.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cbDiagCIE10 As ComboBox
    Friend WithEvents btn_grDiagCIE10 As Button
    Friend WithEvents BtCerrarDiagCIE10 As Button
    Friend WithEvents gbDiagnosCIE10Selecc As GroupBox
    Friend WithEvents lblDiagnosticoCIE10Ingresado As Label
End Class
