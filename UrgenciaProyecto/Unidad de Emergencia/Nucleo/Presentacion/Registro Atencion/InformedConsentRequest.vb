Namespace Nucleo.Presentacion.Registro_Atencion
    Public Class InformedConsentRequest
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
            ucConsentRequest.Password = password
            ucConsentRequest.Usuario = user
            ucConsentRequest.Servidor = serverIp
            ucConsentRequest.GatillaConexionBaseDatos = True
            ucConsentRequest.ReferenciaEpisodio = reference
            ucConsentRequest.TipoAtencion = "E"
            ucConsentRequest.NumeroPaciente = patientNumber
            ucConsentRequest.TipoServicio = 1
            ucConsentRequest.Servicio = "0022-002"
            ucConsentRequest.Diagnostico = diagnostico
            ucConsentRequest.Cama = cama
            ucConsentRequest.GatilloInicial = True
        End Sub

        Private Sub ucPurchaseOfServiceLaboratoryRequest_SolicitudSeraGuardada(sender As Object, e As EventArgs) Handles ucConsentRequest.SolicitudSeraGuardada
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(_interfaz, 0)
            buscarCodigo.Activate()
            buscarCodigo.BringToFront()
            buscarCodigo.ShowDialog()

            _username = buscarCodigo.numCodigo
            _userProfession = buscarCodigo.tipoUser

            If(_username Is nothing Or _userProfession Is nothing)
                throw New Exception("Código invalido")
            End If

            If (Not _acceptedUserProfession.Contains(_userProfession)) Then
                Throw New Exception("No cuenta con el privilegio de generar esta solicitud")
            End If
        End Sub

        Private Sub ucPurchaseOfServiceLaboratoryRequest_SolicitudGuardada(sender As Object, e As Solicitario.RetornoSoftware) Handles ucConsentRequest.SolicitudGuardada
            _interfaz.UpdateRequestPetitionCenter(e.Correlativo, e.TipoSolicitud, _username)
        End Sub

        Private Sub ucConsentRequest_Imprimir(sender As Object, e As Solicitario.CLS_EventoImprimir) Handles ucConsentRequest.Imprimir
            Dim rpt As New RPT_SolicitudConsentimiento_Informado
            rpt.SetParameterValue(0, 1)
            rpt.SetParameterValue(1, e.idSolicitud)
            
            CLS_Reporte.Conexion_CrystalE(rpt, _interfaz.get_Usuario())
            CLS_Reporte.MostrarReporteE(rpt)
        End Sub
    End Class
End NameSpace