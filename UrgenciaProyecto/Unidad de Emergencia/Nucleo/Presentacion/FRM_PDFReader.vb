Imports System.Drawing.Printing
Imports System.IO
Imports Patagames.Pdf.Net
Public Class FRM_PDFReader
    Private pageForPrint As Integer
    Public viewFile As MemoryStream
    Public tituloFile As String

    Public Sub New(ByVal contenido As MemoryStream, ByVal titulo As String, ByVal test1 As String, ByVal test2 As String)
        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        PdfCommon.Initialize()
        Dim test As New PdfForms
        PdfViewer1.Document = PdfDocument.Load(contenido, test)

        'MsgBox(PdfViewer1.Document.FormFill.InterForm.GetPageControls(0).Count)
        Text = titulo

        Dim forms As PdfInteractiveForms = PdfViewer1.Document.FormFill.InterForm

        Dim i As Integer = 0
        For Each field As PdfField In test.InterForm.Fields
            If field.FieldType = Patagames.Pdf.Enums.FormFieldTypes.FPDF_FORMFIELD_TEXTFIELD Then
                Try
                    Select Case field.FullName
                        Case "apellido1"
                            field.Value = test1
                        Case "apellido2"
                            field.Value = test2
                        Case Else
                            field.Value = ""
                    End Select
                    'field.Value = ""
                Catch ex As Exception
                End Try
            End If
        Next
        '   If (_usuarioGlobal.Permiso = "01") Then
        btnImprimir.Visible = True
        btnImprimir.Enabled = True
        '  End If
    End Sub



    Public Sub New(ByVal contenido As MemoryStream, ByVal titulo As String, Optional botonVisible As Boolean = True)
        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()
        btnImprimir.Visible = botonVisible
        btnImprimir.Enabled = botonVisible
        btnBajarPdf.Visible = botonVisible
        btnBajarPdf.Enabled = botonVisible

        ' If (_usuarioGlobal.Permiso = "01") Then
        btnImprimir.Visible = True
        btnImprimir.Enabled = True
        'End If

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        Dim ruta As String
        If (IntPtr.Size = 8) Then
            ruta = System.IO.Path.GetDirectoryName(Application.ExecutablePath) + "\x64\pdfium.dll"
        Else
            ruta = System.IO.Path.GetDirectoryName(Application.ExecutablePath) + "\x86\pdfium.dll"
        End If
        ruta = ruta.Replace("\", "/")

        ' Tenemos licencia... estamos grandes :)
        PdfCommon.Initialize(specificPath:=ruta, licenseKey:="52433553494d50032923be84e16cd6ae0bce153446af7918d52303038286fd2bb80c571dc586012eee351dadbaa0edc0a46a8eab1d71f2c2fa4efe47492b9885ea5de87795d85761c49fa159e20fbc1674e2082a4d9c947d2465295277365c07b8ca573efbd035d49b2259216b660fd11f51100fffdd5d263a963a1a9e49dd9a21261b340a0dee0cfdfb02303b462055")
        Dim acroForm As New PdfForms
        PdfViewer1.Document = PdfDocument.Load(contenido, acroForm)

        Text = titulo

        'If (_usuarioGlobal.Permiso = "01") Then
        '    btnImprimir.Visible = True
        '    btnImprimir.Enabled = True
        'End If
        btnImprimir.Visible = True
        btnImprimir.Enabled = True

    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim pdf As PdfDocument
        pdf = PdfViewer1.Document
        'set paper size and orientation
        e.PageSettings.PaperSize.RawKind = CInt(PaperKind.Letter)
        e.PageSettings.Landscape = False

        'Calculate actual size in pixels that depends on current printer's DPI 
        Dim actualWidth As Integer = CInt(e.Graphics.DpiX * 210 / 25.4F)
        '210x297 - size of  paper (A4) in millimeters
        Dim actualHeight As Integer = CInt(e.Graphics.DpiY * 270 / 25.4F)
        '25.4f - millimeters per inch
        'Render to PdfBitmap using page's Render method with FPDF_PRINTING flag
        pdf.Pages(pageForPrint).Render(e.Graphics, 0, 0, actualWidth, actualHeight, Patagames.Pdf.Enums.PageRotate.Normal, Patagames.Pdf.Enums.RenderFlags.FPDF_PRINTING)

        'Print next page
        If pageForPrint < pdf.Pages.Count - 1 Then
            pageForPrint += 1
            e.HasMorePages = True
        End If
    End Sub

    Private Sub btnImprimir_Click(sender As Object, e As EventArgs) Handles btnImprimir.Click
        Dim printDialog1 As PrintDialog = New PrintDialog()
        printDialog1.Document = PrintDocument1
        ' Si descomentan esto, saldrá la selección de impresora. :)
        'Dim result As DialogResult = printDialog1.ShowDialog()
        'If (result = DialogResult.OK) Then
        pageForPrint = 0
        PrintDocument1.Print()
        'End If
    End Sub

    Private Sub FRM_PDFReader_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnBajarPdf.Click
        Dim ms As New MemoryStream
        Try
            System.IO.Directory.CreateDirectory(FileIO.SpecialDirectories.MyDocuments + "\tmp")
        Catch ex As Exception

        End Try
        Dim nombreArchivo As String = Path.GetRandomFileName()
        Dim ruta As String = FileIO.SpecialDirectories.MyDocuments + "\tmp\" + nombreArchivo + ".pdf"
        PdfViewer1.Document.Save(ruta, Patagames.Pdf.Enums.SaveFlags.Incremental)
        MessageBox.Show("¡RECUERDE ELIMINAR DESPUÉS DE USAR!." + vbNewLine + "Generado archivo en: " + ruta)
    End Sub
End Class