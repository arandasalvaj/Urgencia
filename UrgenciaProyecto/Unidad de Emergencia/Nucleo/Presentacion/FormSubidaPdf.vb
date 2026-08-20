Public Class FormSubidaPdf
    Private tipoArchivo As Integer
    Private rutMedico As String
    Private servicio As String
    Private numeroPaciente As Double
    Private numeroFormulario As String
    Private numeroBiopsia As String
    Private fechaAdmision As String
    Private fechaEgreso As String

    Private ftpSubidaImagenes As New CLS_Ftp("ftp://10.6.31.45/Urgencia/", "ftpurgencia", "urgenciasecret123!!")
    Private ftpSubidaCarnet As New CLS_Ftp("ftp://10.6.31.45/Urgencia/Carnet/", "ftpurgencia", "urgenciasecret123!!")
    Private Sub btnSeleccionarImagen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSeleccionarImagen.Click, txtArchivo.Click
        Me.ofdSeleccionarSubida.Title = "Seleccione imagen"
        Me.ofdSeleccionarSubida.InitialDirectory = "C:\"
        Me.ofdSeleccionarSubida.Filter = "PDF | *.pdf"
        Me.ofdSeleccionarSubida.RestoreDirectory = True
        If Me.ofdSeleccionarSubida.ShowDialog() = DialogResult.OK Then
            Try

                Me.txtArchivo.Text = Me.ofdSeleccionarSubida.FileName
                Me.wbPdf.Navigate(Me.txtArchivo.Text)
            Catch ex As Exception
                Me.txtArchivo.Text = ""
                Me.wbPdf.Navigate("")
            End Try
        End If
    End Sub

    Private Sub btnSubir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSubir.Click
        If tipoArchivo = 5 Then
            SubirDocumentosRechazados()
        Else
            SubirCarnetIdentidad()
        End If
    End Sub
    Private Sub SubirDocumentosRechazados()
        Dim fInfo As New IO.FileInfo(Me.txtArchivo.Text)
        Dim numBytes As Long = fInfo.Length

        Dim fStream As New IO.FileStream(Me.txtArchivo.Text, IO.FileMode.Open, IO.FileAccess.Read)
        Dim br As New IO.BinaryReader(fStream)
        Dim pdf As Byte() = br.ReadBytes(CInt(numBytes))

        If pdf IsNot Nothing Then
            Dim nombreArchivo As String = CLS_Interface.Instancia.getNow.ToString("ddMMyyyyhhmmss", Globalization.CultureInfo.InvariantCulture) + rutMedico + ".pdf"
            Me.ftpSubidaImagenes.rutaArchivo = nombreArchivo
            Me.ftpSubidaImagenes.save(pdf)
            CLS_Interface.Instancia.grabarImagenSiclope(numeroPaciente, servicio, rutMedico, nombreArchivo, tipoArchivo, Me.txtNombre.Text, numeroFormulario, fechaAdmision, fechaEgreso)
            MsgBox("Documento guardado", MsgBoxStyle.OkOnly, "Unidad De Emergencia")
            Me.Close()
        End If
    End Sub
    Private Sub SubirCarnetIdentidad()

        Dim fInfo As New IO.FileInfo(Me.txtArchivo.Text)
        Dim numBytes As Long = fInfo.Length

        Dim fStream As New IO.FileStream(Me.txtArchivo.Text, IO.FileMode.Open, IO.FileAccess.Read)
        Dim br As New IO.BinaryReader(fStream)
        Dim pdf As Byte() = br.ReadBytes(CInt(numBytes))

        If pdf IsNot Nothing Then
            Dim nombreArchivo As String = CLS_Interface.Instancia.getNow.ToString("ddMMyyyyhhmmss", Globalization.CultureInfo.InvariantCulture) + numeroFormulario + ".pdf"
            Me.ftpSubidaCarnet.rutaArchivo = nombreArchivo
            Me.ftpSubidaCarnet.save(pdf)
            CLS_Interface.Instancia.grabarIdentidadPaciente(numeroPaciente, servicio, nombreArchivo, Me.txtNombre.Text)
            MsgBox("Documento guardado", MsgBoxStyle.OkOnly, "Unidad De Emergencia")
            Me.Close()
        End If
    End Sub
    Public Sub cargarData(ByVal servicio As String, ByVal medico As String, ByVal numeroPaciente As Double)
        Me.wbPdf.Navigate("")
        Me.txtArchivo.Text = ""
        Me.rutMedico = medico
        Me.servicio = servicio
        Me.numeroPaciente = numeroPaciente
    End Sub

    Private Sub FormSubidaPdf_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        rutMedico = Trim(lblMedico.Text)
        servicio = Trim(lblServicio.Text)
        numeroPaciente = Trim(lblNumPac.Text)
        numeroFormulario = Trim(lblNumFormulario.Text)
        fechaAdmision = Trim(lblFechaAdmision.Text)
        fechaEgreso = Trim(lblFechaEgreso.Text)
        If Trim(lblTipoArchivo.Text) = "daurechazado" Then
            tipoArchivo = 5
        ElseIf Trim(lblTipoArchivo.Text) = "carnetIdentidad" Then
            tipoArchivo = 6
        End If
        txtNombre.Text = "RUT_" + numeroFormulario
        txtNombre.Enabled = False

    End Sub
End Class