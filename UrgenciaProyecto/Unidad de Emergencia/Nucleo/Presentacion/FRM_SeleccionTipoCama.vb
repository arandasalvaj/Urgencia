Public Class FRM_SeleccionTipoCama
    Private numForm As String
    Private usuario As String
    Private nombre As String
    Private tipoIndicacion As String
    Private controlador As CLS_Controlador
    Private tipocama As String
    Private grabaIndicacion As String
    Public mensaje As String




    Sub New(_numForm As String, _controlador As CLS_Controlador, _usuario As String, _nombre As String, _tipoIndicacion As String)
        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        numForm = _numForm
        controlador = _controlador
        usuario = _usuario
        nombre = _nombre
        tipoIndicacion = _tipoIndicacion

    End Sub

    Private Sub FRM_SeleccionTipoCama_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        controlador.LlenarCombo(CLS_Combo.tipoCombo.tipoCamaIndicacion, Nothing, cbTipoCama)
        'CLS_Combo.tipoCombo.tipoCamaIndicacion
        lblNumDau.Text = numForm
        lblNombre.Text = nombre

    End Sub

    Private Sub btGuardar_Click(sender As Object, e As EventArgs) Handles btGuardar.Click

        If tipocama = "" Then
            MsgBox("¡Debe indicar el tipo de cama!", 48, "Indicación Hospitalización Paciente")
            Exit Sub
        Else
            grabaIndicacion = controlador.ingresarIndicacionTipoCama(numForm, usuario, tipocama, tipoIndicacion)
            If grabaIndicacion = "Si" Then
                'MsgBox("¡ Datos Grabados !", 48, "Grabación")
                mensaje = "S"
                controlador.Cerrar_Formulario(Me)
            Else
                MsgBox("¡Problemas al Grabar Revise los Datos !", 16, "Indicación Hospitalización Paciente")
                Exit Sub
            End If
        End If

    End Sub
    Private Sub cbTipoCama_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbTipoCama.SelectedIndexChanged
        Try
            If cbTipoCama.SelectedIndex = -1 Then
                Exit Sub
            End If
            tipocama = Trim(cbTipoCama.SelectedValue)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        If grabaIndicacion = "" Then
            mensaje = "N"
        End If
        controlador.Cerrar_Formulario(Me)
    End Sub
End Class