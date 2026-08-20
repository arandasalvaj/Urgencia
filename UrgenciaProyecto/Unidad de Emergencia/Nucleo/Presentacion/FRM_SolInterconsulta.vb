Public Class FRM_SolInterconsulta
    Private controlador As CLS_Controlador
    Private _userProfession As String = Nothing
    Private _username As String = Nothing
    Private _acceptedUserProfession As New List(Of String) From {"0001", "0002", "0003", "0020", "0009"} ' Medicos y matronas

    Public Sub New(interfaz As CLS_Controlador, user As String, password As String, serverIp As String, reference As String, patientNumber As Double, diagnostico As String, cama As String)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        controlador = interfaz
        ' Add any initialization after the InitializeComponent() call.
        SolicitudInterconsulta1.Password = password
        SolicitudInterconsulta1.Usuario = user
        SolicitudInterconsulta1.Servidor = serverIp
        SolicitudInterconsulta1.GatillaConexionBaseDatos = True
        SolicitudInterconsulta1.ReferenciaEpisodio = reference
        SolicitudInterconsulta1.TipoAtencion = "E"
        SolicitudInterconsulta1.NumeroPaciente = patientNumber
        SolicitudInterconsulta1.TipoServicio = 1
        SolicitudInterconsulta1.Servicio = "0022-002"
        SolicitudInterconsulta1.Diagnostico = diagnostico
        SolicitudInterconsulta1.Cama = cama
        SolicitudInterconsulta1.GatilloInicial = True

    End Sub


    Private Sub SolicitudInterconsulta1_Guardar(sender As Object, e As EventArgs) Handles SolicitudInterconsulta1.SolicitudSeraGuardada
        Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
        buscarCodigo.Activate()
        buscarCodigo.BringToFront()
        buscarCodigo.ShowDialog()

        _username = buscarCodigo.numCodigo
        _userProfession = buscarCodigo.tipoUser

        If (_username Is Nothing Or _userProfession Is Nothing) Then
            Throw New Exception("Código invalido")
        End If

        If (Not _acceptedUserProfession.Contains(_userProfession)) Then
            Throw New Exception("No cuenta con el privilegio de generar esta solicitud")
        End If


    End Sub

    Private Sub SolicitudInterconsulta1_SolicitudGuardada(sender As Object, e As Solicitario.RetornoSoftware) Handles SolicitudInterconsulta1.SolicitudGuardada
        controlador.UpdateRequestPetitionCenter(e.Correlativo, e.TipoSolicitud, _username)
    End Sub
End Class