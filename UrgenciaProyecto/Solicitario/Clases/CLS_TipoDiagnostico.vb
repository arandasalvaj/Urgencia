Namespace Clases
    Public Class CLS_TipoDiagnostico
        Private TAB_Codigo As String
        Private TAB_Descripcion As String

        Public Sub New(ByVal tabCodigo As String, ByVal tabDescripcion As String)
            TAB_Codigo = tabCodigo
            TAB_Descripcion = tabDescripcion
        End Sub

        Public Sub New()
        End Sub

        Public Property TabCodigo() As String
            Get
                Return TAB_Codigo
            End Get
            Set(ByVal value As String)
                TAB_Codigo = value
            End Set
        End Property

        Public Property TabDescripcion() As String
            Get
                Return TAB_Descripcion
            End Get
            Set(ByVal value As String)
                TAB_Descripcion = value
            End Set
        End Property
    End Class
End Namespace