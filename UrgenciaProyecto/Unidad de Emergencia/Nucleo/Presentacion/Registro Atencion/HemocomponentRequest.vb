Namespace Nucleo.Presentacion.Registro_Atencion
    Public Class HemocomponentRequest
        Private _interfaz as CLS_Controlador
        Private _userProfession as String = Nothing
        Private _username As String = Nothing
        Private _userRut As String = Nothing
        Private _acceptedUserProfession As New List(Of String) From { "0001", "0002", "0003", "0020", "0009" } ' Medicos y matronas
        Public Sub New(interfaz as CLS_Controlador, user As string, password As string, serverIp As String, reference As string, patientNumber As double, diagnostico As string, cama As string)

            ' This call is required by the designer.
            InitializeComponent()

            _interfaz = interfaz
            ' Add any initialization after the InitializeComponent() call.
            ucHemocomponentRequest.Password = password
            ucHemocomponentRequest.Usuario = user
            ucHemocomponentRequest.Servidor = serverIp
            ucHemocomponentRequest.GatillaConexionBaseDatos = True
            ucHemocomponentRequest.ReferenciaEpisodio = reference
            ucHemocomponentRequest.TipoAtencion = "E"
            ucHemocomponentRequest.NumeroPaciente = patientNumber
            ucHemocomponentRequest.TipoServicio = 1
            ucHemocomponentRequest.Servicio = "0022-002"
            ucHemocomponentRequest.Diagnostico = diagnostico
            ucHemocomponentRequest.Cama = cama
            ucHemocomponentRequest.GatilloInicial = True
        End Sub

        Private Sub ucPurchaseOfServiceLaboratoryRequest_SolicitudSeraGuardada(sender As Object, e As EventArgs) Handles ucHemocomponentRequest.SolicitudSeraGuardada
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
                ucHemocomponentRequest.RutMedico = _userRut
            End If
        End Sub

        Private Sub ucPurchaseOfServiceLaboratoryRequest_SolicitudGuardada(sender As Object, e As Solicitario.RetornoSoftware) Handles ucHemocomponentRequest.SolicitudGuardada
            _interfaz.UpdateRequestPetitionCenter(e.Correlativo, e.TipoSolicitud, _username)
        End Sub
    End Class
End NameSpace