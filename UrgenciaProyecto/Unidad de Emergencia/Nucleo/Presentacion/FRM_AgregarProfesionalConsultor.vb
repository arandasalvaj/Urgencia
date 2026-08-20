Public Class FRM_AgregarProfesionalConsultor
    Private box As String
    Private controlador As CLS_Controlador

    Sub New(_controlador As CLS_Controlador,_boxatencion As String)
        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
        box = _boxatencion
    End Sub

    Private Sub FRM_AgregarProfesionalConsultor_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        controlador.LlenarCombo(CLS_Combo.tipoCombo.boxAtencion, Nothing, TAB_BoxText)
        If box IsNot Nothing Then
            TAB_BoxText.SelectedValue = box
        End If

        Dim param As List(Of String) = New List(Of String)
        param.Add("0001")
        controlador.LlenarCombo(CLS_Combo.tipoCombo.profesionalesMedUE, param, cbxProfesional)
    End Sub
    Private Sub btn_grabar_Click(sender As System.Object, e As System.EventArgs) Handles btn_grabar.Click
        If cbxProfesional.SelectedValue <> "" Then
            Dim Mensaje As String = controlador.grabarMedicoFavorito(cbxProfesional.SelectedValue, TAB_BoxText.SelectedValue)
            If Mensaje = "S" Then
                MsgBox("Se ingreso el profesional a favoritos", vbInformation, "establecimiento")
                controlador.Cerrar_Formulario(Me)
            Else
                MsgBox("ERROR!!! NO se ingreso el establecimiento", vbCritical, "establecimiento")
            End If
        Else
            MsgBox("Debe seleccionar profesional Médico", vbCritical, "Error!!")
        End If
    End Sub

    Private Sub btn_salir_Click(sender As System.Object, e As System.EventArgs) Handles btn_salir.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

End Class