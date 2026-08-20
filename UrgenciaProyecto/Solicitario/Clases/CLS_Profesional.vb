Public Class CLS_Profesional
    Private _nombreProfesional As String
    Private _apellidoPaterno As String
    Private _apellidoMaterno As String
    Private _rutProfesional As String
    Private _fechaCitacion As Date
    Private _especialidadDelProfesional As String
    Private _codigoEspecialidadDelProfesional As String
    Private _camaHospitalizado As String
    Public Sub New(ByVal _clsProfesionalBD As CLS_ProfesionalBD)
        _nombreProfesional = _clsProfesionalBD.getNombreProfesionalBD
        _apellidoPaterno = _clsProfesionalBD.getApellidoPaternoBD
        _apellidoMaterno = _clsProfesionalBD.getApellidoMaternoBD
        _rutProfesional = _clsProfesionalBD.getRutProfesionalBD
        _fechaCitacion = _clsProfesionalBD.getFechaAtencionPorProfesionalBD
        _especialidadDelProfesional = _clsProfesionalBD.getEspecialidadDelProfesionalBD
        _codigoEspecialidadDelProfesional = _clsProfesionalBD.getCodigoEspecialidadDelProfesionalBD
        _camaHospitalizado = _clsProfesionalBD.getCamaHospitalizado
    End Sub
    ReadOnly Property getNombreProfesional() As String
        Get
            Return _nombreProfesional
        End Get
    End Property
    ReadOnly Property getApellidoPaterno() As String
        Get
            Return _apellidoPaterno
        End Get
    End Property
    ReadOnly Property getApellidoMaterno() As String
        Get
            Return _apellidoMaterno
        End Get
    End Property
    ReadOnly Property getRutProfesional() As String
        Get
            Return _rutProfesional
        End Get
    End Property
    ReadOnly Property getFechaAtencionPorProfesional() As Date
        Get
            Return _fechaCitacion
        End Get
    End Property
    Property getEspecialidadDelProfesional() As String
        Get
            Return _especialidadDelProfesional
        End Get
        Set(ByVal value As String)
            _especialidadDelProfesional = value
        End Set
    End Property

    ReadOnly Property getCodigoEspecialidadDelProfesional() As String
        Get
            Return _codigoEspecialidadDelProfesional
        End Get
    End Property
    ReadOnly Property getCamaHospitalizado() As String
        Get
            Return _camaHospitalizado
        End Get
    End Property
    ReadOnly Property getNombreCompleto() As String
        Get
            Return _nombreProfesional + " " + _apellidoPaterno + " " + _apellidoMaterno
        End Get
    End Property

    'SSP: Correccion para contrarreferencia
    Property Property_Rut() As String
        Get
            Return Me._rutProfesional
        End Get
        Set(ByVal value As String)
            Me._rutProfesional = value
        End Set
    End Property
End Class
