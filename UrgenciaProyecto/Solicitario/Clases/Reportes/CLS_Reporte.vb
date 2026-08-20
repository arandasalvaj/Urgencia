
Imports cr = CrystalDecisions.CrystalReports.Engine


Public Class CLS_Reporte
    Private _titulo As String
    Public _nombreReporte As String
    Private _fecha_Inicio As String
    Private _fecha_Final As String
    Private Codigo_Servicio As String
    Private _usuarioConectado As CLS_Usuario
    Private _pacGes As String
    Private Logica As CLS_Logica


    Public Sub New(ByVal Var_Nombre As String, ByVal fechaInicio As String, ByVal fechaFin As String, ByVal titulo As String)
        _titulo = titulo
        _nombreReporte = Var_Nombre
        _fecha_Inicio = fechaInicio
        _fecha_Final = fechaFin
        Me.Codigo_Servicio = ""
        Logica = New CLS_Logica()
    End Sub
    
    Property getusuarioConectado()
        Get
            Return _usuarioConectado
        End Get
        Set(ByVal value)
            _usuarioConectado = value
        End Set
    End Property
    Property PacienteGes() As String
        Get
            Return _pacGes
        End Get
        Set(ByVal value As String)
            _pacGes = value
        End Set
    End Property

    Property getTitulo()
        Get
            Return _titulo
        End Get
        Set(ByVal value)
            _titulo = value
        End Set
    End Property
    Property getFecha_Inicio()
        Get
            Return _fecha_Inicio
        End Get
        Set(ByVal value)
            _fecha_Inicio = value
        End Set
    End Property
    Property getFecha_Final()
        Get
            Return _fecha_Final
        End Get
        Set(ByVal value)
            _fecha_Final = value
        End Set
    End Property
    Property getCodigoServicio()
        Get
            Return Codigo_Servicio
        End Get
        Set(ByVal value)
            Codigo_Servicio = value
        End Set
    End Property
    Property getNombre()
        Get
            Return _nombreReporte
        End Get
        Set(ByVal value)
            _nombreReporte = value
        End Set
    End Property

    Public Sub MostrarReporte(ByVal Obj_Reporte As CLS_Reporte, Optional ByVal imprimir As Boolean = False)
        Dim Visor As New FRM_VisorReporte
        Dim reporte As New cr.ReportDocument
        Try
            Select Case Obj_Reporte.getNombre
                Case "ResultadoOmegaxFormulario.rpt"
                    reporte = New ResultadoOmegaxFormulario
                Case "PAB_PRO_OPER.rpt"
                    reporte = New PAB_PRO_OPER
                Case "RPT_Interconsulta.rpt"
                    reporte = New RPT_Interconsulta
                Case "RPT_Comprobante_Recepcion_Pabellon.rpt"

                    reporte = New RPT_Comprobante_Recepcion_Pabellon
                Case "PABSOLICITUDIII.rpt"
                    reporte = New PABSOLICITUDIII
                Case "RPT_Contrareferencias.rpt"
                    reporte = New RPT_Contrareferencias
                Case "RPT_Traslado"
                    reporte = New RPT_Traslado
                Case "RPT_ContraReferencia_Standard.rpt"
                    reporte = New RPT_ContraReferencia_Standard
            End Select
            Conexion_Crystal(reporte)
            Seleccionador_Datos_Envio(Obj_Reporte, reporte)
            Visor.Reporte = reporte
            If imprimir Then

                ' Visor.ShowDialog()
                ' MsgBox("Para imprimir la Receta, Debe retirar la hojas de la impresora y colocar solo la Receta N° " & CType(Obj_Reporte, CLS_ReporteReceta).getCabeceraReceta.getNumeroReceta, MsgBoxStyle.Information, "Precaución para Imprimir la Receta")
                Visor.CrystalReportViewer1.PrintReport()
                Visor.Close()
                'reporte.PrintToPrinter(1, False, 1, 1)
            Else
                If Obj_Reporte.getNombre = "RPT_Indicaciones_Hospitalizacion.rpt" Then
                    reporte.PrintToPrinter(1, False, 1, 1)
                Else
                    Visor.ShowDialog()
                End If

            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Información del sistema", _
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Public Shared Sub MostrarReporteE(ByVal reporte As ReportClass)
        Dim Visor As New FRM_VisorReporte
        Visor.Reporte = reporte
        Visor.ShowDialog()
    End Sub
    Public Sub MostrarReporte(ByVal List_Obj_Reporte As List(Of CLS_Reporte))
        Dim Visor As New FRM_VisorReporte
        Dim obj_reporte As CLS_Reporte
        Dim reporte As New cr.ReportDocument
        Try
            obj_reporte = List_Obj_Reporte.Item(0)
            Select Case obj_reporte.getNombre
                Case "ResultadoOmega.rpt"
                    Exit Sub
            End Select
            Conexion_Crystal(reporte)
            Seleccionador_Datos_Envio(List_Obj_Reporte, reporte)
            Visor.Reporte = reporte
            Visor.ShowDialog()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Información del sistema", _
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    Public Sub Conexion_Crystal(ByVal oRpt As cr.ReportDocument)
        Try
            'oRpt.SetDatabaseLogon(_usuarioConectado.usuario, _usuarioConectado.contraseña)
            'For Each subreporte As CrystalDecisions.CrystalReports.Engine.ReportDocument In oRpt.Subreports
            '    subreporte.SetDatabaseLogon(_usuarioConectado.usuario, _usuarioConectado.contraseña)
            'Next
            Dim oTlog As CrystalDecisions.Shared.TableLogOnInfo
            For Each oTbl As cr.Table In oRpt.Database.Tables
                oTlog = oTbl.LogOnInfo
                oTlog.ConnectionInfo.UserID = _usuarioConectado.usuario
                oTlog.ConnectionInfo.Password = _usuarioConectado.contraseña
                oTlog.ConnectionInfo.ServerName = _usuarioConectado.getnombreServidor ' EL NOMBRE del servidor
                oTbl.ApplyLogOnInfo(oTlog)
            Next
            For Each subreporte As CrystalDecisions.CrystalReports.Engine.ReportDocument In oRpt.Subreports
                For Each oTbl As cr.Table In subreporte.Database.Tables
                    oTlog = oTbl.LogOnInfo
                    oTlog.ConnectionInfo.UserID = _usuarioConectado.usuario
                    oTlog.ConnectionInfo.Password = _usuarioConectado.contraseña
                    oTlog.ConnectionInfo.ServerName = _usuarioConectado.getnombreServidor ' EL NOMBRE del servidor
                    oTbl.ApplyLogOnInfo(oTlog)
                Next
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Información del sistema", _
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    Public Shared Sub Conexion_CrystalE(ByVal oRpt As cr.ReportDocument, _
                                        ByVal _usuarioConectado As CLS_Usuario)
        Try
            'oRpt.SetDatabaseLogon(_usuarioConectado.usuario, _usuarioConectado.contraseña)
            'For Each subreporte As CrystalDecisions.CrystalReports.Engine.ReportDocument In oRpt.Subreports
            '    subreporte.SetDatabaseLogon(_usuarioConectado.usuario, _usuarioConectado.contraseña)
            'Next
            Dim oTlog As CrystalDecisions.Shared.TableLogOnInfo
            For Each oTbl As cr.Table In oRpt.Database.Tables
                oTlog = oTbl.LogOnInfo
                oTlog.ConnectionInfo.UserID = _usuarioConectado.usuario
                oTlog.ConnectionInfo.Password = _usuarioConectado.contraseña
                oTlog.ConnectionInfo.ServerName = _usuarioConectado.getnombreServidor ' EL NOMBRE del servidor
                oTbl.ApplyLogOnInfo(oTlog)
            Next
            For Each subreporte As CrystalDecisions.CrystalReports.Engine.ReportDocument In oRpt.Subreports
                For Each oTbl As cr.Table In subreporte.Database.Tables
                    oTlog = oTbl.LogOnInfo
                    oTlog.ConnectionInfo.UserID = _usuarioConectado.usuario
                    oTlog.ConnectionInfo.Password = _usuarioConectado.contraseña
                    oTlog.ConnectionInfo.ServerName = _usuarioConectado.getnombreServidor ' EL NOMBRE del servidor
                    oTbl.ApplyLogOnInfo(oTlog)
                Next
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Información del sistema", _
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub Seleccionador_Datos_Envio(ByVal Obj_Reporte As CLS_Reporte, ByVal Obj_oRpt As cr.ReportDocument)
        Select Case Obj_Reporte.getNombre


            Case "PAB_PRO_OPER.rpt"
                Obj_oRpt.SetParameterValue(0, Obj_Reporte.getCodigoServicio) 'el codigo de servicio es utilizado en reemplazo del codigo de solicitud de pabellon
                Obj_oRpt.SetParameterValue(1, 1) 'el codigo de servicio es utilizado en reemplazo del codigo de solicitud de pabellon

            Case "RPT_Interconsulta.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_ReporteInterconsulta).getCodigoServicio)
                Obj_oRpt.SetParameterValue(1, CType(Obj_Reporte, CLS_ReporteInterconsulta).getCodigoProfesional)
                Obj_oRpt.SetParameterValue(2, CType(Obj_Reporte, CLS_ReporteInterconsulta).getHoraCitacion)
                Obj_oRpt.SetParameterValue(3, CType(Obj_Reporte, CLS_ReporteInterconsulta).getCorrelativoHora)
                Obj_oRpt.SetParameterValue(4, CType(Obj_Reporte, CLS_ReporteInterconsulta).getFechaCitacion)
                Obj_oRpt.SetParameterValue(5, CType(Obj_Reporte, CLS_ReporteInterconsulta).getNuevoControl)
                Obj_oRpt.SetParameterValue(6, CType(Obj_Reporte, CLS_ReporteInterconsulta).getNumeroPaciente)
                Obj_oRpt.SetParameterValue(7, 1)

            Case "RPT_Comprobante_Recepcion_Pabellon.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_ReporteSolicitudPabellon).getnumeroPaciente)
                Obj_oRpt.SetParameterValue(1, CType(Obj_Reporte, CLS_ReporteSolicitudPabellon).getespecialidad)
                Obj_oRpt.SetParameterValue(2, CType(Obj_Reporte, CLS_ReporteSolicitudPabellon).getrutMedico)
                Obj_oRpt.SetParameterValue(3, CType(Obj_Reporte, CLS_ReporteSolicitudPabellon).getfechaSolicitud)
                Obj_oRpt.DataDefinition.FormulaFields("diagnostico").Text = "'" & CType(Obj_Reporte, CLS_ReporteSolicitudPabellon).getdiagnostico & "'"
                If Me.PacienteGes.Trim.Equals("") Then
                    Obj_oRpt.SetParameterValue(4, 1)
                Else
                    Obj_oRpt.SetParameterValue(4, 2)
                End If
                Obj_oRpt.DataDefinition.FormulaFields("esGes").Text = "'" & Me.PacienteGes & "'"
            Case "PABSOLICITUDIII.rpt"
                Obj_oRpt.SetParameterValue(0, CType(Obj_Reporte, CLS_ReporteSolicitudPabellon).getnumeroPaciente)
                Obj_oRpt.SetParameterValue(1, CType(Obj_Reporte, CLS_ReporteSolicitudPabellon).getespecialidad)
                Obj_oRpt.SetParameterValue(2, CType(Obj_Reporte, CLS_ReporteSolicitudPabellon).getrutMedico)
                Obj_oRpt.SetParameterValue(3, CType(Obj_Reporte, CLS_ReporteSolicitudPabellon).getfechaSolicitud)
                Obj_oRpt.DataDefinition.FormulaFields("diagnostico").Text = "'" & CType(Obj_Reporte, CLS_ReporteSolicitudPabellon).getdiagnostico & "'"
                If Me.PacienteGes.Trim.Equals("") Then
                    Obj_oRpt.SetParameterValue(4, 1)
                Else
                    Obj_oRpt.SetParameterValue(4, 2)
                End If
                Obj_oRpt.DataDefinition.FormulaFields("esGes").Text = "'" & Me.PacienteGes & "'"

            Case "RPT_ConsultarNominas.rpt"
                Obj_oRpt.SetParameterValue(0, Obj_Reporte.getTitulo)
                Obj_oRpt.SetParameterValue(1, Obj_Reporte.getFecha_Inicio)
                Obj_oRpt.SetParameterValue(2, Obj_Reporte.getFecha_Final)
                Obj_oRpt.SetParameterValue(3, 1)

            Case "RPT_Indicaciones_Hospitalizacion.rpt"
                Obj_oRpt.SetParameterValue(0, 1)
                Obj_oRpt.DataDefinition.FormulaFields("Especialidad").Text = "'" & Obj_Reporte.getTitulo & "'"



        End Select
    End Sub

    Public Sub Seleccionador_Datos_Envio(ByVal List_Obj_Reporte As List(Of CLS_Reporte), ByVal Obj_oRpt As cr.ReportDocument)
        Dim Obj_Reporte As CLS_Reporte
        Obj_Reporte = List_Obj_Reporte.Item(0)
        Dim cantidadLista As Integer
        cantidadLista = List_Obj_Reporte.Count
        List_Obj_Reporte.RemoveAt(0)
        Select Case Obj_Reporte.getNombre
            Case "ResultadoOmega.rpt"

        End Select

    End Sub


End Class
