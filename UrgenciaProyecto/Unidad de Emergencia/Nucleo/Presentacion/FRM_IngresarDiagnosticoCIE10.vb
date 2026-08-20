Public Class FRM_IngresarDiagnosticoCIE10
    Private controlador As CLS_Controlador
    Private numForm As String
    Public diagnosticoDescripcion As String
    Sub New(_controlador As CLS_Controlador, _numForm As String)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
        numForm = _numForm
    End Sub

    Private Sub btn_grDiagCIE10_Click(sender As Object, e As EventArgs) Handles btn_grDiagCIE10.Click
        If Me.cbDiagCIE10.SelectedIndex = 0 Then
            MsgBox("Seleccione un diagnóstico de la lista", vbObjectError)
            Exit Sub
        Else
            'GUARDAR DIAGNOSTICO
            'SI NO SE PUDO LOGRAR GUARDAR/ACTUALIZAR
            If controlador.guardarDiagnosticoCIE10Paciente(numForm, "04", cbDiagCIE10.SelectedValue) = "N" Then
                MsgBox("Seleccione un diagnóstico de la lista", vbObjectError)
            Else
                MsgBox("Diagnóstico guardado correctamente", vbObjectError)
                Me.lblDiagnosticoCIE10Ingresado.Text = Me.cbDiagCIE10.Text
            End If
        End If
    End Sub

    Private Sub BtCerrarDiagCIE10_Click(sender As Object, e As EventArgs) Handles BtCerrarDiagCIE10.Click
        Me.Close()

    End Sub

    Private Sub cbDiagCIE10_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbDiagCIE10.SelectedIndexChanged
        Me.diagnosticoDescripcion = cbDiagCIE10.SelectedText
    End Sub
End Class