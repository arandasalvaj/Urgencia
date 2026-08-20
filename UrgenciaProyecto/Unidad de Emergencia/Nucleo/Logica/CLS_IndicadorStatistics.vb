Public Class CLS_IndicadorStatistics
    Private timeInterval As Integer
    Private FechaDigit As String
    Private Usuario As String
    Private tipoProfesional As String
    Private userSaturacion As Integer
    Private userMood As Integer
    Private Id_Calculo As Int64

    Sub New(ByVal _timeIntervar As Integer, ByVal _FechaDigit As String, ByVal _Usuario As String, ByVal _tipoProfesional As String,
            ByVal _userSaturacion As Integer, ByVal _userMood As Integer, ByVal IdCalculo As Int64)
        timeInterval = _timeIntervar
        FechaDigit = _FechaDigit
        Usuario = _Usuario
        tipoProfesional = _tipoProfesional
        userSaturacion = _userSaturacion
        userMood = _userMood
        Id_Calculo = IdCalculo
    End Sub

    Public Property obtTimeInterval As Integer
        Get
            Return timeInterval
        End Get
        Set(value As Integer)
            timeInterval = value
        End Set
    End Property

    Public Property obtFechaDigit As String
        Get
            Return FechaDigit
        End Get
        Set(value As String)
            FechaDigit = value
        End Set
    End Property

    Public Property obtUsuario As String
        Get
            Return Usuario
        End Get
        Set(value As String)
            Usuario = value
        End Set
    End Property

    Public Property obtTipoProfesional As String
        Get
            Return tipoProfesional
        End Get
        Set(value As String)
            tipoProfesional = value
        End Set
    End Property

    Public Property obtUserSaturacion As Integer
        Get
            Return userSaturacion
        End Get
        Set(value As Integer)
            userSaturacion = value
        End Set
    End Property

    Public Property obtUserMood As Integer
        Get
            Return userMood
        End Get
        Set(value As Integer)
            userMood = value
        End Set
    End Property

    Public Property obtId_Calculo As Int64
        Get
            Return Id_Calculo
        End Get
        Set(value As Int64)
            Id_Calculo = value
        End Set
    End Property
End Class
