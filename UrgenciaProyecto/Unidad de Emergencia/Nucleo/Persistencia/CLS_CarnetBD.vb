
Public Class CLS_CarnetBD

    Private archivoBD As String
    Private nombreBD As String
    Private fechaBD As String

    Sub New(registro As SqlClient.SqlDataReader)
        archivoBD = registro("ARCHIVO")
        nombreBD = registro("NOMBRE")
        fechaBD = registro("FECHA")
    End Sub
    Public Property obtArchivoBD() As String
        Get
            Return archivoBD
        End Get
        Set(value As String)
            archivoBD = value
        End Set
    End Property

    Public Property obtNombreBD() As String
        Get
            Return nombreBD
        End Get
        Set(value As String)
            nombreBD = value
        End Set
    End Property
    Public Property obtFechaBD() As String
        Get
            Return fechaBD
        End Get
        Set(value As String)
            fechaBD = value
        End Set
    End Property
End Class
