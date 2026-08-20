Public Class CLS_ProfesionalBD
    Private _nombreProfesional As String
    Private _apellidoPaterno As String
    Private _apellidoMaterno As String
    Private _rutProfesional As String
    Private _fechaCitacion As Date
    Private _especialidadDelProfesional As String
    Private _codigoEspecialidadDelProfesional As String
    Private _camaHospitalizado As String
    Public Sub New(ByVal registro As SqlClient.SqlDataReader)
        _nombreProfesional = registro("SER_PRO_Nombres")
        _apellidoPaterno = registro("SER_PRO_ApellPater")
        _apellidoMaterno = registro("SER_PRO_ApellMater")
        _rutProfesional = registro("SER_PRO_Rut")
        _fechaCitacion = registro("HCE_FechaCitac")
        _especialidadDelProfesional = registro("SER_SER_Descripcio")
        _codigoEspecialidadDelProfesional = registro("SER_SER_Codigo")
        _camaHospitalizado = registro("ATC_EST_CamaActua")
    End Sub

    'Public Sub New(ByVal registro As SqlClient.SqlDataReader)
    '    _rutProfesional = registro("SER_PRO_Rut")
    'End Sub
    Public Sub New(ByRef var_nombreProfesional As String, ByRef var_apellidoPaterno As String, ByRef var_apellidoMaterno As String)
        _nombreProfesional = var_nombreProfesional
        _apellidoPaterno = var_apellidoPaterno
        _apellidoMaterno = var_apellidoMaterno
    End Sub
    ReadOnly Property getNombreProfesionalBD() As String
        Get
            Return _nombreProfesional
        End Get
    End Property
    ReadOnly Property getApellidoPaternoBD() As String
        Get
            Return _apellidoPaterno
        End Get
    End Property
    ReadOnly Property getApellidoMaternoBD() As String
        Get
            Return _apellidoMaterno
        End Get
    End Property
    ReadOnly Property getRutProfesionalBD() As String
        Get
            Return _rutProfesional
        End Get
    End Property
    ReadOnly Property getFechaAtencionPorProfesionalBD() As Date
        Get
            Return _fechaCitacion
        End Get
    End Property
    ReadOnly Property getEspecialidadDelProfesionalBD() As String
        Get
            Return _especialidadDelProfesional
        End Get
    End Property
    ReadOnly Property getCodigoEspecialidadDelProfesionalBD() As String
        Get
            Return _codigoEspecialidadDelProfesional
        End Get
    End Property
    ReadOnly Property getCamaHospitalizado() As String
        Get
            Return _camaHospitalizado
        End Get
    End Property


End Class
