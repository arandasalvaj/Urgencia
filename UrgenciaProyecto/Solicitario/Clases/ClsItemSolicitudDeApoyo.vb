Namespace Clases_Generales
    Public Class ClsItemSolicitudDeApoyo
        Dim _xml As Xml.XmlDocument

        Property IdIndicacion() As Integer
        Property Val1() As Double
        Property Val2() As Double
        Property NombreVal1() As String
        Property NombreVal2() As String
        Property EsOtraIndicaciones() As Boolean
        Property DescripcionLarga() As String
        Property DescripcionCorta() As String
        Property LargoPalabra() As Integer

        Public Function GetPrioridadAjustada() As String
            dim retorno as String = _xml.Item("head").Item("prioridadAjustada").LastChild.Value
            Return retorno
        End Function

        Public Function GetFirmaConsentimiento() As String
            dim retorno as String = _xml.Item("head").Item("firmoConsentimiento").LastChild.Value
            Return retorno
        End Function

        Public Function GetPesoPaciente() As Double
            dim retorno as Double = _xml.Item("head").Item("pesoPaciente").LastChild.Value
            Return retorno
        End Function

        Public Function GetLugarDiferido() As String
            dim retorno as String = _xml.Item("head").Item("lugarDiferido").LastChild.Value
            Return retorno
        End Function

        Public Function GetRangoEtareo() As String
            dim retorno as Integer = _xml.Item("head").Item("rangoEtareo").LastChild.Value
            Return retorno
        End Function

        Public Function DetalleObservacion() As List(Of KeyValuePair(Of String, String))
            Dim retorno As New List(Of KeyValuePair(Of String, String))
            For Each xmlElement As Xml.XmlElement In _xml("head")
                retorno.Add(New KeyValuePair(Of String, String)(xmlElement("key").InnerText, xmlElement("val").InnerText))
            Next
            Return retorno
        End Function

        Private _listadoObservaciones As List(Of KeyValuePair(Of String, String))
        Public ReadOnly Property listadoObservaciones As List(Of KeyValuePair(Of String, String))
            Get
                Return _listadoObservaciones
            End Get
        End Property

        Private _codigoPrestacion As String
        Public Property CodigoPrestacion() As String
            Get
                Return _codigoPrestacion
            End Get
            Set(ByVal value As String)
                _codigoPrestacion = value
            End Set
        End Property

        Private _cantidad As Integer
        Public Property Cantidad() As Integer
            Get
                Return _cantidad
            End Get
            Set(ByVal value As Integer)
                _cantidad = value
            End Set
        End Property

        Private _observacion As String
        Public Property Observacion() As String
            Get
                Return _observacion
            End Get
            Set(ByVal value As String)
                _observacion = value
            End Set
        End Property

        Private _prestacion As String
        Public Property Prestacion() As String
            Get
                Return _prestacion
            End Get
            Set(ByVal value As String)
                _prestacion = value
            End Set
        End Property

        Private _profesional As String
        Public Property Profesional() As String
            Get
                Return _profesional
            End Get
            Set(ByVal value As String)
                _profesional = value
            End Set
        End Property

        Private _fecha As DateTime
        Public Property Fecha() As DateTime
            Get
                Return _fecha
            End Get
            Set(ByVal value As DateTime)
                _fecha = value
            End Set
        End Property

        Private _fechaSol As DateTime
        Public Property FechaSol() As DateTime
            Get
                Return _fechaSol
            End Get
            Set(ByVal value As DateTime)
                _fechaSol = value
            End Set
        End Property

        Private _muestra As String
        Public Property Muestra() As String
            Get
                Return _muestra
            End Get
            Set(ByVal value As String)
                _muestra = value
            End Set
        End Property

        Private _obsMuestra As String
        Public Property ObsMuestra() As String
            Get
                Return _obsMuestra
            End Get
            Set(ByVal value As String)
                _obsMuestra = value
            End Set
        End Property

        Private _uMedida As String
        Public Property UMedida() As String
            Get
                Return _uMedida
            End Get
            Set(ByVal value As String)
                _uMedida = value
            End Set
        End Property

        Private _volumen As Double
        Public Property Volumen() As Double
            Get
                Return _volumen
            End Get
            Set(ByVal value As Double)
                _volumen = value
            End Set
        End Property

        Private _componente As String
        Public Property Componente() As String
            Get
                Return _componente
            End Get
            Set(ByVal value As String)
                _componente = value
            End Set
        End Property

        Private _componenteText As String
        Public Property ComponenteText() As String
            Get
                Return _componenteText
            End Get
            Set(ByVal value As String)
                _componenteText = value
            End Set
        End Property

        Private _MedidaTxt As String
        Public Property MedidaTxt() As String
            Get
                Return _MedidaTxt
            End Get
            Set(ByVal value As String)
                _MedidaTxt = value
            End Set
        End Property


        Private _fechaMuestra As String
        Public Property fechaMuestra() As String
            Get
                Return _fechaMuestra
            End Get
            Set(ByVal value As String)
                _fechaMuestra = value
            End Set
        End Property

        Private _organ As String
        Public Property organ() As String
            Get
                Return _organ
            End Get
            Set(ByVal value As String)
                _organ = value
            End Set
        End Property

        Private _numFrascos As String
        Public Property numFrascos() As String
            Get
                Return _numFrascos
            End Get
            Set(ByVal value As String)
                _numFrascos = value
            End Set
        End Property

        Private _horaExtract As String
        Public Property horaExtract() As String
            Get
                Return _horaExtract
            End Get
            Set(ByVal value As String)
                _horaExtract = value
            End Set
        End Property

        Private _horaFijacion As String
        Public Property horaFijacion() As String
            Get
                Return _horaFijacion
            End Get
            Set(ByVal value As String)
                _horaFijacion = value
            End Set
        End Property

        Private _detMuestra As String
        Public Property detMuestra() As String
            Get
                Return _detMuestra
            End Get
            Set(ByVal value As String)
                _detMuestra = value
            End Set
        End Property

        Private _antClinicos As String
        Public Property antClinicos() As String
            Get
                Return _antClinicos
            End Get
            Set(ByVal value As String)
                _antClinicos = value
            End Set
        End Property

        Private _diag As String
        Public Property diag() As String
            Get
                Return _diag
            End Get
            Set(ByVal value As String)
                _diag = value
            End Set
        End Property

        Private _antecedentes As String
        Public Property antecedentes() As String
            Get
                Return _antecedentes
            End Get
            Set(ByVal value As String)
                _antecedentes = value
            End Set
        End Property

        Private _medSolicitante As String
        Public Property medSolicitante() As String
            Get
                Return _medSolicitante
            End Get
            Set(ByVal value As String)
                _medSolicitante = value
            End Set
        End Property

        Private _tipoEstCromos As String
        Public Property tipoEstCromos() As String
            Get
                Return _tipoEstCromos
            End Get
            Set(ByVal value As String)
                _tipoEstCromos = value
            End Set
        End Property

        Private _PesoTalla As String
        Public Property PesoTalla() As String
            Get
                Return _PesoTalla
            End Get
            Set(ByVal value As String)
                _PesoTalla = value
            End Set
        End Property

        Private _AnomFetOMat As String
        Public Property AnomFetOMat() As String
            Get
                Return _AnomFetOMat
            End Get
            Set(ByVal value As String)
                _AnomFetOMat = value
            End Set
        End Property

        Private _AnomCabCara As String
        Public Property AnomCabCara() As String
            Get
                Return _AnomCabCara
            End Get
            Set(ByVal value As String)
                _AnomCabCara = value
            End Set
        End Property

        Private _AnomCuello As String
        Public Property AnomCuello() As String
            Get
                Return _AnomCuello
            End Get
            Set(ByVal value As String)
                _AnomCuello = value
            End Set
        End Property

        Private _AnomTorax As String
        Public Property AnomTorax() As String
            Get
                Return _AnomTorax
            End Get
            Set(ByVal value As String)
                _AnomTorax = value
            End Set
        End Property

        Private _AnomAbdomen As String
        Public Property AnomAbdomen() As String
            Get
                Return _AnomAbdomen
            End Get
            Set(ByVal value As String)
                _AnomAbdomen = value
            End Set
        End Property

        Private _AnomExtrem As String
        Public Property AnomExtrem() As String
            Get
                Return _AnomExtrem
            End Get
            Set(ByVal value As String)
                _AnomExtrem = value
            End Set
        End Property

        Private _AnomGenitales As String
        Public Property AnomGenitales() As String
            Get
                Return _AnomGenitales
            End Get
            Set(ByVal value As String)
                _AnomGenitales = value
            End Set
        End Property

        Private _OtrasAnom As String
        Public Property OtrasAnom() As String
            Get
                Return _OtrasAnom
            End Get
            Set(ByVal value As String)
                _OtrasAnom = value
            End Set
        End Property

        Private _RM As String
        Public Property RM() As String
            Get
                Return _RM
            End Get
            Set(ByVal value As String)
                _RM = value
            End Set
        End Property

        Private _RDSM As String
        Public Property RDSM() As String
            Get
                Return _RDSM
            End Get
            Set(ByVal value As String)
                _RDSM = value
            End Set
        End Property

        Private _TxtAnomFetOMat As String
        Public Property TxtAnomFetOMat() As String
            Get
                Return _TxtAnomFetOMat
            End Get
            Set(ByVal value As String)
                _TxtAnomFetOMat = value
            End Set
        End Property

        Private _TxtAnomCabCara As String
        Public Property TxtAnomCabCara() As String
            Get
                Return _TxtAnomCabCara
            End Get
            Set(ByVal value As String)
                _TxtAnomCabCara = value
            End Set
        End Property

        Private _TxtAnomCuello As String
        Public Property TxtAnomCuello() As String
            Get
                Return _TxtAnomCuello
            End Get
            Set(ByVal value As String)
                _TxtAnomCuello = value
            End Set
        End Property

        Private _TxtAnomTorax As String
        Public Property TxtAnomTorax() As String
            Get
                Return _TxtAnomTorax
            End Get
            Set(ByVal value As String)
                _TxtAnomTorax = value
            End Set
        End Property

        Private _TxtAnomAbdomen As String
        Public Property TxtAnomAbdomen() As String
            Get
                Return _TxtAnomAbdomen
            End Get
            Set(ByVal value As String)
                _TxtAnomAbdomen = value
            End Set
        End Property

        Private _TxtAnomExtrem As String
        Public Property TxtAnomExtrem() As String
            Get
                Return _TxtAnomExtrem
            End Get
            Set(ByVal value As String)
                _TxtAnomExtrem = value
            End Set
        End Property

        Private _TxtAnomGenitales As String
        Public Property TxtAnomGenitales() As String
            Get
                Return _TxtAnomGenitales
            End Get
            Set(ByVal value As String)
                _TxtAnomGenitales = value
            End Set
        End Property

        Private _TxtOtrasAnom As String
        Public Property TxtOtrasAnom() As String
            Get
                Return _TxtOtrasAnom
            End Get
            Set(ByVal value As String)
                _TxtOtrasAnom = value
            End Set
        End Property

        Private _EdadMadre As String
        Public Property EdadMadre() As String
            Get
                Return _EdadMadre
            End Get
            Set(ByVal value As String)
                _EdadMadre = value
            End Set
        End Property

        Private _EdadPadre As String
        Public Property EdadPadre() As String
            Get
                Return _EdadPadre
            End Get
            Set(ByVal value As String)
                _EdadPadre = value
            End Set
        End Property

        Private _CIMadre As String
        Public Property CIMadre() As String
            Get
                Return _CIMadre
            End Get
            Set(ByVal value As String)
                _CIMadre = value
            End Set
        End Property

        Private _numEmbarazos As String
        Public Property numEmbarazos() As String
            Get
                Return _numEmbarazos
            End Get
            Set(ByVal value As String)
                _numEmbarazos = value
            End Set
        End Property

        Private _AbortosEspontaneos As String
        Public Property AbortosEspontaneos() As String
            Get
                Return _AbortosEspontaneos
            End Get
            Set(ByVal value As String)
                _AbortosEspontaneos = value
            End Set
        End Property

        Private _NumAbortosEsp As String
        Public Property NumAbortosEsp() As String
            Get
                Return _NumAbortosEsp
            End Get
            Set(ByVal value As String)
                _NumAbortosEsp = value
            End Set
        End Property

        Private _DiagCromosomico As String
        Public Property DiagCromosomico() As String
            Get
                Return _DiagCromosomico
            End Get
            Set(ByVal value As String)
                _DiagCromosomico = value
            End Set
        End Property

        Private _MortinatosPMF As String
        Public Property MortinatosPMF() As String
            Get
                Return _MortinatosPMF
            End Get
            Set(ByVal value As String)
                _MortinatosPMF = value
            End Set
        End Property

        Private _TxtDiagCromosomico As String
        Public Property TxtDiagCromosomico() As String
            Get
                Return _TxtDiagCromosomico
            End Get
            Set(ByVal value As String)
                _TxtDiagCromosomico = value
            End Set
        End Property

        Private _FamiliaresRM As String
        Public Property FamiliaresRM() As String
            Get
                Return _FamiliaresRM
            End Get
            Set(ByVal value As String)
                _FamiliaresRM = value
            End Set
        End Property

        Private _TxtFamiliaresRM As String
        Public Property TxtFamiliaresRM() As String
            Get
                Return _TxtFamiliaresRM
            End Get
            Set(ByVal value As String)
                _TxtFamiliaresRM = value
            End Set
        End Property

        Private _DiagClinico As String
        Public Property DiagClinico() As String
            Get
                Return _DiagClinico
            End Get
            Set(ByVal value As String)
                _DiagClinico = value
            End Set
        End Property

        Private _horaMuestra As String
        Public Property horaMuestra() As String
            Get
                Return _horaMuestra
            End Get
            Set(ByVal value As String)
                _horaMuestra = value
            End Set
        End Property

        Private _unidad As String
        Public Property unidad() As String
            Get
                Return _unidad
            End Get
            Set(ByVal value As String)
                _unidad = value
            End Set
        End Property

        Public aMor As String
        Public dIngr As String
        Public dMed As String
        Public pReal As String
        Public pIdeal As String
        Public pAjust As String
        Public talla As String
        Public cc As String
        Public PE As String
        Public TE As String
        Public PT As String
        Public dNutri As String
        Public GEB As String
        Public FACT11 As String
        Public FACT12 As String
        Public FACT21 As String
        Public FACT22 As String
        Public reqGET As String
        Public MCProte As String
        Public MCLipi As String
        Public MCGluci As String
        Public grsTotProte As String
        Public grsTotLipi As String
        Public grsTotGluci As String
        Public grKgProte As String
        Public grKgLipi As String
        Public grKgGluci As String
        Public apActual As String
        Public reqCaloriasActual As String
        Public reqProteActual As String
        Public reqLipiActual As String
        Public reqGluciActual As String
        Public preCaloriasActual As String
        Public preProteActual As String
        Public preLipiActual As String
        Public preGluciActual As String
        Public adecCaloriasActual As String
        Public adecProteActual As String
        Public adecLipiActual As String
        Public adecGluciActual As String
        Public sugPreDiet As String
        Public reqCaloriasSugPre As String
        Public reqProteSugPre As String
        Public reqLipiSugPre As String
        Public reqGluciSugPre As String
        Public preCaloriasSugPre As String
        Public preProteSugPre As String
        Public preLipiSugPre As String
        Public preGluciSugPre As String
        Public adecCaloriasSugPre As String
        Public adecProteSugPre As String
        Public adecLipiSugPre As String
        Public adecGluciSugPre As String

        Public horaDesayuno As String
        Public horaColacion1 As String
        Public horaAlmuerzo As String
        Public horaOnce As String
        Public horaCena As String
        Public horaColacion2 As String

        Public alimDesayuno As String
        Public alimColacion1 As String
        Public alimAlmuerzo As String
        Public alimOnce As String
        Public alimCena As String
        Public alimColacion2 As String

        Public cantDesayuno As String
        Public cantColacion1 As String
        Public cantAlmuerzo As String
        Public cantOnce As String
        Public cantCena As String
        Public cantColacion2 As String

        Public GETIni As String
        Public GETMeta As String
        Public MCProteIni As String
        Public MCProteMeta As String
        Public MCLipiIni As String
        Public MCLipiMeta As String
        Public MCGluciIni As String
        Public MCGluciMeta As String
        Public grsTotProteIni As String
        Public grsTotProteMeta As String
        Public grsTotLipiIni As String
        Public grsTotLipiMeta As String
        Public grsTotGluciIni As String
        Public grsTotGluciMeta As String
        Public grKgProteIni As String
        Public grKgProteMeta As String
        Public grKgLipiIni As String
        Public grKgLipiMeta As String
        Public grKgGluciIni As String
        Public grKgGluciMeta As String
        Public sugPreDietIni As String
        Public reqCaloriasSugPreIni As String
        Public reqProteSugPreIni As String
        Public reqLipiSugPreIni As String
        Public reqGluciSugPreIni As String
        Public preCaloriasSugPreIni As String
        Public preProteSugPreIni As String
        Public preLipiSugPreIni As String
        Public preGluciSugPreIni As String
        Public adecCaloriasSugPreIni As String
        Public adecProteSugPreIni As String
        Public adecLipiSugPreIni As String
        Public adecGluciSugPreIni As String
        Public sugPreDietMeta As String
        Public reqCaloriasSugPreMeta As String
        Public reqProteSugPreMeta As String
        Public reqLipiSugPreMeta As String
        Public reqGluciSugPreMeta As String
        Public preCaloriasSugPreMeta As String
        Public preProteSugPreMeta As String
        Public preLipiSugPreMeta As String
        Public preGluciSugPreMeta As String
        Public adecCaloriasSugPreMeta As String
        Public adecProteSugPreMeta As String
        Public adecLipiSugPreMeta As String
        Public adecGluciSugPreMeta As String

        Public Sub New(ByVal uMedida As String, ByVal volumen As Double, ByVal fecha As DateTime, ByVal componente As String)
            Me.UMedida = uMedida
            Me.Volumen = volumen
            FechaSol = fecha
            Me.Componente = componente
            Me._listadoObservaciones = New List(Of KeyValuePair(Of String, String))
        End Sub

        Public Sub New(ByVal codigoPrestacion As String, ByVal cantidad As Integer, ByVal observacion As String, ByVal profesional As String, ByVal fecha As DateTime)
            Me.CodigoPrestacion = codigoPrestacion
            Me.Cantidad = cantidad
            Me.Observacion = observacion
            Me.Profesional = profesional
            Me.Fecha = fecha
        End Sub

        Public Sub New(ByVal antecedentes As String, ByVal medSolic As String, ByVal tipoEstCromos As Integer, ByVal fechaMuestra As DateTime, ByVal horaMuestra As String, ByVal unidad As String)
            Me.antecedentes = antecedentes
            Me.medSolicitante = medSolic
            Me.tipoEstCromos = tipoEstCromos
            Me.horaMuestra = horaMuestra
            Me.fechaMuestra = fechaMuestra
            Me.unidad = unidad
        End Sub

        Public Sub New(ByVal medSolic As String, ByVal tipoEstCromos As Integer, ByVal fechaMuestra As DateTime, ByVal horaMuestra As String,
                       ByVal PesoTalla As String,
                        ByVal AnomFetOMat As String,
                        ByVal AnomCabCara As String,
                        ByVal AnomCuello As String,
                        ByVal AnomTorax As String,
                        ByVal AnomAbdomen As String,
                        ByVal AnomExtrem As String,
                        ByVal AnomGenitales As String,
                        ByVal OtrasAnom As String,
                        ByVal RM As String,
                        ByVal RDSM As String,
                        ByVal TxtAnomFetOMat As String,
                        ByVal TxtAnomCabCara As String,
                        ByVal TxtAnomCuello As String,
                        ByVal TxtAnomTorax As String,
                        ByVal TxtAnomAbdomen As String,
                        ByVal TxtAnomExtrem As String,
                        ByVal TxtAnomGenitales As String,
                        ByVal TxtOtrasAnom As String,
                        ByVal EdadMadre As String,
                        ByVal EdadPadre As String,
                        ByVal CIMadre As String,
                        ByVal NumEmbarazos As String,
                        ByVal AbortosEspontaneos As String,
                        ByVal NumAbortosEsp As String,
                        ByVal MortinatosPMF As String,
                        ByVal DiagCromosomico As String,
                        ByVal TxtDiagCromosomico As String,
                        ByVal FamiliaresRM As String,
                        ByVal TxtFamiliaresRM As String,
                        ByVal DiagClinico As String,
                       ByVal unidad As String)
            Me.medSolicitante = medSolic
            Me.tipoEstCromos = tipoEstCromos
            Me.horaMuestra = horaMuestra
            Me.fechaMuestra = fechaMuestra
            Me.PesoTalla = PesoTalla
            Me.AnomFetOMat = AnomFetOMat
            Me.AnomCabCara = AnomCabCara
            Me.AnomCuello = AnomCuello
            Me.AnomTorax = AnomTorax
            Me.AnomAbdomen = AnomAbdomen
            Me.AnomExtrem = AnomExtrem
            Me.AnomGenitales = AnomGenitales
            Me.OtrasAnom = OtrasAnom
            Me.RM = RM
            Me.RDSM = RDSM
            Me.TxtAnomFetOMat = TxtAnomFetOMat
            Me.TxtAnomCabCara = TxtAnomCabCara
            Me.TxtAnomCuello = TxtAnomCuello
            Me.TxtAnomTorax = TxtAnomTorax
            Me.TxtAnomAbdomen = TxtAnomAbdomen
            Me.TxtAnomExtrem = TxtAnomExtrem
            Me.TxtAnomGenitales = TxtAnomGenitales
            Me.TxtOtrasAnom = TxtOtrasAnom
            Me.EdadMadre = EdadMadre
            Me.EdadPadre = EdadPadre
            Me.CIMadre = CIMadre
            Me.numEmbarazos = NumEmbarazos
            Me.AbortosEspontaneos = AbortosEspontaneos
            Me.NumAbortosEsp = NumAbortosEsp
            Me.MortinatosPMF = MortinatosPMF
            Me.DiagCromosomico = DiagCromosomico
            Me.TxtDiagCromosomico = TxtDiagCromosomico
            Me.FamiliaresRM = FamiliaresRM
            Me.TxtFamiliaresRM = TxtFamiliaresRM
            Me.DiagClinico = DiagClinico
            Me.unidad = unidad
        End Sub

        Public Sub New(ByVal fechaMuestra As String, ByVal organo As String, ByVal numFrascos As String, ByVal horaExtract As String, ByVal horaFijacion As String,
                       ByVal detMuestra As String, ByVal antClinicos As String, ByVal diag As String)
            Me.fechaMuestra = fechaMuestra
            Me.organ = organo
            Me.numFrascos = numFrascos
            Me.horaExtract = horaExtract
            Me.horaFijacion = horaFijacion
            Me.detMuestra = detMuestra
            Me.antClinicos = antClinicos
            Me.diag = diag
        End Sub

        Public Sub New(ByVal codigoPrestacion As String, ByVal cantidad As Integer, ByVal observacion As String)
            Me.CodigoPrestacion = codigoPrestacion
            Me.Cantidad = cantidad
            Me.Observacion = observacion
            Me._listadoObservaciones = New List(Of KeyValuePair(Of String, String))
        End Sub

        Public Sub New(ByVal lector As SqlClient.SqlDataReader)
            Try
                CodigoPrestacion = lector("codPrestacion")
            Catch ex As Exception
                CodigoPrestacion = ""
            End Try
            Try
                Cantidad = lector("Cantidad")
            Catch ex As Exception
                Cantidad = 1
            End Try
            Try
                Observacion = lector("obs")
            Catch ex As Exception
                Observacion = ""
            End Try
            Try
                Prestacion = lector("PRE_PRE_Descripcio")
            Catch ex As Exception
                Prestacion = ""
            End Try
            Try
                Profesional = lector("Profesional.nombre")
            Catch ex As Exception
                Profesional = ""
            End Try
            Fecha = lector("fechaSolicitud")
            Try
                Muestra = lector("Muestra")
            Catch ex As Exception
                Muestra = ""
            End Try
            Try
                ObsMuestra = lector("Observacion")
            Catch ex As Exception
                ObsMuestra = ""
            End Try
            Try
                FechaSol = lector("fechaAUsar")
            Catch ex As Exception

            End Try
            Try
                UMedida = lector("uMedida")
            Catch ex As Exception

            End Try
            Try
                MedidaTxt = lector("umedidaTxt")
            Catch ex As Exception

            End Try
            Try
                Volumen = lector("volumen")
            Catch ex As Exception

            End Try
            Try
                ComponenteText = lector("componenteTxt")
            Catch ex As Exception

            End Try

            Try
                Componente = lector("idComponente")
            Catch ex As Exception

            End Try

            Try
                IdIndicacion = lector("idIndicacion")
            Catch ex As Exception

            End Try

            Try
                Val1 = lector("val1")
            Catch ex As Exception

            End Try

            Try
                Val2 = lector("val2")
            Catch ex As Exception

            End Try

            Try
                NombreVal1 = lector("nombreVal1")
            Catch ex As Exception

            End Try

            Try
                NombreVal2 = lector("nombreVal2")
            Catch ex As Exception

            End Try

            Try
                EsOtraIndicaciones = lector("EsOtraIndicaciones")
            Catch ex As Exception

            End Try

            try
                DescripcionLarga = lector("Descripcion")
            Catch ex As Exception

            End Try
            
            Try
                DescripcionCorta = lector("DescripcionCorta")
            Catch ex As Exception

            End Try

            Try
                LargoPalabra = lector("largoPalabra")
            Catch ex As Exception

            End Try

            Try
                _xml = New Xml.XmlDocument()
                _xml.LoadXml("<head>" + lector("obs_xml") + "</head>")
            Catch ex As Exception
                _xml = Nothing
            End Try
        End Sub

        Public Sub New(aMor As String, dIngr As String, dMed As String, pReal As String, pIdeal As String, pAjust As String, talla As String, cc As String, pE As String, tE As String, pT As String, dNutri As String, gEB As String, fACT11 As String, fACT12 As String, fACT21 As String, fACT22 As String, reqGET As String, mCProte As String, mCLipi As String, mCGluci As String, grsTotProte As String, grsTotLipi As String, grsTotGluci As String, grKgProte As String, grKgLipi As String, grKgGluci As String, apActual As String, reqCaloriasActual As String, reqProteActual As String, reqLipiActual As String, reqGluciActual As String, preCaloriasActual As String, preProteActual As String, preLipiActual As String, preGluciActual As String, adecCaloriasActual As String, adecProteActual As String, adecLipiActual As String, adecGluciActual As String, sugPreDiet As String, reqCaloriasSugPre As String, reqProteSugPre As String, reqLipiSugPre As String, reqGluciSugPre As String, preCaloriasSugPre As String, preProteSugPre As String, preLipiSugPre As String, preGluciSugPre As String, adecCaloriasSugPre As String, adecProteSugPre As String, adecLipiSugPre As String, adecGluciSugPre As String, fecha As String)
            Me.aMor = aMor
            Me.dIngr = dIngr
            Me.dMed = dMed
            Me.pReal = pReal
            Me.pIdeal = pIdeal
            Me.pAjust = pAjust
            Me.talla = talla
            Me.cc = cc
            Me.PE = pE
            Me.TE = tE
            Me.PT = pT
            Me.dNutri = dNutri
            Me.GEB = gEB
            Me.FACT11 = fACT11
            Me.FACT12 = fACT12
            Me.FACT21 = fACT21
            Me.FACT22 = fACT22
            Me.reqGET = reqGET
            Me.MCProte = mCProte
            Me.MCLipi = mCLipi
            Me.MCGluci = mCGluci
            Me.grsTotProte = grsTotProte
            Me.grsTotLipi = grsTotLipi
            Me.grsTotGluci = grsTotGluci
            Me.grKgProte = grKgProte
            Me.grKgLipi = grKgLipi
            Me.grKgGluci = grKgGluci
            Me.apActual = apActual
            Me.reqCaloriasActual = reqCaloriasActual
            Me.reqProteActual = reqProteActual
            Me.reqLipiActual = reqLipiActual
            Me.reqGluciActual = reqGluciActual
            Me.preCaloriasActual = preCaloriasActual
            Me.preProteActual = preProteActual
            Me.preLipiActual = preLipiActual
            Me.preGluciActual = preGluciActual
            Me.adecCaloriasActual = adecCaloriasActual
            Me.adecProteActual = adecProteActual
            Me.adecLipiActual = adecLipiActual
            Me.adecGluciActual = adecGluciActual
            Me.sugPreDiet = sugPreDiet
            Me.reqCaloriasSugPre = reqCaloriasSugPre
            Me.reqProteSugPre = reqProteSugPre
            Me.reqLipiSugPre = reqLipiSugPre
            Me.reqGluciSugPre = reqGluciSugPre
            Me.preCaloriasSugPre = preCaloriasSugPre
            Me.preProteSugPre = preProteSugPre
            Me.preLipiSugPre = preLipiSugPre
            Me.preGluciSugPre = preGluciSugPre
            Me.adecCaloriasSugPre = adecCaloriasSugPre
            Me.adecProteSugPre = adecProteSugPre
            Me.adecLipiSugPre = adecLipiSugPre
            Me.adecGluciSugPre = adecGluciSugPre
            Me.Fecha = fecha
        End Sub

        Public Sub New(aMor As String, dIngr As String, dMed As String, pReal As String, pIdeal As String, pAjust As String, talla As String, cc As String, PE As String, TE As String, PT As String, dNutri As String, GETIni As String, GETMeta As String, MCProteIni As String, MCProteMeta As String, MCLipiIni As String, MCLipiMeta As String, MCGluciIni As String, MCGluciMeta As String, grsTotProteIni As String, grsTotProteMeta As String, grsTotLipiIni As String, grsTotLipiMeta As String, grsTotGluciIni As String, grsTotGluciMeta As String, grKgProteIni As String, grKgProteMeta As String, grKgLipiIni As String, grKgLipiMeta As String, grKgGluciIni As String, grKgGluciMeta As String, apActual As String, reqCaloriasActual As String, reqProteActual As String, reqLipiActual As String, reqGluciActual As String, preCaloriasActual As String, preProteActual As String, preLipiActual As String, preGluciActual As String, adecCaloriasActual As String, adecProteActual As String, adecLipiActual As String, adecGluciActual As String, sugPreDietIni As String, reqCaloriasSugPreIni As String, reqProteSugPreIni As String, reqLipiSugPreIni As String, reqGluciSugPreIni As String, preCaloriasSugPreIni As String, preProteSugPreIni As String, preLipiSugPreIni As String, preGluciSugPreIni As String, adecCaloriasSugPreIni As String, adecProteSugPreIni As String, adecLipiSugPreIni As String, adecGluciSugPreIni As String, sugPreDietMeta As String, reqCaloriasSugPreMeta As String, reqProteSugPreMeta As String, reqLipiSugPreMeta As String, reqGluciSugPreMeta As String, preCaloriasSugPreMeta As String, preProteSugPreMeta As String, preLipiSugPreMeta As String, preGluciSugPreMeta As String, adecCaloriasSugPreMeta As String, adecProteSugPreMeta As String, adecLipiSugPreMeta As String, adecGluciSugPreMeta As String, fecha As String)
            Me.aMor = aMor
            Me.dIngr = dIngr
            Me.dMed = dMed
            Me.pReal = pReal
            Me.pIdeal = pIdeal
            Me.pAjust = pAjust
            Me.talla = talla
            Me.cc = cc
            Me.PE = PE
            Me.TE = TE
            Me.PT = PT
            Me.dNutri = dNutri
            Me.GETIni = GETIni
            Me.GETMeta = GETMeta
            Me.MCProteIni = MCProteIni
            Me.MCProteMeta = MCProteMeta
            Me.MCLipiIni = MCLipiIni
            Me.MCLipiMeta = MCLipiMeta
            Me.MCGluciIni = MCGluciIni
            Me.MCGluciMeta = MCGluciMeta
            Me.grsTotProteIni = grsTotProteIni
            Me.grsTotProteMeta = grsTotProteMeta
            Me.grsTotLipiIni = grsTotLipiIni
            Me.grsTotLipiMeta = grsTotLipiMeta
            Me.grsTotGluciIni = grsTotGluciIni
            Me.grsTotGluciMeta = grsTotGluciMeta
            Me.grKgProteIni = grKgProteIni
            Me.grKgProteMeta = grKgProteMeta
            Me.grKgLipiIni = grKgLipiIni
            Me.grKgLipiMeta = grKgLipiMeta
            Me.grKgGluciIni = grKgGluciIni
            Me.grKgGluciMeta = grKgGluciMeta
            Me.apActual = apActual
            Me.reqCaloriasActual = reqCaloriasActual
            Me.reqProteActual = reqProteActual
            Me.reqLipiActual = reqLipiActual
            Me.reqGluciActual = reqGluciActual
            Me.preCaloriasActual = preCaloriasActual
            Me.preProteActual = preProteActual
            Me.preLipiActual = preLipiActual
            Me.preGluciActual = preGluciActual
            Me.adecCaloriasActual = adecCaloriasActual
            Me.adecProteActual = adecProteActual
            Me.adecLipiActual = adecLipiActual
            Me.adecGluciActual = adecGluciActual
            Me.sugPreDietIni = sugPreDietIni
            Me.reqCaloriasSugPreIni = reqCaloriasSugPreIni
            Me.reqProteSugPreIni = reqProteSugPreIni
            Me.reqLipiSugPreIni = reqLipiSugPreIni
            Me.reqGluciSugPreIni = reqGluciSugPreIni
            Me.preCaloriasSugPreIni = preCaloriasSugPreIni
            Me.preProteSugPreIni = preProteSugPreIni
            Me.preLipiSugPreIni = preLipiSugPreIni
            Me.preGluciSugPreIni = preGluciSugPreIni
            Me.adecCaloriasSugPreIni = adecCaloriasSugPreIni
            Me.adecProteSugPreIni = adecProteSugPreIni
            Me.adecLipiSugPreIni = adecLipiSugPreIni
            Me.adecGluciSugPreIni = adecGluciSugPreIni
            Me.sugPreDietMeta = sugPreDietMeta
            Me.reqCaloriasSugPreMeta = reqCaloriasSugPreMeta
            Me.reqProteSugPreMeta = reqProteSugPreMeta
            Me.reqLipiSugPreMeta = reqLipiSugPreMeta
            Me.reqGluciSugPreMeta = reqGluciSugPreMeta
            Me.preCaloriasSugPreMeta = preCaloriasSugPreMeta
            Me.preProteSugPreMeta = preProteSugPreMeta
            Me.preLipiSugPreMeta = preLipiSugPreMeta
            Me.preGluciSugPreMeta = preGluciSugPreMeta
            Me.adecCaloriasSugPreMeta = adecCaloriasSugPreMeta
            Me.adecProteSugPreMeta = adecProteSugPreMeta
            Me.adecLipiSugPreMeta = adecLipiSugPreMeta
            Me.adecGluciSugPreMeta = adecGluciSugPreMeta
            Me.Fecha = fecha
        End Sub

        Public Sub New(horaDesayuno As String, horaColacion1 As String, horaAlmuerzo As String, horaOnce As String, horaCena As String, horaColacion2 As String, alimDesayuno As String, alimColacion1 As String, alimAlmuerzo As String, alimOnce As String, alimCena As String, alimColacion2 As String, cantDesayuno As String, cantColacion1 As String, cantAlmuerzo As String, cantOnce As String, cantCena As String, cantColacion2 As String)
            Me.horaDesayuno = horaDesayuno
            Me.horaColacion1 = horaColacion1
            Me.horaAlmuerzo = horaAlmuerzo
            Me.horaOnce = horaOnce
            Me.horaCena = horaCena
            Me.horaColacion2 = horaColacion2
            Me.alimDesayuno = alimDesayuno
            Me.alimColacion1 = alimColacion1
            Me.alimAlmuerzo = alimAlmuerzo
            Me.alimOnce = alimOnce
            Me.alimCena = alimCena
            Me.alimColacion2 = alimColacion2
            Me.cantDesayuno = cantDesayuno
            Me.cantColacion1 = cantColacion1
            Me.cantAlmuerzo = cantAlmuerzo
            Me.cantOnce = cantOnce
            Me.cantCena = cantCena
            Me.cantColacion2 = cantColacion2
        End Sub
    End Class

End Namespace