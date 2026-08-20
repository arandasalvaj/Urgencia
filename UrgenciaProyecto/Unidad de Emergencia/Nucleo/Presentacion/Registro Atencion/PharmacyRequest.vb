Namespace Nucleo.Presentacion.Registro_Atencion
    Public Class PharmacyRequest
        Private _interfaz as CLS_Controlador
        Private _userProfession as String = nothing
        Private _username As string = nothing
        Private _userRut As string = nothing
        private _acceptedUserProfession As New List(Of String) From { "0001", "0002", "0003", "0020", "0009" } ' Medicos y matronas
        Public Sub New(interfaz As CLS_Controlador, user As String, password As String, serverIp As String, patientNumber As Double, camilla As String, atc_est As Double)
            Dim estadia As Double
            If atc_est = 0 Then
                estadia = -1
            Else
                estadia = atc_est
            End If
            ' This call is required by the designer.
            InitializeComponent()
            _interfaz = interfaz
            ' Add any initialization after the InitializeComponent() call.
            ucPharmacyRequest.CargarData(
                numeroPaciente:=patientNumber,
                numeroEstadia:=estadia,
                servicio:="0022-002",
                unidad:="0022-002",
                cama:=camilla,
                rutProfesional:="",
                tipoProfesional:="0001",
                usuario:=user,
                password:=password,
                servidor:=serverIp,
                sala:="")
        End Sub

        Private Sub ucPurchaseOfServiceLaboratoryRequest_SolicitudSeraGuardada(sender As Object, e As EventArgs) Handles ucPharmacyRequest.SolicitudSeraGuardada
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(_interfaz, 0)
            buscarCodigo.Activate()
            buscarCodigo.BringToFront()
            buscarCodigo.ShowDialog()

            _username = buscarCodigo.numCodigo
            _userProfession = buscarCodigo.tipoUser
            _userRut = buscarCodigo.rutUser

            If(_username Is nothing Or _userProfession Is nothing Or _userRut Is nothing)
                throw New Exception("Código invalido")
            End If

            if(Not _acceptedUserProfession.Contains(_userProfession))
                throw New Exception("No cuenta con el privilegio de generar esta solicitud")
            End If

            ucPharmacyRequest.numUsuario = buscarCodigo.numCodigo
            ucPharmacyRequest.tipoUser = buscarCodigo.tipoUser
            ucPharmacyRequest.rutUser = buscarCodigo.rutUser
        End Sub

        Private Sub ucPharmacyRequest_SolicitudGuardada(sender As Object, e As Solicitario.RetornoSoftware) Handles ucPharmacyRequest.SolicitudGuardada
            _interfaz.UpdateRequestPetitionCenter(e.Correlativo, e.TipoSolicitud, _username)
        End Sub
    End Class
End NameSpace