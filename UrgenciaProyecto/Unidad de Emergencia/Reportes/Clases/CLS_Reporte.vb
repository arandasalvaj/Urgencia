
Imports VB = Microsoft.VisualBasic
Imports System.Drawing.Printing
Imports CrystalDecisions.CrystalReports.Engine

Public Class CLS_Reporte
    Private _nombre As String
    Private _usuario As CLS_Usuario
    Private _fechaInicio As String
    Private _fechaFin As String
    Private _estado As String
    Private _servicio As String
    Private _tipoProfesional As String
    Private _copias As String


    Public Sub New(var_Nombre As String)
        _nombre = var_Nombre
    End Sub
    Property UsuarioConectado()
        Get
            Return _usuario
        End Get
        Set(value)
            _usuario = value
        End Set
    End Property
    Property get_tipoProfesional()
        Get
            Return _tipoProfesional
        End Get
        Set(value)

            _tipoProfesional = value

        End Set
    End Property

    Property get_servicio()
        Get
            Return _servicio
        End Get
        Set(value)

            _servicio = value

        End Set
    End Property

    Property get_estado()
        Get
            Return _estado
        End Get
        Set(value)

            _estado = value

        End Set
    End Property

    Property get_fechaInicio()
        Get
            Return _fechaInicio
        End Get
        Set(value)

            _fechaInicio = value

        End Set
    End Property
    Property get_fechaFin()
        Get
            Return _fechaFin
        End Get
        Set(value)

            _fechaFin = value

        End Set
    End Property
    ReadOnly Property get_nombre()
        Get
            Return _nombre
        End Get

    End Property
    Property get_copias()
        Get
            Return _copias
        End Get
        Set(value)

            _copias = value

        End Set
    End Property

    Public Sub Conexion_Crystal(oRpt As CrystalDecisions.CrystalReports.Engine.ReportDocument)
        Dim oTbl As CrystalDecisions.CrystalReports.Engine.Table
        Try
            Dim oTlog As CrystalDecisions.Shared.TableLogOnInfo
            For Each oTbl In oRpt.Database.Tables
                oTlog = oTbl.LogOnInfo
                oTlog.ConnectionInfo.UserID = _usuario.obtUsuario
                oTlog.ConnectionInfo.Password = _usuario.obtContraseña
                oTlog.ConnectionInfo.ServerName = _usuario.obtServidor ' EL NOMBRE del servidor
                'oTlog.ConnectionInfo.ServerName = IIf(_usuario.obtServidor.Equals("HRA_DESA"), "10.6.29.64\COLOSO", _usuario.obtServidor) ' EL NOMBRE del servidor
                oTbl.ApplyLogOnInfo(oTlog)
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Información del sistema", _
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub MostrarReporte(Obj_Reporte As CLS_Reporte)
        Dim Visor As New FRM_VisorReportes
        Dim reporte As New CrystalDecisions.CrystalReports.Engine.ReportDocument

        Try
            Select Case Obj_Reporte.get_nombre
                Case "CamasDisponibles.rpt"
                    'reporte = New CamasDisponibles
                Case "Citacion.rpt"
                    reporte = New Citacion
                Case "acchogar.rpt"
                    reporte = New ACCHOGAR
                Case "resurg.rpt"
                    reporte = New RESURG
                Case "accintra.rpt"
                    reporte = New ACCINTRA
                Case "RPT_ATENCIONGECA.rpt"
                    reporte = New RPT_ATENCIONGECA
                Case "DauPImp.rpt"
                    reporte = New DauPImp
                Case "ticket_ingreso.rpt"
                    reporte = New ticket_ingreso
                Case "DauImp.rpt"
                    reporte = New DauImp
                Case "DauImpMejillones.rpt"
                    reporte = New DauImpMejillones
                Case "DauPImpMejillones.rpt"
                    reporte = New DauPImpMejillones
                Case "DauImpTaltal.rpt"
                    reporte = New DauImpTaltal
                Case "DauPImpTaltal.rpt"
                    reporte = New DauPImpTaltal
                Case "RPT_Solicitudes.rpt"
                    reporte = New RPT_Solicitudes
                Case "Brazalete.rpt"
                    reporte = New Brazalete
                Case "BrazaleteNiño.rpt"
                    reporte = New BrazaleteNiño
                Case "BrazaleteBebe.rpt"
                    reporte = New BrazaleteBebe
                Case "BrazaleteNiñoHRA.rpt"
                    reporte = New BrazaleteNiñoHRA
                Case "BrazaleteBebeHRA.rpt"
                    reporte = New BrazaleteBebeHRA
                Case "BrazaleteBebeHRANN.rpt"
                    reporte = New BrazaleteBebeHRANN
                Case "rem_Cat_urgencia.rpt"
                    reporte = New rem_Cat_urgencia
                Case "rem_Cat_hospitalizacion.rpt"
                    reporte = New rem_Cat_hospitalizacion
                Case "RPT_ListadoPacientes.rpt"
                    reporte = New RPT_ListadoPacientes
                Case "RPT_ConstanciaGes.rpt"
                    reporte = New RPT_ConstanciaGes
                Case "RPT_Consentimiento.rpt"
                    reporte = New RPT_Consentimiento
                Case "RPT_EntregaTurno.rpt"
                    reporte = New RPT_EntregaTurno
                Case "Rpt_nomina_alcoholemia.rpt"
                    reporte = New Rpt_nomina_alcoholemia
                Case "DauPImpAdmision.rpt"
                    reporte = New DauPImpAdmision
                Case "Alcoholemia.rpt"
                    reporte = New Alcoholemia
                Case "RPT_SolicitudGesInforme.rpt"
                    reporte = New RPT_SolicitudGesInforme
                Case "DauRegional.rpt"
                    reporte = New DauRegional
            End Select

            Conexion_Crystal(reporte)
            Seleccionador_Datos_Envio(Obj_Reporte, reporte)

            Select Case Obj_Reporte.get_nombre
                Case "DauImp.rpt", "DauImpMejillones.rpt", "Brazalete.rpt", "BrazaleteBebe.rpt", "BrazaleteNiño.rpt", "BrazaleteBebeHRA.rpt", "BrazaleteNiñoHRA.rpt", "BrazaleteBebeHRANN.rpt", "RPT_ConstanciaGes.rpt", "RPT_SolicitudGesInforme.rpt"
                    reporte.PrintToPrinter(1, True, 1, 1)
                    reporte.Close()
                    reporte.Dispose()
                Case Else
                    Visor.Reporte = reporte
                    Visor.ShowDialog()
            End Select

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Información del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Throw
        End Try
    End Sub

    Public Sub Seleccionador_Datos_Envio(Obj_Reporte As CLS_Reporte, Obj_oRpt As CrystalDecisions.CrystalReports.Engine.ReportDocument)
        Select Case Obj_Reporte.get_nombre
            Case "Citacion.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptCitacion).getNumPaciente)
                Obj_oRpt.SetParameterValue(1, CType(Obj_Reporte, CLS_RptCitacion).getNumEstadia)
            Case "AFC_RptResumen.rpt"
                Obj_oRpt.SetParameterValue(0, Obj_Reporte.get_fechaInicio)
                Obj_oRpt.SetParameterValue(1, Obj_Reporte.get_fechaFin)
                Obj_oRpt.SetParameterValue(2, Obj_Reporte.get_estado)
            Case "AFC_RptResumenCon.rpt"
                Obj_oRpt.SetParameterValue(0, Obj_Reporte.get_fechaInicio)
                Obj_oRpt.SetParameterValue(1, Obj_Reporte.get_fechaFin)
                Obj_oRpt.SetParameterValue(2, Obj_Reporte.get_estado)
            Case "acchogar.rpt", "accintra.rpt", "RPT_ATENCIONGECA.rpt", "RPT_INSUMOSDAU.rpt"
                Obj_oRpt.SetParameterValue(0, Obj_Reporte.get_fechaInicio)
                Obj_oRpt.SetParameterValue(1, Obj_Reporte.get_fechaFin)
            Case "resurg.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptMesyAnio).getMes)
                Obj_oRpt.SetParameterValue(1, CType(Obj_Reporte, CLS_RptMesyAnio).getAnio)
            Case "DauPImp.rpt"
                'Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptDau).getNroDau)
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptSolicitudes).getNroDau)
                Obj_oRpt.SetParameterValue(1, CType(Obj_Reporte, CLS_RptSolicitudes).getTipo)
            Case "ticket_ingreso.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptDau).getNroDau)
            Case "DauImp.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptDau).getNroDau)
                Obj_oRpt.SetParameterValue(1, CType(Obj_Reporte, CLS_RptDau).getNroDau)
            Case "DauImpMejillones.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptDau).getNroDau)
            Case "DauPImpMejillones.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptDau).getNroDau)
            Case "RPT_Solicitudes.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptSolicitudes).getNroDau)
                Obj_oRpt.SetParameterValue(1, CType(Obj_Reporte, CLS_RptSolicitudes).getTipo)
            Case "Brazalete.rpt", "BrazaleteNiño.rpt", "BrazaleteBebe.rpt", "BrazaleteNiñoHRA.rpt", "BrazaleteBebeHRA.rpt", "BrazaleteBebeHRANN.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptBrazalete).getNroDau)
            Case "rem_Cat_urgencia.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptMesyAnio).getAnio)
                Obj_oRpt.SetParameterValue(1, CType(Obj_Reporte, CLS_RptMesyAnio).getMes)
            Case "DauImpTaltal.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptDau).getNroDau)
            Case "DauPImpTaltal.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptDau).getNroDau)
            Case "RPT_ConstanciaGes.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptGes).getNroDau)
                Obj_oRpt.SetParameterValue(1, CType(Obj_Reporte, CLS_RptGes).getTipo)
            Case "RPT_Consentimiento.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptConsentimiento).tipoDau)
                Obj_oRpt.SetParameterValue(1, CType(Obj_Reporte, CLS_RptConsentimiento).nroDau)
                Obj_oRpt.SetParameterValue(2, CType(Obj_Reporte, CLS_RptConsentimiento).rutProfesional)
                If CType(Obj_Reporte, CLS_RptConsentimiento).fecha IsNot Nothing Then
                    Obj_oRpt.SetParameterValue(3, CType(Obj_Reporte, CLS_RptConsentimiento).fecha)
                Else
                    Obj_oRpt.SetParameterValue(3, DBNull.Value)
                End If
            Case "RPT_EntregaTurno.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptSolicitudes).getNroDau)
                Obj_oRpt.SetParameterValue(1, CType(Obj_Reporte, CLS_RptSolicitudes).getTipo)
            Case "Rpt_nomina_alcoholemia.rpt"
                Obj_oRpt.SetParameterValue(0, Obj_Reporte.get_fechaInicio)
                Obj_oRpt.SetParameterValue(1, Obj_Reporte.get_fechaFin)
                Obj_oRpt.SetParameterValue(1, 1)
            Case "DauPImpAdmision.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptSolicitudes).getNroDau)
                Obj_oRpt.SetParameterValue(1, CType(Obj_Reporte, CLS_RptSolicitudes).getTipo)
            Case "Alcoholemia.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptDau).getNroDau)
            Case "RPT_SolicitudGesInforme.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptGesIPD).getBanner)
                Obj_oRpt.SetParameterValue(1, CType(Obj_Reporte, CLS_RptGesIPD).getCorrelativo)
            Case "DauRegional.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_RptSolicitudes).getNroDau)
                Obj_oRpt.SetParameterValue(1, CType(Obj_Reporte, CLS_RptSolicitudes).getTipo)
                Obj_oRpt.SetParameterValue(2, CType(Obj_Reporte, CLS_RptSolicitudes).getTipoFuente)
        End Select
    End Sub

    Public Shared Sub MostrarReporteE(reporte As ReportClass)
        Dim Visor As New FRM_VisorReportes
        Visor.Reporte = reporte
        Visor.ShowDialog()
    End Sub

    Public Shared Sub Conexion_CrystalE(oRpt As ReportDocument, _
                                        _usuarioConectado As CLS_Usuario)
        Try
            'oRpt.SetDatabaseLogon(_usuarioConectado.usuario, _usuarioConectado.contraseña)
            'For Each subreporte As CrystalDecisions.CrystalReports.Engine.ReportDocument In oRpt.Subreports
            '    subreporte.SetDatabaseLogon(_usuarioConectado.usuario, _usuarioConectado.contraseña)
            'Next
            Dim oTlog As CrystalDecisions.Shared.TableLogOnInfo
            For Each oTbl As Table In oRpt.Database.Tables
                oTlog = oTbl.LogOnInfo
                oTlog.ConnectionInfo.UserID = _usuarioConectado.obtUsuario
                oTlog.ConnectionInfo.Password = _usuarioConectado.obtContraseña
                oTlog.ConnectionInfo.ServerName = _usuarioConectado.obtIpServidor ' EL NOMBRE del servidor
                oTbl.ApplyLogOnInfo(oTlog)
            Next
            For Each subreporte As CrystalDecisions.CrystalReports.Engine.ReportDocument In oRpt.Subreports
                For Each oTbl As Table In subreporte.Database.Tables
                    oTlog = oTbl.LogOnInfo
                    oTlog.ConnectionInfo.UserID = _usuarioConectado.obtUsuario
                    oTlog.ConnectionInfo.Password = _usuarioConectado.obtContraseña
                    oTlog.ConnectionInfo.ServerName = _usuarioConectado.obtIpServidor ' EL NOMBRE del servidor
                    oTbl.ApplyLogOnInfo(oTlog)
                Next
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Información del sistema", _
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class