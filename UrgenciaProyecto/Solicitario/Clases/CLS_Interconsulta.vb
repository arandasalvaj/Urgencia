Public Class CLS_Interconsulta
    Private _establecimiento As Integer
    Public Property establecimiento() As Integer
        Get
            Return _establecimiento
        End Get
        Set(ByVal value As Integer)
            _establecimiento = value
        End Set
    End Property
    Private _especialidad As String
    Public Property especialidad() As String
        Get
            Return _especialidad
        End Get
        Set(ByVal value As String)
            _especialidad = value
        End Set
    End Property
    Private _tipoInterconsulta As String
    Public Property tipoInterconsulta() As String
        Get
            Return _tipoInterconsulta
        End Get
        Set(ByVal value As String)
            _tipoInterconsulta = value
        End Set
    End Property
    Private _descripcionOtro As String
    Public Property descripcionOtro() As String
        Get
            Return _descripcionOtro
        End Get
        Set(ByVal value As String)
            _descripcionOtro = value
        End Set
    End Property
    Private _fundamento As String
    Public Property fundamento() As String
        Get
            Return _fundamento
        End Get
        Set(ByVal value As String)
            _fundamento = value
        End Set
    End Property
    Private _examenRealizado As String
    Property examenRealizado() As String
        Get
            Return _examenRealizado
        End Get
        Set(ByVal value As String)
            _examenRealizado = value
        End Set
    End Property

    Property diagnostico() As String
    Property problemaGes() As String

    Public Sub New(ByVal establecimiento As Integer, _
        ByVal especialidad As String, _
        ByVal tipoInterconsulta As String, _
        ByVal descripcionOtro As String, _
        ByVal fundamento As String, _
        ByVal examenRealizado As String, _
                   diagnostico As String, _
                   problemaGes As String)
        _establecimiento = establecimiento
        _especialidad = especialidad
        _tipoInterconsulta = tipoInterconsulta
        _descripcionOtro = descripcionOtro
        _fundamento = fundamento
        _examenRealizado = examenRealizado

        Me.diagnostico = diagnostico
        Me.problemaGes = problemaGes
    End Sub

    Public Sub New(ByVal reader As SqlClient.SqlDataReader)
        _establecimiento = reader("destinoEstablecimento")
        _especialidad = reader("destinoEspecialidad")
        _tipoInterconsulta = reader("tipo")
        _descripcionOtro = reader("otrosTipo")
        _fundamento = reader("fundamento")
        _examenRealizado = reader("examenesRealizados")
        diagnostico = reader("diagnostico")
        problemaGes = reader("problemaGes")
    End Sub
End Class
