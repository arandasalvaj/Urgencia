Namespace Nucleo.Presentacion.Registro_Atencion
    Public Class BloodBankExamRequest
        Private _interfaz as CLS_Controlador
        Private _userProfession as String = Nothing
        Private _username As String = Nothing
        Private _userRut As String = Nothing
        Private _acceptedUserProfession As New List(Of String) From { "0001", "0002", "0003", "0020", "0009" } ' Medicos y matronas
        Public Sub New(interfaz As CLS_Controlador, user As String, password As String, serverIp As String, numForm As String, numeroPaciente As Double, diagnostico As String, cama As String)

            ' This call is required by the designer.
            InitializeComponent()
            _interfaz = interfaz
            ' Add any initialization after the InitializeComponent() call.
            ucBloodBankRequest.Password = password
            ucBloodBankRequest.Usuario = user
            ucBloodBankRequest.Servidor = serverIp
            ucBloodBankRequest.GatillaConexionBaseDatos = True
            ucBloodBankRequest.ReferenciaEpisodio = numForm
            ucBloodBankRequest.TipoAtencion = "E"
            ucBloodBankRequest.NumeroPaciente = numeroPaciente
            ucBloodBankRequest.TipoServicio = 1
            ucBloodBankRequest.Servicio = "0022-002"
            ucBloodBankRequest.Diagnostico = diagnostico
            ucBloodBankRequest.Cama = cama
            ucBloodBankRequest.RutMedico = _userRut
            ucBloodBankRequest.GatilloInicial = True
        End Sub

        Private Sub ucPurchaseOfServiceLaboratoryRequest_SolicitudSeraGuardada(sender As Object, e As EventArgs) Handles ucBloodBankRequest.SolicitudSeraGuardada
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
                ucBloodBankRequest.RutMedico = _userRut
            End If
        End Sub

        Private Sub ucPurchaseOfServiceLaboratoryRequest_SolicitudGuardada(sender As Object, e As Solicitario.RetornoSoftware) Handles ucBloodBankRequest.SolicitudGuardada
            _interfaz.UpdateRequestPetitionCenter(e.Correlativo, e.TipoSolicitud, _username)
        End Sub

    End Class
End NameSpace