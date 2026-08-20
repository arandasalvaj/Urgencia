Public Class FRM_Categorizacion

    Private controlador As CLS_Controlador
    Private Ordenamiento As String
    Private dau As CLS_Dau
    Private dauRec As CLS_Dau
    Private numForm As String
    Private numFormRe As String
    Private codigoHospital As String
    Private quienCategroriza As String
    Private edificio As String

    Sub New(_controlador As CLS_Controlador, _edificio As String)
        ' Llamada necesaria para el diseñador.
        InitializeComponent()
        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        'obj_Registro = obj_Formulario
        controlador = _controlador
        edificio = _edificio
    End Sub
    Private Sub FRM_Categorizacion_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        limpiarVariables()
        controlador.LlenarCombo(CLS_Combo.tipoCombo.boxAtencion, Nothing, box_busq)
        buscarPacientesCategorizar()
        buscarPacientesRECategorizar()
        BuscarHospital()
        quienCategroriza = controlador.get_Usuario.obtRut
    End Sub

    Public Sub buscarPacientesCategorizar()
        Dim criterioPac As String
        'Ordenamiento = "B"
        box_busq.SelectedValue = "01"
        ' para la busqueda de pacientes en espera
        criterioPac = "E"
        BuscarPacientes(GR_Pacientes, "B", "01", criterioPac)

    End Sub
    Public Sub buscarPacientesRECategorizar()

        BuscarPacientesRec(GR_PacientesRecat)
    End Sub
    Private Sub BuscarHospital()
        codigoHospital = controlador.ObtCodigoHospital()
    End Sub

    Sub limpiarVariables()
        PAC_PAC_Nombre.Text = ""
        PAC_PAC_Rut.Text = ""
        PAC_CAR_NumerFicha.Text = ""
        PAC_Edad.Text = ""
        PAC_Unidad.Text = ""

        PAC_PAC_NombreRec.Text = ""
        PAC_PAC_RutRec.Text = ""
        PAC_CAR_NumerFichaRec.Text = ""
        PAC_EdadRec.Text = ""
        PAC_UnidadRec.Text = ""
    End Sub


    Private Sub BuscarPacientes(grilla As DataGridView, _ordenamiento As String, _codBox As String, _criterio As String)
        Dim listaProced As List(Of Hashtable)
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        listaProced = controlador.listadoPacientesDemanda(tiempo.getFecha, _ordenamiento, _codBox, _criterio, 101, edificio)

        cargaGrillaLlamadoBox(grilla, listaProced)
        coloresGrillaPorCategorizacion(grilla)

    End Sub
    Private Sub BuscarPacientesRec(grilla As DataGridView)
        Dim listaProced As List(Of Hashtable)
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        listaProced = controlador.listadoPacientesRecategorizar()

        cargaGrillaLlamadoBox(grilla, listaProced)
        coloresGrillaPorCategorizacion(grilla)

    End Sub
    Private Sub cargaGrillaLlamadoBox(grilla As DataGridView, listaProced As List(Of Hashtable))
        '--  Dim listaProced As List(Of Hashtable)
        '--Dim tiempo As CLS_Tiempo = controlador.getTiempo
        Dim criterioPac As String = ""

        '-- listaProced = controlador.listadoPacientesDemanda(tiempo.getFecha, _miOrden, _mibox, _criterio)

        grilla.DataSource = Nothing
        grilla.Rows.Clear()
        If listaProced IsNot Nothing Then
            For i = 0 To listaProced.Count - 1
                Dim tupla As Hashtable = listaProced.Item(i)
                grilla.Rows.Add()
                grilla.Item(0, i).Value = tupla.Item("numerFormu")
                grilla.Item(1, i).Value = tupla.Item("nombre")
                grilla.Item(2, i).Value = tupla.Item("edad")
                grilla.Item(3, i).Value = tupla.Item("tipoAtencion")
                If tupla.Item("tipoConsulta") = 1 Then
                    grilla.Item(4, i).Value = tupla.Item("motivoConsulta")
                    grilla.Item(5, i).Value = tupla.Item("detConsulta")
                Else
                    grilla.Item(4, i).Value = "Accidente"
                    grilla.Item(5, i).Value = tupla.Item("tipoAccidente")
                End If
                grilla.Item(5, i).Value = tupla.Item("motivoConsultaCod")
                grilla.Item(7, i).Value = tupla.Item("fecha")
                grilla.Item(8, i).Value = tupla.Item("hora")
                grilla.Item(9, i).Value = tupla.Item("categorizacion")
                grilla.Item(10, i).Value = tupla.Item("espera")
            Next
            grilla.ClearSelection()
        End If
    End Sub
    Private Sub coloresGrillaPorCategorizacion(grilla As DataGridView)
        For i = 0 To grilla.Rows.Count - 1
            Select Case grilla.Rows(i).Cells(9).Value '"gr_categ"
                Case "C1"
                    grilla.Rows(i).DefaultCellStyle.BackColor = Color.Red
                Case "C2"
                    grilla.Rows(i).DefaultCellStyle.BackColor = Color.Orange
                Case "C3"
                    grilla.Rows(i).DefaultCellStyle.BackColor = Color.Yellow
                Case "C4"
                    grilla.Rows(i).DefaultCellStyle.BackColor = Color.LightGreen
                Case "C5"
                    grilla.Rows(i).DefaultCellStyle.BackColor = Color.LightSteelBlue
                Case Else
                    grilla.Rows(i).DefaultCellStyle.BackColor = Color.LightGray
            End Select
        Next
    End Sub



  
    Private Sub EnterNumerForm(numero As String)
        dau = controlador.cargaRegAtencionUrgencia(numero)
        If dau.obtVigencia = "N" Then
            MsgBox("DAU No Vigente...", vbOKOnly, "Aviso de Atención")
            ' bloquearControles()
            Exit Sub
        End If
        Txt_FechaDigit.Text = dau.obtFechaDigit
        Txt_Recep.Text = controlador.BuscarUsuario(Trim(dau.obtCodigRecep))

        If dau.obtMotivConsu = 0 Then
            lbl_motivoAtencion.Text = "Accidente"
            lbl_motivoAtencionUbic.Text = dau.obtClaseAccGlosa

        Else
            lbl_motivoAtencion.Text = dau.obtMotConGlosa
            lbl_motivoAtencionUbic.Text = dau.obtMotUbicacionGlosa
        End If
        Me.lb_observacion.Text = dau.obtEnferText

        dau.obtPaciente = controlador.buscaPacientePorNumPac(dau.obtPaciente.obtNumPaciente)
        Text = dau.obtPaciente.obtNombre & " " & dau.obtPaciente.obtApPaterno & " " _
            & dau.obtPaciente.obtApMaterno & " [Registro de Atención]"
        PAC_PAC_Rut.Text = dau.obtPaciente.obtRut
        PAC_PAC_Nombre.Text = dau.obtPaciente.obtNombre & " " & dau.obtPaciente.obtApPaterno & " " & dau.obtPaciente.obtApMaterno 'obtNumPaciente
        PAC_NUM.Text = dau.obtPaciente.obtNumPaciente
        PAC_CAR_NumerFicha.Text = dau.obtPaciente.obtNumFicha
        PAC_Edad.Text = dau.obtPaciente.obtEdad
        PAC_Unidad.Text = dau.obtPaciente.obtUnidadEdad
        RPA_FOR_NumerFormu.Text = dau.obtNumForm

        Dim antecedClinicos As CLS_AntecedentesClinicos
        antecedClinicos = controlador.buscarAntecedentesClinicos(dau.obtPaciente.obtNumPaciente)
        If antecedClinicos IsNot Nothing Then
            If (antecedClinicos.obtDiabetico = "S") Then

                Me.lb_diabetico.Visible = True
            Else
                Me.lb_diabetico.Visible = False
            End If

            If (antecedClinicos.obtAlerg = "S") Then
                Me.lb_alergico.Visible = True
            Else
                Me.lb_alergico.Visible = False
            End If

            If (antecedClinicos.obtHipertenso = "S") Then
                Me.lb_hipertenso.Visible = True
            Else
                Me.lb_hipertenso.Visible = False
            End If
        End If


    End Sub

    Private Sub EnterNumerFormRecateg(numero As String)
        dauRec = controlador.cargaRegAtencionUrgencia(numero)

        Txt_FechaDigitRec.Text = dauRec.obtFechaDigit
        Txt_RecepRec.Text = controlador.BuscarUsuario(Trim(dauRec.obtCodigRecep))
        Txt_RecepCategREGRec.Text = dauRec.obtAtencionUrgencia.obtNombreCategorizador
        Txt_FechaCategREGRec.Text = dauRec.obtAtencionUrgencia.obtRPA_FDA_FechaCategorizacion



        If dauRec.obtMotivConsu = 0 Then
            lbl_motivoAtencionRec.Text = "Accidente"
            lbl_motivoAtencionUbicRec.Text = dauRec.obtClaseAccGlosa

        Else
            lbl_motivoAtencionRec.Text = dauRec.obtMotConGlosa
            lbl_motivoAtencionUbicRec.Text = dauRec.obtMotUbicacionGlosa
        End If
        Me.lb_observacionRec.Text = dauRec.obtEnferText

        dauRec.obtPaciente = controlador.buscaPacientePorNumPac(dauRec.obtPaciente.obtNumPaciente)
        Text = dauRec.obtPaciente.obtNombre & " " & dauRec.obtPaciente.obtApPaterno & " " _
            & dauRec.obtPaciente.obtApMaterno & " [Registro de Atención]"
        PAC_PAC_RutRec.Text = dauRec.obtPaciente.obtRut
        PAC_PAC_NombreRec.Text = dauRec.obtPaciente.obtNombre & " " & dauRec.obtPaciente.obtApPaterno & " " & dauRec.obtPaciente.obtApMaterno 'obtNumPaciente
        PAC_NUMRec.Text = dauRec.obtPaciente.obtNumPaciente
        PAC_CAR_NumerFichaRec.Text = dauRec.obtPaciente.obtNumFicha
        PAC_EdadRec.Text = dauRec.obtPaciente.obtEdad
        PAC_UnidadRec.Text = dauRec.obtPaciente.obtUnidadEdad


        Dim antecedClinicos As CLS_AntecedentesClinicos
        antecedClinicos = controlador.buscarAntecedentesClinicos(dauRec.obtPaciente.obtNumPaciente)
        If antecedClinicos IsNot Nothing Then
            If (antecedClinicos.obtDiabetico = "S") Then

                Me.lb_diabeticoRec.Visible = True
            Else
                Me.lb_diabeticoRec.Visible = False
            End If

            If (antecedClinicos.obtAlerg = "S") Then
                Me.lb_alergicoRec.Visible = True
            Else
                Me.lb_alergicoRec.Visible = False
            End If

            If (antecedClinicos.obtHipertenso = "S") Then
                Me.lb_hipertensoRec.Visible = True
            Else
                Me.lb_hipertensoRec.Visible = False
            End If
        End If


    End Sub




    Private Sub Timer1_Tick(sender As System.Object, e As System.EventArgs) Handles Timer1.Tick
        buscarPacientesCategorizar()
        buscarPacientesRECategorizar()
    End Sub

       
    Private Sub Cmd_Salir_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Salir.Click
        Me.Dispose()
    End Sub

    
    Private Sub bt_anClinicos_Click(sender As System.Object, e As System.EventArgs) Handles bt_anClinicos.Click
        If GR_Pacientes.CurrentCellAddress.X < 0 Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        Dim antClinicos As FRM_AntecedentesClinicos = New FRM_AntecedentesClinicos(dau.obtPaciente.obtNumPaciente, controlador, Me)
        CLS_Controlador.Abrir_Formulario(antClinicos, True)
        Dim antecedClinicos As CLS_AntecedentesClinicos
        antecedClinicos = controlador.buscarAntecedentesClinicos(dau.obtPaciente.obtNumPaciente)
        If antecedClinicos IsNot Nothing Then
            If (antecedClinicos.obtDiabetico = "S") Then

                Me.lb_diabetico.Visible = True
            Else
                Me.lb_diabetico.Visible = False
            End If

            If (antecedClinicos.obtAlerg = "S") Then
                Me.lb_alergico.Visible = True
            Else
                Me.lb_alergico.Visible = False
            End If

            If (antecedClinicos.obtHipertenso = "S") Then
                Me.lb_hipertenso.Visible = True
            Else
                Me.lb_hipertenso.Visible = False
            End If
        End If
    End Sub


    Private Sub Btn_antecedPaciente_Click(sender As System.Object, e As System.EventArgs)
        Dim antecedentes As FRM_AntecedentesPac = New FRM_AntecedentesPac(controlador)
        CLS_Controlador.Abrir_Formulario(antecedentes, True)
    End Sub


    Private Sub bt_categorizar_Click(sender As System.Object, e As System.EventArgs) Handles bt_categorizar.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If

        Select Case RTrim(101)

            Case 101, 100, 350

                Dim permisoESI As String = controlador.esEnfermeraESI(quienCategroriza)
                Console.WriteLine(quienCategroriza)
                Console.WriteLine(permisoESI)
                If permisoESI = "N" Then
                    'Dim objetoFormulario As FRM_DetCategorizacionMater = New FRM_DetCategorizacionMater(controlador, numForm, Me)
                    'CLS_Controlador.Abrir_Formulario(objetoFormulario, False)
                Else
                    Dim objetoFormulario As FRM_DetCategorizacionESI = New FRM_DetCategorizacionESI(controlador, edificio)
                    CLS_Controlador.Abrir_Formulario(objetoFormulario, False)
                End If

            Case Else

                '   Dim objetoFormulario As FRM_DetCategorizacionNew = New FRM_DetCategorizacionNew(controlador, numForm, Me)
                '   CLS_Controlador.Abrir_Formulario(objetoFormulario, False)

        End Select
    End Sub

    Private Sub bt_ReCategorizar_Click(sender As System.Object, e As System.EventArgs) Handles bt_ReCategorizar.Click
        'If GR_PacientesRecat.CurrentCellAddress.X >= 0 Then
        '    'Dim objetoFormulario As FRM_DetCategorizacion = New FRM_DetCategorizacion(controlador, numForm, Me)
        '    'CLS_Controlador.Abrir_Formulario(objetoFormulario, False)

        '    Dim objetoFormulario As FRM_DetCategorizacionESI = New FRM_DetCategorizacionESI(controlador)
        '    CLS_Controlador.Abrir_Formulario(objetoFormulario, False)
        'Else
        '    MsgBox("Debe Seleccionar Paciente", vbObjectError)
        '    Exit Sub
        'End If
    End Sub

    Private Sub bt_anClinicosRec_Click(sender As System.Object, e As System.EventArgs) Handles bt_anClinicosRec.Click
        If GR_PacientesRecat.CurrentCellAddress.X < 0 Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If

        Dim antClinicos As FRM_AntecedentesClinicos = New FRM_AntecedentesClinicos(dauRec.obtPaciente.obtNumPaciente, controlador, Me)
        CLS_Controlador.Abrir_Formulario(antClinicos, True)
        Dim antecedClinicos As CLS_AntecedentesClinicos
        antecedClinicos = controlador.buscarAntecedentesClinicos(dauRec.obtPaciente.obtNumPaciente)
        If antecedClinicos IsNot Nothing Then
            If (antecedClinicos.obtDiabetico = "S") Then

                Me.lb_diabeticoRec.Visible = True
            Else
                Me.lb_diabeticoRec.Visible = False
            End If

            If (antecedClinicos.obtAlerg = "S") Then
                Me.lb_alergicoRec.Visible = True
            Else
                Me.lb_alergicoRec.Visible = False
            End If

            If (antecedClinicos.obtHipertenso = "S") Then
                Me.lb_hipertensoRec.Visible = True
            Else
                Me.lb_hipertensoRec.Visible = False
            End If
        End If
    End Sub

   



    Private Sub GR_Pacientes_DoubleClick(sender As Object, e As System.EventArgs) Handles GR_Pacientes.DoubleClick
        If GR_Pacientes.CurrentCellAddress.X >= 0 Then
            numForm = GR_Pacientes.CurrentRow.Cells(0).Value
            EnterNumerForm(numForm)
        End If
    End Sub

    Private Sub GR_PacientesRecat_DoubleClick(sender As Object, e As System.EventArgs) Handles GR_PacientesRecat.DoubleClick
        If GR_PacientesRecat.CurrentCellAddress.X >= 0 Then
            numFormRe = GR_PacientesRecat.CurrentRow.Cells(0).Value
            EnterNumerFormRecateg(numFormRe)
        End If
    End Sub

 
    Private Sub box_busq_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles box_busq.SelectedIndexChanged
        Try
            ' LimpiaFormRegistroAtencion()
            BuscarPacientes(GR_Pacientes, "B", box_busq.SelectedValue, "")
        Catch ex As Exception

        End Try
    End Sub


    Private Sub BT_AnularDAU_Click(sender As System.Object, e As System.EventArgs) Handles BT_AnularDAU.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        anularOtrosHospitales()
    End Sub

    Private Sub BT_SacarLlamado_Click(sender As System.Object, e As System.EventArgs) Handles BT_SacarLlamado.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        controlador.VBG_SC_SacaPaciList_Exec(RTrim(RPA_FOR_NumerFormu.Text))
    End Sub
    Private Sub anularDauHRA()
        Dim time As CLS_Tiempo = controlador.getTiempo
        Dim usuario As CLS_Usuario = controlador.get_Usuario
        Dim Message As String = "Desea Anular Dau por NEA (No espera atención) ?"
        Dim Caption As String = "Unidad de Emergencia"
        Dim Buttons As MessageBoxButtons = MessageBoxButtons.YesNo

        Dim Result As DialogResult

        Result = MessageBox.Show(Message, Caption, Buttons)

        If Result = System.Windows.Forms.DialogResult.Yes Then
            Call controlador.SC_URG_URG_AnulaDAU_Exec(numForm)
            Dim grabo As String = controlador.GrabarEstadoFormulario(numForm, time.getFecha, "01", "01", usuario.obtUsuario, "No espera atención")
            If grabo = "si" Then
                MsgBox("Atención:Los Datos han sido ingresados...")
                '***************Grabar alta Camilla
                Dim camillaPac As String = controlador.existeEnCamilla(numForm)
                If Trim(camillaPac) = "Si" Then
                    controlador.AltaCamillaXFormulario(numForm)
                End If
                '*******
                EnterNumerForm(Trim(RPA_FOR_NumerFormu.Text))
            End If
        End If
    End Sub
    Private Sub anularOtrosHospitales()
        If GR_Pacientes.CurrentRow.Cells(0).Value <> "" Then
            Dim camilla As String = ""
            Dim numForm As String = Trim(RPA_FOR_NumerFormu.Text) 'Convert.ToString(GR_Pacientes.CurrentRow.Cells(0).Value)
            Dim nombreCompleto As String = Trim(PAC_PAC_Nombre.Text) 'Convert.ToString(GR_Pacientes.CurrentRow.Cells(1).Value)
            Dim estadoFormulario As String = "01"
            Dim anularRecepcion As FRM_AnularRecepcion = New FRM_AnularRecepcion(camilla, estadoFormulario, numForm, nombreCompleto, controlador, "atencion")
            CLS_Controlador.Abrir_Formulario(anularRecepcion, True)
            EnterNumerForm(Trim(RPA_FOR_NumerFormu.Text))
        Else
            MsgBox("Debe seleccionar un Paciente del Listado", vbCritical)
        End If
    End Sub
    Private Sub RPA_FOR_NumerFormu_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles RPA_FOR_NumerFormu.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            numForm = Trim(RPA_FOR_NumerFormu.Text)
            EnterNumerForm(numForm)

        Else
            If InStr(1, "0123456789" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If
    End Sub

    Private Sub btnLimpiar_Click(sender As System.Object, e As System.EventArgs) Handles btnLimpiar.Click
        RPA_FOR_NumerFormu.Text = ""
        PAC_PAC_Nombre.Text = ""
        PAC_PAC_Rut.Text = ""
        PAC_CAR_NumerFicha.Text = ""
        PAC_Edad.Text = ""
        PAC_Unidad.Text = ""
        lbl_motivoAtencion.Text = ""
        lb_observacion.Text = ""
        lbl_motivoAtencionUbic.Text = ""
        lb_diabetico.Text = ""
        lb_hipertenso.Text = ""
        lb_alergico.Text = ""
        Txt_FechaDigit.Text = ""
        Txt_Recep.Text = ""
    End Sub
End Class