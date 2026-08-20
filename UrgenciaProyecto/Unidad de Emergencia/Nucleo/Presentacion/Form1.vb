Imports System.IO

Public Class Form1
    Private contadorIntentosWebkermit As Integer = 0
    Private contadorIntentosOpenlab As Integer = 0
    Private contadorIntentosRisweb As Integer = 0
    Private contadorIntentosUC As Integer = 0

    Private Property formulario As String
    Private Property PrimeraVez As Boolean
    Private Property RutUsuarioLab As String
    Private Property RutUsuarioIma As String
    Private Property _nombreCompleto As String
    Private Property Risweb As Boolean
    Private Property UCCristus As Boolean
    Public Property borrado As Boolean = False
    Public Property userGipi As String
    Public Property userpassGipi As String

    Private Property urlGIPI As String

    Private Property urlRISWEB As String

    Private Property usuario As String

    Private Property pass As String


    Sub New(_RutPaciente As String, NombreCompleto As String, numform As String, _FichaPaciente As String, numeroPaciente As Long, controlador As CLS_Controlador)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()
        obtenerURLWebBrowsers(controlador)

        PrimeraVez = True
        Risweb = False

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        Dim rutCero As String
        RutUsuarioLab = _RutPaciente
        If (_RutPaciente.Replace("0", "").Replace("-", "").Equals("")) Then
            RutUsuarioLab = _FichaPaciente.ToString
        End If
        rutCero = RutUsuarioLab.Substring(0, 1)
        If rutCero.Equals("0") Then
            RutUsuarioLab = RutUsuarioLab.TrimStart("0")
        End If
        RutUsuarioIma = _RutPaciente
        _nombreCompleto = NombreCompleto
        formulario = numform
        userGipi = "LABSiclope."
        userpassGipi = "8[cuHGTi"

        Text = _nombreCompleto & ", RUT: " & _RutPaciente & ", N° DAU: " & formulario & " [Visor Exámenes]"

        Dim listaResultadosBD = controlador.GetResultadosBectonDickinson(numeroPaciente)
        dgvResultadosMicroBD.Rows.Clear()
        For Each resultado As ResultadoBectonDickinson In listaResultadosBD
            Dim i As Integer = dgvResultadosMicroBD.Rows.Add()
            dgvResultadosMicroBD.Rows(i).Cells(dgvResultadosMicroBD_File.Index).Value = resultado.Filename
            dgvResultadosMicroBD.Rows(i).Cells(dgvResultadosMicroBDTipo.Index).Value = resultado.TipoDocumento
            dgvResultadosMicroBD.Rows(i).Cells(dgvResultadosMicroBDUbicacion.Index).Value = resultado.ubicacion
            dgvResultadosMicroBD.Rows(i).Cells(dgvResultadosMicroBDMedico.Index).Value = resultado.medico
            dgvResultadosMicroBD.Rows(i).Cells(dgvResultadosMicroBDExamen.Index).Value = resultado.Examen
            dgvResultadosMicroBD.Rows(i).Cells(dgvResultadosMicroBDMuestra.Index).Value = resultado.Muestra
            dgvResultadosMicroBD.Rows(i).Cells(dgvResultadosMicroBDFechaSolicitud.Index).Value = resultado.fecha_solicitud.ToString("dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture)
            dgvResultadosMicroBD.Rows(i).Cells(dgvResultadosMicroBDFechaResultado.Index).Value = resultado.FechaResultado.ToString("dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture)
            dgvResultadosMicroBD.Rows(i).Cells(dgvResultadosMicroBDFechaCarga.Index).Value = resultado.FechaCarga.ToString("dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture)
        Next
    End Sub
    Private Sub Cmd_Salir_Click(sender As Object, e As EventArgs) Handles Cmd_Salir.Click
        Me.Dispose()
    End Sub

    Private Sub btnVolverOpenlab_Click(sender As Object, e As EventArgs) Handles btnVolverOpenlab.Click
        wbGipi.GoBack()
    End Sub

    Private Sub btnListadoOpenlab_Click(sender As Object, e As EventArgs) Handles btnListadoOpenlab.Click
        wbGipi.Url = New Uri("http://10.67.63.101/GIPI/Request/ReqExplorer2.aspx")
        PrimeraVez = True
    End Sub

    Private Sub wbGipi_DocumentCompleted(sender As Object, e As WebBrowserDocumentCompletedEventArgs) Handles wbGipi.DocumentCompleted
        btnVolverOpenlab.Visible = False
        btnListadoOpenlab.Visible = False
        Select Case e.Url.ToString
            Case urlGIPI
                If (contadorIntentosOpenlab < 3) Then
                    contadorIntentosOpenlab = contadorIntentosOpenlab + 1
                    ' Dim jsstrings As Object() = {"document.getElementById(""txtName"").value = ""LABSiclope"""}
                    Dim jsstrings As Object() = {"document.getElementById(""txtName"").value = """ + userGipi + """"}
                    wbGipi.Document.InvokeScript("eval", jsstrings)
                    'jsstrings = {"document.getElementById(""txtPassword"").value = ""MARAYA"""}
                    jsstrings = {"document.getElementById(""txtPassword"").value = """ + userpassGipi + """"}
                    wbGipi.Document.InvokeScript("eval", jsstrings)
                    jsstrings = {"document.getElementById(""btnOpenSession"").click()"}
                    wbGipi.Document.InvokeScript("eval", jsstrings)
                    PrimeraVez = True
                Else
                    MessageBox.Show("No ha sido posible conectar con Openlab")
                End If
            Case "http://10.67.63.101/GIPI/default.aspx"
                contadorIntentosOpenlab = 0
                wbGipi.Url = New Uri("http://10.67.63.101/GIPI/Request/ReqExplorer2.aspx")
                PrimeraVez = True
            Case "http://10.67.63.101/GIPI/Request/ReqExplorer2.aspx"
                If (PrimeraVez) Then
                    If (RutUsuarioLab IsNot Nothing) Then
                        Dim jsstrings As Object() = {"document.getElementById(""Tabs_ctl15_ctl03_Patient_ClinHisNum__TXT"").value = """ + RutUsuarioLab + """"}
                        wbGipi.Document.InvokeScript("eval", jsstrings)
                        jsstrings = {"document.getElementsByName(""Tabs$ctl15$ctl04$ctl00"")[0].click();"}
                        wbGipi.Document.InvokeScript("eval", jsstrings)
                        PrimeraVez = False
                    End If
                End If
            Case Else
                PrimeraVez = True
                btnVolverOpenlab.Visible = True
                btnListadoOpenlab.Visible = True
        End Select
    End Sub

    Private Sub wbImagenologia_DocumentCompleted(sender As Object, e As WebBrowserDocumentCompletedEventArgs) Handles wbImagenologia.DocumentCompleted


        Select Case e.Url.ToString
            Case "http://200.29.6.146/Riswebtr/"
                If (contadorIntentosRisweb < 3) Then
                    contadorIntentosRisweb = contadorIntentosRisweb + 1
                    Dim jsstrings As Object() = {"document.getElementById(""LoginSite_UserName"").value = ""polihra"""}
                    wbImagenologia.Document.InvokeScript("eval", jsstrings)
                    jsstrings = {"document.getElementById(""LoginSite_Password"").value = ""hra2017"""}
                    wbImagenologia.Document.InvokeScript("eval", jsstrings)
                    jsstrings = {"document.getElementById(""LoginSite_LoginButton"").click()"}
                    wbImagenologia.Document.InvokeScript("eval", jsstrings)
                    Risweb = False
                Else
                    MessageBox.Show("No ha sido posible conectar con Risweb")
                End If
            Case "http://200.29.6.146/RISWEBTR/Web/Examen/ListaExamen.aspx"
                If (Not Risweb) Then
                    contadorIntentosRisweb = 0
                    Dim jsstrings As Object() = {"document.getElementById(""idpaciente"").value = """ + RutUsuarioLab + """"}
                    wbImagenologia.Document.InvokeScript("eval", jsstrings)
                    jsstrings = {"document.getElementById(""fechadesde"").value = """""}
                    wbImagenologia.Document.InvokeScript("eval", jsstrings)
                    jsstrings = {"document.getElementById(""btnBuscar"").click()"}
                    wbImagenologia.Document.InvokeScript("eval", jsstrings)
                    Risweb = True
                End If
            Case Else
                Risweb = False
        End Select
    End Sub

    Private Sub dgvResultadosMicroBD_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvResultadosMicroBD.CellClick
        If (e.RowIndex < 0) Then
            Return
        End If
        Dim nombreArchivo As String = dgvResultadosMicroBD.Rows(e.RowIndex).Cells(dgvResultadosMicroBD_File.Index).Value

        If (ConexionesFtp.ContainsKey("Integracion Becton Dickinson")) Then
            Dim conexion As New CLS_Ftp("ftp://" + ConexionesFtp("Integracion Becton Dickinson").Direccion, "/" + nombreArchivo, ConexionesFtp("Integracion Becton Dickinson").Usuario, ConexionesFtp("Integracion Becton Dickinson").Contrasenia)
            Dim modal As New FRM_PDFReader(New MemoryStream(conexion.getFile()), "Resultado Laboratorio", False)
            modal.ShowDialog()
        End If
    End Sub

    Private Sub obtenerURLWebBrowsers(controlador As CLS_Controlador)
        urlGIPI = controlador.GetItemFromDictionary(12) '12 = ide de URL GIPI en la BD_HCE..Diccionario
        urlRISWEB = controlador.GetItemFromDictionary(6) '6 = ide de URL RISWEB en la BD_HCE..Diccionario
        usuario = controlador.GetItemFromDictionary(7)
        pass = controlador.GetItemFromDictionary(8)


    End Sub
End Class