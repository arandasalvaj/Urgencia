Public Class FRM_MotivoDauSinRut
    Private nombreCompleto As String
    Private numForm As String
    Private controlador As CLS_Controlador
    Sub New(_nombreCompleto As String, _numForm As String, _controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        nombreCompleto = _nombreCompleto
        numForm = _numForm
        controlador = _controlador
    End Sub

    Private Sub FRM_MotivoDauSinRut_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Me.LB_NDau.Text = nombreCompleto
    End Sub

    Private Sub Cmd_Limpiar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Limpiar.Click
        TXT_Motivo_Obs.Text = ""
    End Sub

    Private Sub Cmd_Grabar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Grabar.Click
        If Trim(Me.TXT_Motivo_Obs.Text) = "" Then
            MsgBox("Este espacio no puede ir en blanco, ingrese un motivo.")
        Else
            controlador.GrabaMotivoSinRut(numForm, Me.TXT_Motivo_Obs.Text)
            controlador.Cerrar_Formulario(Me)
        End If
    End Sub
End Class