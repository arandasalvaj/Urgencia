Public Class CLS_DiagnosticoCIE10
    Private codigo As String
    Private descripcion As String

    Sub New(_codigo As String, _descripcion As String)
        codigo = _codigo
        descripcion = _descripcion
    End Sub

    Property obtCodigo()
        Get
            Return codigo
        End Get
        Set(value)
            codigo = value
        End Set
    End Property

    Property obtDescripcion()
        Get
            Return descripcion
        End Get
        Set(value)
            descripcion = value
        End Set
    End Property
End Class
