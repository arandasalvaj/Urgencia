Public Class CLS_EventoImprimir
    Inherits EventArgs

    Private _idSolicitud As String
    Public Property idSolicitud() As String
        Get
            Return _idSolicitud
        End Get
        Set(ByVal value As String)
            _idSolicitud = value
        End Set
    End Property

    Private _tipoSolicitud As Integer
    Public Property tipoSolicitud() As Integer
        Get
            Return _tipoSolicitud
        End Get
        Set(ByVal value As Integer)
            _tipoSolicitud = value
        End Set
    End Property

    Private _numeroPaciente As Double
    Public Property numeroPaciente() As Double
        Get
            Return _numeroPaciente
        End Get
        Set(ByVal value As Double)
            _numeroPaciente = value
        End Set
    End Property

    Public Sub New(ByVal idSolicitud As String)
        Me.idSolicitud = idSolicitud
    End Sub

    Private _correlativoExamen As Integer
    Public Property correlativoExamen() As Integer
        Get
            Return _correlativoExamen
        End Get
        Set(ByVal value As Integer)
            _correlativoExamen = value
        End Set
    End Property

    Public Sub New(ByVal idSolicitud As String, ByVal tipoSolicitud As Integer, ByVal numeroPaciente As Double)
        Me.idSolicitud = idSolicitud
        Me.tipoSolicitud = tipoSolicitud
        Me.numeroPaciente = numeroPaciente
    End Sub
End Class
