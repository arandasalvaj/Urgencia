Public Class FRM_Presentacion
    Private controlador As CLS_Controlador
    Sub New(_controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
    End Sub
    Private Sub Timer1_Tick(sender As System.Object, e As System.EventArgs) Handles Timer1.Tick
        Me.Hide()
        Me.Dispose(True)

        Dim activo As Integer = controlador.obtnerUrgenciasActivas()

        If activo > 1 Then
            Dim objAtencion As FRM_Atencion = New FRM_Atencion(controlador)
            CLS_Controlador.Abrir_Formulario(objAtencion, False)
        Else
            Dim objMenu As FRM_Menu = New FRM_Menu(controlador, 2)
            CLS_Controlador.Abrir_Formulario(objMenu, False)
        End If

        ' Dim objAtencion As FRM_Atencion = New FRM_Atencion(controlador)
        ' CLS_Controlador.Abrir_Formulario(objAtencion, False)

    End Sub

    Private Sub FRM_Presentacion_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Me.Timer1.Start()
        lb_version.Text = "Version : " & My.Application.Info.Version.ToString()
        txt_admisor_conectado.Text = controlador.BuscarUsuario(Trim(controlador.get_Usuario.obtUsuario))
    End Sub

End Class