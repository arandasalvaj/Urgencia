Imports Solicitario.Clases.Compartido
Imports Solicitario.Clases_Generales
Public Class Pabellon
    Private tipo As String
    Private nPac As Integer
    Private rutProfesional As String
    Private servicio As String
    Private fechaAtencion As DateTime
    Private nEstad As Double
    Public interfaz As CLS_Interface

    Public Sub cargarData(ByVal tipo As String,
                          ByVal rutProfesional As String,
                          ByVal numeroPaciente As Integer,
                          ByVal esGes As Boolean?,
                          Optional ByVal servicio As String = Nothing,
                          Optional ByVal fechaAtencion As DateTime = Nothing,
                          Optional ByVal nEstad As Double = 0)
        interfaz.LlenarCombo(ClsCombo.Tipocombo.Anestesia, Me.cmb_Anestesia)
        interfaz.LlenarCombo(ClsCombo.Tipocombo.Medico, Me.cmb_Cirujano)
        interfaz.LlenarCombo(ClsCombo.Tipocombo.Medico, Me.cmb_Ayudante)
        Me.fechaAtencion = fechaAtencion
        Me.tipo = tipo
        Me.nPac = numeroPaciente
        Me.rutProfesional = rutProfesional
        Me.servicio = servicio
        Me.nEstad = nEstad
        If esGes IsNot Nothing Then
            If esGes Then
                Me.rbPabellonEsGesSi.Checked = True
            Else
                Me.rbPabellonEsGesNo.Checked = True
            End If
        End If
        Select Case Me.tipo
            Case "A"
                Me.bnIndice.Visible = False
                Dim solicitudPabellon As CLS_SolicitudPabellon = interfaz.getSolicitudPabellonDelPaciente(numeroPaciente,
                                                                                                          servicio,
                                                                                                          rutProfesional,
                                                                                                          fechaAtencion)
                Me.showSolicitud(solicitudPabellon)
            Case "C"
                Me.bnIndice.Visible = True
                reloadHospitalizado()
        End Select
    End Sub

    Private Sub reloadHospitalizado()
        Dim lista As List(Of CLS_SolicitudPabellon) = interfaz.getSolicitudPabellonDelPacienteCerrada(Me.nPac, Me.nEstad)
        lista.Add(Nothing)
        Me.BindingSource1 = Nothing
        Me.BindingSource1 = New BindingSource(lista, Nothing)
        Me.bnIndice.BindingSource = Me.BindingSource1
        Me.BindingNavigatorMoveLastItem.PerformClick()
    End Sub

    Private Sub BtnBuscar1_controlClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnBuscar1.controlClick
        Dim frm As New FRM_BuscarRegistro("CIE10")
        frm.ShowDialog(Me)
        If frm.returnValue IsNot Nothing Then
            Dim temp As KeyValuePair(Of String, String) = frm.returnValue
            Me.cargarCodigoCie10(frm.returnValue.Value.Key, frm.returnValue.Value.Value)
        End If
    End Sub

    Private Sub BtnBuscarIntervencionPpal_controlClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnBuscarIntervencionPpal.controlClick, BtnBuscarIntervencion1.controlClick, BtnBuscarIntervencion2.controlClick
        Dim frm As New FRM_BuscarRegistro("INTERVENCIONES")
        frm.ShowDialog(Me)
        If frm.returnValue IsNot Nothing Then
            Me.cargarCodigoFonasa(frm.returnValue.Value.Key.Trim, frm.returnValue.Value.Value.Trim, CType(CType(sender, Control).Parent, UserControl).Parent)
        End If
    End Sub

    Private Sub Txt_CodigoFonasa_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Txt_CodigoFonasa.TextChanged, Txt_CodigoFonasa_2.TextChanged, Txt_CodigoFonasa_3.TextChanged
        For Each ctrl As Control In CType(sender, Control).Parent.Controls
            Select Case ctrl.Tag
                Case "nombre"
                    CType(ctrl, TextBox).Text = ""
                Case "extremidad"
                    ctrl.Visible = False
                Case "plano"
                    ctrl.Visible = False
                Case Else
                    'Return
            End Select
        Next
    End Sub

    Private Sub Txt_CodigoFonasa_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Txt_CodigoFonasa.KeyDown, Txt_CodigoFonasa_2.KeyDown, Txt_CodigoFonasa_3.KeyDown
        If e.KeyCode = Keys.Enter Then
            Dim posiblesNombres As List(Of KeyValuePair(Of String, String)) = interfaz.getPrestacionesSmart(CType(sender, TextBox).Text)
            If posiblesNombres.Count = 1 Then
                Me.cargarCodigoFonasa(CType(sender, TextBox).Text, posiblesNombres(0).Value, CType(sender, Control).Parent)
            End If
        End If
    End Sub

    Private Sub cargarCodigoFonasa(ByVal codigo As String, ByVal nombre As String, ByVal controlPadre As Control)
        For Each ctrl As Control In controlPadre.Controls
            Select Case ctrl.Tag
                Case "codigo"
                    CType(ctrl, TextBox).Text = codigo
                Case "nombre"
                    CType(ctrl, TextBox).Text = nombre
                Case "extremidad"
                    ctrl.Visible = interfaz.ValidaExtremidad(codigo).Trim.Equals("S")
                    CType(ctrl, ComboBox).DataSource = Nothing
                    Try
                        CType(ctrl, ComboBox).DataSource = New BindingSource(interfaz.getExtremidadPrestacion(codigo), Nothing)
                        CType(ctrl, ComboBox).DisplayMember = "Value"
                        CType(ctrl, ComboBox).ValueMember = "Key"
                    Catch ex As Exception

                    End Try
                Case "plano"
                    ctrl.Visible = interfaz.ValidaLateralidad(codigo).Trim.Equals("S")
                    CType(ctrl, ComboBox).DataSource = Nothing
                    Try
                        CType(ctrl, ComboBox).DataSource = New BindingSource(interfaz.getPlanoPrestacion(codigo), Nothing)
                        CType(ctrl, ComboBox).DisplayMember = "Value"
                        CType(ctrl, ComboBox).ValueMember = "Key"
                    Catch ex As Exception

                    End Try
                Case Else
                    'Return
            End Select
        Next
    End Sub

    Private Sub cargarCodigoCie10(ByVal id As String, ByVal nombre As String)
        Me.txtCie10CodPab.Text = id
        Me.txtDiagnosticoCie10Pab.Text = nombre
    End Sub

    Private Sub txtCie10CodPab_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCie10CodPab.TextChanged
        Me.txtDiagnosticoCie10Pab.Text = ""
    End Sub

    Private Sub txtCie10CodPab_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCie10CodPab.KeyDown
        If e.KeyCode = Keys.Enter Then
            Dim posiblesNombres As List(Of KeyValuePair(Of String, String)) = interfaz.getSearchCie10(CType(sender, TextBox).Text)
            If posiblesNombres.Count = 1 Then
                Me.cargarCodigoCie10(CType(sender, TextBox).Text.Trim, posiblesNombres(0).Value.Trim)
            End If
        End If
    End Sub

    Private Sub showSolicitud(ByVal solicitud As CLS_SolicitudPabellon)
        If solicitud Is Nothing Then
            Me.txtCie10CodPab.Text = ""
            Me.Txt_CodigoFonasa.Text = ""
            Me.Txt_CodigoFonasa_2.Text = ""
            Me.Txt_CodigoFonasa_3.Text = ""
            Me.Txt_Observaciones.Text = ""
            Me.txtNecesidadesEspeciales.Text = ""
            Me.cmb_Anestesia.SelectedIndex = -1
            Me.cmb_Cirujano.SelectedIndex = -1
            Me.cmb_Ayudante.SelectedIndex = -1
            Me.dtp_FechaSol.Value = DateTime.Now
            Me.Txt_Hora.Text = ""
            Me.rbPabellonEsOncologicoSi.Checked = False
            Me.rbPabellonEsOncologicoNo.Checked = False
            Me.txtNecesidadesEspeciales.Text = ""
        Else
            Me.txtCie10CodPab.Text = solicitud.diagnostico
            Me.Txt_CodigoFonasa.Text = solicitud.get_Codigo_Interv
            Me.Txt_CodigoFonasa_2.Text = solicitud.get_Codigo_Interv2
            Me.Txt_CodigoFonasa_3.Text = solicitud.get_Codigo_Interv3
            Me.Txt_Observaciones.Text = solicitud.get_Detalle_Interv
            Me.txtNecesidadesEspeciales.Text = ""
            Me.cmb_Anestesia.SelectedValue = solicitud.get_Codigo_Anest
            Me.cmb_Cirujano.SelectedValue = solicitud.get_Codigo_Cirujano
            Me.cmb_Ayudante.SelectedValue = solicitud.get_Codigo_PrimAyudante
            Me.dtp_FechaSol.Value = solicitud.get_Fecha_Pabellon
            Me.Txt_Hora.Text = solicitud.get_Hora_Pabellon
            Me.rbPabellonEsOncologicoSi.Checked = solicitud.esOnco
            Me.rbPabellonEsOncologicoNo.Checked = Not solicitud.esOnco
            Me.txtNecesidadesEspeciales.Text = solicitud.necesidadEspecial

            Me.performEnterToall()

            If Me.cmbPlano.Visible Then
                Me.cmbPlano.SelectedValue = solicitud.plano1
            End If

            If Me.cmbPlano2.Visible Then
                Me.cmbPlano.SelectedValue = solicitud.plano2
            End If

            If Me.cmbPlano3.Visible Then
                Me.cmbPlano.SelectedValue = solicitud.plano3
            End If

            If Me.cmbExtremidad.Visible Then
                Me.cmbExtremidad.SelectedValue = solicitud.extremidad1
            End If

            If Me.cmbExtremidad2.Visible Then
                Me.cmbExtremidad.SelectedValue = solicitud.extremidad2
            End If

            If Me.cmbExtremidad3.Visible Then
                Me.cmbExtremidad.SelectedValue = solicitud.extremidad3
            End If

            If solicitud.esGes IsNot Nothing Then
                Me.rbPabellonEsGesSi.Checked = solicitud.esGes
                Me.rbPabellonEsGesNo.Checked = Not solicitud.esGes
            End If
        End If
    End Sub

    Private Sub performEnterToall()
        Me.txtCie10CodPab_KeyDown(Me.txtCie10CodPab, New KeyEventArgs(Keys.Enter))
        Me.Txt_CodigoFonasa_KeyDown(Me.Txt_CodigoFonasa, New KeyEventArgs(Keys.Enter))
        Me.Txt_CodigoFonasa_KeyDown(Me.Txt_CodigoFonasa_2, New KeyEventArgs(Keys.Enter))
        Me.Txt_CodigoFonasa_KeyDown(Me.Txt_CodigoFonasa_3, New KeyEventArgs(Keys.Enter))
    End Sub

    Private Sub btnGrabar_controlClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGrabar.controlClick
        Dim solicitud As CLS_SolicitudPabellon = BindingSource1.Current
        If solicitud IsNot Nothing Then
            Me.fechaAtencion = solicitud.fechaSolicitud
        Else
            fechaAtencion = interfaz.getNow
        End If
        If interfaz.getNombreEstablecimiento.Trim = "Hospital Regional de Antofagasta" Then
            If interfaz.getLock(Me.fechaAtencion) Then
                MsgBox("ERROR: Esta solicitud no puede ser grabada. Ha pasado su periodo de edición.", MsgBoxStyle.OkOnly, "UNIDAD EMERGENCIA")
                Return
            End If
            If Me.txtDiagnosticoCie10Pab.Text.Trim = "" Then
                MsgBox("ERROR: Debe indicar Diagnostico", MsgBoxStyle.OkOnly, "UNIDAD EMERGENCIA")
                Return
            End If
        End If

        If Txt_CodigoFonasa.Text = "" Then
            MessageBox.Show("Error Debe Indicar Prestacion Fonasa !!!", "UNIDAD EMERGENCIA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        If (Not Me.rbPabellonEsOncologicoSi.Checked) And (Not Me.rbPabellonEsOncologicoNo.Checked) Then
            MessageBox.Show("Debe indicar si la prestación es o no oncologica", "UNIDAD EMERGENCIA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        If (Not Me.rbPabellonEsGesSi.Checked) And (Not Me.rbPabellonEsGesNo.Checked) Then
            MessageBox.Show("Debe indicar si la prestación es o no Ges", "UNIDAD EMERGENCIA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        Select Case Me.tipo
            Case "A"
                Me.guardarSolicitudPabellon()
            Case "C"
                Me.guardarSolicitudPabellonHospitalizado()
        End Select

        MsgBox("Grabado con éxito", MsgBoxStyle.OkOnly, "UNIDAD EMERGENCIA")
    End Sub

    Private Sub guardarSolicitudPabellon()
        Try
            Dim _valida As String

            Dim esOncologico As Boolean = Me.rbPabellonEsOncologicoSi.Checked
            Dim esGes As Boolean = Me.rbPabellonEsGesSi.Checked

            Dim plano1 As String = ""
            Dim plano2 As String = ""
            Dim plano3 As String = ""
            If Me.cmbPlano.Visible Then
                plano1 = Me.cmbPlano.SelectedValue
            End If
            If Me.cmbPlano2.Visible Then
                plano2 = Me.cmbPlano2.SelectedValue
            End If
            If Me.cmbPlano3.Visible Then
                plano3 = Me.cmbPlano3.SelectedValue
            End If

            Dim extremidad1 As String = ""
            Dim extremidad2 As String = ""
            Dim extremidad3 As String = ""
            If Me.cmbExtremidad.Visible Then
                extremidad1 = Me.cmbExtremidad.SelectedValue
            End If

            If Me.cmbExtremidad2.Visible Then
                extremidad2 = Me.cmbExtremidad2.SelectedValue
            End If

            If Me.cmbExtremidad3.Visible Then
                extremidad3 = Me.cmbExtremidad3.SelectedValue
            End If

            Dim listaProcedimientosListaEspera As New List(Of String)
            Dim listaPlanoListaEspera As New List(Of String)
            Dim listaProcedimientoId As New List(Of Integer)
            Dim listaExtremidadListaEspera As New List(Of String)
            Dim solicitudPabellon As CLS_SolicitudPabellon = interfaz.getSolicitudPabellonDelPaciente(Me.nPac,
                                                                                                          Me.servicio,
                                                                                                          Me.rutProfesional,
                                                                                                          Me.fechaAtencion)
            If Not solicitudPabellon Is Nothing Then
                interfaz.eliminarSolicitudPabellon(Me.nPac, Me.servicio, Me.rutProfesional, Me.fechaAtencion, solicitudPabellon)
            End If
            If interfaz.getNombreEstablecimiento.Trim = "Hospital Regional de Antofagasta" Then

                If interfaz.pabellonDebeRegistrarListaEspera(Txt_CodigoFonasa.Text, Me.nPac).Equals("S") Then
                    listaProcedimientosListaEspera.Add(Txt_CodigoFonasa.Text)
                    listaPlanoListaEspera.Add(plano1)
                    listaExtremidadListaEspera.Add(extremidad1)
                    listaProcedimientoId.Add(1)
                End If
            End If

            Dim estadia1 As Double = -1
            Dim estadia2 As Double = -1
            Dim estadia3 As Double = -1
            Dim idListaEspera As Int64? = Nothing
            Dim codigoCie10Ppal As String = Me.txtCie10CodPab.Text
            If interfaz.getNombreEstablecimiento.Trim = "Hospital Regional de Antofagasta" Then
                If listaProcedimientosListaEspera.Count <> 0 Then
                    For i As Integer = 1 To listaProcedimientosListaEspera.Count
                        Dim idProcedimientoSolicitado = listaProcedimientoId(i - 1)
                        Dim codigo As String = listaProcedimientosListaEspera(i - 1)
                        Dim plano As String = listaPlanoListaEspera(i - 1)
                        Dim extremidad As String = listaExtremidadListaEspera(i - 1)
                        Dim estadia = Nothing
                        'Dim estadia As Double = interfaz.grabarPreHospi(Me.nPac _
                        '                           , "0" _
                        '                           , Me.fechaAtencion.AddDays(i - 1).ToString("dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture) _
                        '                           , "4" _
                        '                           , Me.servicio _
                        '                           , "" _
                        '                           , "10" _
                        '                           , "7" _
                        '                           , "S" _
                        '                           , "C" _
                        '                           , Me.fechaAtencion.AddDays(i - 1).ToString("dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture) _
                        '                           , "0" _
                        '                           , Me.fechaAtencion.AddDays(i - 1).ToString("dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture) _
                        '                           , "" _
                        '                           , "N" _
                        '                           , "0" _
                        '                           , Me.rutProfesional _
                        '                           , "" _
                        '                           , Me.rutProfesional _
                        '                           , "" _
                        '                           , "" _
                        '                           , interfaz.getUsuario().usuario _
                        '                           , "" _
                        '                           , "" _
                        '                           , "0")
                        idListaEspera = interfaz.grabarLE(Me.nPac, Me.fechaAtencion.AddDays(i - 1).ToString("dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture),
                                          estadia, extremidad, plano, If(esGes, "S", Nothing), codigoCie10Ppal, Me.servicio)
                        'interfaz.grabarDiagnosticoLE(codigoCie10Ppal, Me.fechaAtencion.AddDays(i - 1).ToString("dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture) _
                        '                             , "01", Me.nPac, estadia, interfaz.getUsuario().usuario)
                        'interfaz.AsociaDiagnosticoLE(nPac, codigoCie10Ppal, estadia)
                        interfaz.asociaPrestacionLE(nPac, codigo, estadia, esGes, esOncologico, idListaEspera)
                        Select Case idProcedimientoSolicitado
                            Case 1
                                estadia1 = estadia
                            Case 2
                                estadia2 = estadia
                            Case 3
                                estadia3 = estadia
                        End Select
                    Next
                End If
            End If

            _valida = interfaz.guardarSolicitudPabellon(idListaEspera, Me.nPac, Me.servicio, Me.rutProfesional, Me.fechaAtencion, Txt_CodigoFonasa.Text,
                                                        Me.Txt_Observaciones.Text, If(Me.cmb_Anestesia.SelectedValue, ""), If(Me.cmb_Cirujano.SelectedValue, ""),
                                                        If(Me.cmb_Ayudante.SelectedValue, ""), dtp_FechaSol.Text, Txt_Hora.Text, Txt_CodigoFonasa_2.Text,
                                                        Txt_CodigoFonasa_3.Text, plano1, plano2, plano3, extremidad1, extremidad2, extremidad3,
                                                        estadia1, estadia2, estadia3, codigoCie10Ppal, esOncologico, Me.txtNecesidadesEspeciales.Text,
                                                        Me.tipo, Me.rbPabellonEsGesSi.Checked)
            CLS_Validacion.ValidaRegistro(_valida)
            'BuscarSolicitudPabellon()
        Catch ex As Exception
            MsgBox("ERROR: " + ex.Message, MsgBoxStyle.Critical, "UNIDAD EMERGENCIA")
        End Try
    End Sub

    Private Sub guardarSolicitudPabellonHospitalizado()
        Dim solicitud As CLS_SolicitudPabellon = BindingSource1.Current
        Dim ide As Double
        If solicitud IsNot Nothing Then
            ide = solicitud.ide
            fechaAtencion = solicitud.fechaSolicitud
        Else
            ide = 0
            fechaAtencion = interfaz.getNow
        End If
        Me.servicio = ""
        interfaz.guardarSolicitudPabellon(-1, Me.nPac, Me.servicio, Me.rutProfesional, Me.fechaAtencion, Txt_CodigoFonasa.Text, Me.Txt_Observaciones.Text, If(Me.cmb_Anestesia.SelectedValue, ""), If(Me.cmb_Cirujano.SelectedValue, ""), If(Me.cmb_Ayudante.SelectedValue, ""), dtp_FechaSol.Value.ToString("dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture), Txt_Hora.Text, Txt_CodigoFonasa_2.Text, Txt_CodigoFonasa_3.Text,
                                                        Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, -1, -1, -1, Me.txtCie10CodPab.Text, Me.rbPabellonEsOncologicoSi.Checked, Me.txtNecesidadesEspeciales.Text, Me.tipo, Me.nEstad, ide)
        Me.reloadHospitalizado()
        Me.BindingNavigatorMovePreviousItem.PerformClick()
    End Sub

    Private Sub btnLimpiar_controlClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLimpiar.controlClick
        Me.showSolicitud(Nothing)
    End Sub

    Private Sub BindingSource1_CurrentItemChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingSource1.CurrentItemChanged
        Dim solicitud As CLS_SolicitudPabellon = BindingSource1.Current
        Me.showSolicitud(solicitud)
    End Sub

    Private Sub btnEliminar_controlClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEliminar.controlClick

    End Sub

    Private Sub btnImprimir_controlClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImprimir.controlClick
        Dim solicitud As CLS_SolicitudPabellon = Nothing
        If Me.tipo = "A" Then
            solicitud = interfaz.getSolicitudPabellonDelPaciente(Me.nPac, Me.servicio, Me.rutProfesional, Me.fechaAtencion)
        Else
            If Me.BindingSource1.Current IsNot Nothing Then
                solicitud = Me.BindingSource1.Current
            End If
        End If
        If solicitud IsNot Nothing Then
            Dim rpt As New PABSOLICITUDIII
            rpt.SetParameterValue(0, 1)
            rpt.SetParameterValue(1, solicitud.ide)
            rpt.SetParameterValue(2, solicitud.fechaSolicitud.Year)
            CLS_Reporte.Conexion_CrystalE(rpt, interfaz.getUsuario())
            CLS_Reporte.MostrarReporteE(rpt)
        End If
    End Sub

    Private Sub btnGrabar_Load(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub bnIndice_RefreshItems(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bnIndice.RefreshItems

    End Sub

    Private Sub BtnBuscar1_Load(sender As Object, e As EventArgs) Handles BtnBuscar1.Load

    End Sub



    Public Sub VestirSolicitudConAnterior(valores As Dictionary(Of Integer, String))
        cmb_Anestesia.SelectedValue = valores(11)
        cmb_Cirujano.SelectedValue = valores(13)
        cmb_Ayudante.SelectedValue = valores(15)
        txtCie10CodPab.Text = valores(24)
        txtDiagnosticoCie10Pab.Text = valores(23)
        Txt_CodigoFonasa.Text = valores(8)
        Txt_DescripcionFonasa.Text = valores(9)
        Txt_CodigoFonasa_2.Text = valores(19)
        Txt_DescripcionFonasa_2.Text = valores(20)
        Txt_CodigoFonasa_3.Text = valores(21)
        Txt_DescripcionFonasa_3.Text = valores(22)
        Txt_Observaciones.Text = valores(10)
        txtNecesidadesEspeciales.Text = valores(25)
    End Sub


End Class