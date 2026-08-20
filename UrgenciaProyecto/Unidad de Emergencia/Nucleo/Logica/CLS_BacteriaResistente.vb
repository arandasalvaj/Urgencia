Public Class CLS_BacteriaResistente
    Private _numeroPaciente As Double
    Public Property numeroPaciente() As Double
        Get
            Return _numeroPaciente
        End Get
        Set(ByVal value As Double)
            _numeroPaciente = value
        End Set
    End Property

    Private _Id As Integer
    Public Property Id() As Integer
        Get
            Return _Id
        End Get
        Set(ByVal value As Integer)
            _Id = value
        End Set
    End Property

    Private _IdBacteria As Integer
    Public Property IdBacteria() As Integer
        Get
            Return _IdBacteria
        End Get
        Set(ByVal value As Integer)
            _IdBacteria = value
        End Set
    End Property

    Private _IdBacteriaTipo As Integer
    Public Property IdBacteriaTipo() As Integer
        Get
            Return _IdBacteriaTipo
        End Get
        Set(ByVal value As Integer)
            _IdBacteriaTipo = value
        End Set
    End Property

    Private _FechaDeteccion As Date
    Public Property FechaDeteccion() As Date
        Get
            Return _FechaDeteccion
        End Get
        Set(ByVal value As Date)
            _FechaDeteccion = value
        End Set
    End Property

    Private _UsuarioDetecta As String
    Public Property UsuarioDetecta() As String
        Get
            Return _UsuarioDetecta
        End Get
        Set(ByVal value As String)
            _UsuarioDetecta = value
        End Set
    End Property

    Private _FechaRegistra As Date
    Public Property FechaRegistra() As Date
        Get
            Return _FechaRegistra
        End Get
        Set(ByVal value As Date)
            _FechaRegistra = value
        End Set
    End Property

    Private _Vigente As Boolean
    Public Property Vigente() As Boolean
        Get
            Return _Vigente
        End Get
        Set(ByVal value As Boolean)
            _Vigente = value
        End Set
    End Property

    Private _Bacteria As String
    Public Property Bacteria() As String
        Get
            Return _Bacteria
        End Get
        Set(ByVal value As String)
            _Bacteria = value
        End Set
    End Property

    Private _BacteriaTipo As String
    Public Property BacteriaTipo() As String
        Get
            Return _BacteriaTipo
        End Get
        Set(ByVal value As String)
            _BacteriaTipo = value
        End Set
    End Property
    Public Sub New(ByVal numeroPaciente As Double, ByVal Id As Integer, ByVal IdBacteria As Integer,
                   ByVal IdBacteriaTipo As Integer, ByVal FechaDeteccion As Date, ByVal UsuarioDetecta As String,
                   ByVal FechaRegistra As Date, ByVal Vigente As Boolean, ByVal Bacteria As String, ByVal BacteriaTipo As String)
        Me.numeroPaciente = numeroPaciente
        Me.Id = Id
        Me.IdBacteria = IdBacteria
        Me.IdBacteriaTipo = IdBacteriaTipo
        Me.FechaDeteccion = FechaDeteccion
        Me.UsuarioDetecta = UsuarioDetecta
        Me.FechaRegistra = FechaRegistra
        Me.Vigente = Vigente
        Me.Bacteria = Bacteria
        Me.BacteriaTipo = BacteriaTipo
    End Sub
End Class
