Public Class CLS_AccidenteTrabajoBD
    Inherits CLS_AccidenteBD
    Private ocasionBD As String
    Private ageCausaBD As String
    Private diaBD As String
    Private mecanismoBD As String
    Private rutEmpBD As String
    Private nombreEmpBD As String
    Private ubicacionBD As String
    Private regionCodigoBD As String
    Private ciudadCodigoBD As String
    Private comunaCodigoBD As String
    Private observacionBD As String
    Private estadoBD As String
    Private direccionBD As String
    Private fonoBD As String
    Private ocupacionBD As String
    Private giroEmpresaBD As String

    Sub New(registro As SqlClient.SqlDataReader)
        MyBase.New(registro)
        ocasionBD = RTrim(registro("ACC_Ocasion"))
        ageCausaBD = RTrim(registro("ACC_AgeCausa"))
        diaBD = RTrim(registro("ACC_Dia"))
        mecanismoBD = RTrim(registro("ACC_Mecanismo"))
        rutEmpBD = registro("ACC_RutEmp")
        nombreEmpBD = registro("ACC_NombreEmp")
        ubicacionBD = registro("ACC_Ubicacion")
        regionCodigoBD = RTrim(registro("TAB_Region_Codigo"))
        ciudadCodigoBD = RTrim(registro("TAB_Ciudad_Codigo"))
        comunaCodigoBD = RTrim(registro("TAB_Comuna_Codigo"))
        observacionBD = registro("ACC_Observacion")
        estadoBD = registro("ACC_Estado")
        direccionBD = registro("ACC_Direccion")
        fonoBD = registro("ACC_Fono")
        ocupacionBD = registro("ACC_Ocupacion")
        giroEmpresaBD = registro("ACC_Giro")
    End Sub

    Public Property obtOcasionBD() As String
        Get
            Return ocasionBD
        End Get
        Set(value As String)
            ocasionBD = value
        End Set
    End Property

    Public Property obtAgeCausaBD() As String
        Get
            Return ageCausaBD
        End Get
        Set(value As String)
            ageCausaBD = value
        End Set
    End Property

    Public Property obtDiaBD() As String
        Get
            Return diaBD
        End Get
        Set(value As String)
            diaBD = value
        End Set
    End Property

    Public Property obtMecanismoBD() As String
        Get
            Return mecanismoBD
        End Get
        Set(value As String)
            mecanismoBD = value
        End Set
    End Property

    Public Property obtRutEmpBD() As String
        Get
            Return rutEmpBD
        End Get
        Set(value As String)
            rutEmpBD = value
        End Set
    End Property

    Public Property obtNombreEmpBD() As String
        Get
            Return nombreEmpBD
        End Get
        Set(value As String)
            nombreEmpBD = value
        End Set
    End Property

    Public Property obtUbicacionBD() As String
        Get
            Return ubicacionBD
        End Get
        Set(value As String)
            ubicacionBD = value
        End Set
    End Property

    Public Property obtRegionCodigoBD() As String
        Get
            Return regionCodigoBD
        End Get
        Set(value As String)
            regionCodigoBD = value
        End Set
    End Property

    Public Property obtCiudadCodigoBD() As String
        Get
            Return ciudadCodigoBD
        End Get
        Set(value As String)
            ciudadCodigoBD = value
        End Set
    End Property

    Public Property obtComunaCodigoBD() As String
        Get
            Return comunaCodigoBD
        End Get
        Set(value As String)
            comunaCodigoBD = value
        End Set
    End Property

    Public Property obtObservacionBD() As String
        Get
            Return observacionBD
        End Get
        Set(value As String)
            observacionBD = value
        End Set
    End Property

    Public Property obtEstadoBD() As String
        Get
            Return estadoBD
        End Get
        Set(value As String)
            estadoBD = value
        End Set
    End Property

    Public Property obtDireccionBD() As String
        Get
            Return direccionBD
        End Get
        Set(value As String)
            direccionBD = value
        End Set
    End Property

    Public Property obtFonoBD() As String
        Get
            Return fonoBD
        End Get
        Set(value As String)
            fonoBD = value
        End Set
    End Property

    Public Property obtOcupacionBD() As String
        Get
            Return ocupacionBD
        End Get
        Set(value As String)
            ocupacionBD = value
        End Set
    End Property

    Public Property obtGiroEmpresaBD() As String
        Get
            Return giroEmpresaBD
        End Get
        Set(value As String)
            giroEmpresaBD = value
        End Set
    End Property
End Class
