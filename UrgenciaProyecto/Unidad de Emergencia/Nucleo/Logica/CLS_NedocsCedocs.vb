Public Class CLS_NedocsCedocs
    Private ID_Indicador As Int64
    Private FechaDigit As String
    Private HoraDigit As String
    Private timeInterval As Integer
    Private NPacSalaEspera As Integer
    Private NPacPediatrico As Integer
    Private NPacObstetra As Integer
    Private NPacAdulto As Integer
    Private NCamasHo As Integer
    Private TEPIL As String
    Private TEPSEL As String
    Private NPacURG As Integer
    Private NPacHoURG As Integer
    Private NPacObsURG As Integer
    Private NPacVM As Integer
    Private NPacESI2 As Integer
    Private NPacESI3 As Integer
    Private NPacRea As Integer
    Private NPacPendingTransfer As Integer
    Private NCamDispURG As Integer
    Private NCamProcedimientos As Integer
    Private NCamAltoRiesgo As Integer
    Private NCamBox As Integer

    Sub New(ByVal registro As CLS_NedocsCedocsBD)
        If registro Is Nothing Then
            Return
        End If
        ID_Indicador = registro.obtID_BD
        FechaDigit = registro.obtFechaDigit_BD
        HoraDigit = registro.obtHoraDigit_BD
        timeInterval = registro.obtTimeInterval_BD
        NPacSalaEspera = registro.obtNPacSalaEspera_BD
        NPacPediatrico = registro.obtNPacPediatrico_BD
        NPacObstetra = registro.obtNPacObstetra_BD
        NPacAdulto = registro.obtNPacAdulto_BD
        NCamasHo = registro.obtNCamasHo_BD
        TEPIL = registro.obtTEPIL_BD
        TEPSEL = registro.obtTEPSEL_BD
        NPacURG = registro.obtNPacURG_BD
        NPacHoURG = registro.obtNPacHoURG_BD
        NPacObsURG = registro.obtNPacObsURG_BD
        NPacVM = registro.obtNPacVM_BD
        NPacESI2 = registro.obtNPacESI2_BD
        NPacESI3 = registro.obtNPacESI3_BD
        NPacRea = registro.obtNPacRea_BD
        NPacPendingTransfer = registro.obtNPacPendingTransfer_BD
        NCamDispURG = registro.obtNCamDispURG_BD
        NCamProcedimientos = registro.obtNCamProcedimientos_BD
        NCamAltoRiesgo = registro.obtNCamAltoRiesgo_BD
        NCamBox = registro.obtNCamBox_BD
    End Sub

    Public Property obtID As Int64
        Get
            Return ID_Indicador
        End Get
        Set(value As Int64)
            ID_Indicador = value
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

    Public Property obtHoraDigit As String
        Get
            Return HoraDigit
        End Get
        Set(value As String)
            HoraDigit = value
        End Set
    End Property

    Public Property obtTimeInterval As Integer
        Get
            Return timeInterval
        End Get
        Set(value As Integer)
            timeInterval = value
        End Set
    End Property

    Public Property obtNPacSalaEspera As Integer
        Get
            Return NPacSalaEspera
        End Get
        Set(value As Integer)
            NPacSalaEspera = value
        End Set
    End Property

    Public Property obtNPacPediatrico As Integer
        Get
            Return NPacPediatrico
        End Get
        Set(value As Integer)
            NPacPediatrico = value
        End Set
    End Property

    Public Property obtNPacObstetra As Integer
        Get
            Return NPacObstetra
        End Get
        Set(value As Integer)
            NPacObstetra = value
        End Set
    End Property

    Public Property obtNPacAdulto As Integer
        Get
            Return NPacAdulto
        End Get
        Set(value As Integer)
            NPacAdulto = value
        End Set
    End Property

    Public Property obtNCamasHo As Integer
        Get
            Return NCamasHo
        End Get
        Set(value As Integer)
            NCamasHo = value
        End Set
    End Property

    Public Property obtTEPIL As String
        Get
            Return TEPIL
        End Get
        Set(value As String)
            TEPIL = value
        End Set
    End Property

    Public Property obtTEPSEL As String
        Get
            Return TEPSEL
        End Get
        Set(value As String)
            TEPSEL = value
        End Set
    End Property

    Public Property obtNPacURG As Integer
        Get
            Return NPacURG
        End Get
        Set(value As Integer)
            NPacURG = value
        End Set
    End Property

    Public Property obtNPacHoURG As Integer
        Get
            Return NPacHoURG
        End Get
        Set(value As Integer)
            NPacHoURG = value
        End Set
    End Property

    Public Property obtNPacObsURG As Integer
        Get
            Return NPacObsURG
        End Get
        Set(value As Integer)
            NPacObsURG = value
        End Set
    End Property

    Public Property obtNPacVM As Integer
        Get
            Return NPacVM
        End Get
        Set(value As Integer)
            NPacVM = value
        End Set
    End Property

    Public Property obtNPacESI2 As Integer
        Get
            Return NPacESI2
        End Get
        Set(value As Integer)
            NPacESI2 = value
        End Set
    End Property

    Public Property obtNPacESI3 As Integer
        Get
            Return NPacESI3
        End Get
        Set(value As Integer)
            NPacESI3 = value
        End Set
    End Property

    Public Property obtNPacRea As Integer
        Get
            Return NPacRea
        End Get
        Set(value As Integer)
            NPacRea = value
        End Set
    End Property

    Public Property obtNPacPendingTransfer As Integer
        Get
            Return NPacPendingTransfer
        End Get
        Set(value As Integer)
            NPacPendingTransfer = value
        End Set
    End Property

    Public Property obtNCamDispURG As Integer
        Get
            Return NCamDispURG
        End Get
        Set(value As Integer)
            NCamDispURG = value
        End Set
    End Property

    Public Property obtNCamProcedimientos As Integer
        Get
            Return NCamProcedimientos
        End Get
        Set(value As Integer)
            NCamProcedimientos = value
        End Set
    End Property

    Public Property obtNCamAltoRiesgo As Integer
        Get
            Return NCamAltoRiesgo
        End Get
        Set(value As Integer)
            NCamAltoRiesgo = value
        End Set
    End Property

    Public Property obtNCamBox As Integer
        Get
            Return NCamBox
        End Get
        Set(value As Integer)
            NCamBox = value
        End Set
    End Property
End Class
