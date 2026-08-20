Imports System.Data.SqlClient
Public Class CLS_DauBD
    Private numFormBD As String
    Private fechaSolicBD As String
    Private codProcedenciaBD As String
    Private codDerivadorBD As String
    Private estadCanceCodigoBD As String
    Private previsionCodigoBD As String
    Private tipoPrevisionCodigoBD As String
    Private tipoUrgenciaCodigoBD As String
    Private motivConsuBD As Integer
    Private claseAccCodigoBD As String
    Private claseAccGlosaBD As String
    Private enferTextBD As String
    Private medioTransCodigoBD As String
    Private numerAmbuBD As String
    Private motConCodigoBD As String
    Private motUbicacionCodigoBD As String
    Private motConGlosaBD As String
    Private motUbicacionGlosaBD As String
    Private nombAcompBD As String
    Private rutAcompBD As String
    Private telAcompBD As String
    Private modalidadBD As String

    Private fechaDigitBD As String
    Private vigenciaBD As String
    Private horaDigitBD As String
    Private valorPagarBD As Integer
    Private tipoAtencionBD As String
    Private glosaMedTratanteBD As String
    Private codigRecepBD As String
    Private salaEsperaBD As String
    Private qtcBD As Integer

    Private pacienteBD As CLS_PacienteBD
    Private atencionUrgenciaBD As CLS_AtencionUrgenciaBD
    Private accidente As CLS_Accidente
    Private listaProcedBD As List(Of CLS_RegistroBD)

    Private LugarAccBD As String


    ' === Helpers seguros (puedes pegarlos dentro de la clase o en un módulo) ===
    Private Shared Function SafeGetString(r As SqlDataReader, col As String, Optional trimIt As Boolean = True) As String
        Dim i = r.GetOrdinal(col)
        If r.IsDBNull(i) Then Return String.Empty
        Dim s = Convert.ToString(r.GetValue(i))
        If trimIt Then Return s.Trim() Else Return s
    End Function

    Private Shared Function SafeGetInt32(r As SqlDataReader, col As String) As Integer
        Dim i = r.GetOrdinal(col)
        If r.IsDBNull(i) Then Return 0
        Return Convert.ToInt32(r.GetValue(i))
    End Function

    Private Shared Function SafeGetDecimal(r As SqlDataReader, col As String) As Decimal
        Dim i = r.GetOrdinal(col)
        If r.IsDBNull(i) Then Return 0D
        Return Convert.ToDecimal(r.GetValue(i))
    End Function

    ' === Constructor robusto (reemplaza tu Sub New actual) ===
    Sub New(registro As SqlDataReader)
        ' Cabecera / identificadores
        numFormBD = SafeGetString(registro, "RPA_FOR_NumerFormu")
        fechaDigitBD = SafeGetString(registro, "RPA_FOR_FechaDigit")
        vigenciaBD = SafeGetString(registro, "RPA_FOR_Vigencia")
        horaDigitBD = SafeGetString(registro, "RPA_FOR_HoraDigit")
        codigRecepBD = SafeGetString(registro, "RPA_FOR_CodigRecep")
        salaEsperaBD = SafeGetString(registro, "RPA_FOR_Sala")
        fechaSolicBD = SafeGetString(registro, "RPA_FOR_FechaSolic")

        ' Procedencia / derivador
        codProcedenciaBD = SafeGetString(registro, "SER_PRO_Codigo")
        codDerivadorBD = SafeGetString(registro, "SER_DER_Codigo")

        ' Estados / pagos / convenios
        estadCanceCodigoBD = SafeGetString(registro, "TAB_EstadCanceCodigo")
        previsionCodigoBD = SafeGetString(registro, "TAB_FormaPagoCodigo")

        ' El proc devuelve money: convierto a Decimal y trunco a Integer (mantengo tu tipo)
        valorPagarBD = CInt(Math.Truncate(SafeGetDecimal(registro, "RPA_FCA_ValorPagar")))
        modalidadBD = SafeGetString(registro, "RPA_FCA_Modalidad")

        ' Regla que ya tenías para tipoPrevision
        If previsionCodigoBD = "F" Then
            tipoPrevisionCodigoBD = SafeGetString(registro, "TAB_TipoBenefCodigo")
        Else
            tipoPrevisionCodigoBD = SafeGetString(registro, "CON_CON_Codigo1")
        End If

        ' Urgencia / atención
        tipoUrgenciaCodigoBD = SafeGetString(registro, "TAB_TipoUrgenciaCodigo") ' NO piso con URG_TipoCodigo
        tipoAtencionBD = SafeGetString(registro, "RPA_FDA_TipoAtenc")
        motivConsuBD = SafeGetInt32(registro, "RPA_FDA_MotivConsu")

        ' Motivo / traslado / accidente
        enferTextBD = SafeGetString(registro, "RPA_FDA_EnferText", trimIt:=False)
        medioTransCodigoBD = SafeGetString(registro, "RPA_FDA_MedioTrans")
        numerAmbuBD = SafeGetString(registro, "RPA_FDA_NumerAmbu")
        claseAccCodigoBD = SafeGetString(registro, "ACC_ClaseAccCodigo")
        claseAccGlosaBD = SafeGetString(registro, "ACC_ClaseAccGlosa", trimIt:=False)
        LugarAccBD = SafeGetString(registro, "TAB_CodigoLug")

        ' Motivo y ubicación (códigos + glosas)
        motConCodigoBD = SafeGetString(registro, "TAB_MotConCodigo")
        motUbicacionCodigoBD = SafeGetString(registro, "TAB_MotUbicacionCodigo")
        motConGlosaBD = SafeGetString(registro, "TAB_MotConGlosa", trimIt:=False)
        motUbicacionGlosaBD = SafeGetString(registro, "TAB_MotUbicacionGlosa", trimIt:=False)

        ' Acompañante (con fallback por si el proc trae NULL o vacío)
        rutAcompBD = SafeGetString(registro, "RPA_FDA_RutAcomp")
        If String.IsNullOrWhiteSpace(rutAcompBD) Then rutAcompBD = "00000000-0"
        nombAcompBD = SafeGetString(registro, "RPA_FDA_NombAcomp", trimIt:=False)
        telAcompBD = SafeGetString(registro, "RPA_FDA_TelAcomp")

        ' Profesional tratante / QTC
        glosaMedTratanteBD = SafeGetString(registro, "RPA_GlosaMedicoTratante", trimIt:=False)
        qtcBD = SafeGetInt32(registro, "RPA_FOR_QTC")

        ' Objetos compuestos iniciales
        pacienteBD = Nothing
        atencionUrgenciaBD = Nothing
        ' accidente          = Nothing ' si lo necesitas más adelante
    End Sub


    Public Property obtCodProcedenciaBD() As String
        Get
            Return codProcedenciaBD
        End Get
        Set(value As String)
            codProcedenciaBD = value
        End Set
    End Property

    Public Property obtCodDerivadorBD() As String
        Get
            Return codDerivadorBD
        End Get
        Set(value As String)
            codDerivadorBD = value
        End Set
    End Property

    Public Property obtEstadCanceCodigoBD() As String
        Get
            Return estadCanceCodigoBD
        End Get
        Set(value As String)
            estadCanceCodigoBD = value
        End Set
    End Property

    Public Property obtNumFormBD() As String
        Get
            Return numFormBD
        End Get
        Set(value As String)
            numFormBD = value
        End Set
    End Property

    Public Property obtFechaSolicBD() As String
        Get
            Return fechaSolicBD
        End Get
        Set(value As String)
            fechaSolicBD = value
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

    Public Property obtTipoUrgenciaCodigoBD() As String
        Get
            Return tipoUrgenciaCodigoBD
        End Get
        Set(value As String)
            tipoUrgenciaCodigoBD = value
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

    Public Property obtMotivConsuBD() As Integer
        Get
            Return motivConsuBD
        End Get
        Set(value As Integer)
            motivConsuBD = value
        End Set
    End Property

    Public Property obtClaseAccCodigoBD() As String
        Get
            Return claseAccCodigoBD
        End Get
        Set(value As String)
            claseAccCodigoBD = value
        End Set
    End Property

    Public Property obtClaseAccGlosaBD() As String
        Get
            Return claseAccGlosaBD
        End Get
        Set(value As String)
            claseAccGlosaBD = value
        End Set
    End Property

    Public Property obtEnferTextBD() As String
        Get
            Return enferTextBD
        End Get
        Set(value As String)
            enferTextBD = value
        End Set
    End Property

    Public Property obtMedioTransCodigoBD() As String
        Get
            Return medioTransCodigoBD
        End Get
        Set(value As String)
            medioTransCodigoBD = value
        End Set
    End Property

    Public Property obtNumerAmbuBD() As String
        Get
            Return numerAmbuBD
        End Get
        Set(value As String)
            numerAmbuBD = value
        End Set
    End Property

    Public Property obtMotConCodigoBD() As String
        Get
            Return motConCodigoBD
        End Get
        Set(value As String)
            motConCodigoBD = value
        End Set
    End Property

    Public Property obtMotConGlosaBD() As String
        Get
            Return motConGlosaBD
        End Get
        Set(value As String)
            motConGlosaBD = value
        End Set
    End Property

    Public Property obtMotUbicacionCodigoBD() As String
        Get
            Return motUbicacionCodigoBD
        End Get
        Set(value As String)
            motUbicacionCodigoBD = value
        End Set
    End Property

    Public Property obtMotUbicacionGlosaBD() As String
        Get
            Return motUbicacionGlosaBD
        End Get
        Set(value As String)
            motUbicacionGlosaBD = value
        End Set
    End Property

    Public Property obtNombAcompBD() As String
        Get
            Return nombAcompBD
        End Get
        Set(value As String)
            nombAcompBD = value
        End Set
    End Property

    Public Property obtRutAcompBD() As String
        Get
            Return rutAcompBD
        End Get
        Set(value As String)
            rutAcompBD = value
        End Set
    End Property

    Public Property obtTelAcompBD() As String
        Get
            Return telAcompBD
        End Get
        Set(value As String)
            telAcompBD = value
        End Set
    End Property

    Public Property obtModalidadBD() As String
        Get
            Return modalidadBD
        End Get
        Set(value As String)
            modalidadBD = value
        End Set
    End Property

    Public Property obtPacienteBD() As CLS_PacienteBD
        Get
            Return pacienteBD
        End Get
        Set(value As CLS_PacienteBD)
            pacienteBD = value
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

    Public Property obtVigenciaBD() As String
        Get
            Return vigenciaBD
        End Get
        Set(value As String)
            vigenciaBD = value
        End Set
    End Property

    Public Property obtHoraDigitBD() As String
        Get
            Return horaDigitBD
        End Get
        Set(value As String)
            horaDigitBD = value
        End Set
    End Property

    Public Property obtValorPagarBD() As Integer
        Get
            Return valorPagarBD
        End Get
        Set(value As Integer)
            valorPagarBD = value
        End Set
    End Property

    Public Property obtTipoAtencionBD() As String
        Get
            Return tipoAtencionBD
        End Get
        Set(value As String)
            tipoAtencionBD = value
        End Set
    End Property

    Public Property obtGlosaMedTratanteBD() As String
        Get
            Return glosaMedTratanteBD
        End Get
        Set(value As String)
            glosaMedTratanteBD = value
        End Set
    End Property

    Public Property obtCodigRecepBD() As String
        Get
            Return codigRecepBD
        End Get
        Set(value As String)
            codigRecepBD = value
        End Set
    End Property
    Public Property obtSalaEsperaBD() As String
        Get
            Return salaEsperaBD
        End Get
        Set(value As String)
            salaEsperaBD = value
        End Set
    End Property
    Public Property obtQtcBD() As Integer
        Get
            Return qtcBD
        End Get
        Set(value As Integer)
            qtcBD = value
        End Set
    End Property
    Public Property obtLugarAccBD() As String
        Get
            Return LugarAccBD
        End Get
        Set(value As String)
            LugarAccBD = value
        End Set
    End Property
    Public Property obtAtencionUrgenciaBD() As CLS_AtencionUrgenciaBD
        Get
            Return atencionUrgenciaBD
        End Get
        Set(value As CLS_AtencionUrgenciaBD)
            atencionUrgenciaBD = value
        End Set
    End Property

    Public Property obtAccidente() As CLS_Accidente
        Get
            Return accidente
        End Get
        Set(value As CLS_Accidente)
            accidente = value
        End Set
    End Property

    Public ReadOnly Property obtListaProcedBD() As List(Of CLS_RegistroBD)
        Get
            Return listaProcedBD
        End Get
    End Property

    Public Sub inicializarListaProced()
        listaProcedBD = New List(Of CLS_RegistroBD)
    End Sub

    Public Sub agregarProcedimiento(proced As CLS_RegistroBD)
        listaProcedBD.Add(proced)
    End Sub
End Class
