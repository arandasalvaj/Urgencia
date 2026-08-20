Public Class CLS_SignosVitalesBD
    Inherits CLS_RegistroBD
    Private presionBD As String
    Private pulsoBD As String
    Private respiracionBD As String
    Private temperaturaBD As String
    Private tempRectalBD As String
    Private tempGlicemiaBD As String
    Private glasgowBD As String
    Private sat02BD As String
    Private evaBD As String
    Private fio2BD As String
    Private pamBD As String


    Sub New(registro As SqlClient.SqlDataReader)
        MyBase.New(registro)
        presionBD = registro("RPA_SIG_Presion")
        pulsoBD = registro("RPA_SIG_Pulso")
        respiracionBD = registro("RPA_SIG_Respiracion")
        temperaturaBD = registro("RPA_SIG_Temperatura")
        tempRectalBD = registro("RPA_SIG_TempRectal")
        tempGlicemiaBD = registro("RPA_SIG_TempGlicemia")
        glasgowBD = registro("RPA_SIG_Glasgow")
        sat02BD = registro("RPA_SIG_sat02")
        evaBD = registro("RPA_SIG_eva")
        fio2BD = registro("RPA_SIG_FIO2")
        pamBD = registro("URG_SIG_PAM")
    End Sub
    Public Property obtsat02BD() As String
        Get
            Return sat02BD
        End Get
        Set(value As String)
            sat02BD = value
        End Set
    End Property
    Public Property obtevaBD() As String
        Get
            Return evaBD
        End Get
        Set(value As String)
            evaBD = value
        End Set
    End Property
    Public Property obtfioBD() As String
        Get
            Return fio2BD
        End Get
        Set(value As String)
            fio2BD = value
        End Set
    End Property
    Public Property obtPamBD() As String
        Get
            Return pamBD
        End Get
        Set(value As String)
            pamBD = value
        End Set
    End Property
    Public Property obtPresionBD() As String
        Get
            Return presionBD
        End Get
        Set(value As String)
            presionBD = value
        End Set
    End Property

    Public Property obtPulsoBD() As String
        Get
            Return pulsoBD
        End Get
        Set(value As String)
            pulsoBD = value
        End Set
    End Property

    Public Property obtRespiracionBD() As String
        Get
            Return respiracionBD
        End Get
        Set(value As String)
            respiracionBD = value
        End Set
    End Property

    Public Property obtTemperaturaBD() As String
        Get
            Return temperaturaBD
        End Get
        Set(value As String)
            temperaturaBD = value
        End Set
    End Property

    Public Property obtTempRectalBD() As String
        Get
            Return tempRectalBD
        End Get
        Set(value As String)
            tempRectalBD = value
        End Set
    End Property

    Public Property obtTempGlicemiaBD() As String
        Get
            Return tempGlicemiaBD
        End Get
        Set(value As String)
            tempGlicemiaBD = value
        End Set
    End Property

    Public Property obtGlasgowBD() As String
        Get
            Return glasgowBD
        End Get
        Set(value As String)
            glasgowBD = value
        End Set
    End Property

End Class
