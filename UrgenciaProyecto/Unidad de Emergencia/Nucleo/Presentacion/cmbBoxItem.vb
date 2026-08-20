Public Class cmbBoxItem
    Private _codigo As Integer
    Private _texto As String
    Public ReadOnly Property codigo As Integer
        Get
            Return _codigo
        End Get
    End Property

    Public ReadOnly Property texto As String
        Get
            Return _texto
        End Get
    End Property

    Public Sub New(codigo As Integer, texto As String)
        _codigo = codigo
        _texto = texto
    End Sub

    Public Overrides Function ToString() As String
        Return _texto
    End Function
End Class
