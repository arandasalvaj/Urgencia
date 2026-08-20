Public Class CLS_TrasladoALaRed
    Private _sintomatologia As String
    Public Property sintomatologia() As String
        Get
            Return _sintomatologia
        End Get
        Set(ByVal value As String)
            _sintomatologia = value
        End Set
    End Property

    Private _examenGeneral As String
    Public Property examenGeneral() As String
        Get
            Return _examenGeneral
        End Get
        Set(ByVal value As String)
            _examenGeneral = value
        End Set
    End Property

    Private _examenApoyo As String
    Public Property examenApoyo() As String
        Get
            Return _examenApoyo
        End Get
        Set(ByVal value As String)
            _examenApoyo = value
        End Set
    End Property

    Private _tratamientos As String
    Public Property tratamientos() As String
        Get
            Return _tratamientos
        End Get
        Set(ByVal value As String)
            _tratamientos = value
        End Set
    End Property

    Private _motivo As String
    Public Property motivo() As String
        Get
            Return _motivo
        End Get
        Set(ByVal value As String)
            _motivo = value
        End Set
    End Property

    Public Sub New(ByVal sintomatologia As String, ByVal examenGeneral As String, ByVal examenApoyo As String, _
                   ByVal tratamientos As String, ByVal motivo As String)
        Me.sintomatologia = sintomatologia
        Me.examenGeneral = examenGeneral
        Me.examenApoyo = examenApoyo
        Me.tratamientos = tratamientos
        Me.motivo = motivo
    End Sub

    Public Sub New(ByVal lector As SqlClient.SqlDataReader)
        Try
            Me.sintomatologia = lector("sintomatologia")
        Catch ex As Exception
            Me.sintomatologia = ""
        End Try
        Try
            Me.examenGeneral = lector("examenGeneral")
        Catch ex As Exception
            Me.examenGeneral = ""
        End Try
        Try
            Me.examenApoyo = lector("examenApoyo")
        Catch ex As Exception
            Me.examenApoyo = ""
        End Try
        Try
            Me.tratamientos = lector("tratamientos")
        Catch ex As Exception
            Me.tratamientos = ""
        End Try
        Try
            Me.motivo = lector("motivo")
        Catch ex As Exception
            Me.motivo = ""
        End Try
    End Sub
End Class
