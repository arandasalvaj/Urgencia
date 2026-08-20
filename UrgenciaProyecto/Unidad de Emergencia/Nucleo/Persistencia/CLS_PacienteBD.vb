Public Class CLS_PacienteBD
    Private numPacienteBD As Integer
    Private rutBD As String
    Private nombreBD As String
    Private apPaternoBD As String
    Private apMaternoBD As String
    Private nombreCompletoBD As String
    Private numFichaBD As Integer
    Private edadBD As Integer
    Private unidadEdadBD As String
    Private sexoBD As String
    Private previsionBD As String
    Private previsionCodigoBD As String
    Private tipoPrevisionBD As String
    Private tipoPrevisionCodigoBD As String


    Sub New(registro As SqlClient.SqlDataReader)
        numPacienteBD = registro("PAC_PAC_Numero")
        rutBD = registro("PAC_PAC_Rut")
        nombreBD = registro("PAC_PAC_Nombre")
        apPaternoBD = registro("PAC_PAC_ApellPater")
        apMaternoBD = registro("PAC_PAC_ApellMater")
        nombreCompletoBD = registro("PAC_PAC_Nombre") & " " & registro("PAC_PAC_ApellPater") & " " & registro("PAC_PAC_ApellMater")
        numFichaBD = registro("PAC_CAR_NumerFicha")
        edadBD = registro("PAC_Edad")
        unidadEdadBD = registro("PAC_Unidad")
        sexoBD = registro("PAC_PAC_Sexo")
        previsionCodigoBD = RTrim(registro("TAB_FormaPagoCodigo"))
        previsionBD = RTrim(registro("TAB_FormaPagoGlosa"))
        If previsionCodigoBD = "F" Then
            tipoPrevisionCodigoBD = RTrim(registro("TAB_TipoBenefCodigo"))
            tipoPrevisionBD = RTrim(registro("TAB_TipoBenefGlosa"))
        Else
            tipoPrevisionCodigoBD = RTrim(registro("CON_CON_Codigo"))
            tipoPrevisionBD = RTrim(registro("CON_CON_Descripcio"))
        End If
        
        
    End Sub

    Public Property obtNumPacienteBD() As Integer
        Get
            Return numPacienteBD
        End Get
        Set(value As Integer)
            numPacienteBD = value
        End Set
    End Property

    Public Property obtRutBD() As String
        Get
            Return rutBD
        End Get
        Set(value As String)
            rutBD = value
        End Set
    End Property

    Public Property obtNombreBD() As String
        Get
            Return nombreBD
        End Get
        Set(value As String)
            nombreBD = value
        End Set
    End Property

    Public Property obtApPaternoBD() As String
        Get
            Return apPaternoBD
        End Get
        Set(value As String)
            apPaternoBD = value
        End Set
    End Property

    Public Property obtApMaternoBD() As String
        Get
            Return apMaternoBD
        End Get
        Set(value As String)
            apMaternoBD = value
        End Set
    End Property

    Public Property obtNombreCompletoBD() As String
        Get
            Return nombreCompletoBD
        End Get
        Set(value As String)
            nombreCompletoBD = value
        End Set
    End Property

    Public Property obtNumFichaBD() As Integer
        Get
            Return numFichaBD
        End Get
        Set(value As Integer)
            numFichaBD = value
        End Set
    End Property

    Public Property obtEdadBD() As Integer
        Get
            Return edadBD
        End Get
        Set(value As Integer)
            edadBD = value
        End Set
    End Property

    Public Property obtUnidadEdadBD() As String
        Get
            Return unidadEdadBD
        End Get
        Set(value As String)
            unidadEdadBD = value
        End Set
    End Property

    Public Property obtSexoBD() As String
        Get
            Return sexoBD
        End Get
        Set(value As String)
            sexoBD = value
        End Set
    End Property

    Public Property obtPrevisionCodigoBD() As String
        Get
            Return previsionCodigoBD
        End Get
        Set(value As String)
            previsionCodigoBD = value
        End Set
    End Property

    Public Property obtPrevisionBD() As String
        Get
            Return previsionBD
        End Get
        Set(value As String)
            previsionBD = value
        End Set
    End Property

    Public Property obtTipoPrevisionBD() As String
        Get
            Return tipoPrevisionBD
        End Get
        Set(value As String)
            tipoPrevisionBD = value
        End Set
    End Property

    Public Property obtTipoPrevisionCodigoBD() As String
        Get
            Return tipoPrevisionCodigoBD
        End Get
        Set(value As String)
            tipoPrevisionCodigoBD = value
        End Set
    End Property

End Class
