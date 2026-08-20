Public Class CLS_WebServiceBD
    Private WS_RutBD As String
    Private WS_DigitoBD As String
    Private WS_TipoEmisorBD As String
    Private WS_TipoUsuarioBD As String
    Private WS_CanalBD As String
    Private WS_ClaveBD As String


    Sub New(registro As SqlClient.SqlDataReader)
        WS_RutBD = registro("TAB_WS_Rut")
        WS_DigitoBD = registro("TAB_WS_Digito")
        WS_TipoEmisorBD = registro("TAB_WS_TipoEmisor")
        WS_TipoUsuarioBD = registro("TAB_WS_TipoUsuario")
        WS_CanalBD = registro("TAB_WS_Canal")
        WS_ClaveBD = registro("TAB_WS_Clave")
    End Sub

    Public Property obtWS_RutBD As String
        Get
            Return WS_RutBD
        End Get
        Set(value As String)
            WS_RutBD = value
        End Set
    End Property

    Public Property obtWS_DigitoBD As String
        Get
            Return WS_DigitoBD
        End Get
        Set(value As String)
            WS_DigitoBD = value
        End Set
    End Property

    Public Property obtWS_TipoEmisorBD As String
        Get
            Return WS_TipoEmisorBD
        End Get
        Set(value As String)
            WS_TipoEmisorBD = value
        End Set
    End Property

    Public Property obtWS_TipoUsuarioBD As String
        Get
            Return WS_TipoUsuarioBD
        End Get
        Set(value As String)
            WS_TipoUsuarioBD = value
        End Set
    End Property

    Public Property obtWS_CanalBD As String
        Get
            Return WS_CanalBD
        End Get
        Set(value As String)
            WS_CanalBD = value
        End Set
    End Property

    Public Property obtWS_ClaveBD As String
        Get
            Return WS_ClaveBD
        End Get
        Set(value As String)
            WS_ClaveBD = value
        End Set
    End Property
End Class

