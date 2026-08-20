Public Class FRM_AccTrab
    Private numPaciente As Integer
    Private numForm As String
    Private nroAccidente As Integer
    Private observacion As String
    Private controlador As CLS_Controlador

    Sub New(_numPaciente As Integer, _numForm As String, _controlador As CLS_Controlador, _observacion As String)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        numPaciente = _numPaciente
        numForm = _numForm
        controlador = _controlador
        observacion = _observacion
    End Sub

    Private Sub FRM_AccTrab_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        ACC_Ocasion1.Checked = True
        ACC_HoraAccidente.Text = "00:00"
        ACC_FechaAccidente.Text = controlador.getDau.obtFechaSolic
        controlador.LlenarCombo(CLS_Combo.tipoCombo.agenteCausal, Nothing, TAB_AgeCausa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.diasSemana, Nothing, CbACC_DiaGlosa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.mecanismos, Nothing, CbACC_MecanismoGlosa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.region, Nothing, TAB_Region_Glosa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.ocupaciones, Nothing, CbACC_OcupacionGlosa)

        Dim accidente As CLS_AccidenteTrabajo = controlador.cargaDetalleAccidenteTrabajo(numPaciente, numForm)
        nroAccidente = accidente.obtNroAccidente
        If nroAccidente <> 0 Then
            ACC_RutEmp.Text = accidente.obtRutEmp
            ACC_NombreEmp.Text = accidente.obtNombreEmp
            ACC_Ubicacion.Text = accidente.obtUbicacion
            ACC_FechaAccidente.Text = accidente.obtFechaAccidente
            ACC_HoraAccidente.Text = accidente.obtHoraAccidente
            ACC_Calle.Text = accidente.obtDireccion
            ACC_Fono.Text = accidente.obtFono
            txt_giroEmpresa.Text = accidente.obtGiroEmpresa
            If Trim(accidente.obtOcupacion) <> "" Then CbACC_OcupacionGlosa.SelectedValue = accidente.obtOcupacion
            If Trim(accidente.obtAgeCausa) <> "" Then TAB_AgeCausa.SelectedValue = accidente.obtAgeCausa
            If Trim(accidente.obtMecanismo) <> "" Then CbACC_MecanismoGlosa.SelectedValue = accidente.obtMecanismo
            If Trim(accidente.obtDia) <> "" Then CbACC_DiaGlosa.SelectedValue = accidente.obtDia
            If Trim(accidente.obtRegionCodigo) <> "" Then TAB_Region_Glosa.SelectedValue = accidente.obtRegionCodigo
            If Trim(accidente.obtCiudadCodigo) <> "" Then TAB_Ciudad_Glosa.SelectedValue = accidente.obtCiudadCodigo
            If Trim(accidente.obtComunaCodigo) <> "" Then TAB_Comuna_Glosa.SelectedValue = accidente.obtComunaCodigo
            If Trim(accidente.obtOcasion) = "1" Then 'En el trayecto
                ACC_Ocasion1.Checked = True
            Else
                ACC_Ocasion2.Checked = True
            End If

        End If
    End Sub

    Private Sub Cmd_Cerrar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Cerrar.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

    Private Sub Cmd_Limpiar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Limpiar.Click
        TAB_AgeCausa.SelectedIndex = -1
        CbACC_DiaGlosa.SelectedIndex = -1
        CbACC_MecanismoGlosa.SelectedIndex = -1
        ACC_RutEmp.Text = ""
        ACC_NombreEmp.Text = ""
        ACC_Ubicacion.Text = ""
        TAB_Region_Glosa.SelectedIndex = -1
        TAB_Ciudad_Glosa.SelectedIndex = -1
        TAB_Comuna_Glosa.SelectedIndex = -1
        ACC_Calle.Text = ""
        ACC_Numero.Text = ""
        ACC_Fono.Text = ""
        txt_giroEmpresa.Text = ""
    End Sub

    Private Sub Cmd_Grabar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Grabar.Click
        If CbACC_OcupacionGlosa.Text = "" Then
            MsgBox("¡Debe ingresar ocupacion u actividad del paciente!", 16, "Grabación del DAU")
            Exit Sub
        End If
        If ACC_RutEmp.Text = "" Or ACC_NombreEmp.Text = "" Then
            MsgBox("¡Debe ingresar rut o nombre de la empresa!", 16, "Grabación del DAU")
            Exit Sub
        End If
        If ACC_HoraAccidente.Text = "00:00" Then
            MsgBox("¡Debe ingresar hora del accidente!", 16, "Grabación del DAU")
            Exit Sub
        End If


        If nroAccidente = 0 Then
            nroAccidente = controlador.generaNuevoNumeroAccidente()
        End If

        Dim direccion As String = Trim(ACC_Calle.Text) + " " + Trim(ACC_Numero.Text)
        Dim claseAccidente As String = "02" 'TRABAJO
        Dim asociaAcc As Integer = 1 'Viene de Unidad de Emergencia
        Dim ocasion As String = ""

        If ACC_Ocasion1.Checked Then
            ocasion = "1"
        End If
        If ACC_Ocasion2.Checked Then
            ocasion = "2"
        End If

        Dim estado As String = controlador.grabaDetalleAccidenteTrabajo(numPaciente, numForm, asociaAcc, claseAccidente, nroAccidente, ACC_FechaAccidente.Text,
                                                                                      ACC_HoraAccidente.Text, ocasion, CbACC_OcupacionGlosa.SelectedValue, ACC_RutEmp.Text,
                                                                                      ACC_NombreEmp.Text, CbACC_MecanismoGlosa.SelectedValue, CbACC_DiaGlosa.SelectedValue,
                                                                                      TAB_Region_Glosa.SelectedValue, TAB_Ciudad_Glosa.SelectedValue, TAB_Comuna_Glosa.SelectedValue,
                                                                                      ACC_Ubicacion.Text, TAB_AgeCausa.SelectedValue, ACC_Fono.Text, direccion, txt_giroEmpresa.Text, observacion)
        Select Case Trim(estado)
            Case "1"
                MsgBox("Datos Grabados", 48, "Grabacion")
                controlador.Cerrar_Formulario(Me)
                Exit Sub
            Case "2"
                MsgBox("Problemas al grabar Detalle de accidente de Trabajo" + Chr(10) + Chr(13) + "¡¡ Reintente !!")
                Exit Sub
            Case "3"
                MsgBox("Nro de Accidente No Valido" + Chr(10) + Chr(13) + "¡¡ Verifique Datos del Accidente y Reintente !!")
                Exit Sub
        End Select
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

End Class