Public Class CLS_Diagnostico
    Private Fecha_Atencion As String
    Private Fecha_Alta As String
    Private Cod_Diagnos As String
    Private Desc_Diagnod As String
    Private especialidad As String
    Private _prof As String
    Public Sub New(ByVal _diag As CLS_DiagnosticoBD)
        Fecha_Alta = _diag.getFecha_Alt
        Fecha_Atencion = _diag.getFecha_Ate
        Cod_Diagnos = _diag.getCod_Diag
        especialidad = _diag.getEspecialidad
        _prof = _diag.getRutPro
    End Sub
    Public Property getDes_diagnos()
        Get
            Return Desc_Diagnod
        End Get
        Set(ByVal value)
            Desc_Diagnod = value
        End Set
    End Property
    Public Property getFecha_Alta()
        Get
            Return Fecha_Alta
        End Get
        Set(ByVal value)
            Fecha_Alta = value
        End Set
    End Property
    Public Property getFecha_Atencion()
        Get
            Return Fecha_Atencion
        End Get
        Set(ByVal value)
            Fecha_Atencion = value
        End Set
    End Property
    Public Property getCod_Diagnostico()
        Get
            Return Cod_Diagnos
        End Get
        Set(ByVal value)
            Cod_Diagnos = value
        End Set
    End Property

    Public Property getRutProf()
        Get
            Return _prof
        End Get
        Set(ByVal value)
            _prof = value
        End Set
    End Property
    Public Property getEspecialidad()
        Get
            Return especialidad
        End Get
        Set(ByVal value)
            especialidad = value
        End Set
    End Property

End Class
