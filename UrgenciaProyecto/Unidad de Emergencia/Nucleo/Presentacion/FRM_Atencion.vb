Imports VB = Microsoft.VisualBasic

Public Class FRM_Atencion
    Private controlador As CLS_Controlador
    Private edificio As Integer

    Sub New(_controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador

    End Sub

   
    Private Sub btnArgentina_Click(sender As System.Object, e As System.EventArgs) Handles btnArgentina.Click
        edificio = 3
        Dim objMenu As FRM_Menu = New FRM_Menu(controlador, edificio)
        CLS_Controlador.Abrir_Formulario(objMenu, False)
        Me.Hide()
        Me.Dispose(True)
    End Sub

    Private Sub btnAzapa_Click(sender As System.Object, e As System.EventArgs) Handles btnAzapa.Click
        edificio = 2
        Dim objMenu As FRM_Menu = New FRM_Menu(controlador, edificio)
        CLS_Controlador.Abrir_Formulario(objMenu, False)
        Me.Hide()
        Me.Dispose(True)
    End Sub

    'Private Sub FRM_Atencion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    '    Me.Timer1.Start()
    'End Sub

    'Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
    '    Me.Hide()
    '    Me.Dispose(True)
    'End Sub
End Class