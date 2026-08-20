Public Class CLS_AccidenteTrabajo
    Inherits CLS_Accidente
    Private ocasion As String
    Private ageCausa As String
    Private dia As String
    Private mecanismo As String
    Private rutEmp As String
    Private nombreEmp As String
    Private ubicacion As String
    Private regionCodigo As String
    Private ciudadCodigo As String
    Private comunaCodigo As String
    Private observacion As String
    Private estado As String
    Private direccion As String
    Private fono As String
    Private ocupacion As String
    Private giroEmpresa As String

    Sub New(accidenteTrabajoBD As CLS_AccidenteTrabajoBD)
        MyBase.New(accidenteTrabajoBD)
        ocasion = accidenteTrabajoBD.obtOcasionBD
        ageCausa = accidenteTrabajoBD.obtAgeCausaBD
        dia = accidenteTrabajoBD.obtDiaBD
        mecanismo = accidenteTrabajoBD.obtMecanismoBD
        rutEmp = accidenteTrabajoBD.obtRutEmpBD
        nombreEmp = accidenteTrabajoBD.obtNombreEmpBD
        ubicacion = accidenteTrabajoBD.obtUbicacionBD
        regionCodigo = accidenteTrabajoBD.obtRegionCodigoBD
        ciudadCodigo = accidenteTrabajoBD.obtCiudadCodigoBD
        comunaCodigo = accidenteTrabajoBD.obtComunaCodigoBD
        observacion = accidenteTrabajoBD.obtObservacionBD
        estado = accidenteTrabajoBD.obtEstadoBD
        direccion = accidenteTrabajoBD.obtDireccionBD
        fono = accidenteTrabajoBD.obtFonoBD
        ocupacion = accidenteTrabajoBD.obtOcupacionBD
        giroEmpresa = accidenteTrabajoBD.obtGiroEmpresaBD
    End Sub

    Public Property obtOcasion() As String
        Get
            Return ocasion
        End Get
        Set(value As String)
            ocasion = value
        End Set
    End Property

    Public Property obtAgeCausa() As String
        Get
            Return ageCausa
        End Get
        Set(value As String)
            ageCausa = value
        End Set
    End Property

    Public Property obtDia() As String
        Get
            Return dia
        End Get
        Set(value As String)
            dia = value
        End Set
    End Property

    Public Property obtMecanismo() As String
        Get
            Return mecanismo
        End Get
        Set(value As String)
            mecanismo = value
        End Set
    End Property

    Public Property obtRutEmp() As String
        Get
            Return rutEmp
        End Get
        Set(value As String)
            rutEmp = value
        End Set
    End Property

    Public Property obtNombreEmp() As String
        Get
            Return nombreEmp
        End Get
        Set(value As String)
            nombreEmp = value
        End Set
    End Property

    Public Property obtUbicacion() As String
        Get
            Return ubicacion
        End Get
        Set(value As String)
            ubicacion = value
        End Set
    End Property

    Public Property obtRegionCodigo() As String
        Get
            Return regionCodigo
        End Get
        Set(value As String)
            regionCodigo = value
        End Set
    End Property

    Public Property obtCiudadCodigo() As String
        Get
            Return ciudadCodigo
        End Get
        Set(value As String)
            ciudadCodigo = value
        End Set
    End Property

    Public Property obtComunaCodigo() As String
        Get
            Return comunaCodigo
        End Get
        Set(value As String)
            comunaCodigo = value
        End Set
    End Property

    Public Property obtObservacion() As String
        Get
            Return observacion
        End Get
        Set(value As String)
            observacion = value
        End Set
    End Property

    Public Property obtEstado() As String
        Get
            Return estado
        End Get
        Set(value As String)
            estado = value
        End Set
    End Property

    Public Property obtDireccion() As String
        Get
            Return direccion
        End Get
        Set(value As String)
            direccion = value
        End Set
    End Property

    Public Property obtFono() As String
        Get
            Return fono
        End Get
        Set(value As String)
            fono = value
        End Set
    End Property

    Public Property obtOcupacion() As String
        Get
            Return ocupacion
        End Get
        Set(value As String)
            ocupacion = value
        End Set
    End Property

    Public Property obtGiroEmpresa() As String
        Get
            Return giroEmpresa
        End Get
        Set(value As String)
            giroEmpresa = value
        End Set
    End Property
End Class
