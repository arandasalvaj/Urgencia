Public Class CLS_RptConsentimiento
    Inherits CLS_Reporte
    Private _nroDau As String
    Private _tipoDau As String
    Private _fecha As DateTime?
    Private _rutProfesional As String

    Public Sub New(var_nombre As String, nroDau As String, tipoDau As String, fecha As DateTime?, _
                   rutProfesional As String)
        MyBase.New(var_nombre)
        Me._nroDau = nroDau
        Me._tipoDau = tipoDau
        Me._fecha = fecha
        Me._rutProfesional = rutProfesional
    End Sub

    ReadOnly Property nroDau As String
        Get
            Return Me._nroDau
        End Get
    End Property

    ReadOnly Property tipoDau As String
        Get
            Return Me._tipoDau
        End Get
    End Property

    ReadOnly Property fecha As DateTime?
        Get
            Return Me._fecha
        End Get
    End Property

    ReadOnly Property rutProfesional As String
        Get
            Return Me._rutProfesional
        End Get
    End Property
End Class
