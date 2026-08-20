Public Class FRM_Alcoholemia
    Private numForm As String
    Private usuario As String
    Private camilla As String
    Public nombre As String
    Private controlador As CLS_Controlador
    Private tiempoObs As CLS_TiempoAtencionMedica
    Private alcoholemia As CLS_Alcoholemia

    Sub New(_numForm As String, _controlador As CLS_Controlador, _usuario As String, _nombre As String)
        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        numForm = _numForm
        controlador = _controlador
        usuario = _usuario
        nombre = _nombre

    End Sub

    Private Sub Button2_Click(sender As System.Object, e As System.EventArgs) Handles Button2.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

    Private Sub FRM_Alcoholemia_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        controlador.LlenarCombo(CLS_Combo.tipoCombo.apreciacion, Nothing, cbxApreciacion)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.observacion, Nothing, cbxObservacion)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.condicion, Nothing, cbxCondicion)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.medico, Nothing, cbxMedico)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.juzgado, Nothing, cbxJuzgado)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.policial, Nothing, cbxPolicial)
        lblNumDau.Text = numForm
        lblNombre.Text = nombre

        cargaDatosIniciales()

    End Sub

    Private Sub cargaDatosIniciales()
        Dim tiempo As CLS_Tiempo = controlador.getTiempo

        Dim tieneA As String = controlador.existeIngresoAlcoholemia(numForm)

        If tieneA = "si" Then
            alcoholemia = controlador.cargarDatosAlcoholemia(numForm)
            txtFrasco.Text = alcoholemia.obtFrasco
            If Trim(alcoholemia.obtCodCondicion) <> "" Then
                cbxCondicion.SelectedValue = RTrim(alcoholemia.obtCodCondicion)
            End If
            If Trim(alcoholemia.obtCodApClinica) <> "" Then
                cbxApreciacion.SelectedValue = RTrim(alcoholemia.obtCodApClinica)
            End If
            If Trim(alcoholemia.obtCodObs) <> "" Then
                cbxObservacion.SelectedValue = RTrim(alcoholemia.obtCodObs)
            End If
            If Trim(alcoholemia.obtRutMedico) <> "" Then
                cbxMedico.SelectedValue = RTrim(alcoholemia.obtRutMedico)
            End If
            If Trim(alcoholemia.obtUnidadPolicial) <> "" Then
                cbxPolicial.SelectedValue = RTrim(alcoholemia.obtUnidadPolicial)
            End If
            If Trim(alcoholemia.obtJuzgado) <> "" Then
                cbxJuzgado.SelectedValue = RTrim(alcoholemia.obtJuzgado)
            End If
            dtpFecha.Text = alcoholemia.obtFechaTomaMuestra
            txtHora.Text = alcoholemia.obtHoraTomaMuestra
            txtHoraSuceso.Text = alcoholemia.obtHoraTomaMuestra
            txtPlaca.Text = alcoholemia.obtPlaca
            txtParte.Text = alcoholemia.obtParte
            btnImprimirAlcohol.Enabled = True
        Else
            dtpFecha.Text = tiempo.getFecha
            txtHora.Text = tiempo.getHora
            txtHoraSuceso.Text = tiempo.getHora
            limpiarDatos()
        End If

    End Sub

    Private Sub limpiarDatos()
        txtFrasco.Text = ""
        txtParte.Text = ""
        txtPlaca.Text = ""
        cbxCondicion.SelectedIndex = -1
        cbxApreciacion.SelectedIndex = -1
        cbxObservacion.SelectedIndex = -1
        cbxMedico.SelectedIndex = -1
        cbxPolicial.SelectedIndex = -1
        cbxPolicial.SelectedIndex = -1
    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        If txtFrasco.Text = "" Then
            MsgBox("¡Debe ingresar número del frasco!", 48, "Grabación Alcoholemia")
            Exit Sub
        End If
        If cbxApreciacion.Text = "" Then
            MsgBox("¡Debe ingresar apreciación clínica del paciente!", 48, "Grabación Alcoholemia")
            Exit Sub
        End If
        If cbxCondicion.Text = "" Then
            MsgBox("¡Debe ingresar condición del paciente!", 48, "Grabación Alcoholemia")
            Exit Sub
        End If
        If cbxMedico.Text = "" Then
            MsgBox("¡Debe ingresar médico que toma la muestra!", 48, "Grabación Alcoholemia")
            Exit Sub
        End If
        If txtPlaca.Text = "" Then
            MsgBox("¡Debe ingresar número de placa del carabinero!", 48, "Grabación Alcoholemia")
            Exit Sub
        End If


        ingresarAlcoholemia()
        Me.Dispose()
    End Sub

    Private Sub ingresarAlcoholemia()
        Dim numfrasco As String
        Dim apreciacion As String
        Dim condicion As String
        Dim medico As String
        Dim placa As String
        Dim fechaIngreso As String
        Dim fechaSuceso As String
        Dim obs As String
        Dim unidadPolicial As String
        Dim juzgado As String
        Dim numparte As String


        numfrasco = Trim(txtFrasco.Text)
        apreciacion = cbxApreciacion.SelectedValue
        condicion = cbxCondicion.SelectedValue
        medico = cbxMedico.SelectedValue
        placa = Trim(txtPlaca.Text)
        numparte = Trim(txtParte.Text)



        fechaIngreso = dtpFecha.Text & " " & txtHora.Text

        If cbxObservacion.Text = "" Then
            obs = ""
        Else
            obs = cbxObservacion.SelectedValue
        End If

        fechaSuceso = dtpFecha.Text & " " & txtHoraSuceso.Text

        If cbxPolicial.Text = "" Then
            unidadPolicial = ""
        Else
            unidadPolicial = cbxPolicial.SelectedValue
        End If

        If cbxJuzgado.Text = "" Then
            juzgado = ""
        Else
            juzgado = cbxJuzgado.SelectedValue
        End If

        Dim grabo As String

        grabo = controlador.registroAlcoholemia(numForm, usuario, fechaIngreso, numfrasco, condicion, apreciacion, _
                                                obs, medico, placa, numparte, fechaSuceso, unidadPolicial, juzgado)

        If grabo = "Si" Then
            MsgBox("¡Se ha ingresado la información!", 64, "Ingreso Tiempos")
            btnImprimirAlcohol.Enabled = True
        Else
            MsgBox("¡Problemas al ingresar los datos, si persiste el problema llamar a informática!", 16, "Grabación Alcoholemia")
            Exit Sub
        End If
    End Sub

    
    Private Sub btnImprimirAlcohol_Click(sender As System.Object, e As System.EventArgs) Handles btnImprimirAlcohol.Click
        controlador.levantarReporteDau("Alcoholemia.rpt", numForm)
    End Sub

End Class