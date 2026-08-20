Public Class CLS_AccidenteTransitoBD
    Inherits CLS_AccidenteBD
    Private rutPropietarioBD As String
    Private nombrePropietarioBD As String
    Private apellPaterPropietarioBD As String
    Private apellMaterPropietarioBD As String
    Private rutConductorBD As String
    Private nombreConductorBD As String
    Private apellPaterConductorBD As String
    Private apellMaterConductorBD As String
    Private nroPatenteBD As String
    Private tipoAccidenteBD As String
    Private nroParteBD As String
    Private fechaParteBD As String
    Private comisariaBD As String
    Private tipoVehiculoBD As String
    Private seguroBD As String
    Private nroPolizaBD As String
    Private vigenciaPolizaBD As String
    Private involucradoBD As String
    Private ubicacionBD As String

    Sub New(registro As SqlClient.SqlDataReader)
        MyBase.New(registro)
        rutPropietarioBD = registro("ACC_RutPro")
        nombrePropietarioBD = registro("ACC_NombrePro")
        apellPaterPropietarioBD = registro("ACC_ApellPaterPro")
        apellMaterPropietarioBD = registro("ACC_ApellMaterPro")
        rutConductorBD = registro("ACC_RutCon")
        nombreConductorBD = registro("ACC_NombreCon")
        apellPaterConductorBD = registro("ACC_ApellPaterCon")
        apellMaterConductorBD = registro("ACC_ApellMaterCon")
        nroPatenteBD = registro("ACC_NroPatente")
        tipoAccidenteBD = Trim(registro("ACC_TipoAccidente"))
        nroParteBD = registro("ACC_NroParte")
        fechaParteBD = registro("ACC_FechaParte")
        comisariaBD = registro("ACC_Comisaria")
        ubicacionBD = registro("ACC_Ubicacion")
        tipoVehiculoBD = Trim(registro("ACC_TipoVehiculo"))
        seguroBD = Trim(registro("ACC_ComSeguros"))
        nroPolizaBD = registro("ACC_NroPoliza")
        vigenciaPolizaBD = registro("ACC_VigenciaPoliza")
        involucradoBD = Trim(registro("ACC_Involucrado"))
    End Sub

    Public Property obtRutPropietarioBD() As String
        Get
            Return rutPropietarioBD
        End Get
        Set(value As String)
            rutPropietarioBD = value
        End Set
    End Property

    Public Property obtNombrePropietarioBD() As String
        Get
            Return nombrePropietarioBD
        End Get
        Set(value As String)
            nombrePropietarioBD = value
        End Set
    End Property

    Public Property obtApellPaterPropietarioBD() As String
        Get
            Return apellPaterPropietarioBD
        End Get
        Set(value As String)
            apellPaterPropietarioBD = value
        End Set
    End Property

    Public Property obtApellMaterPropietarioBD() As String
        Get
            Return apellMaterPropietarioBD
        End Get
        Set(value As String)
            apellMaterPropietarioBD = value
        End Set
    End Property

    Public Property obtRutConductorBD() As String
        Get
            Return rutConductorBD
        End Get
        Set(value As String)
            rutConductorBD = value
        End Set
    End Property

    Public Property obtNombreConductorBD() As String
        Get
            Return nombreConductorBD
        End Get
        Set(value As String)
            nombreConductorBD = value
        End Set
    End Property

    Public Property obtApellPaterConductorBD() As String
        Get
            Return apellPaterConductorBD
        End Get
        Set(value As String)
            apellPaterConductorBD = value
        End Set
    End Property

    Public Property obtApellMaterConductorBD() As String
        Get
            Return apellMaterConductorBD
        End Get
        Set(value As String)
            apellMaterConductorBD = value
        End Set
    End Property

    Public Property obtNroPatenteBD() As String
        Get
            Return nroPatenteBD
        End Get
        Set(value As String)
            nroPatenteBD = value
        End Set
    End Property

    Public Property obtTipoAccidenteBD() As String
        Get
            Return tipoAccidenteBD
        End Get
        Set(value As String)
            tipoAccidenteBD = value
        End Set
    End Property

    Public Property obtNroParteBD() As String
        Get
            Return nroParteBD
        End Get
        Set(value As String)
            nroParteBD = value
        End Set
    End Property

    Public Property obtFechaParteBD() As String
        Get
            Return fechaParteBD
        End Get
        Set(value As String)
            fechaParteBD = value
        End Set
    End Property

    Public Property obtComisariaBD() As String
        Get
            Return comisariaBD
        End Get
        Set(value As String)
            comisariaBD = value
        End Set
    End Property

    Public Property obtTipoVehiculoBD() As String
        Get
            Return tipoVehiculoBD
        End Get
        Set(value As String)
            tipoVehiculoBD = value
        End Set
    End Property

    Public Property obtSeguroBD() As String
        Get
            Return seguroBD
        End Get
        Set(value As String)
            seguroBD = value
        End Set
    End Property

    Public Property obtNroPolizaBD() As String
        Get
            Return nroPolizaBD
        End Get
        Set(value As String)
            nroPolizaBD = value
        End Set
    End Property

    Public Property obtVigenciaPolizaBD() As String
        Get
            Return vigenciaPolizaBD
        End Get
        Set(value As String)
            vigenciaPolizaBD = value
        End Set
    End Property

    Public Property obtInvolucradoBD() As String
        Get
            Return involucradoBD
        End Get
        Set(value As String)
            involucradoBD = value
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
End Class
