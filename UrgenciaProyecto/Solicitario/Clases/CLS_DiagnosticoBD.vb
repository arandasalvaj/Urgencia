Public Class CLS_DiagnosticoBD
    Private _fecha_Ate As String
    Private _fecha_Alt As String
    Private _cod_diag As String
    Private _desc_diagnos As String
    Private _especialidad As String
    Private _prof As String

    Public Sub New(ByVal registro As SqlClient.SqlDataReader)
        _fecha_Ate = IIf(IsDBNull(registro("HCE_FechaInicial")), "", registro("HCE_FechaInicial"))
        _fecha_Alt = IIf(IsDBNull(registro("HCE_FechaAlta")), "", registro("HCE_FechaAlta"))
        _cod_diag = IIf(IsDBNull(registro("HCE_Diagnostico")), "", registro("HCE_Diagnostico")) '
        _especialidad = IIf(IsDBNull(registro("SER_SER_Codigo")), "", registro("SER_SER_Codigo")) '
        _prof = IIf(IsDBNull(registro("SER_PRO_Rut")), "", registro("SER_PRO_Rut")) '
    End Sub
    Public Property getDes_diagnos()
        Get
            Return _desc_diagnos
        End Get
        Set(ByVal value)
            _desc_diagnos = value
        End Set
    End Property
    Public Property getFecha_Ate()
        Get
            Return _fecha_Ate
        End Get
        Set(ByVal value)
            _fecha_Ate = value
        End Set
    End Property

    Public Property getFecha_Alt()
        Get
            Return _fecha_Alt
        End Get
        Set(ByVal value)
            _fecha_Alt = value
        End Set
    End Property

    Public Property getCod_Diag()
        Get
            Return _cod_diag
        End Get
        Set(ByVal value)
            _cod_diag = value
        End Set
    End Property

    Public Property getEspecialidad()
        Get
            Return _especialidad
        End Get
        Set(ByVal value)
            _especialidad = value
        End Set
    End Property

    Public Property getRutPro()
        Get
            Return _prof
        End Get
        Set(ByVal value)
            _prof = value
        End Set
    End Property

End Class
