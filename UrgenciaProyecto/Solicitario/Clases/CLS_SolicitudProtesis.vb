Public Class CLS_SolicitudProtesis

    Private _tipoProtesis As String
    Public Property tipoProtesis() As String
        Get
            Return _tipoProtesis
        End Get
        Set(ByVal value As String)
            _tipoProtesis = value
        End Set
    End Property

    Private _diagnostico As String
    Public Property diagnostico() As String
        Get
            Return _diagnostico
        End Get
        Set(ByVal value As String)
            _diagnostico = value
        End Set
    End Property

    Private _informeSocial As String
    Public Property informeSocial() As String
        Get
            Return _informeSocial
        End Get
        Set(ByVal value As String)
            _informeSocial = value
        End Set
    End Property

    Public Sub New(ByVal tipoProtesis As String, ByVal diagnosticto As String, ByVal informeSocial As String)
        _tipoProtesis = tipoProtesis
        _diagnostico = diagnosticto
        _informeSocial = informeSocial
    End Sub

    Public Sub New(ByVal reader As SqlClient.SqlDataReader)
        _tipoProtesis = reader("HCE_TipoProtesis")
        _diagnostico = reader("HCE_Diagnostico")
        _informeSocial = reader("HCE_InformeSocial")
    End Sub
End Class
