Public Class CLS_LugarAtencionBD
    Private camillaBD As String
    Private lugarBD As String
    Private boxBD As String
    Private salaBD As String
    Private codboxBD As String
    Private codCamillaBD As String
    Private estadoCamillaBD As String

    Sub New(registro As SqlClient.SqlDataReader)
        codboxBD = registro("CBOX")
        boxBD = registro("DBOX")
        lugarBD = registro("LUGAR")
        codCamillaBD = registro("CCAMILLA")
        camillaBD = registro("DCAMILLA")
        salaBD = registro("SALA")
        estadoCamillaBD = registro("ESTCAMILLA")
    End Sub

    Public Property getCamillaBD As String
        Get
            Return camillaBD
        End Get
        Set(value As String)
            camillaBD = value
        End Set
    End Property

    Public Property getLugarBD As String
        Get
            Return lugarBD
        End Get
        Set(value As String)
            lugarBD = value
        End Set
    End Property

    Public Property getBoxBD As String
        Get
            Return boxBD
        End Get
        Set(value As String)
            boxBD = value
        End Set
    End Property

    Public Property getSalaBD As String
        Get
            Return salaBD
        End Get
        Set(value As String)
            salaBD = value
        End Set
    End Property

    Public Property getCodboxBD As String
        Get
            Return codboxBD
        End Get
        Set(value As String)
            codboxBD = value
        End Set
    End Property

    Public Property getCodCamillaBD As String
        Get
            Return codCamillaBD
        End Get
        Set(value As String)
            codCamillaBD = value
        End Set
    End Property

    Public Property getEstadoCamillaBD As String
        Get
            Return estadoCamillaBD
        End Get
        Set(value As String)
            estadoCamillaBD = value
        End Set
    End Property
End Class
