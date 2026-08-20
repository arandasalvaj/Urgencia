Imports System.ComponentModel

Public Class CLS_SolicitudAMostrar
    Private _correlativo As String
    Public Property correlativo() As String
        Get
            Return _correlativo
        End Get
        Set(ByVal value As String)
            _correlativo = value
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


    Private _prioridad As String
    Public Property prioridad() As String
        Get
            Return _prioridad
        End Get
        Set(ByVal value As String)
            _prioridad = value
        End Set
    End Property

    Private _ambito As String
    Public Property ambito() As String
        Get
            Return _ambito
        End Get
        Set(ByVal value As String)
            _ambito = value
        End Set
    End Property

    Private _servicio As String
    Public Property servicio() As String
        Get
            Return _servicio
        End Get
        Set(ByVal value As String)
            _servicio = value
        End Set
    End Property

    Private _estado As String
    Public Property estado() As String
        Get
            Return _estado
        End Get
        Set(ByVal value As String)
            _estado = value
        End Set
    End Property

    Private _codEstado As Integer
    <Browsable(False)> _
    Public Property codEstado() As Integer
        Get
            Return _codEstado
        End Get
        Set(ByVal value As Integer)
            _codEstado = value
        End Set
    End Property

    Private _codServicio As String
    <Browsable(False)> _
    Public Property codServicio() As String
        Get
            Return _codServicio
        End Get
        Set(ByVal value As String)
            _codServicio = value
        End Set
    End Property

    Public Sub New( _
                   ByVal correlativo As String, _
                   ByVal fechaSolicitud As DateTime, _
                   ByVal prioridad As String, _
                   ByVal ambito As String, _
                   ByVal servicio As String, _
                   ByVal estado As String, _
                   ByVal codEstado As Integer, _
                   ByVal codServicio As String)
        Me.correlativo = correlativo
        Me.fechaSolicitud = fechaSolicitud
        Me.prioridad = prioridad
        Me.ambito = ambito
        Me.servicio = servicio
        Me.estado = estado
        Me.codEstado = codEstado
        Me.codServicio = codServicio
    End Sub

    Public Sub New(ByVal reader As SqlClient.SqlDataReader)
        Me.correlativo = reader("correlativo")
        Me.fechaSolicitud = reader("Fecha Solicitud")
        Me.prioridad = reader("Prioridad")
        Me.ambito = reader("Ambito")
        Me.servicio = reader("Servicio")
        Me.estado = reader("Estado")
        Me.codEstado = reader("Codigo Estado")
        Me.codServicio = reader("Cod Serv")
    End Sub
End Class
