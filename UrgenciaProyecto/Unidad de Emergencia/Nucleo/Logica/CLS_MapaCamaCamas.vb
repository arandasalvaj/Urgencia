Public Class CLS_MapaCamaCamas

    Private _codigo As String
    Public Property codigo() As String
        Get
            Return _codigo
        End Get
        Set(value As String)
            _codigo = value
        End Set
    End Property

    Private _descripcion As String
    Public Property descripcion() As String
        Get
            Return _descripcion
        End Get
        Set(value As String)
            _descripcion = value
        End Set
    End Property

    Private _estado As String
    Public Property estado() As String
        Get
            Return _estado
        End Get
        Set(value As String)
            _estado = value
        End Set
    End Property

    Private _ubicacion As String
    Public Property ubicacion() As String
        Get
            Return _ubicacion
        End Get
        Set(value As String)
            _ubicacion = value
        End Set
    End Property

    Private _tipo As String
    Public Property tipo() As String
        Get
            Return _tipo
        End Get
        Set(value As String)
            _tipo = value
        End Set
    End Property

    Private _sexo As String
    Public Property sexo() As String
        Get
            Return _sexo
        End Get
        Set(value As String)
            _sexo = value
        End Set
    End Property

    Private _numeroPieza As String
    Public Property numeroPieza() As String
        Get
            Return _numeroPieza
        End Get
        Set(value As String)
            _numeroPieza = value
        End Set
    End Property

    Private _servicio As String
    Public Property servicio() As String
        Get
            Return _servicio
        End Get
        Set(value As String)
            _servicio = value
        End Set
    End Property

    Private _tipoCama As String
    Public Property tipoCama() As String
        Get
            Return _tipoCama
        End Get
        Set(value As String)
            _tipoCama = value
        End Set
    End Property

    Private _causaNoDisponible As String
    Public Property causaNoDisponible() As String
        Get
            Return _causaNoDisponible
        End Get
        Set(value As String)
            _causaNoDisponible = value
        End Set
    End Property

    Private _especialidad As String
    Public Property especialidad() As String
        Get
            Return _especialidad
        End Get
        Set(value As String)
            _especialidad = value
        End Set
    End Property

    Private _cantidad As String
    Public Property cantidad() As String
        Get
            Return _cantidad
        End Get
        Set(value As String)
            _cantidad = value
        End Set
    End Property

    Public Sub New(codigo As String, descripcion As String, estado As String, _
                   ubicacion As String, tipo As String, sexo As String, _
                   numeroPieza As String, servicio As String, tipoCama As String, _
                   causaNoDisponible As String, especialidad As String, cantidad As String)
        Me.codigo = codigo
        Me.descripcion = descripcion
        Me.estado = estado
        Me.ubicacion = ubicacion
        Me.tipo = tipo
        Me.sexo = sexo
        Me.numeroPieza = numeroPieza
        Me.servicio = servicio
        Me.tipoCama = tipoCama
        Me.causaNoDisponible = causaNoDisponible
        Me.especialidad = especialidad
        Me.cantidad = cantidad
    End Sub
End Class
