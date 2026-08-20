Namespace Clases.Farmacia
    Public Class TipoReceta
        Property Key() As KeyValuePair(Of String, Integer)
            Get

            End Get
            Set(value As KeyValuePair(Of String, Integer))

            End Set
        End Property
        Property Value() As String
            Get

            End Get
            Set(value As String)

            End Set
        End Property

        Public Sub New(tipo As String, meses As Integer, caption As String)
            Me.Key = New KeyValuePair(Of String, Integer)(tipo, meses)
            Me.Value = caption
        End Sub
    End Class
End NameSpace