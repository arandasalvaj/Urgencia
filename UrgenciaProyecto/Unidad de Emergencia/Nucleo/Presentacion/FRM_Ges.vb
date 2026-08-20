

Public Class FRM_Ges
    Inherits Form
    Private controlador As CLS_Controlador
    Private numdau As String
    Private pacnumero As Double
    Private diagnostico As String
    Private tratamiento As String
    Private gesurg As String
    Private camilla As String
    Private usuarioMedico As String

    Private _userProfession As String = Nothing
    Private _username As String = Nothing
    Private _acceptedUserProfession As New List(Of String) From {"0001", "0002", "0003", "0020", "0009"} ' Medicos y matronas
    Public correlativoSolicitud As String

    Public Event OnCargarGes(ByVal args As EventArgs)

    Public Sub New(interfaz As CLS_Controlador, reference As String, patientNumber As Double, _diagnostico As String, _tratamiento As String, _gesurg As String, _camilla As String, _usuarioMedico As String)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        controlador = interfaz
        numdau = reference
        pacnumero = patientNumber
        diagnostico = _diagnostico
        tratamiento = _tratamiento
        gesurg = _gesurg
        camilla = _camilla
        usuarioMedico = _usuarioMedico

        tabGes.SelectedTab = tbConstancia

        mostrarPestaniaGes()

        'cargarConstanciaGes()
    End Sub

    Private _isEnterHandled As Boolean = False
    Private Sub mostrarPestaniaGes()

        If _isEnterHandled Then
            Return
        End If

        _isEnterHandled = True

        If gesurg = 4 Then
            For Each tabPage As TabPage In tabGes.TabPages
                If TabPageExists(tabGes, tabPage) And Not tabPage.Name = "tbInformeGes" Then
                    tabGes.TabPages.Remove(tabPage)
                End If
            Next
            MessageBox.Show("Según lo registrado en evolución médica, aplica hacer el IPD.", "ATENCIÓN", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            'tpIPD_Enter(Nothing, Nothing)
        Else
            If Not TabPageExists(tabGes, tbConstancia) Then
                tabGes.TabPages.Insert(0, tbConstancia)
                tabGes.TabPages.Insert(2, tbExcepcionGes)
                tabGes.TabPages.Insert(3, tbCierreGes)
            Else
                For Each tabPage As TabPage In tabGes.TabPages
                    Dim existeTab = TabPageExists(tabGes, tabPage)
                    If Not existeTab Then
                        tabGes.TabPages.Insert(tabGes.TabPages.IndexOf(tabPage), tabPage)
                    End If
                Next
            End If
            tabGes.SelectedTab = tbConstancia
            cargarConstanciaGes()
        End If

    End Sub

    Private Sub tsbGes_Leave(sender As Object, e As EventArgs) Handles tabGes.Leave
        _isEnterHandled = False
    End Sub

    Private Function TabPageExists(tabControl As TabControl, tabPage As TabPage) As Boolean
        Return tabControl.TabPages.Contains(tabPage)
    End Function

    Private Sub tbInformeGes_Enter(sender As Object, e As EventArgs) Handles tbInformeGes.Enter
        UC_IPDGes1.Cama = camilla
        UC_IPDGes1.Diagnostico = diagnostico
        UC_IPDGes1.FechaAtencion = Date.Now
        UC_IPDGes1.NumeroPaciente = pacnumero
        UC_IPDGes1.ReferenciaEpisodio = numdau
        UC_IPDGes1.Servicio = "0022-002"
        UC_IPDGes1.TipoAtencion = "E"
        UC_IPDGes1.TipoServicio = 1

        UC_IPDGes1.Password = controlador.get_Usuario.obtContraseña
        UC_IPDGes1.Usuario = controlador.get_Usuario.obtUsuario
        UC_IPDGes1.Servidor = controlador.get_Usuario.obtIpServidor
        UC_IPDGes1.GatilloInicial = True
    End Sub

    Private Sub cargarConstanciaGes()
        UC_ConstanciaGes1.Cama = camilla
        UC_ConstanciaGes1.Diagnostico = diagnostico
        UC_ConstanciaGes1.FechaAtencion = Date.Now
        UC_ConstanciaGes1.NumeroPaciente = pacnumero
        UC_ConstanciaGes1.ReferenciaEpisodio = numdau
        UC_ConstanciaGes1.Servicio = "0022-002"
        UC_ConstanciaGes1.TipoAtencion = "E"
        UC_ConstanciaGes1.TipoServicio = 1
        UC_ConstanciaGes1.CodigoTipoGes = gesurg
        UC_ConstanciaGes1.AtencionNoPresencial = 0

        UC_ConstanciaGes1.Password = controlador.get_Usuario.obtContraseña
        UC_ConstanciaGes1.Usuario = controlador.get_Usuario.obtUsuario
        UC_ConstanciaGes1.Servidor = controlador.get_Usuario.obtIpServidor
        UC_ConstanciaGes1.GatilloInicial = True

    End Sub

    Private Sub tbExcepcionGes_Enter(sender As Object, e As EventArgs) Handles tbExcepcionGes.Enter
        UC_GesExecpcion1.Cama = camilla
        UC_GesExecpcion1.Diagnostico = diagnostico
        UC_GesExecpcion1.FechaAtencion = Date.Now
        UC_GesExecpcion1.NumeroPaciente = pacnumero
        UC_GesExecpcion1.ReferenciaEpisodio = numdau
        UC_GesExecpcion1.Servicio = "0022-002"
        UC_GesExecpcion1.TipoAtencion = "E"
        UC_GesExecpcion1.TipoServicio = 1

        UC_GesExecpcion1.Password = controlador.get_Usuario.obtContraseña
        UC_GesExecpcion1.Usuario = controlador.get_Usuario.obtUsuario
        UC_GesExecpcion1.Servidor = controlador.get_Usuario.obtIpServidor
        UC_GesExecpcion1.GatilloInicial = True
    End Sub
    Private Sub tbCierreGes_Enter(sender As Object, e As EventArgs) Handles tbCierreGes.Enter
        UC_GesCierre1.Cama = camilla
        UC_GesCierre1.Diagnostico = diagnostico
        UC_GesCierre1.FechaAtencion = Date.Now
        UC_GesCierre1.NumeroPaciente = pacnumero
        UC_GesCierre1.ReferenciaEpisodio = numdau
        UC_GesCierre1.Servicio = "0022-002"
        UC_GesCierre1.TipoAtencion = "E"
        UC_GesCierre1.TipoServicio = 1

        UC_GesCierre1.Password = controlador.get_Usuario.obtContraseña
        UC_GesCierre1.Usuario = controlador.get_Usuario.obtUsuario
        UC_GesCierre1.Servidor = controlador.get_Usuario.obtIpServidor
        UC_GesCierre1.GatilloInicial = True
    End Sub
    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        RaiseEvent OnCargarGes(e)
        Me.Dispose()
    End Sub

    Private Sub UC_ConstanciaGes1_Imprimir(sender As Object, e As Solicitario.CLS_EventoImprimir) Handles UC_ConstanciaGes1.Imprimir
        Dim rpt As New RPT_SolicitudGesConstancia
        rpt.SetParameterValue(0, 1)
        rpt.SetParameterValue(1, e.idSolicitud)
        CLS_Reporte.Conexion_CrystalE(rpt, controlador.get_Usuario())
        CLS_Reporte.MostrarReporteE(rpt)
    End Sub

    Private Sub UC_IPDGes1_Imprimir(sender As Object, e As Solicitario.CLS_EventoImprimir) Handles UC_IPDGes1.Imprimir
        Dim rpt As New RPT_SolicitudGesInforme
        rpt.SetParameterValue(0, 1)
        rpt.SetParameterValue(1, e.idSolicitud)
        CLS_Reporte.Conexion_CrystalE(rpt, controlador.get_Usuario())
        CLS_Reporte.MostrarReporteE(rpt)
    End Sub

    Private Sub UC_GesExecpcion1_Imprimir(sender As Object, e As Solicitario.CLS_EventoImprimir) Handles UC_GesExecpcion1.Imprimir
        Dim rpt As New RPT_SolicitudGesExcepcion
        rpt.SetParameterValue(0, 1)
        rpt.SetParameterValue(1, e.idSolicitud)
        CLS_Reporte.Conexion_CrystalE(rpt, controlador.get_Usuario())
        CLS_Reporte.MostrarReporteE(rpt)
    End Sub

    Private Sub UC_GesCierre1_Imprimir(sender As Object, e As Solicitario.CLS_EventoImprimir) Handles UC_GesCierre1.Imprimir
        Dim rpt As New RPT_SolicitudGesCierre
        rpt.SetParameterValue(0, 1)
        rpt.SetParameterValue(1, e.idSolicitud)
        CLS_Reporte.Conexion_CrystalE(rpt, controlador.get_Usuario())
        CLS_Reporte.MostrarReporteE(rpt)
    End Sub


    'Private Sub UC_ConstanciaGes1_SolicitudGuardada(sender As Object, e As Solicitario.RetornoSoftware) Handles UC_ConstanciaGes1.SolicitudGuardada
    'correlativoSolicitud = e.Correlativo
    'controlador.UpdateRequestPetitionCenter(e.Correlativo, e.TipoSolicitud, usuarioMedico)
    'End Sub

    'Private Sub UC_IPDGes1_SolicitudGuardada(sender As Object, e As Solicitario.RetornoSoftware) Handles UC_IPDGes1.SolicitudGuardada
    'correlativoSolicitud = e.Correlativo
    'controlador.UpdateRequestPetitionCenter(e.Correlativo, e.TipoSolicitud, usuarioMedico)
    'End Sub

    'Private Sub UC_GesExecpcion1_SolicitudGuardada(sender As Object, e As Solicitario.RetornoSoftware) Handles UC_GesExecpcion1.SolicitudGuardada
    'correlativoSolicitud = e.Correlativo
    'controlador.UpdateRequestPetitionCenter(e.Correlativo, e.TipoSolicitud, usuarioMedico)
    'End Sub

    'Private Sub UC_GesCierre1_SolicitudGuardada(sender As Object, e As Solicitario.RetornoSoftware) Handles UC_GesCierre1.SolicitudGuardada
    'correlativoSolicitud = e.Correlativo
    'controlador.UpdateRequestPetitionCenter(e.Correlativo, e.TipoSolicitud, usuarioMedico)
    'End Sub
End Class