Public Class FRM_AccTran
    Private numPaciente As Integer
    Private numFormu As String
    Private nroAccidente As Integer
    Private controlador As CLS_Controlador

    Sub New(_numPaciente As Integer, _numFormu As String, _controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        numPaciente = _numPaciente
        numFormu = _numFormu
        controlador = _controlador
    End Sub

    Private Sub FRM_AccTran_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        ACC_HoraAccidente.Text = "00:00"
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        ACC_FechaAccidente.Text = Trim(tiempo.getFecha)
        ACC_FechaParte.Text = Trim(tiempo.getFecha)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.involucrados, Nothing, CbACC_InvolucradoGlosa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.tipoAccidente, Nothing, CbACC_TipoAccidenteGlosa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.tipoVehiculo, Nothing, CbACC_TipoVehiculoGlosa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.seguro, Nothing, ACC_CIASegurosGlosa)
        Dim accidente As CLS_AccidenteTransito = controlador.cargaDetalleAccidenteTransito(numPaciente, numFormu)
        nroAccidente = accidente.obtNroAccidente
        If nroAccidente <> 0 Then
            ACC_RutPro.Text = accidente.obtRutPropietario
            ACC_NombrePro.Text = accidente.obtNombrePropietario
            ACC_ApellPaterPro.Text = accidente.obtApellPaterPropietario
            ACC_ApellMaterPro.Text = accidente.obtApellMaterPropietario
            ACC_RutCon.Text = accidente.obtRutConductor
            ACC_NombreCon.Text = accidente.obtNombreConductor
            ACC_ApellPaterCon.Text = accidente.obtApellPaterConductor
            ACC_ApellMaterCon.Text = accidente.obtApellMaterConductor
            ACC_NroPatente.Text = accidente.obtNroPatente
            ACC_NroParte.Text = accidente.obtNroParte
            ACC_FechaParte.Text = accidente.obtFechaParte
            ACC_Comisaria.Text = accidente.obtComisaria
            ACC_Ubicacion.Text = accidente.obtUbicacion
            ACC_CIASegurosGlosa.Text = accidente.obtSeguro
            ACC_NroPoliza.Text = accidente.obtNroPoliza
            ACC_VigenciaPoliza.Text = accidente.obtVigenciaPoliza
            ACC_FechaAccidente.Text = accidente.obtFechaAccidente
            ACC_HoraAccidente.Text = accidente.obtHoraAccidente
            If Trim(accidente.obtTipoAccidente) <> "" Then CbACC_TipoAccidenteGlosa.SelectedValue = accidente.obtTipoAccidente 'Call Decode_ACC_TipoAccidente()
            If Trim(accidente.obtTipoVehiculo) <> "" Then CbACC_TipoVehiculoGlosa.SelectedValue = accidente.obtTipoVehiculo 'Call Decode_ACC_TipoVehiculo()
            ' If Trim(GLB_ACC_ComSegurosCodigo) <> "" Then Call Decode_ACC_ComSegurosCodigo
            ' hay que modificar la tabla para que guarde el codigo y no la glosa
            ' una vezque esten traspasado los datos de la tabla de Accidentes

            If Trim(accidente.obtInvolucrado) <> "" Then CbACC_InvolucradoGlosa.SelectedValue = accidente.obtInvolucrado 'Call Decode_ACC_Involucrado()
        End If
    End Sub

    Private Sub Cmd_Cerrar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Cerrar.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

    Private Sub Cmd_Limpiar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Limpiar.Click
        ACC_NroPatente.Text = ""
        ACC_Ubicacion.Text = ""
        CbACC_InvolucradoGlosa.SelectedIndex = -1
        CbACC_TipoAccidenteGlosa.SelectedIndex = -1
        ACC_NroParte.Text = ""
        ACC_Comisaria.Text = ""
        CbACC_TipoVehiculoGlosa.SelectedIndex = -1
        ACC_CIASegurosGlosa.SelectedIndex = -1
        ACC_NroPoliza.Text = ""
        ACC_RutCon.Text = ""
        ACC_NombreCon.Text = ""
        ACC_ApellPaterCon.Text = ""
        ACC_ApellMaterCon.Text = ""
        ACC_RutPro.Text = ""
        ACC_NombrePro.Text = ""
        ACC_ApellPaterPro.Text = ""
        ACC_ApellMaterPro.Text = ""
    End Sub

    Private Sub Cmd_Grabar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Grabar.Click
        If Trim(ACC_NroPatente.Text) = "" Then
            MsgBox("Debe ingresar el No. de la Patente", 48, "Accidente de Tránsito")
            Exit Sub
        End If

        If nroAccidente = 0 Then
            nroAccidente = controlador.generaNuevoNumeroAccidente()
        End If

        Dim claseAccidente As String = "01"
        Dim asociaAcc As Integer = 1

        Dim estado As String = controlador.grabaDetalleAccidenteTransito(numPaciente, numFormu, asociaAcc, claseAccidente, nroAccidente, ACC_NroPatente.Text, _
                                                                                       ACC_RutCon.Text, ACC_NombreCon.Text, ACC_ApellPaterCon.Text, ACC_ApellMaterCon.Text, _
                                                                                       CbACC_InvolucradoGlosa.SelectedValue, ACC_FechaAccidente.Text, ACC_HoraAccidente.Text, _
                                                                                       ACC_RutPro.Text, ACC_NombrePro.Text, ACC_ApellPaterPro.Text, ACC_ApellMaterPro.Text, _
                                                                                       CbACC_TipoAccidenteGlosa.SelectedValue, ACC_NroParte.Text, ACC_FechaParte.Text, _
                                                                                       ACC_Comisaria.Text, ACC_CIASegurosGlosa.Text, CbACC_TipoVehiculoGlosa.SelectedValue, _
                                                                                       ACC_NroPoliza.Text, ACC_VigenciaPoliza.Text, ACC_Ubicacion.Text)

        Select Case Trim(estado)
            Case "1"
                MsgBox("Datos Grabados", 48, "Grabacion")
                controlador.Cerrar_Formulario(Me)
                Exit Sub
            Case "2"
                MsgBox("Los Datos han sido modificados", 48, "Modificación")
                controlador.Cerrar_Formulario(Me)
                Exit Sub
            Case "3"
                MsgBox("Nro de Accidente No Valido" + Chr(10) + Chr(13) + "¡¡ Verifique Datos del Accidente y Reintente !!")
                'Me.MousePointer = 0
        End Select
        'Me.MousePointer = 0
    End Sub
End Class