Namespace Nucleo.Presentacion.Registro_Atencion
    Public Class MicrobiologyRequest
        Private _interfaz as CLS_Controlador
        Private _userProfession as String = Nothing
        Private _username As String = Nothing
        Private _userRut As String = Nothing
        Private _acceptedUserProfession As New List(Of String) From { "0001", "0002", "0003", "0020", "0009" } ' Medicos y matronas

        Public Sub New(interfaz as CLS_Controlador, user As string, password As string, serverIp As String, reference As string, patientNumber As double, diagnostico As string, cama As string)

            ' This call is required by the designer.
            InitializeComponent()

            _interfaz = interfaz
            ucMicrobiologyRequest.Integrado = False
            ' Add any initialization after the InitializeComponent() call.
            ucMicrobiologyRequest.Password = password
            ucMicrobiologyRequest.Usuario = user
            ucMicrobiologyRequest.Servidor = serverIp
            ucMicrobiologyRequest.GatillaConexionBaseDatos = True
            ucMicrobiologyRequest.ReferenciaEpisodio = reference
            ucMicrobiologyRequest.TipoAtencion = "E"
            ucMicrobiologyRequest.NumeroPaciente = patientNumber
            ucMicrobiologyRequest.TipoServicio = 1
            ucMicrobiologyRequest.Servicio = "0022-002"
            ucMicrobiologyRequest.Cama = cama
            ucMicrobiologyRequest.Diagnostico = diagnostico
            ucMicrobiologyRequest.GatilloInicial = True
        End Sub

        Private Sub ucPurchaseOfServiceLaboratoryRequest_SolicitudSeraGuardada(sender As Object, e As EventArgs) Handles ucMicrobiologyRequest.SolicitudSeraGuardada
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(_interfaz, 0)
            buscarCodigo.Activate()
            buscarCodigo.BringToFront()
            buscarCodigo.ShowDialog()

            _username = buscarCodigo.numCodigo
            _userProfession = buscarCodigo.tipoUser
            _userRut = buscarCodigo.rutUser

            If (_username Is nothing Or _userProfession Is nothing)Then
                throw New Exception("Código invalido")
            End If

            If (Not _acceptedUserProfession.Contains(_userProfession)) Then
                Throw New Exception("No cuenta con el privilegio de generar esta solicitud")
            Else
                ucMicrobiologyRequest.RutMedico = _userRut
            End If
        End Sub

        Private Sub ucPurchaseOfServiceLaboratoryRequest_SolicitudGuardada(sender As Object, e As Solicitario.RetornoSoftware) Handles ucMicrobiologyRequest.SolicitudGuardada
            _interfaz.UpdateRequestPetitionCenter(e.Correlativo, e.TipoSolicitud, _username)
        End Sub
    End Class
End NameSpace