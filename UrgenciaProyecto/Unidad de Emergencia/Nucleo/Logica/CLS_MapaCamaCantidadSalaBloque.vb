Public Class CLS_MapaCamaCantidadSalaBloque
    Private _numeroPieza As String
    Public Property numeroPieza() As String
        Get
            Return _numeroPieza
        End Get
        Set(value As String)
            _numeroPieza = value
        End Set
    End Property

    Private _tipoCama As String
    Public Property tipoCama() As String
        Get
            Return _tipoCama
        End Get
        Set(value As String)
            _tipoCama = value
        End Set
    End Property

    Public Sub New(numeroPieza As String, tipoCama As String)
        Me.numeroPieza = numeroPieza
        Me.tipoCama = tipoCama
    End Sub
End Class
