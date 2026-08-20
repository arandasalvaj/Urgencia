Namespace solicitud_laboratorio
    Public Class ClsExamenesBd
        Public ReadOnly FechaDigit As Date
        Private ReadOnly _codigPrest As String
        Private ReadOnly _codigTubo As String
        Private ReadOnly _tipoMuest As String
        Private ReadOnly _estado As String
        Private ReadOnly _descripcioPres As String
        Private ReadOnly _glosaMuestra As String
        Private ReadOnly _estadoGlosa As String
        Public NumerFormuPres As String
        Private ReadOnly _tipoFormulario As String
        Private ReadOnly _correlDiari As Integer
        Private ReadOnly _numerOrden As String
        Private ReadOnly _codigoPres As String
        Public CorrelativoOmega As String
        Private ReadOnly _tipoMovim As String
        Private ReadOnly _fechaDigitPres As Date

        Public Sub New(ByVal registro As SqlClient.SqlDataReader)

            Try
                FechaDigit = registro("CEX_EXS_FechaDigit")
            Catch ex As Exception
                FechaDigit = #1/1/1900#
            End Try
            _codigPrest = registro("ATE_PRE_Codigo") '("CEX_EXS_CodigPrest")
            _codigTubo = registro("CEX_EXS_CodigTubo")
            _tipoMuest = registro("CEX_EXS_TipoMuest")
            _estado = registro("CEX_EXS_Estado")
            _descripcioPres = registro("PRE_PRE_Descripcio")
            _glosaMuestra = registro("TAB_GlosaMuestra")
            NumerFormuPres = registro("ATE_PRE_NumerFormu")
            _correlDiari = registro("CEX_OTE_CorrelDiari")
            _numerOrden = registro("CEX_OTE_NumerOrden")
            _codigoPres = registro("ATE_PRE_Codigo")
            CorrelativoOmega = registro("CEX_EXS_CorrelativoOmega")
            _tipoMovim = registro("ATE_PRE_TipoMovim")
            _fechaDigitPres = registro("ATE_PRE_FechaDigit")
            _estadoGlosa = registro("TAB_EstadoGlosa")
            _tipoFormulario = registro("ATE_PRE_TipoFormu")

        End Sub
        Public Sub New(ByVal registro As SqlClient.SqlDataReader, ByVal opcion As Integer)
            Try
                FechaDigit = registro("CEX_EXS_FechaDigit")
            Catch ex As Exception
                FechaDigit = #1/1/1900#
            End Try
            NumerFormuPres = registro("ATE_PRE_NumerFormu")
            CorrelativoOmega = registro("CEX_EXS_CorrelativoOmega")
        End Sub
        Public Sub New(ByVal registro As SqlClient.SqlDataReader, ByVal codigo As String)

            _codigPrest = registro("PRE_PRE_Codigo")
            _descripcioPres = registro("PRE_PRE_Descripcio")

        End Sub
        Public Sub New(ByVal formu As String, ByVal omega As String)

            NumerFormuPres = formu
            CorrelativoOmega = omega

        End Sub

        ReadOnly Property GetFechaDigitacionBd() As Date
            Get
                Return FechaDigit
            End Get
        End Property
        ReadOnly Property GetCodigoPrestBd() As String
            Get
                Return _codigPrest
            End Get
        End Property
        ReadOnly Property GetCodigoTuboBd() As String
            Get
                Return _codigTubo
            End Get
        End Property
        ReadOnly Property GetTipoMuestraBd() As String
            Get
                Return _tipoMuest
            End Get
        End Property
        ReadOnly Property GetNumeroFormuPresBd() As String
            Get
                Return NumerFormuPres
            End Get
        End Property
        ReadOnly Property GetEstadoExamenBd() As String
            Get
                Return _estado
            End Get
        End Property
        ReadOnly Property GetCorrelaDiarioBd() As Integer
            Get
                Return _correlDiari
            End Get
        End Property

        ReadOnly Property GetNumeOrdenBd() As String
            Get
                Return _numerOrden
            End Get
        End Property

        ReadOnly Property GetCorrelatOmegaBd() As String
            Get
                Return CorrelativoOmega
            End Get

        End Property

        ReadOnly Property GetCodigoPresBd() As String
            Get
                Return _codigoPres
            End Get
        End Property

        ReadOnly Property GetTipoMovimientoBd() As String
            Get
                Return _tipoMovim
            End Get
        End Property
        ReadOnly Property GetFechaDigitPrestBd() As Date
            Get
                Return _fechaDigitPres
            End Get
        End Property
        ReadOnly Property GetGlosMuestraBd() As String
            Get
                Return _glosaMuestra
            End Get
        End Property
        ReadOnly Property GetDescriocionPresBd() As String
            Get
                Return _descripcioPres
            End Get
        End Property

        ReadOnly Property GetEstadoGlosaBd() As String
            Get
                Return _estadoGlosa
            End Get
        End Property

        ReadOnly Property GetTipoFormulario() As String
            Get
                Return _tipoFormulario
            End Get
        End Property
    End Class

End Namespace