<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_PDFReader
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_PDFReader))
        Me.PdfViewer1 = New Patagames.Pdf.Net.Controls.WinForms.PdfViewer()
        Me.PdfToolStripZoom1 = New Patagames.Pdf.Net.Controls.WinForms.ToolBars.PdfToolStripZoom()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.btnImprimir = New System.Windows.Forms.PictureBox()
        Me.btnBajarPdf = New System.Windows.Forms.PictureBox()
        CType(Me.btnImprimir, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnBajarPdf, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PdfViewer1
        '
        Me.PdfViewer1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PdfViewer1.BackColor = System.Drawing.SystemColors.ControlDark
        Me.PdfViewer1.CurrentIndex = -1
        Me.PdfViewer1.CurrentPageHighlightColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.PdfViewer1.Document = Nothing
        Me.PdfViewer1.FormHighlightColor = System.Drawing.Color.Transparent
        Me.PdfViewer1.FormsBlendMode = Patagames.Pdf.Enums.BlendTypes.FXDIB_BLEND_MULTIPLY
        Me.PdfViewer1.LoadingIconText = "Loading..."
        Me.PdfViewer1.Location = New System.Drawing.Point(0, 91)
        Me.PdfViewer1.MouseMode = Patagames.Pdf.Net.Controls.WinForms.MouseModes.[Default]
        Me.PdfViewer1.Name = "PdfViewer1"
        Me.PdfViewer1.OptimizedLoadThreshold = 1000
        Me.PdfViewer1.Padding = New System.Windows.Forms.Padding(10)
        Me.PdfViewer1.PageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.PdfViewer1.PageAutoDispose = True
        Me.PdfViewer1.PageBackColor = System.Drawing.Color.White
        Me.PdfViewer1.PageBorderColor = System.Drawing.Color.Black
        Me.PdfViewer1.PageMargin = New System.Windows.Forms.Padding(10)
        Me.PdfViewer1.PageSeparatorColor = System.Drawing.Color.Gray
        Me.PdfViewer1.RenderFlags = CType((Patagames.Pdf.Enums.RenderFlags.FPDF_LCD_TEXT Or Patagames.Pdf.Enums.RenderFlags.FPDF_NO_CATCH), Patagames.Pdf.Enums.RenderFlags)
        Me.PdfViewer1.ShowCurrentPageHighlight = True
        Me.PdfViewer1.ShowLoadingIcon = True
        Me.PdfViewer1.ShowPageSeparator = True
        Me.PdfViewer1.Size = New System.Drawing.Size(784, 485)
        Me.PdfViewer1.SizeMode = Patagames.Pdf.Net.Controls.WinForms.SizeModes.Zoom
        Me.PdfViewer1.TabIndex = 0
        Me.PdfViewer1.TextSelectColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.PdfViewer1.TilesCount = 2
        Me.PdfViewer1.UseProgressiveRender = True
        Me.PdfViewer1.ViewMode = Patagames.Pdf.Net.Controls.WinForms.ViewModes.Vertical
        Me.PdfViewer1.Zoom = 1.0!
        '
        'PdfToolStripZoom1
        '
        Me.PdfToolStripZoom1.Location = New System.Drawing.Point(0, 0)
        Me.PdfToolStripZoom1.Name = "PdfToolStripZoom1"
        Me.PdfToolStripZoom1.PdfViewer = Me.PdfViewer1
        Me.PdfToolStripZoom1.Size = New System.Drawing.Size(784, 73)
        Me.PdfToolStripZoom1.TabIndex = 1
        Me.PdfToolStripZoom1.Text = "PdfToolStripZoom1"
        Me.PdfToolStripZoom1.ZoomLevel = New Single() {8.33!, 12.5!, 25.0!, 33.33!, 50.0!, 66.67!, 75.0!, 100.0!, 125.0!, 150.0!, 200.0!, 300.0!, 400.0!, 600.0!, 800.0!}
        '
        'PrintDocument1
        '
        '
        'btnImprimir
        '
        Me.btnImprimir.Enabled = False
        Me.btnImprimir.Image = CType(resources.GetObject("btnImprimir.Image"), System.Drawing.Image)
        Me.btnImprimir.Location = New System.Drawing.Point(205, 0)
        Me.btnImprimir.Name = "btnImprimir"
        Me.btnImprimir.Size = New System.Drawing.Size(106, 85)
        Me.btnImprimir.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnImprimir.TabIndex = 4
        Me.btnImprimir.TabStop = False
        Me.btnImprimir.Visible = False
        '
        'btnBajarPdf
        '
        Me.btnBajarPdf.Enabled = False
        Me.btnBajarPdf.Image = CType(resources.GetObject("btnBajarPdf.Image"), System.Drawing.Image)
        Me.btnBajarPdf.Location = New System.Drawing.Point(317, 0)
        Me.btnBajarPdf.Name = "btnBajarPdf"
        Me.btnBajarPdf.Size = New System.Drawing.Size(106, 85)
        Me.btnBajarPdf.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnBajarPdf.TabIndex = 5
        Me.btnBajarPdf.TabStop = False
        Me.btnBajarPdf.Visible = False
        '
        'FRM_PDFReader
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(784, 561)
        Me.Controls.Add(Me.btnBajarPdf)
        Me.Controls.Add(Me.btnImprimir)
        Me.Controls.Add(Me.PdfToolStripZoom1)
        Me.Controls.Add(Me.PdfViewer1)
        Me.Name = "FRM_PDFReader"
        Me.Text = "FRM_PDFReader"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.btnImprimir, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnBajarPdf, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PdfViewer1 As Patagames.Pdf.Net.Controls.WinForms.PdfViewer
    Friend WithEvents PdfToolStripZoom1 As Patagames.Pdf.Net.Controls.WinForms.ToolBars.PdfToolStripZoom
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents btnImprimir As PictureBox
    Friend WithEvents btnBajarPdf As PictureBox
End Class
