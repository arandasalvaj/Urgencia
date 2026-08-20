Public Class CLS_SolicitudPabellonBD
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
            Return _plano1
        End Get
        Set(ByVal value As String)
            _plano1 = value
        End Set
    End Property

    Private _plano2 As String
    Public Property plano2() As String
        Get
            Return _plano2
        End Get
        Set(ByVal value As String)
            _plano2 = value
        End Set
    End Property

    Private _plano3 As String
    Public Property plano3() As String
        Get
            Return _plano3
        End Get
        Set(ByVal value As String)
            _plano3 = value
        End Set
    End Property

    Private _extremidad1 As String
    Public Property extremidad1() As String
        Get
            Return _extremidad1
        End Get
        Set(ByVal value As String)
            _extremidad1 = value
        End Set
    End Property

    Private _extremidad2 As String
    Public Property extremidad2() As String
        Get
            Return _extremidad2
        End Get
        Set(ByVal value As String)
            _extremidad2 = value
        End Set
    End Property

    Private _extremidad3 As String
    Public Property extremidad3() As String
        Get
            Return _extremidad3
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

    Public Sub New(ByVal registro As SqlClient.SqlDataReader)
        _Codigo_Interv = registro("HCE_Codigo_Interv")
        _Detalle_Interv = registro("HCE_Detalle_Interv")
        _Codigo_Anest = registro("HCE_Codigo_Anest")
        _Codigo_Cirujano = registro("HCE_Codigo_Cirujano")
        _Codigo_PrimAyudante = registro("HCE_Codigo_PrimAyudante")
        _Fecha_Pabellon = registro("HCE_Fecha_Pabellon")
        _Hora_Pabellon = registro("HCE_Hora_Pabellon")
        _Codigo_Interv2 = registro("HCE_Codigo_Interv2")
        _Codigo_Interv3 = registro("HCE_Codigo_Interv3")
        Me.fechaSolicitud = registro("HCE_Fecha_Solicitud")
        Try
            Me.extremidad1 = registro("extremidad1")
        Catch ex As Exception
            Me.extremidad1 = ""
        End Try
        Try
            Me.extremidad2 = registro("extremidad2")
        Catch ex As Exception
            Me.extremidad2 = ""
        End Try
        Try
            Me.extremidad3 = registro("extremidad3")
        Catch ex As Exception
            Me.extremidad3 = ""
        End Try
        Try
            Me.plano1 = registro("plano1")
        Catch ex As Exception
            Me.plano1 = ""
        End Try
        Try
            Me.plano2 = registro("plano2")
        Catch ex As Exception
            Me.plano2 = ""
        End Try
        Try
            Me.plano3 = registro("plano3")
        Catch ex As Exception
            Me.plano3 = ""
        End Try
        Try
            Me.numeroEstadia1 = registro("HCE_NumeroEstadia1")
        Catch ex As Exception
            Me.numeroEstadia1 = ""
        End Try
        Try
            Me.diagnostico = registro("HCE_Diagnostico")
        Catch ex As Exception
            Me.diagnostico = ""
        End Try
        Try
            Me.esOnco = registro("HCE_EsOncologico")
        Catch ex As Exception
            Me.esOnco = Nothing
        End Try
        Try
            Me.necesidadEspecial = registro("HCE_NecesidadEspecial")
        Catch ex As Exception
            Me.necesidadEspecial = ""
        End Try
        Try
            Me.ide = registro("HCE_PabSolId")
        Catch ex As Exception

        End Try
        Try
            Me.esGes = registro("HCE_Ges")
        Catch ex As Exception
            Me.esGes = Nothing
        End Try
    End Sub
    ReadOnly Property get_Hora_PabellonBD() As String
        Get
            Return _Hora_Pabellon
        End Get
    End Property
    ReadOnly Property get_Fecha_PabellonBD() As String
        Get
            Return _Fecha_Pabellon
        End Get
    End Property
    ReadOnly Property get_Codigo_PrimAyudanteBD() As String
        Get
            Return _Codigo_PrimAyudante
        End Get
    End Property
    ReadOnly Property get_Codigo_CirujanoBD() As String
        Get
            Return _Codigo_Cirujano
        End Get
    End Property
    ReadOnly Property get_Codigo_AnestBD() As String
        Get
            Return _Codigo_Anest
        End Get
    End Property
    ReadOnly Property get_Detalle_IntervBD() As String
        Get
            Return _Detalle_Interv
        End Get
    End Property
    ReadOnly Property get_Codigo_IntervBD() As String
        Get
            Return _Codigo_Interv
        End Get
    End Property
    ReadOnly Property get_Codigo_Interv2BD() As String
        Get
            Return _Codigo_Interv2
        End Get
    End Property
    ReadOnly Property get_Codigo_Interv3BD() As String
        Get
            Return _Codigo_Interv3
        End Get
    End Property
End Class
