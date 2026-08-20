Public Class FRM_AntecedentesClinicos
    Private numPaciente As Integer
    Private controlador As CLS_Controlador
    Dim obj_Registro As FRM_RegistroAtencion
    Dim obj_Categorizacion As FRM_Categorizacion
    Dim obj_CategorizacionESI As FRM_DetCategorizacionESI

    Sub New(_numPaciente As Integer, _controlador As CLS_Controlador, _formulario As Form)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        numPaciente = _numPaciente
        controlador = _controlador
        ' Comparación del tipo de formulario
        If TypeOf _formulario Is FRM_RegistroAtencion Then
            obj_Registro = CType(_formulario, FRM_RegistroAtencion)
        ElseIf TypeOf _formulario Is FRM_Categorizacion Then
            obj_Categorizacion = CType(_formulario, FRM_Categorizacion)
        ElseIf TypeOf _formulario Is FRM_DetCategorizacionESI Then
            obj_CategorizacionESI = CType(_formulario, FRM_DetCategorizacionESI)
        End If
    End Sub
    Sub New(_numPaciente As Integer, _controlador As CLS_Controlador, _formulario As Form, estado As String)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        numPaciente = _numPaciente
        controlador = _controlador
        obj_Categorizacion = _formulario
    End Sub

    Private Sub FRM_AntecedentesClinicos_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        controlador.LlenarCombo(CLS_Combo.tipoCombo.grupoSanguineo, Nothing, Cmb_GrupoSang)
        Call desplegarDatos()
    End Sub

    Private Sub desplegarDatos()
        Dim paciente As CLS_Paciente = controlador.buscaPacientePorNumPac(numPaciente)
        PAC_PAC_Rut.Text = ""
        If (paciente.obtRut <> "00000000-0") Then PAC_PAC_Rut.Text = paciente.obtRut
        PAC_CAR_NumerFicha.Text = ""
        If (paciente.obtNumFicha <> 0) Then PAC_CAR_NumerFicha.Text = paciente.obtNumFicha

        PAC_PAC_Nombre.Text = paciente.obtNombre
        PAC_PAC_ApellPater.Text = paciente.obtApPaterno
        PAC_PAC_ApellMater.Text = paciente.obtApMaterno
        PAC_ANT_FactorRH_1.Checked = False
        PAC_ANT_FactorRH_2.Checked = False
        Dim subantecedClinicos As CLS_SubAntecedentesClinicos
        subantecedClinicos = controlador.buscarAntecedentesClinicosRegistroAtencion(numPaciente) 'AL CERRAR VENTANA DE ANTECEDENTES CLÍNICOS
        If subantecedClinicos IsNot Nothing Then
            If (subantecedClinicos.obtFactRH = "2") Then
                PAC_ANT_FactorRH_1.Checked = True 'Positivo
            End If
            If (subantecedClinicos.obtFactRH = "1") Then
                PAC_ANT_FactorRH_2.Checked = True 'Negativo
            End If

            If (subantecedClinicos.obtFactDU = "2") Then
                PAC_ANT_FactorDU_1.Checked = True 'Positivo
            End If
            If (subantecedClinicos.obtFactDU = "1") Then
                PAC_ANT_FactorDU_2.Checked = True 'Negativo
            End If

            If (subantecedClinicos.obtCoombs = "2") Then
                PAC_ANT_CoombIndir_1.Checked = True 'Positivo
            End If
            If (subantecedClinicos.obtCoombs = "1") Then
                PAC_ANT_CoombIndir_2.Checked = True 'Negativo
            End If

            Cmb_GrupoSang.SelectedValue = Trim(subantecedClinicos.obtGSang)

            PAC_ANT_Observacio.Text = Trim(subantecedClinicos.obtObservacion)

            If (subantecedClinicos.obtDiabetico = "S") Then
                PAC_Diabetico.Checked = True
            End If

            If (subantecedClinicos.obtAlerg = "S") Then
                PAC_Alergico.Checked = True
            End If

            If (subantecedClinicos.obtHipertenso = "S") Then
                PAC_Hipertenso.Checked = True
            End If

            If subantecedClinicos.obtEsquizofrenico = "S" Then
                PAC_Esquizofrenico.Checked = True
            End If

            If (Trim(subantecedClinicos.obtHIV)) = "S" Then
                PAC_HIV.Checked = True
            End If

            If Trim(subantecedClinicos.obtAnticoagulante) = "S" Then
                PAC_Anticoagulante.Checked = True
            End If

            If subantecedClinicos.obtFiebre = "S" Then
                PAC_FiebreReumatica.Checked = True
            End If

            If (subantecedClinicos.obtEpileptico = "S") Then
                PAC_Epileptico.Checked = True
            End If

            If (subantecedClinicos.obtEmbarazada = "S") Then
                PAC_Embarazada.Checked = True
            End If
            If subantecedClinicos.obtPeso <> "" Then
                txt_peso.Text = subantecedClinicos.obtPeso
            End If
            If subantecedClinicos.obtAltura <> "" Then
                txt_altura.Text = subantecedClinicos.obtAltura
            End If
            If subantecedClinicos.obtCardiopatia = "S" Then
                PAC_Cardiopatia.Checked = True
            End If
            If subantecedClinicos.obtOncoAdulto = "S" Then
                PAC_ONCO.Checked = True
            End If
            If subantecedClinicos.obtDm2 = "S" Then
                PAC_DM2.Checked = True
            End If
            PAC_ANT_Identifica.Text = Trim(subantecedClinicos.obtIdentifica())
        End If
    End Sub

    Private Sub BtCerrar_Click(sender As System.Object, e As System.EventArgs) Handles BtCerrar.Click
        If TypeOf obj_Registro Is FRM_RegistroAtencion Then
            Call obj_Registro.AntecedenteClinico()
            'Call obj_Registro.buscarNumerForm()
            Me.Dispose()
        ElseIf TypeOf obj_Categorizacion Is FRM_Categorizacion Then
            Call obj_Categorizacion.buscarPacientesRECategorizar()
            Me.Dispose()
        ElseIf TypeOf obj_CategorizacionESI Is FRM_DetCategorizacionESI Then
            Me.Dispose()
        End If
    End Sub

    Private Sub BtGrabar_Click(sender As System.Object, e As System.EventArgs) Handles BtGrabar.Click
        Call HacerModificaciones()
        Call desplegarDatos()
    End Sub

    Private Sub HacerModificaciones()
        Dim cardiopatia As String = ""
        Dim dm2 As String = ""
        Dim oncologico As String = ""

        Dim antecedClinicos As CLS_AntecedentesClinicos = New CLS_AntecedentesClinicos
        If (PAC_ANT_FactorRH_1.Checked = True) Then
            antecedClinicos.obtFactRH = "2" 'Positivo
        End If
        If (PAC_ANT_FactorRH_2.Checked = True) Then
            antecedClinicos.obtFactRH = "1" 'Negativo
        End If

        If (PAC_ANT_FactorDU_1.Checked = True) Then
            antecedClinicos.obtFactDU = "2" 'Positivo
        End If
        If (PAC_ANT_FactorDU_2.Checked = True) Then
            antecedClinicos.obtFactDU = "1" 'Negativo
        End If

        If (PAC_ANT_CoombIndir_1.Checked = True) Then
            antecedClinicos.obtCoombs = "2" 'Positivo
        End If
        If (PAC_ANT_CoombIndir_2.Checked = True) Then
            antecedClinicos.obtCoombs = "1" 'Negativo
        End If

        If Trim(Cmb_GrupoSang.SelectedValue) IsNot Nothing Then
            antecedClinicos.obtGSang = Trim(Cmb_GrupoSang.SelectedValue)
        End If


        antecedClinicos.obtObservacion = Trim(PAC_ANT_Observacio.Text)

        If (PAC_Diabetico.Checked = True) Then
            antecedClinicos.obtDiabetico = "S"
        End If

        If (PAC_Alergico.Checked = True) Then
            antecedClinicos.obtAlerg = "S"
        End If

        If (PAC_Hipertenso.Checked = True) Then
            antecedClinicos.obtHipertenso = "S"
        End If

        If PAC_Esquizofrenico.Checked = True Then
            antecedClinicos.obtEsquizofrenico = "S"
        End If

        If PAC_HIV.Checked = True Then
            antecedClinicos.obtHIV = "S"
        End If

        If PAC_Anticoagulante.Checked = True Then
            antecedClinicos.obtAnticoagulante = "S"
        End If

        If PAC_FiebreReumatica.Checked = True Then
            antecedClinicos.obtFiebre = "S"
        End If

        If PAC_Epileptico.Checked = True Then
            antecedClinicos.obtEpileptico = "S"
        End If

        If PAC_Embarazada.Checked = True Then
            antecedClinicos.obtEmbarazada = "S"
        End If

        If PAC_Cardiopatia.Checked = True Then
            cardiopatia = "S"
        End If
        If PAC_ONCO.Checked = True Then
            oncologico = "S"
        End If
        If PAC_DM2.Checked = True Then
            dm2 = "S"
        End If

        antecedClinicos.obtIdentifica() = Trim(PAC_ANT_Identifica.Text)

        Dim actualizar As Boolean = controlador.ActualizarAntecedentesClinicos(numPaciente, antecedClinicos)

        controlador.ActualizarPesoAlturaClinicos(numPaciente, txt_peso.Text, txt_altura.Text, cardiopatia, oncologico, dm2)

        Dim Estilo = vbOKOnly + vbInformation
        Dim Título = "Se ha modificado información"
        Dim Mensaje = ""

        If (actualizar) Then Mensaje = "Se han realizado modificaciones"
        If (Not actualizar) Then Mensaje = "NO se ha podido realizar modificaciones"

        MsgBox(Mensaje, Estilo, Título)
    End Sub

    Private Sub PAC_Hipertenso_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles PAC_Hipertenso.CheckedChanged

    End Sub

    Private Sub Label13_Click(sender As System.Object, e As System.EventArgs) Handles Label13.Click

    End Sub

    Private Sub PAC_PAC_Rut_TextChanged(sender As System.Object, e As System.EventArgs) Handles PAC_PAC_Rut.TextChanged

    End Sub

    Private Sub txt_peso_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_peso.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            

        Else
            If InStr(1, "0123456789" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If

    End Sub

    Private Sub txt_altura_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_altura.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then


        Else
            If InStr(1, "0123456789" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If
    End Sub


End Class