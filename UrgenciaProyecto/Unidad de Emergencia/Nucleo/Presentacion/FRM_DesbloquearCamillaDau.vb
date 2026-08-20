Public Class FRM_DesbloquearCamillaDau
    Private controlador As CLS_Controlador
    Private numFormulario As String

    Sub New(_controlador As CLS_Controlador)
        InitializeComponent()
        controlador = _controlador
    End Sub

    Private Sub Cmd_Salir_Click(sender As Object, e As EventArgs) Handles Cmd_Salir.Click
        Me.Dispose()
    End Sub

    Private Sub btn_grIngreso_Click(sender As Object, e As EventArgs) Handles btn_grIngreso.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MessageBox.Show("Debe Ingresar Número de DAU", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error,
                               MessageBoxDefaultButton.Button1)
            Exit Sub
        End If


        Dim mensaje As String

        mensaje = controlador.desbloquearCamillaTomada(RTrim(RPA_FOR_NumerFormu.Text))

        Select Case mensaje
            Case "er"
                MessageBox.Show("¡ Problemas al liberar Camilla, Contactarse con Informática !", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error,
                               MessageBoxDefaultButton.Button1)
                Exit Sub
            Case "no"
                MessageBox.Show("El paciente no ha egresado de Urgencias, no se puede liberar camilla", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning,
                                MessageBoxDefaultButton.Button1)
            Case "si"
                MessageBox.Show("Se ha liberado la camilla correctamente.", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Information,
                               MessageBoxDefaultButton.Button1)
            Case "ne"
                MessageBox.Show("No existe Dau ingresado, Contactarse con Informática.", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Information,
                               MessageBoxDefaultButton.Button1)
            Case Else
                MessageBox.Show("¡ Problemas al liberar Camilla, Contactarse con Informática !", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error,
                                MessageBoxDefaultButton.Button1)
                Exit Sub
        End Select
    End Sub
End Class