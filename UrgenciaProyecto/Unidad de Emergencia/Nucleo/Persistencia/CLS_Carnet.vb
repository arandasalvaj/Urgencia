Public Class CLS_Carnet
    Private archivo As String
    Private nombre As String
    Private fecha As String

    Sub New(identidad As CLS_CarnetBD)
        If identidad Is Nothing Then
            Return
        End If
        archivo = identidad.obtArchivoBD
        nombre = identidad.obtNombreBD
        fecha = identidad.obtFechaBD
    End Sub
    Public Property obtArchivo() As String
        Get
            Return archivo
        End Get
        Set(value As String)
            archivo = value
        End Set
    End Property

    Public Property obtNombre() As String
        Get
            Return nombre
        End Get
        Set(value As String)
            nombre = value
        End Set
    End Property
    Public Property obtFecha() As String
        Get
            Return fecha
        End Get
        Set(value As String)
            fecha = value
        End Set
    End Property
End Class
