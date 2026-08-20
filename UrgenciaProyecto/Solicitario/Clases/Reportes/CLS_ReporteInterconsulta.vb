Public Class CLS_ReporteInterconsulta
    Inherits CLS_Reporte
    Private _numeroPaciente As Double
    Private _codigoServicio As String
    Private _codigoProfesional As String
    Private _horaCitac As String
    Private _correlativo As Integer
    Private _fechaCitacion As Date
    Private _nuevoControl As String

    Public Sub New(ByVal _aux_nombreReporte As String, ByVal _aux_numeroPaciente As Double, ByVal var_codigoServicio As String, ByVal var_codigoProfesional As String, ByVal var_horaCitac As String, _
                   ByVal var_correlativo As Integer, ByVal var_fechaCitacion As Date, ByVal var_nuevoControl As String)
        MyBase.New(_aux_nombreReporte, "", "", "")
        _numeroPaciente = _aux_numeroPaciente
        _codigoServicio = var_codigoServicio
        _codigoProfesional = var_codigoProfesional
        _horaCitac = var_horaCitac
        _correlativo = var_correlativo
        _fechaCitacion = var_fechaCitacion
        _nuevoControl = var_nuevoControl

    End Sub
    
    ReadOnly Property getNumeroPaciente() As Double
        Get
            Return _numeroPaciente
        End Get
    End Property
    Overloads ReadOnly Property getCodigoServicio() As String
        Get
            Return _codigoServicio
        End Get
    End Property
    ReadOnly Property getCodigoProfesional() As String
        Get
            Return _codigoProfesional
        End Get
    End Property
    ReadOnly Property getHoraCitacion() As String
        Get
            Return _horaCitac
        End Get
    End Property
    ReadOnly Property getCorrelativoHora() As Integer
        Get
            Return _correlativo
        End Get
    End Property
    ReadOnly Property getFechaCitacion() As Date
        Get
            Return _fechaCitacion
        End Get
    End Property
    ReadOnly Property getNuevoControl() As String
        Get
            Return _nuevoControl
        End Get
    End Property
End Class
