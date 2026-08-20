Public Class CLS_NedocsCedocsBD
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

    Sub New(ByVal registro As SqlClient.SqlDataReader)
        ID_Indicador = registro("ID")
        FechaDigit = registro("FechaDigit")
        HoraDigit = registro("HoraDigit")
        timeInterval = registro("timeInterval")
        NPacSalaEspera = registro("NPacSalaEspera")
        NPacURG = registro("NPacAtencionMedicaURG")
        NPacPediatrico = registro("NPacPediatrico")
        NPacObstetra = registro("NPacObstetra")
        NPacAdulto = registro("NPacAdulto")
        NCamasHo = registro("NCamasHo")
        TEPIL = registro("TEPIL_Float")
        TEPSEL = registro("TEPSEL_Float")
        NPacHoURG = registro("NPacHoURG")
        NPacObsURG = registro("NPacObsURG")
        NPacVM = registro("NPacVM")
        NPacESI2 = registro("NPacESI2")
        NPacESI3 = registro("NPacESI3")
        NPacRea = registro("NPacRea")
        NPacPendingTransfer = registro("NPacPendingTransfer")
        NCamDispURG = registro("NCamDispURG")
        NCamProcedimientos = registro("NCamProcedimientos")
        NCamAltoRiesgo = registro("NCamAltoRiesgo")
        NCamBox = registro("NCamBox")
    End Sub

    Public Property obtID_BD As Int64
        Get
            Return ID_Indicador
        End Get
        Set(value As Int64)
            ID_Indicador = value
        End Set
    End Property

    Public Property obtFechaDigit_BD As String
        Get
            Return FechaDigit
        End Get
        Set(value As String)
            FechaDigit = value
        End Set
    End Property

    Public Property obtHoraDigit_BD As String
        Get
            Return HoraDigit
        End Get
        Set(value As String)
            HoraDigit = value
        End Set
    End Property

    Public Property obtTimeInterval_BD As Integer
        Get
            Return timeInterval
        End Get
        Set(value As Integer)
            timeInterval = value
        End Set
    End Property

    Public Property obtNPacSalaEspera_BD As Integer
        Get
            Return NPacSalaEspera
        End Get
        Set(value As Integer)
            NPacSalaEspera = value
        End Set
    End Property

    Public Property obtNPacPediatrico_BD As Integer
        Get
            Return NPacPediatrico
        End Get
        Set(value As Integer)
            NPacPediatrico = value
        End Set
    End Property

    Public Property obtNPacObstetra_BD As Integer
        Get
            Return NPacObstetra
        End Get
        Set(value As Integer)
            NPacObstetra = value
        End Set
    End Property

    Public Property obtNPacAdulto_BD As Integer
        Get
            Return NPacAdulto
        End Get
        Set(value As Integer)
            NPacAdulto = value
        End Set
    End Property

    Public Property obtNCamasHo_BD As Integer
        Get
            Return NCamasHo
        End Get
        Set(value As Integer)
            NCamasHo = value
        End Set
    End Property

    Public Property obtTEPIL_BD As String
        Get
            Return TEPIL
        End Get
        Set(value As String)
            TEPIL = value
        End Set
    End Property

    Public Property obtTEPSEL_BD As String
        Get
            Return TEPSEL
        End Get
        Set(value As String)
            TEPSEL = value
        End Set
    End Property

    Public Property obtNPacURG_BD As Integer
        Get
            Return NPacURG
        End Get
        Set(value As Integer)
            NPacURG = value
        End Set
    End Property

    Public Property obtNPacHoURG_BD As Integer
        Get
            Return NPacHoURG
        End Get
        Set(value As Integer)
            NPacHoURG = value
        End Set
    End Property

    Public Property obtNPacObsURG_BD As Integer
        Get
            Return NPacObsURG
        End Get
        Set(value As Integer)
            NPacObsURG = value
        End Set
    End Property

    Public Property obtNPacVM_BD As Integer
        Get
            Return NPacVM
        End Get
        Set(value As Integer)
            NPacVM = value
        End Set
    End Property

    Public Property obtNPacESI2_BD As Integer
        Get
            Return NPacESI2
        End Get
        Set(value As Integer)
            NPacESI2 = value
        End Set
    End Property

    Public Property obtNPacESI3_BD As Integer
        Get
            Return NPacESI3
        End Get
        Set(value As Integer)
            NPacESI3 = value
        End Set
    End Property

    Public Property obtNPacRea_BD As Integer
        Get
            Return NPacRea
        End Get
        Set(value As Integer)
            NPacRea = value
        End Set
    End Property

    Public Property obtNPacPendingTransfer_BD As Integer
        Get
            Return NPacPendingTransfer
        End Get
        Set(value As Integer)
            NPacPendingTransfer = value
        End Set
    End Property

    Public Property obtNCamDispURG_BD As Integer
        Get
            Return NCamDispURG
        End Get
        Set(value As Integer)
            NCamDispURG = value
        End Set
    End Property

    Public Property obtNCamProcedimientos_BD As Integer
        Get
            Return NCamProcedimientos
        End Get
        Set(value As Integer)
            NCamProcedimientos = value
        End Set
    End Property

    Public Property obtNCamAltoRiesgo_BD As Integer
        Get
            Return NCamAltoRiesgo
        End Get
        Set(value As Integer)
            NCamAltoRiesgo = value
        End Set
    End Property

    Public Property obtNCamBox_BD As Integer
        Get
            Return NCamBox
        End Get
        Set(value As Integer)
            NCamBox = value
        End Set
    End Property

    Friend Shared Function Instancia() As Object
        Throw New NotImplementedException()
    End Function
End Class
