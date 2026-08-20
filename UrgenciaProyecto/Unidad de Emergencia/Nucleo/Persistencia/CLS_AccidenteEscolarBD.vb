Public Class CLS_AccidenteEscolarBD
    Inherits CLS_AccidenteBD
    Private ocasionBD As String
    Private ageCausaBD As String
    Private diaBD As String
    Private mecanismoBD As String
    Private rutEmpBD As String
    Private nombreEmpBD As String
    Private colegioCodigoBD As String
    Private cursoCodigoBD As String
    Private jornadaCodigoBD As String
    Private ubicacionBD As String
    Private regionCodigoBD As String
    Private ciudadCodigoBD As String
    Private comunaCodigoBD As String
    Private observacionBD As String
    Private estadoBD As String
    Private tipoEstablecimientoCodigoBD As String
    Private establecimientoCodigoBD As String

    Sub New(registro As SqlClient.SqlDataReader)
        MyBase.New(registro)
        ocasionBD = RTrim(registro("ACC_Ocasion"))
        ageCausaBD = RTrim(registro("ACC_AgeCausa"))
        diaBD = RTrim(registro("ACC_Dia"))
        mecanismoBD = RTrim(registro("ACC_Mecanismo"))
        rutEmpBD = registro("ACC_RutEmp")
        nombreEmpBD = registro("ACC_NombreEmp")
        colegioCodigoBD = registro("TAB_ColegioCodigo")
        cursoCodigoBD = registro("TAB_CursoCodigo")
        jornadaCodigoBD = registro("TAB_JornadaCodigo")
        ubicacionBD = registro("ACC_Ubicacion")
        regionCodigoBD = RTrim(registro("TAB_Region_Codigo"))
        ciudadCodigoBD = RTrim(registro("TAB_Ciudad_Codigo"))
        comunaCodigoBD = RTrim(registro("TAB_Comuna_Codigo"))
        observacionBD = registro("ACC_Observacion")
        estadoBD = registro("ACC_Estado")
        tipoEstablecimientoCodigoBD = registro("TAB_TipoEstablecimiento")
        establecimientoCodigoBD = registro("TAB_EstabEducacional")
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

    Public Property obtNombreEmp() As String
        Get
            Return nombreEmpBD
        End Get
        Set(value As String)
            nombreEmpBD = value
        End Set
    End Property

    Public Property obtColegioCodigoBD() As String
        Get
            Return colegioCodigoBD
        End Get
        Set(value As String)
            colegioCodigoBD = value
        End Set
    End Property

    Public Property obtCursoCodigoBD() As String
        Get
            Return cursoCodigoBD
        End Get
        Set(value As String)
            cursoCodigoBD = value
        End Set
    End Property

    Public Property obtJornadaCodigoBD() As String
        Get
            Return jornadaCodigoBD
        End Get
        Set(value As String)
            jornadaCodigoBD = value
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

    Public Property obtTipoEstablecimientoCodigoBD() As String
        Get
            Return tipoEstablecimientoCodigoBD
        End Get
        Set(value As String)
            tipoEstablecimientoCodigoBD = value
        End Set
    End Property

    Public Property obtEstablecimientoCodigoBD() As String
        Get
            Return establecimientoCodigoBD
        End Get
        Set(value As String)
            establecimientoCodigoBD = value
        End Set
    End Property
End Class
