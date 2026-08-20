Namespace Formularios.Imagenologia
    Public Class VisorIma
        Public Sub New(ByVal ruta As String)

            ' Esta llamada es exigida por el diseñador.
            InitializeComponent()

            ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
            wbVerImagenes.Url = New Uri(ruta)
        End Sub
    End Class
End NameSpace