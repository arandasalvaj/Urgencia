Public Class CLS_WebService
    Private WS_Rut As String
    Private WS_Digito As String
    Private WS_TipoEmisor As String
    Private WS_TipoUsuario As String
    Private WS_Canal As String
    Private WS_Clave As String

    Sub New(ws As CLS_WebServiceBD)
        WS_Rut = ws.obtWS_RutBD
        WS_Digito = ws.obtWS_DigitoBD
        WS_TipoEmisor = ws.obtWS_TipoEmisorBD
        WS_TipoUsuario = ws.obtWS_TipoUsuarioBD
        WS_Canal = ws.obtWS_CanalBD
        WS_Clave = ws.obtWS_ClaveBD

    End Sub

    Public Property obtWS_Rut As String
        Get
            Return WS_Rut
        End Get
        Set(value As String)
            WS_Rut = value
        End Set
    End Property

    Public Property obtWS_Digito As String
        Get
            Return WS_Digito
        End Get
        Set(value As String)
            WS_Digito = value
        End Set
    End Property

    Public Property obtWS_TipoEmisor As String
        Get
            Return WS_TipoEmisor
        End Get
        Set(value As String)
            WS_TipoEmisor = value
        End Set
    End Property

    Public Property obtWS_TipoUsuario As String
        Get
            Return WS_TipoUsuario
        End Get
        Set(value As String)
            WS_TipoUsuario = value
        End Set
    End Property

    Public Property obtWS_Canal As String
        Get
            Return WS_Canal
        End Get
        Set(value As String)
            WS_Canal = value
        End Set
    End Property

    Public Property obtWS_Clave As String
        Get
            Return WS_Clave
        End Get
        Set(value As String)
            WS_Clave = value
        End Set
    End Property
End Class
