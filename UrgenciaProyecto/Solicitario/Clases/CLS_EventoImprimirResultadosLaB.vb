Public Class CLS_EventoImprimirResultadosLab
    Inherits EventArgs

    Private _xml As String
    Public Property xml() As String
        Get
            Return _xml
        End Get
        Set(ByVal value As String)
            _xml = value
        End Set
    End Property

    Public Sub New(ByVal xml As String)
        Me.xml = xml
    End Sub
End Class
