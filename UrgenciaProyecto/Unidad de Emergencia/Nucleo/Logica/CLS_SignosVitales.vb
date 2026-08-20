Public Class CLS_SignosVitales
    Inherits CLS_Registro
    Private presion As String
    Private pulso As String
    Private respiracion As String
    Private temperatura As String
    Private tempRectal As String
    Private tempGlicemia As String
    Private glasgow As String
    Private sat02 As String
    Private eva As String
    Private fio2 As String
    Private pam As String

    Sub New(signosvitalesBD As CLS_SignosVitalesBD)
        MyBase.New(signosvitalesBD)
        presion = signosvitalesBD.obtPresionBD
        pulso = signosvitalesBD.obtPulsoBD
        respiracion = signosvitalesBD.obtRespiracionBD
        temperatura = signosvitalesBD.obtTemperaturaBD
        tempRectal = signosvitalesBD.obtTempRectalBD
        tempGlicemia = signosvitalesBD.obtTempGlicemiaBD
        glasgow = signosvitalesBD.obtGlasgowBD
        sat02 = signosvitalesBD.obtsat02BD
        eva = signosvitalesBD.obtevaBD
        fio2 = signosvitalesBD.obtfioBD
        pam = signosvitalesBD.obtPamBD
    End Sub
    Public Property obtsat02() As String
        Get
            Return sat02
        End Get
        Set(value As String)
            sat02 = value
        End Set
    End Property
    Public Property obteva() As String
        Get
            Return eva
        End Get
        Set(value As String)
            eva = value
        End Set
    End Property
    Public Property obtfio() As String
        Get
            Return fio2
        End Get
        Set(value As String)
            fio2 = value
        End Set
    End Property
    Public Property obtPam() As String
        Get
            Return pam
        End Get
        Set(value As String)
            pam = value
        End Set
    End Property
    Public Property obtPresion() As String
        Get
            Return presion
        End Get
        Set(value As String)
            presion = value
        End Set
    End Property

    Public Property obtPulso() As String
        Get
            Return pulso
        End Get
        Set(value As String)
            pulso = value
        End Set
    End Property

    Public Property obtRespiracion() As String
        Get
            Return respiracion
        End Get
        Set(value As String)
            respiracion = value
        End Set
    End Property

    Public Property obtTemperatura() As String
        Get
            Return temperatura
        End Get
        Set(value As String)
            temperatura = value
        End Set
    End Property

    Public Property obtTempRectal() As String
        Get
            Return tempRectal
        End Get
        Set(value As String)
            tempRectal = value
        End Set
    End Property

    Public Property obtTempGlicemia() As String
        Get
            Return tempGlicemia
        End Get
        Set(value As String)
            tempGlicemia = value
        End Set
    End Property

    Public Property obtGlasgow() As String
        Get
            Return glasgow
        End Get
        Set(value As String)
            glasgow = value
        End Set
    End Property
End Class
