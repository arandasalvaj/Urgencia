Public Class FRM_AntecedentesPac
    Private controlador As CLS_Controlador

    Sub New(_controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
    End Sub

    Private Sub FRM_AntecedentesPac_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        lbl_nombrePac.Text = controlador.getDau.obtPaciente.obtNombreCompleto
        RPA_FDA_EnferText.Text = controlador.getDau.obtEnferText
        RPA_FDA_NombAcomp.Text = controlador.getDau.obtNombAcomp
        RPA_FDA_RutAcomp.Text = controlador.getDau.obtRutAcomp
        RPA_FDA_TelAcomp.Text = controlador.getDau.obtTelAcomp
        controlador.LlenarCombo(CLS_Combo.tipoCombo.transporte, Nothing, TAB_Text)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.procedencia, Nothing, SER_PRO_Descripcio)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.formaPago, Nothing, TAB_FormaPagoGlosa)
        TAB_FormaPagoGlosa.SelectedValue = Trim(controlador.getDau.obtPrevisionCodigo)
        If TAB_FormaPagoGlosa.SelectedValue <> "F" Then
            Dim param As List(Of String) = New List(Of String)
            param.Add(TAB_FormaPagoGlosa.SelectedValue)
            controlador.LlenarCombo(CLS_Combo.tipoCombo.institucional, param, TAB_TipoPrevGlosa)
        Else
            controlador.LlenarCombo(CLS_Combo.tipoCombo.tipoBeneficio, Nothing, TAB_TipoPrevGlosa)
        End If
        TAB_TipoPrevGlosa.SelectedValue = Trim(controlador.getDau.obtTipoPrevisionCodigo)

        SER_PRO_Descripcio.SelectedValue = Trim(controlador.getDau.obtCodProcedencia)
        Dim param2 As List(Of String) = New List(Of String)
        param2.Add(SER_PRO_Descripcio.SelectedValue)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.derivador, param2, SER_DER_Descripcio)
        SER_DER_Descripcio.SelectedValue = Trim(controlador.getDau.obtCodDerivador)

        RPA_FDA_NumerAmbu.Text = controlador.getDau.obtNumerAmbu
        TAB_Text.SelectedValue = Trim(controlador.getDau.obtMedioTransCodigo)
        If Trim(TAB_Text.SelectedValue) = "11" Then
            RPA_FDA_NumerAmbu.Visible = True
            Lbl_NroAmbu.Visible = True
        Else
            RPA_FDA_NumerAmbu.Visible = False
            Lbl_NroAmbu.Visible = False
        End If
    End Sub

    Private Sub Cmd_Salir_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Salir.Click
        controlador.Cerrar_Formulario(Me)
    End Sub
End Class