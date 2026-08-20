Public Class CLS_AccidenteTransito
    Inherits CLS_Accidente
    Private rutPropietario As String
    Private nombrePropietario As String
    Private apellPaterPropietario As String
    Private apellMaterPropietario As String
    Private rutConductor As String
    Private nombreConductor As String
    Private apellPaterConductor As String
    Private apellMaterConductor As String
    Private nroPatente As String
    Private tipoAccidente As String
    Private nroParte As String
    Private fechaParte As String
    Private comisaria As String
    Private tipoVehiculo As String
    Private seguro As String
    Private nroPoliza As String
    Private vigenciaPoliza As String
    Private involucrado As String
    Private ubicacion As String

    Sub New(accidenteTransitoBD As CLS_AccidenteTransitoBD)
        MyBase.New(accidenteTransitoBD)
        rutPropietario = accidenteTransitoBD.obtRutPropietarioBD
        nombrePropietario = accidenteTransitoBD.obtNombrePropietarioBD
        apellPaterPropietario = accidenteTransitoBD.obtApellPaterPropietarioBD
        apellMaterPropietario = accidenteTransitoBD.obtApellMaterPropietarioBD
        rutConductor = accidenteTransitoBD.obtRutConductorBD
        nombreConductor = accidenteTransitoBD.obtNombreConductorBD
        apellPaterConductor = accidenteTransitoBD.obtApellPaterConductorBD
        apellMaterConductor = accidenteTransitoBD.obtApellMaterConductorBD
        nroPatente = accidenteTransitoBD.obtNroPatenteBD
        tipoAccidente = accidenteTransitoBD.obtTipoAccidenteBD
        nroParte = accidenteTransitoBD.obtNroParteBD
        fechaParte = accidenteTransitoBD.obtFechaParteBD
        comisaria = accidenteTransitoBD.obtComisariaBD
        ubicacion = accidenteTransitoBD.obtUbicacionBD
        tipoVehiculo = accidenteTransitoBD.obtTipoVehiculoBD
        seguro = accidenteTransitoBD.obtSeguroBD
        nroPoliza = accidenteTransitoBD.obtNroPolizaBD
        vigenciaPoliza = accidenteTransitoBD.obtVigenciaPolizaBD
        involucrado = accidenteTransitoBD.obtInvolucradoBD
    End Sub

    Public Property obtRutPropietario() As String
        Get
            Return rutPropietario
        End Get
        Set(value As String)
            rutPropietario = value
        End Set
    End Property

    Public Property obtNombrePropietario() As String
        Get
            Return nombrePropietario
        End Get
        Set(value As String)
            nombrePropietario = value
        End Set
    End Property

    Public Property obtApellPaterPropietario() As String
        Get
            Return apellPaterPropietario
        End Get
        Set(value As String)
            apellPaterPropietario = value
        End Set
    End Property

    Public Property obtApellMaterPropietario() As String
        Get
            Return apellMaterPropietario
        End Get
        Set(value As String)
            apellMaterPropietario = value
        End Set
    End Property

    Public Property obtRutConductor() As String
        Get
            Return rutConductor
        End Get
        Set(value As String)
            rutConductor = value
        End Set
    End Property

    Public Property obtNombreConductor() As String
        Get
            Return nombreConductor
        End Get
        Set(value As String)
            nombreConductor = value
        End Set
    End Property

    Public Property obtApellPaterConductor() As String
        Get
            Return apellPaterConductor
        End Get
        Set(value As String)
            apellPaterConductor = value
        End Set
    End Property

    Public Property obtApellMaterConductor() As String
        Get
            Return apellMaterConductor
        End Get
        Set(value As String)
            apellMaterConductor = value
        End Set
    End Property

    Public Property obtNroPatente() As String
        Get
            Return nroPatente
        End Get
        Set(value As String)
            nroPatente = value
        End Set
    End Property

    Public Property obtTipoAccidente() As String
        Get
            Return tipoAccidente
        End Get
        Set(value As String)
            tipoAccidente = value
        End Set
    End Property

    Public Property obtNroParte() As String
        Get
            Return nroParte
        End Get
        Set(value As String)
            nroParte = value
        End Set
    End Property

    Public Property obtFechaParte() As String
        Get
            Return fechaParte
        End Get
        Set(value As String)
            fechaParte = value
        End Set
    End Property

    Public Property obtComisaria() As String
        Get
            Return comisaria
        End Get
        Set(value As String)
            comisaria = value
        End Set
    End Property

    Public Property obtTipoVehiculo() As String
        Get
            Return tipoVehiculo
        End Get
        Set(value As String)
            tipoVehiculo = value
        End Set
    End Property

    Public Property obtSeguro() As String
        Get
            Return seguro
        End Get
        Set(value As String)
            seguro = value
        End Set
    End Property

    Public Property obtNroPoliza() As String
        Get
            Return nroPoliza
        End Get
        Set(value As String)
            nroPoliza = value
        End Set
    End Property

    Public Property obtVigenciaPoliza() As String
        Get
            Return vigenciaPoliza
        End Get
        Set(value As String)
            vigenciaPoliza = value
        End Set
    End Property

    Public Property obtInvolucrado() As String
        Get
            Return involucrado
        End Get
        Set(value As String)
            involucrado = value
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
End Class
