Public Class CLS_CodigoUser
    Private codigo As String
    Private tipoProf As String
    Private rutProf As String


    Sub New(codUser As CLS_CodigoUserBD)
        If codUser Is Nothing Then
            Exit Sub
        Else
            codigo = codUser.obtCodigoBD
            tipoProf = codUser.obtTipoProfBD
            rutProf = codUser.obtRutProfBD
        End If
    End Sub

    Public Property obtCodigo() As String
        Get
            Return codigo
        End Get
        Set(value As String)
            codigo = value
        End Set
    End Property

    Public Property obtTipoProf() As String
        Get
            Return tipoProf
        End Get
        Set(value As String)
            tipoProf = value
        End Set
    End Property
    Public Property obtRutProf() As String
        Get
            Return rutProf
        End Get
        Set(value As String)
            rutProf = value
        End Set
    End Property
End Class
