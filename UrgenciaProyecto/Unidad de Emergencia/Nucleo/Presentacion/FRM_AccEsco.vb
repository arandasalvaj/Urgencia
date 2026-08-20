Public Class FRM_AccEsco
    Private numPaciente As Integer
    Private numForm As String
    Private nroAccidente As Integer
    Private controlador As CLS_Controlador

    Sub New(_numPaciente As Integer, _numForm As String, _controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        numPaciente = _numPaciente
        numForm = _numForm
        controlador = _controlador
    End Sub
   
    Private Sub FRM_AccEsco_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        ACC_FechaAccidente.Text = tiempo.getFecha
        ACC_HoraAccidente.Text = "00:00"
        controlador.LlenarCombo(CLS_Combo.tipoCombo.agenteCausal, Nothing, TAB_AgeCausaGlosa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.diasSemana, Nothing, CbACC_DiaGlosa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.mecanismos, Nothing, CbACC_MecanismoGlosa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.colegios, Nothing, TAB_ColegioGlosa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.tipoEstablecimiento, Nothing, cmb_tipoEstablecimiento)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.curso, Nothing, TAB_CursoGlosa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.jornada, Nothing, TAB_JornadaGlosa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.region, Nothing, TAB_Region_Glosa)
        'GV_TAB_TipoFormuCodigo = "04"
        'GV_asociaacc = "1"
        Dim accidente As CLS_AccidenteEscolar = controlador.cargaDetalleAccidenteEscolar(numPaciente, numForm)
        nroAccidente = accidente.obtNroAccidente
        If nroAccidente <> 0 Then
            ACC_RutEmp.Text = accidente.obtRutEmp
            ACC_NombreEmp.Text = accidente.obtNombreEmp
            ACC_Ubicacion.Text = accidente.obtUbicacion
            ACC_FechaAccidente.Text = accidente.obtFechaAccidente
            ACC_HoraAccidente.Text = accidente.obtHoraAccidente
            ACC_Observacion.Text = accidente.obtObservacion
            If Trim(accidente.obtAgeCausa) <> "" Then TAB_AgeCausaGlosa.SelectedValue = accidente.obtAgeCausa 'Call Decode_TAB_AgeCausaGlosa()
            If Trim(accidente.obtMecanismo) <> "" Then CbACC_MecanismoGlosa.SelectedValue = accidente.obtMecanismo 'Call Decode_CbACC_MecanismoGlosa()
            If Trim(accidente.obtColegioCodigo) <> "" Then TAB_ColegioGlosa.SelectedValue = accidente.obtColegioCodigo 'Call Decode_TAB_ColegioGlosa()
            If Trim(accidente.obtCursoCodigo) <> "" Then TAB_CursoGlosa.SelectedValue = accidente.obtCursoCodigo 'Call Decode_TAB_CursoGlosa()
            If Trim(accidente.obtJornadaCodigo) <> "" Then TAB_JornadaGlosa.SelectedValue = accidente.obtJornadaCodigo 'Call Decode_TAB_JornadaGlosa()
            If Trim(accidente.obtDia) <> "" Then CbACC_DiaGlosa.SelectedValue = accidente.obtDia 'Call Decode_CbACC_DiaGlosa()
            If Trim(accidente.obtRegionCodigo) <> "" Then TAB_Region_Glosa.SelectedValue = accidente.obtRegionCodigo 'Call Decode_TAB_Region_Glosa()
            If Trim(accidente.obtCiudadCodigo) <> "" Then TAB_Ciudad_Glosa.SelectedValue = accidente.obtCiudadCodigo
            If Trim(accidente.obtComunaCodigo) <> "" Then TAB_Comuna_Glosa.SelectedValue = accidente.obtComunaCodigo
            If Trim(accidente.obtTipoEstablecimientoCodigo) <> "" Then cmb_tipoEstablecimiento.SelectedValue = accidente.obtTipoEstablecimientoCodigo 'Call Decode_CodTipoEstablecimiento()
            If Trim(accidente.obtEstablecimientoCodigo) <> "" Then cmb_establecimiento.SelectedValue = accidente.obtEstablecimientoCodigo 'Call Decode_CodEstablecimiento()
            If accidente.obtOcasion = "1" Then ACC_Ocasion1.Checked = True
            If accidente.obtOcasion = "2" Then ACC_Ocasion2.Checked = True
            If accidente.obtOcasion = "3" Then ACC_Ocasion3.Checked = True
        End If
    End Sub

    Private Sub cmb_tipoEstablecimiento_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles cmb_tipoEstablecimiento.SelectedIndexChanged
        cmb_establecimiento.DataSource = Nothing
        Try
            Dim param As List(Of String) = New List(Of String)
            param.Add(cmb_tipoEstablecimiento.SelectedValue)
            controlador.LlenarCombo(CLS_Combo.tipoCombo.establecimiento, param, cmb_establecimiento)
        Catch ex As Exception
        End Try
    End Sub

    Private Sub btn_AgregarEstablecimientos_Click(sender As System.Object, e As System.EventArgs) Handles btn_AgregarEstablecimientos.Click
        Dim agregarEstablecimiento As FRM_AgregarEstablecimiento = New FRM_AgregarEstablecimiento(cmb_tipoEstablecimiento.SelectedValue, controlador)
        CLS_Controlador.Abrir_Formulario(agregarEstablecimiento, True)
    End Sub

    Private Sub TAB_Region_Glosa_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles TAB_Region_Glosa.SelectedIndexChanged
        TAB_Ciudad_Glosa.DataSource = Nothing
        TAB_Comuna_Glosa.DataSource = Nothing
        Try
            Dim param As List(Of String) = New List(Of String)
            param.Add(TAB_Region_Glosa.SelectedValue)
            controlador.LlenarCombo(CLS_Combo.tipoCombo.ciudad, param, TAB_Ciudad_Glosa)
        Catch ex As Exception
        End Try
    End Sub

    Private Sub TAB_Ciudad_Glosa_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles TAB_Ciudad_Glosa.SelectedIndexChanged
        TAB_Comuna_Glosa.DataSource = Nothing
        Try
            Dim param As List(Of String) = New List(Of String)
            param.Add(TAB_Region_Glosa.SelectedValue)
            param.Add(TAB_Ciudad_Glosa.SelectedValue)
            controlador.LlenarCombo(CLS_Combo.tipoCombo.comuna, param, TAB_Comuna_Glosa)
        Catch ex As Exception
        End Try
    End Sub

    Private Sub Cmd_Cerrar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Cerrar.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

    Private Sub Cmd_Limpiar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Limpiar.Click
        TAB_AgeCausaGlosa.SelectedIndex = -1
        CbACC_DiaGlosa.SelectedIndex = -1
        CbACC_MecanismoGlosa.SelectedIndex = -1
        TAB_ColegioGlosa.SelectedIndex = -1
        TAB_CursoGlosa.SelectedIndex = -1
        TAB_JornadaGlosa.SelectedIndex = -1
        TAB_Region_Glosa.SelectedIndex = -1
        TAB_Ciudad_Glosa.SelectedIndex = -1
        TAB_Comuna_Glosa.SelectedIndex = -1
        ACC_RutEmp.Text = ""
        ACC_NombreEmp.Text = ""
        ACC_Ubicacion.Text = ""
        ACC_Observacion.Text = ""
        cmb_establecimiento.SelectedIndex = -1
        cmb_tipoEstablecimiento.SelectedIndex = -1
    End Sub

    Private Sub Cmd_Grabar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Grabar.Click
        If cmb_establecimiento.Text = "" Then
            MsgBox("¡Debe ingresar nombre del establecimiento!", 16, "Grabación del DAU")
            Exit Sub
        End If
        If cmb_establecimiento.Text = "" Then
            MsgBox("¡Debe ingresar Curso del paciente!", 16, "Grabación del DAU")
            Exit Sub
        End If

        If nroAccidente = 0 Then
            nroAccidente = controlador.generaNuevoNumeroAccidente()
        End If

        'accidente.obtQuienLlama = "2"

        Dim asociaAcc As Integer = 1 'Viene de Urgencia
        Dim claseAccidente As String = "03" ' ACCIDENTE ESCOLAR
        Dim ocasion As String = ""

        If ACC_Ocasion1.Checked Then
            ocasion = "1"
        End If
        If ACC_Ocasion2.Checked Then
            ocasion = "2"
        End If
        If ACC_Ocasion3.Checked Then
            ocasion = "3"
        End If
        Dim estado As String = controlador.grabaDetalleAccidenteEscolar(numPaciente, numForm, asociaAcc, claseAccidente, nroAccidente, ocasion, ACC_RutEmp.Text, _
                                                                                      ACC_NombreEmp.Text, CbACC_MecanismoGlosa.SelectedValue, CbACC_DiaGlosa.SelectedValue, _
                                                                                      TAB_Region_Glosa.SelectedValue, TAB_Ciudad_Glosa.SelectedValue, TAB_Comuna_Glosa.SelectedValue, _
                                                                                      ACC_Ubicacion.Text, ACC_Observacion.Text, TAB_AgeCausaGlosa.SelectedValue, ACC_FechaAccidente.Text, _
                                                                                      ACC_HoraAccidente.Text, TAB_ColegioGlosa.SelectedValue, TAB_CursoGlosa.SelectedValue, _
                                                                                      TAB_JornadaGlosa.SelectedValue, cmb_establecimiento.SelectedValue)

        Select Case Trim(estado)
            Case "1"
                MsgBox("Datos Grabados", 48, "Grabacion")
                controlador.Cerrar_Formulario(Me)
                Exit Sub
            Case "0"
                MsgBox("Problemas al grabar Detalle de accidente Escolar" + Chr(10) + Chr(13) + "¡¡ Reintente !!")
                Exit Sub
            Case "3"
                MsgBox("Nro de Accidente No Valido" + Chr(10) + Chr(13) + "¡¡ Verifique Datos del Accidente y Reintente !!")
                Exit Sub
        End Select
    End Sub

    

    
End Class