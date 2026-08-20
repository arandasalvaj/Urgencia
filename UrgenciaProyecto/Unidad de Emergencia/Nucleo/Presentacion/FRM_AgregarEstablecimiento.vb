Public Class FRM_AgregarEstablecimiento
    Private tipoEstabCodigo As String
    Private controlador As CLS_Controlador

    Sub New(_tipoEstabCodigo As String, _controlador As CLS_Controlador)
        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        tipoEstabCodigo = _tipoEstabCodigo
        controlador = _controlador
    End Sub

    Private Sub FRM_AgregarEstablecimiento_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        controlador.LlenarCombo(CLS_Combo.tipoCombo.tipoEstablecimiento, Nothing, cmb_tipoEstablecimiento)
        If tipoEstabCodigo IsNot Nothing Then
            cmb_tipoEstablecimiento.SelectedValue = tipoEstabCodigo
        End If
    End Sub

    Private Sub btn_salir_Click(sender As System.Object, e As System.EventArgs) Handles btn_salir.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

    Private Sub btn_grabar_Click(sender As System.Object, e As System.EventArgs) Handles btn_grabar.Click
        txt_establecimiento.Text = UCase(txt_establecimiento.Text)
        If txt_establecimiento.Text <> "" Then
            If cmb_tipoEstablecimiento.SelectedValue <> "" Then
                Dim Mensaje As String = controlador.grabarEstablecimiento(cmb_tipoEstablecimiento.SelectedValue, txt_establecimiento.Text)
                If Mensaje = "S" Then
                    MsgBox("Se ingreso el establecimiento", vbInformation, "establecimiento")
                    controlador.Cerrar_Formulario(Me)
                Else
                    MsgBox("ERROR!!! NO se ingreso el establecimiento", vbCritical, "establecimiento")
                End If
            Else
                MsgBox("Debe seleccionar un tipo de establecimiento", vbCritical, "Error!!")
            End If
        Else
            MsgBox("Debe ingresar un establecimiento", vbCritical, "Error!!")
        End If
    End Sub
End Class