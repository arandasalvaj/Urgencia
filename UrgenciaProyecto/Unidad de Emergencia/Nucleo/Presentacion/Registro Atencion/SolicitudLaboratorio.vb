Namespace Nucleo.Presentacion.Registro_Atencion
    Public Class SolicitudLaboratorio
        Private _interfaz as CLS_Controlador
        Private _userProfession as String = Nothing
        Private _username As String = Nothing
        Private _userRut As String = Nothing
        Private _egreso As String = Nothing
        Private _acceptedUserProfession As New List(Of String) From { "0001", "0002", "0003", "0020", "0009" } ' Medicos y matronas

        Public Sub New(interfaz As CLS_Controlador, user As String, password As String, serverIp As String, numForm As String, numeroPaciente As Double,
                       diagnostico As String, cama As String)

            ' This call is required by the designer.
            InitializeComponent()

            _interfaz = interfaz
            ucSolicitudLaboratorio.Integrado = False
            ' Add any initialization after the InitializeComponent() call.
            ucSolicitudLaboratorio.Usuario = user
            ucSolicitudLaboratorio.Password = password
            ucSolicitudLaboratorio.Servidor = serverIp
            ucSolicitudLaboratorio.GatillaConexionBaseDatos = True
            ucSolicitudLaboratorio.ReferenciaEpisodio = numForm
            ucSolicitudLaboratorio.TipoAtencion = "E"
            ucSolicitudLaboratorio.NumeroPaciente = numeroPaciente
            ucSolicitudLaboratorio.TipoServicio = 1
            ucSolicitudLaboratorio.Servicio = "0022-002"
            ucSolicitudLaboratorio.Diagnostico = diagnostico
            ucSolicitudLaboratorio.Cama = cama
            ucSolicitudLaboratorio.GatilloInicial = True
        End Sub

        Private Sub ucPurchaseOfServiceLaboratoryRequest_SolicitudSeraGuardada(sender As Object, e As EventArgs) Handles ucSolicitudLaboratorio.SolicitudSeraGuardada
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(_interfaz, 0)
            buscarCodigo.Activate()
            buscarCodigo.BringToFront()
            buscarCodigo.ShowDialog()

            _username = buscarCodigo.numCodigo
            _userProfession = buscarCodigo.tipoUser
            _userRut = buscarCodigo.rutUser

            If (_username Is Nothing Or _userProfession Is Nothing) Then
                Throw New Exception("Código invalido")
            End If

            If (Not _acceptedUserProfession.Contains(_userProfession)) Then
                Throw New Exception("No cuenta con el privilegio de generar esta solicitud")
            Else
                ucSolicitudLaboratorio.RutMedico = _userRut
            End If
        End Sub

        Private Sub ucPurchaseOfServiceLaboratoryRequest_SolicitudGuardada(sender As Object, e As Solicitario.RetornoSoftware) Handles ucSolicitudLaboratorio.SolicitudGuardada
            _interfaz.UpdateRequestPetitionCenter(e.Correlativo, e.TipoSolicitud, _username)
        End Sub
    End Class
End NameSpace