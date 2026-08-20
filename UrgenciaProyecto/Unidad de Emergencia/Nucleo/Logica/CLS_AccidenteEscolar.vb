Public Class CLS_AccidenteEscolar
    Inherits CLS_Accidente
    Private ocasion As String
    Private ageCausa As String
    Private dia As String
    Private mecanismo As String
    Private rutEmp As String
    Private nombreEmp As String
    Private colegioCodigo As String
    Private cursoCodigo As String
    Private jornadaCodigo As String
    Private ubicacion As String
    Private regionCodigo As String
    Private ciudadCodigo As String
    Private comunaCodigo As String
    Private observacion As String
    Private estado As String
    Private tipoEstablecimientoCodigo As String
    Private establecimientoCodigo As String

    Sub New(accidenteEscolarBD As CLS_AccidenteEscolarBD)
        MyBase.New(accidenteEscolarBD)
        ocasion = accidenteEscolarBD.obtOcasionBD
        ageCausa = accidenteEscolarBD.obtAgeCausaBD
        dia = accidenteEscolarBD.obtDiaBD
        mecanismo = accidenteEscolarBD.obtMecanismoBD
        rutEmp = accidenteEscolarBD.obtRutEmpBD
        nombreEmp = accidenteEscolarBD.obtNombreEmp
        colegioCodigo = accidenteEscolarBD.obtColegioCodigoBD
        cursoCodigo = accidenteEscolarBD.obtCursoCodigoBD
        jornadaCodigo = accidenteEscolarBD.obtJornadaCodigoBD
        ubicacion = accidenteEscolarBD.obtUbicacionBD
        regionCodigo = accidenteEscolarBD.obtRegionCodigoBD
        ciudadCodigo = accidenteEscolarBD.obtCiudadCodigoBD
        comunaCodigo = accidenteEscolarBD.obtComunaCodigoBD
        observacion = accidenteEscolarBD.obtObservacionBD
        estado = accidenteEscolarBD.obtEstadoBD
        tipoEstablecimientoCodigo = accidenteEscolarBD.obtTipoEstablecimientoCodigoBD
        establecimientoCodigo = accidenteEscolarBD.obtEstablecimientoCodigoBD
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

    Public Property obtColegioCodigo() As String
        Get
            Return colegioCodigo
        End Get
        Set(value As String)
            colegioCodigo = value
        End Set
    End Property

    Public Property obtCursoCodigo() As String
        Get
            Return cursoCodigo
        End Get
        Set(value As String)
            cursoCodigo = value
        End Set
    End Property

    Public Property obtJornadaCodigo() As String
        Get
            Return jornadaCodigo
        End Get
        Set(value As String)
            jornadaCodigo = value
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

    Public Property obtTipoEstablecimientoCodigo() As String
        Get
            Return tipoEstablecimientoCodigo
        End Get
        Set(value As String)
            tipoEstablecimientoCodigo = value
        End Set
    End Property

    Public Property obtEstablecimientoCodigo() As String
        Get
            Return establecimientoCodigo
        End Get
        Set(value As String)
            establecimientoCodigo = value
        End Set
    End Property
End Class
