Public Class FRM_SolPabellon
    Private controlador As CLS_Controlador
    Private _userProfession As String = Nothing
    Private _username As String = Nothing
    Private _acceptedUserProfession As New List(Of String) From {"0001", "0002", "0003", "0020", "0009"} ' Medicos y matronas

    Public Sub New(interfaz As CLS_Controlador, user As String, password As String, serverIp As String, reference As String, patientNumber As Double)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        controlador = interfaz
        ' Add any initialization after the InitializeComponent() call.
        UC_Pabellon1.Password = password
        UC_Pabellon1.Usuario = user
        UC_Pabellon1.Servidor = serverIp
        UC_Pabellon1.GatillaConexionBaseDatos = True
        UC_Pabellon1.ReferenciaEpisodio = reference
        UC_Pabellon1.RutMedico = controlador.get_Usuario.obtRut
        UC_Pabellon1.TipoAtencion = "E"
        UC_Pabellon1.NumeroPaciente = patientNumber
        UC_Pabellon1.TipoServicio = 1
        UC_Pabellon1.Servicio = "0022-002"
        UC_Pabellon1.GatilloInicial = True

    End Sub
    Private Sub UC_Pabellon1_Guardar(sender As Object, e As EventArgs) Handles UC_Pabellon1.SolicitudSeraGuardada
        Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
        buscarCodigo.Activate()
        buscarCodigo.BringToFront()
        buscarCodigo.ShowDialog()

        _username = buscarCodigo.numCodigo
        _userProfession = buscarCodigo.tipoUser
        UC_Pabellon1.RutMedico = buscarCodigo.rutUser


        If (_username Is Nothing Or _userProfession Is Nothing) Then
            Throw New Exception("Código invalido")
        End If

        If (Not _acceptedUserProfession.Contains(_userProfession)) Then
            Throw New Exception("No cuenta con el privilegio de generar esta solicitud")
        End If

    End Sub

    Private Sub UC_Pabellon1_SolicitudGuardada(sender As Object, e As Solicitario.RetornoSoftware) Handles UC_Pabellon1.SolicitudGuardada
        controlador.UpdateRequestPetitionCenter(e.Correlativo, e.TipoSolicitud, _username)
    End Sub

End Class