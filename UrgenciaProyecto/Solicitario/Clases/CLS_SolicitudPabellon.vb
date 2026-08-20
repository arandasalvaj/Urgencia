Public Class CLS_SolicitudPabellon
    Private _Codigo_Interv As String
    Private _Detalle_Interv As String
    Private _Codigo_Anest As String
    Private _Codigo_Cirujano As String
    Private _Codigo_PrimAyudante As String
    Private _Fecha_Pabellon As String
    Private _Hora_Pabellon As String
    Private _Codigo_Interv2 As String
    Private _Codigo_Interv3 As String

    Private _diagnostico As String
    Public Property diagnostico() As String
        Get
            Return _diagnostico
        End Get
        Set(ByVal value As String)
            _diagnostico = value
        End Set
    End Property


    Private _plano1 As String
    Public Property plano1() As String
        Get
            Return _plano1.Trim
        End Get
        Set(ByVal value As String)
            _plano1 = value
        End Set
    End Property

    Private _plano2 As String
    Public Property plano2() As String
        Get
            Return _plano2.Trim
        End Get
        Set(ByVal value As String)
            _plano2 = value
        End Set
    End Property

    Private _plano3 As String
    Public Property plano3() As String
        Get
            Return _plano3.Trim
        End Get
        Set(ByVal value As String)
            _plano3 = value
        End Set
    End Property

    Private _extremidad1 As String
    Public Property extremidad1() As String
        Get
            Return _extremidad1.Trim
        End Get
        Set(ByVal value As String)
            _extremidad1 = value
        End Set
    End Property

    Private _extremidad2 As String
    Public Property extremidad2() As String
        Get
            Return _extremidad2.Trim
        End Get
        Set(ByVal value As String)
            _extremidad2 = value
        End Set
    End Property

    Private _extremidad3 As String
    Public Property extremidad3() As String
        Get
            Return _extremidad3.Trim
        End Get
        Set(ByVal value As String)
            _extremidad3 = value
        End Set
    End Property

    Private _numeroEstadia1 As String
    Public Property numeroEstadia1() As String
        Get
            Return _numeroEstadia1
        End Get
        Set(ByVal value As String)
            _numeroEstadia1 = value
        End Set
    End Property

    Private _esOnco As Boolean?
    Public Property esOnco() As Boolean?
        Get
            Return _esOnco
        End Get
        Set(ByVal value As Boolean?)
            _esOnco = value
        End Set
    End Property

    Private _necesidadEspecial As String
    Public Property necesidadEspecial() As String
        Get
            Return _necesidadEspecial
        End Get
        Set(ByVal value As String)
            _necesidadEspecial = value
        End Set
    End Property

    Private _ide As Double
    Public Property ide() As Double
        Get
            Return _ide
        End Get
        Set(ByVal value As Double)
            _ide = value
        End Set
    End Property

    Private _fechaSolicitud As DateTime
    Public Property fechaSolicitud() As DateTime
        Get
            Return _fechaSolicitud
        End Get
        Set(ByVal value As DateTime)
            _fechaSolicitud = value
        End Set
    End Property

    Private _esGes As Boolean?
    Public Property esGes() As Boolean?
        Get
            Return _esGes
        End Get
        Set(ByVal value As Boolean?)
            _esGes = value
        End Set
    End Property

    Public Sub New(ByVal solicitudPabellon As CLS_SolicitudPabellonBD)
        _Codigo_Interv = solicitudPabellon.get_Codigo_IntervBD
        _Detalle_Interv = solicitudPabellon.get_Detalle_IntervBD

        _Codigo_Anest = solicitudPabellon.get_Codigo_AnestBD
        _Codigo_Cirujano = solicitudPabellon.get_Codigo_CirujanoBD
        _Codigo_PrimAyudante = solicitudPabellon.get_Codigo_PrimAyudanteBD
        _Fecha_Pabellon = solicitudPabellon.get_Fecha_PabellonBD
        _Hora_Pabellon = solicitudPabellon.get_Hora_PabellonBD
        _Codigo_Interv2 = solicitudPabellon.get_Codigo_Interv2BD
        _Codigo_Interv3 = solicitudPabellon.get_Codigo_Interv3BD
        Me.extremidad1 = solicitudPabellon.extremidad1
        Me.extremidad2 = solicitudPabellon.extremidad2
        Me.extremidad3 = solicitudPabellon.extremidad3
        Me.plano1 = solicitudPabellon.plano1
        Me.plano2 = solicitudPabellon.plano2
        Me.plano3 = solicitudPabellon.plano3
        Me.numeroEstadia1 = solicitudPabellon.numeroEstadia1
        Me.diagnostico = solicitudPabellon.diagnostico
        Me.esOnco = solicitudPabellon.esOnco
        Me.necesidadEspecial = solicitudPabellon.necesidadEspecial
        Me.ide = solicitudPabellon.ide
        Me.fechaSolicitud = solicitudPabellon.fechaSolicitud
        Me.esGes = solicitudPabellon.esGes
    End Sub
    ReadOnly Property get_Hora_Pabellon() As String
        Get
            Return _Hora_Pabellon
        End Get
    End Property
    ReadOnly Property get_Fecha_Pabellon() As String
        Get
            Return _Fecha_Pabellon
        End Get
    End Property
    ReadOnly Property get_Codigo_PrimAyudante() As String
        Get
            Return _Codigo_PrimAyudante
        End Get
    End Property
    ReadOnly Property get_Codigo_Cirujano() As String
        Get
            Return _Codigo_Cirujano
        End Get
    End Property
    ReadOnly Property get_Codigo_Anest() As String
        Get
            Return _Codigo_Anest
        End Get
    End Property
    ReadOnly Property get_Detalle_Interv() As String
        Get
            Return _Detalle_Interv
        End Get
    End Property
    ReadOnly Property get_Codigo_Interv() As String
        Get
            Return _Codigo_Interv
        End Get
    End Property
    ReadOnly Property get_Codigo_Interv2() As String
        Get
            Return _Codigo_Interv2
        End Get
    End Property
    ReadOnly Property get_Codigo_Interv3() As String
        Get
            Return _Codigo_Interv3
        End Get
    End Property
End Class
