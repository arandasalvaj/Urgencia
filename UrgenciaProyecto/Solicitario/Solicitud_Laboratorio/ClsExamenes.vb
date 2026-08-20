Namespace solicitud_laboratorio
    Public Class ClsExamenes
        Private ReadOnly _fechaDigit As Date
        Public ReadOnly CodigPrest As String
        Private ReadOnly _codigTubo As String
        Private ReadOnly _tipoMuest As String
        Private ReadOnly _estado As String
        Private ReadOnly _descripcioPres As String
        Private ReadOnly _glosaMuestra As String
        Private ReadOnly _estadoGlosa As String
        Public ReadOnly NumerFormuPres As String
        Private ReadOnly _correlDiari As Integer
        Private ReadOnly _numerOrden As String
        Private ReadOnly _codigoPres As String
        Public ReadOnly CorrelativoOmega As String
        Private ReadOnly _tipoMovim As String
        Private ReadOnly _fechaDigitPres As Date
        Private ReadOnly _tipoFormulario As String
        Public Sub New(ByVal clsExamenesBd As ClsExamenesBd)
            _fechaDigit = clsExamenesBd.GetFechaDigitacionBd()
            CodigPrest = clsExamenesBd.GetCodigoPrestBd()
            _codigTubo = clsExamenesBd.getCodigoTuboBd()
            _tipoMuest = clsExamenesBd.GetTipoMuestraBd()
            _estado = clsExamenesBd.GetEstadoExamenBd()
            _descripcioPres = clsExamenesBd.GetDescriocionPresBd()
            _glosaMuestra = clsExamenesBd.GetGlosMuestraBd()
            _estadoGlosa = clsExamenesBd.GetEstadoGlosaBd()
            NumerFormuPres = clsExamenesBd.GetNumeroFormuPresBd()
            _correlDiari = clsExamenesBd.GetCorrelaDiarioBd()
            _numerOrden = clsExamenesBd.GetNumeOrdenBd()
            _codigoPres = clsExamenesBd.GetCodigoPresBd()
            CorrelativoOmega = clsExamenesBd.GetCorrelatOmegaBd()
            _tipoMovim = clsExamenesBd.GetTipoMovimientoBd()
            _fechaDigitPres = clsExamenesBd.GetFechaDigitPrestBd()
            _tipoFormulario = clsExamenesBd.GetTipoFormulario
        End Sub
        Public Sub New(ByVal codigoPrestacion As String, ByVal nombrePrestacion As String)
            _codigoPres = codigoPrestacion
            _descripcioPres = nombrePrestacion
        End Sub
        ReadOnly Property GetFechaDigitacion() As Date
            Get
                Return _fechaDigit
            End Get
        End Property
        ReadOnly Property GetCodigoPrestacion() As String
            Get
                Return CodigPrest
            End Get
        End Property
        ReadOnly Property GetCodigoTubo() As String
            Get
                Return _codigTubo
            End Get
        End Property

        ReadOnly Property GetEstadoExamen() As String
            Get
                Return _estado
            End Get
        End Property
        ReadOnly Property GetTipoMuestra() As String
            Get
                Return _tipoMuest
            End Get
        End Property

        ReadOnly Property GetDescripcionPres() As String
            Get
                Return _descripcioPres
            End Get
        End Property
        ReadOnly Property GetGlosMuestra() As String
            Get
                Return _glosaMuestra
            End Get
        End Property
        ReadOnly Property GetEstadoGlosa() As String
            Get
                Return _estadoGlosa
            End Get
        End Property
        ReadOnly Property GetNumeroPres() As String
            Get
                Return NumerFormuPres
            End Get
        End Property

        ReadOnly Property GetCorrelaDiario() As Integer
            Get
                Return _correlDiari
            End Get
        End Property
        ReadOnly Property GetNumeroOrden() As String
            Get
                Return _numerOrden
            End Get
        End Property
        ReadOnly Property GetCodigoPres() As String
            Get
                Return _codigoPres
            End Get
        End Property
        ReadOnly Property GetCorelativoOmega() As String
            Get
                Return CorrelativoOmega
            End Get
        End Property
        ReadOnly Property GetTipoMovi() As String
            Get
                Return _tipoMovim
            End Get
        End Property

        ReadOnly Property GetTipoFormulario() As String
            Get
                Return _tipoFormulario
            End Get
        End Property

        ReadOnly Property FechaDigitPres() As String
            Get
                Return _fechaDigitPres
            End Get
        End Property
    End Class
End Namespace