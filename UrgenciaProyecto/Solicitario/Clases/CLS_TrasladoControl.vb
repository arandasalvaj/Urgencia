Public Class CLS_TrasladoControl
    Private _fechaControl As DateTime?
    Public Property fechaControl() As DateTime?
        Get
            Return _fechaControl
        End Get
        Set(ByVal value As DateTime?)
            _fechaControl = value
        End Set
    End Property

    Private _fechaTomaExamen As DateTime?
    Public Property fechaTomaExamen() As DateTime?
        Get
            Return _fechaTomaExamen
        End Get
        Set(ByVal value As DateTime?)
            _fechaTomaExamen = value
        End Set
    End Property

    Private _fechaQuimio As DateTime?
    Public Property fechaQuimio() As DateTime?
        Get
            Return _fechaQuimio
        End Get
        Set(ByVal value As DateTime?)
            _fechaQuimio = value
        End Set
    End Property

    Private _fechaOtros As DateTime?
    Public Property fechaOtros() As DateTime?
        Get
            Return _fechaOtros
        End Get
        Set(ByVal value As DateTime?)
            _fechaOtros = value
        End Set
    End Property

    Private _txtOtros As String
    Public Property txtOtros() As String
        Get
            Return _txtOtros
        End Get
        Set(ByVal value As String)
            _txtOtros = value
        End Set
    End Property

    Public Sub New(ByVal fechaControl As DateTime?, ByVal fechaTomaExamen As DateTime?, ByVal fechaQuimio As DateTime?, _
                   ByVal fechaOtros As DateTime?, ByVal txtOtroas As String)
        Me.fechaControl = fechaControl
        Me.fechaTomaExamen = fechaTomaExamen
        Me.fechaQuimio = fechaQuimio
        Me.fechaOtros = fechaOtros
        Me.txtOtros = txtOtroas
    End Sub

    Public Sub New(ByVal lector As SqlClient.SqlDataReader)
        Try
            Me.fechaControl = lector("fechaControl")
        Catch ex As Exception
            Me.fechaControl = Nothing
        End Try
        Try
            Me.fechaTomaExamen = lector("fechaTomaExamen")
        Catch ex As Exception
            Me.fechaTomaExamen = Nothing
        End Try
        Try
            Me.fechaQuimio = lector("fechaQuimio")
        Catch ex As Exception
            Me.fechaQuimio = Nothing
        End Try
        Try
            Me.fechaOtros = lector("fechaOtros")
        Catch ex As Exception
            Me.fechaOtros = Nothing
        End Try
        Try
            Me.txtOtros = lector("txtOtroMotivo")
        Catch ex As Exception
            Me.txtOtros = ""
        End Try
    End Sub
End Class
