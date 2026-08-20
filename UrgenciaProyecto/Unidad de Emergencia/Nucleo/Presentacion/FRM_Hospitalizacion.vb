Public Class FRM_Hospitalizacion
    Private controlador As CLS_Controlador
    Private numForm As String

    'Se crea una nueva instancia del formulario
    Sub New(_numForm As String, _controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        numForm = _numForm
        controlador = _controlador
    End Sub
    Private Sub FRM_Hospitalizacion_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        RPA_FDA_FechaHospi.Text = tiempo.getFecha
        RPA_FDA_HoraHospi.Text = tiempo.getHora
        lblDau.Text = numForm
    End Sub

    Private Sub Button2_Click(sender As System.Object, e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub


    Private Sub btnGuardar_Click(sender As System.Object, e As System.EventArgs) Handles btnGuardar.Click
        Dim estado As String
        Dim fecha As String

        fecha = RPA_FDA_FechaHospi.Text + " " + RPA_FDA_HoraHospi.Text

        estado = controlador.guardarFechaHospiUE(lblDau.Text, fecha)

        If Trim(estado) = "no" Then
            MsgBox("¡ Problemas al Grabar Revise los Datos !", 16, "Grabación")
            Exit Sub
        Else
            MsgBox("¡ Hospitalización Ingresada !", 48, "Grabación")
        End If
    End Sub
End Class