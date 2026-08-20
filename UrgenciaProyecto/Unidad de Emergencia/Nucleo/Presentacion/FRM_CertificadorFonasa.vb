Public Class FRM_CertificadorFonasa
    Private controlador As CLS_Controlador
    Private wsFonasa As CLS_WebService
    Private paciente As CLS_Paciente
    Private rutPaciente As String
    Private dvPaciente As String
    Private esFallecido As String
    Private isapreHra As String
    Private tipoBenef As String
    Private tipoPrev As String

    Sub New(_controlador As CLS_Controlador, _paciente As CLS_Paciente)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
        rutPaciente = _paciente.obtRut.Substring(0, 8)
        dvPaciente = _paciente.obtRut.Substring(9)

    End Sub

    Private Sub FRM_CertificadorFonasa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        wsFonasa = controlador.cargaWebServiceFonasa()

        conexionFonasa()


    End Sub
    Private Sub conexionFonasa()
        Dim soapClient As New Fonasa.CertificadorPrevisionalSoapClient

        Dim request As New Fonasa.getCertificadoPrevisionalRequest
        request.Body = New Fonasa.getCertificadoPrevisionalRequestBody

        request.Body.query = New Fonasa.QueryCertificadorPrevisionalTO
        request.Body.query.queryTO = New Fonasa.queryTO
        request.Body.query.queryTO.tipoEmisor = wsFonasa.obtWS_TipoEmisor
        request.Body.query.queryTO.tipoUsuario = wsFonasa.obtWS_TipoUsuario
        request.Body.query.entidad = wsFonasa.obtWS_Rut
        request.Body.query.claveEntidad = wsFonasa.obtWS_Clave
        request.Body.query.canal = wsFonasa.obtWS_Canal
        request.Body.query.rutBeneficiario = rutPaciente
        request.Body.query.dgvBeneficiario = dvPaciente

        Dim response As Fonasa.getCertificadoPrevisionalResponse = soapClient.getCertificadoPrevisional(request)

        cargarDatosBeneficiario(response)

    End Sub
    Private Sub cargarDatosBeneficiario(response As Fonasa.getCertificadoPrevisionalResponse)
        Dim fecha As String = response.Body.getCertificadoPrevisionalResult.replyTO.fecha
        lblFolio.Text = fecha 'response.Body.getCertificadoPrevisionalResult.folio
        lblFecha.Text = fecha.Substring(6, 2) & "/" & fecha.Substring(4, 2) & "/" & fecha.Substring(0, 4)

        '-------------------------------------------------------
        'Lectura Beneficiario

        lblNombre.Text = response.Body.getCertificadoPrevisionalResult.beneficiarioTO.nombres
        lblPaterno.Text = response.Body.getCertificadoPrevisionalResult.beneficiarioTO.apell1
        lblMaterno.Text = response.Body.getCertificadoPrevisionalResult.beneficiarioTO.apell2
        lblRut.Text = response.Body.getCertificadoPrevisionalResult.beneficiarioTO.rutbenef
        lblNacimiento.Text = response.Body.getCertificadoPrevisionalResult.beneficiarioTO.fechaNacimiento
        lblSexo.Text = response.Body.getCertificadoPrevisionalResult.beneficiarioTO.generoDes
        lblNacionalidad.Text = response.Body.getCertificadoPrevisionalResult.beneficiarioTO.desNacionalidad
        lblRegion.Text = response.Body.getCertificadoPrevisionalResult.beneficiarioTO.desRegion
        lblComuna.Text = response.Body.getCertificadoPrevisionalResult.beneficiarioTO.desComuna
        lblDireccion.Text = response.Body.getCertificadoPrevisionalResult.beneficiarioTO.direccion
        lblTelefono.Text = response.Body.getCertificadoPrevisionalResult.beneficiarioTO.telefono


        '-------------------------------------------------------
        ' Lectura Afiliado
        lblAfName.Text = response.Body.getCertificadoPrevisionalResult.afiliadoTO.nombres
        lblAfRut.Text = response.Body.getCertificadoPrevisionalResult.afiliadoTO.rutafili & "-" & response.Body.getCertificadoPrevisionalResult.afiliadoTO.dgvafili
        lblAfSexo.Text = response.Body.getCertificadoPrevisionalResult.afiliadoTO.generoDes
        lblAfPaterno.Text = response.Body.getCertificadoPrevisionalResult.afiliadoTO.apell1
        lblAfNacimiento.Text = response.Body.getCertificadoPrevisionalResult.afiliadoTO.fecnac
        lblAfEstado.Text = response.Body.getCertificadoPrevisionalResult.afiliadoTO.desEstado
        lblAfMaterno.Text = response.Body.getCertificadoPrevisionalResult.afiliadoTO.apell2
        lblAfTramo.Text = response.Body.getCertificadoPrevisionalResult.afiliadoTO.tramo

        lblDescripcion.Text = response.Body.getCertificadoPrevisionalResult.coddesc

        Dim desIsapre As String = response.Body.getCertificadoPrevisionalResult.desIsapre
        Dim desPrais As String = response.Body.getCertificadoPrevisionalResult.descprais
        Dim codIsapre As String = response.Body.getCertificadoPrevisionalResult.cdgIsapre
        Dim fechaFallecimiento As String = response.Body.getCertificadoPrevisionalResult.beneficiarioTO.fechaFallecimiento

        Select Case response.Body.getCertificadoPrevisionalResult.codcybl
            Case "01901"
                If Not desIsapre Is Nothing Then
                    If Not desPrais Is Nothing Then
                        lblDescripcion.Text = lblDescripcion.Text & " - " & desPrais
                    Else
                        lblDescripcion.Text = lblDescripcion.Text & " - " & desIsapre
                    End If
                End If
            Case "01921", "01902"
                If Not fechaFallecimiento Is Nothing Then
                    Dim Fall_FechaAnnio As String
                    Dim Fall_FechaMes As String
                    Dim Fall_FechaDia As String
                    Fall_FechaAnnio = fechaFallecimiento.Substring(0, 4)
                    Fall_FechaMes = fechaFallecimiento.Substring(5, 2)
                    Fall_FechaDia = fechaFallecimiento.Substring(8, 2)
                    Me.lblDescripcion.Text = Me.lblDescripcion.Text & "  " & Fall_FechaDia & "/" & Fall_FechaMes & "/" & Fall_FechaAnnio
                End If
        End Select


        Try
            For Each carga In response.Body.getCertificadoPrevisionalResult.listCargas
                dgvCarga.Rows.Add(carga.rutcarga, carga.nombres, carga.parentesco, carga.fecnac, carga.generoDes)
            Next
        Catch ex As Exception

        End Try







    End Sub

    Private Sub btnsalir_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
        Me.Dispose()
    End Sub
End Class