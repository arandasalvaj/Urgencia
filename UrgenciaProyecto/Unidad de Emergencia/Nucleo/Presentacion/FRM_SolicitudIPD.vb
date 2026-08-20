Public Class FRM_SolicitudIPD
    Private controlador As CLS_Controlador
    Private _userProfession As String = Nothing
    Private _username As String = Nothing
    Private _acceptedUserProfession As New List(Of String) From {"0001", "0002", "0003", "0020", "0009"} ' Medicos y matronas
    Public correlativoSolicitud As String

    Public Sub New(interfaz As CLS_Controlador, reference As String, patientNumber As Double, diagnostico As String, tratamiento As String, gesurg As String)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        controlador = interfaz
        ' Add any initialization after the InitializeComponent() call.
        UC_IPDGes1.Password = interfaz.get_Usuario.obtContraseña
        UC_IPDGes1.Usuario = interfaz.get_Usuario.obtUsuario
        UC_IPDGes1.Servidor = interfaz.get_Usuario.obtIpServidor
        UC_IPDGes1.GatillaConexionBaseDatos = True
        UC_IPDGes1.ReferenciaEpisodio = reference
        UC_IPDGes1.TipoAtencion = "E"
        UC_IPDGes1.NumeroPaciente = patientNumber
        UC_IPDGes1.TipoServicio = 1
        UC_IPDGes1.Servicio = "0022-002"
        UC_IPDGes1.Diagnostico = diagnostico
        UC_IPDGes1.TratamientoUrgencia = tratamiento
        UC_IPDGes1.GesUrgencia = gesurg
        UC_IPDGes1.GatilloInicial = True

    End Sub

    Private Sub UC_IPDGes1_Imprimir(sender As Object, e As Solicitario.CLS_EventoImprimir) Handles UC_IPDGes1.Imprimir

        Dim rpt As New RPT_SolicitudGesInforme
        rpt.SetParameterValue(0, 1)
        rpt.SetParameterValue(1, e.idSolicitud)
        CLS_Reporte.Conexion_CrystalE(rpt, controlador.get_Usuario())
        CLS_Reporte.MostrarReporteE(rpt)
    End Sub

    Private Sub UC_IPDGes1_Guardar(sender As Object, e As EventArgs) Handles UC_IPDGes1.SolicitudSeraGuardada
        Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
        buscarCodigo.Activate()
        buscarCodigo.BringToFront()
        buscarCodigo.ShowDialog()

        _username = buscarCodigo.numCodigo
        _userProfession = buscarCodigo.tipoUser
        UC_IPDGes1.RutMedico = buscarCodigo.rutUser

        If (_username Is Nothing Or _userProfession Is Nothing) Then
            Throw New Exception("Código invalido")
        End If


        If (Not _acceptedUserProfession.Contains(_userProfession)) Then
            Throw New Exception("No cuenta con el privilegio de generar esta solicitud")
        End If

    End Sub
    Private Sub UC_IPDGes1_SolicitudGuardada(sender As Object, e As Solicitario.RetornoSoftware) Handles UC_IPDGes1.SolicitudGuardada
        correlativoSolicitud = e.Correlativo
        controlador.UpdateRequestPetitionCenter(e.Correlativo, e.TipoSolicitud, _username)
    End Sub
End Class