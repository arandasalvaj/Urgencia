Public Class CLS_AlcoholemiaBD
    Private frascoBD As String
    Private fechaTomaMuestraBD As String
    Private horaTomaMuestraBD As String
    Private codCondicionBD As String
    Private codApClinicaBD As String
    Private codObsBD As String
    Private rechazaBD As String
    Private rutMedicoBD As String
    Private placaBD As String
    Private fechaDigitBD As String
    Private usuarioDigitBD As String
    Private parteBD As String
    Private unidadPolicialBD As String
    Private juzgadoBD As String
    Private horaSucesoBD As String

    Sub New(registro As SqlClient.SqlDataReader)
        frascoBD = registro("Frasco")
        fechaTomaMuestraBD = registro("FechaTomaMuestra")
        horaTomaMuestraBD = registro("HoraTomaMuestra")
        codCondicionBD = registro("CodCondicion")
        codApClinicaBD = registro("CodApClinica")
        codObsBD = registro("CodObs")
        rechazaBD = registro("Rechaza")
        rutMedicoBD = registro("RutMedico")
        placaBD = registro("Placa")
        fechaDigitBD = registro("FechaDigit")
        usuarioDigitBD = registro("UsuarioDigit")
        parteBD = registro("Parte")
        unidadPolicialBD = registro("UnidadPolicial")
        juzgadoBD = registro("Juzgado")
        horaSucesoBD = registro("HoraSuceso")
    End Sub
    Public Property obtFrascoBD() As String
        Get
            Return frascoBD
        End Get
        Set(value As String)
            frascoBD = value
        End Set
    End Property
    Public Property obtFechaTomaMuestraBD() As String
        Get
            Return fechaTomaMuestraBD
        End Get
        Set(value As String)
            fechaTomaMuestraBD = value
        End Set
    End Property
    Public Property obtHoraTomaMuestraBD() As String
        Get
            Return horaTomaMuestraBD
        End Get
        Set(value As String)
            horaTomaMuestraBD = value
        End Set
    End Property
    Public Property obtCodCondicionBD() As String
        Get
            Return codCondicionBD
        End Get
        Set(value As String)
            codCondicionBD = value
        End Set
    End Property
    Public Property obtCodApClinicaBD() As String
        Get
            Return codApClinicaBD
        End Get
        Set(value As String)
            codApClinicaBD = value
        End Set
    End Property
    Public Property obtCodObsBD() As String
        Get
            Return codObsBD
        End Get
        Set(value As String)
            codObsBD = value
        End Set
    End Property
    Public Property obtRechazaBD() As String
        Get
            Return rechazaBD
        End Get
        Set(value As String)
            rechazaBD = value
        End Set
    End Property
    Public Property obtRutMedicoBD() As String
        Get
            Return rutMedicoBD
        End Get
        Set(value As String)
            rutMedicoBD = value
        End Set
    End Property
    Public Property obtPlacaBD() As String
        Get
            Return placaBD
        End Get
        Set(value As String)
            placaBD = value
        End Set
    End Property
    Public Property obtFechaDigitBD() As String
        Get
            Return fechaDigitBD
        End Get
        Set(value As String)
            fechaDigitBD = value
        End Set
    End Property
    Public Property obtUsuarioDigitBD() As String
        Get
            Return usuarioDigitBD
        End Get
        Set(value As String)
            usuarioDigitBD = value
        End Set
    End Property
    Public Property obtParteBD() As String
        Get
            Return parteBD
        End Get
        Set(value As String)
            parteBD = value
        End Set
    End Property
    Public Property obtUnidadPolicialBD() As String
        Get
            Return unidadPolicialBD
        End Get
        Set(value As String)
            unidadPolicialBD = value
        End Set
    End Property
    Public Property obtJuzgadoBD() As String
        Get
            Return juzgadoBD
        End Get
        Set(value As String)
            juzgadoBD = value
        End Set
    End Property
    Public Property obtHoraSucesoBD() As String
        Get
            Return horaSucesoBD
        End Get
        Set(value As String)
            horaSucesoBD = value
        End Set
    End Property
End Class
