Public Class CLS_FarmacoNoProgramado

    Private _nombreFarmaco As String
    Public Property nombreFarmaco() As String
        Get
            Return _nombreFarmaco
        End Get
        Set(ByVal value As String)
            _nombreFarmaco = value
        End Set
    End Property

    Private _formaFarmaceutica As String
    Public Property formaFarmaceutica() As String
        Get
            Return _formaFarmaceutica
        End Get
        Set(ByVal value As String)
            _formaFarmaceutica = value
        End Set
    End Property

    Private _presentacion As String
    Public Property presentacion() As String
        Get
            Return _presentacion
        End Get
        Set(ByVal value As String)
            _presentacion = value
        End Set
    End Property

    Private _dosisDiaria As Double
    Public Property dosisDiaria() As Double
        Get
            Return _dosisDiaria
        End Get
        Set(ByVal value As Double)
            _dosisDiaria = value
        End Set
    End Property

    Private _dias As Double
    Public Property dias() As Double
        Get
            Return _dias
        End Get
        Set(ByVal value As Double)
            _dias = value
        End Set
    End Property

    Private _costoUnitario As Double
    Public Property costoUnitario() As Double
        Get
            Return _costoUnitario
        End Get
        Set(ByVal value As Double)
            _costoUnitario = value
        End Set
    End Property

    Public Sub New(ByVal nombreFarmaco As String, ByVal formaFarmaceutica As String, ByVal presentacion As String, _
                   ByVal dosisDiaria As Double, ByVal dias As Double, ByVal costoUnitario As Double)
        Me.nombreFarmaco = nombreFarmaco
        Me.formaFarmaceutica = formaFarmaceutica
        Me.presentacion = presentacion
        Me.dosisDiaria = dosisDiaria
        Me.dias = dias
        Me.costoUnitario = costoUnitario

        If (Me.nombreFarmaco.Trim().Length = 0) Then
            Throw New Exception("Debe llenar el nombre de farmaco")
        End If

        If (Me.formaFarmaceutica.Trim().Length = 0) Then
            Throw New Exception("Debe llenar la forma farmaceutica de farmaco")
        End If

        If (Me.presentacion.Trim().Length = 0) Then
            Throw New Exception("Debe llenar el presentación de farmaco")
        End If

        If (Me.dosisDiaria < 0) Then
            Throw New Exception("Dosis debe ser mayor a 0")
        End If
        If (Me.dias < 0) Then
            Throw New Exception("Días debe ser mayor a 0")
        End If
        If (Me.costoUnitario < 0) Then
            Throw New Exception("El costo unitario debe ser mayor a 0")
        End If
    End Sub

    Public Sub New(ByVal reader As SqlClient.SqlDataReader)
        Me.nombreFarmaco = reader("nombreFarmaco")
        Me.formaFarmaceutica = reader("formaFarmaceutica")
        Me.presentacion = reader("presentacion")
        Me.dosisDiaria = reader("dosisUnitaria")
        Me.dias = reader("dias")
        Me.costoUnitario = reader("costoUnitario")
    End Sub
End Class