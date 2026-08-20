Public Class FRM_BloqueoDesbloqueoCam
    Private controlador As CLS_Controlador
    Private camilla As String
    Private estadoCam As String

    Sub New(_controlador As CLS_Controlador, ncamilla As String)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
        camilla = ncamilla
    End Sub
    Private Sub Button2_Click(sender As System.Object, e As System.EventArgs) Handles Button2.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

    Private Sub FRM_BloqueoDesbloqueoCam_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        controlador.LlenarCombo(CLS_Combo.tipoCombo.bloqueo, Nothing, cbCausaBD)
        lblCamilla.Text = camilla
    End Sub

    Private Sub btGuardar_Click(sender As System.Object, e As System.EventArgs) Handles btGuardar.Click
        Dim estado As String

        If lblCamilla.Text = ":" Then
            MsgBox("¡ Verifique selección de cama !", 16, "Bloqueo/Desbloqueo")
            Exit Sub
        Else
            If cbCausaBD.Text = "" And estadoCam = "04" Then
                MsgBox("¡ Debe seleccionar una causa !", 16, "Bloqueo/Desbloqueo")
                Exit Sub
            Else
                estado = controlador.BloqDesbloqCama(lblCamilla.Text, cbCausaBD.SelectedValue, estadoCam)
                MsgBox(estado, 64, "Bloqueo/Desbloqueo")

                If estadoCam = "01" Then
                    controlador.bloquearDesCamilla("", camilla, "") 'camilla normal
                Else
                    controlador.bloquearDesCamilla("camBloq", camilla, "04") 'camilla normal
                End If

            End If
        End If
    End Sub

    Private Sub rbBloqueo_Click(sender As Object, e As EventArgs) Handles rbBloqueo.Click
        estadoCam = "04"
        btGuardar.Text = "Bloquear"
    End Sub

    Private Sub rbDesbloqueo_Click(sender As Object, e As EventArgs) Handles rbDesbloqueo.Click
        estadoCam = "01"
        btGuardar.Text = "Desbloquear"
    End Sub
End Class