Namespace Clases
    Public Class CLS_DiagnosticoPaciente
        Private TAB_Text As String
        Private PAC_HOJ_CodigDiagnC10 As String
        Private Nombre As String
        Private PAC_HOJ_ObservacionesDiagn As String
        Private PAC_HOJ_Fecha As String
        Private PAC_HOJ_TipoDiagn As String
        Private PAC_HOJ_Correlativo As String

        Public Sub New(ByVal tabText As String, ByVal pacHojCodigDiagnC10 As String, ByVal nombre As String, ByVal pacHojFecha As String, ByVal pacHojTipoDiagn As String, ByVal pacHojCorrelativo As String, ByVal pacHojObservaciones As String)
            TAB_Text = tabText
            PAC_HOJ_CodigDiagnC10 = pacHojCodigDiagnC10
            Me.Nombre = nombre
            PAC_HOJ_ObservacionesDiagn = pacHojObservaciones
            PAC_HOJ_Fecha = pacHojFecha
            PAC_HOJ_TipoDiagn = pacHojTipoDiagn
            PAC_HOJ_Correlativo = pacHojCorrelativo
        End Sub

        Public Sub New()
        End Sub

        Public Property TabText() As String
            Get
                Return TAB_Text
            End Get
            Set(ByVal value As String)
                TAB_Text = value
            End Set
        End Property

        Public Property PacHojCodigDiagnC10() As String
            Get
                Return PAC_HOJ_CodigDiagnC10
            End Get
            Set(ByVal value As String)
                PAC_HOJ_CodigDiagnC10 = value
            End Set
        End Property

        Public Property NombreProperty() As String
            Get
                Return Nombre
            End Get
            Set(ByVal value As String)
                Nombre = value
            End Set
        End Property

        Public Property pacHojObservaciones() As String
            Get
                Return PAC_HOJ_ObservacionesDiagn
            End Get
            Set(ByVal value As String)
                PAC_HOJ_ObservacionesDiagn = value
            End Set
        End Property

        Public Property PacHojFecha() As String
            Get
                Return PAC_HOJ_Fecha
            End Get
            Set(ByVal value As String)
                PAC_HOJ_Fecha = value
            End Set
        End Property

        Public Property PacHojTipoDiagn() As String
            Get
                Return PAC_HOJ_TipoDiagn
            End Get
            Set(ByVal value As String)
                PAC_HOJ_TipoDiagn = value
            End Set
        End Property

        Public Property PacHojCorrelativo() As String
            Get
                Return PAC_HOJ_Correlativo
            End Get
            Set(ByVal value As String)
                PAC_HOJ_Correlativo = value
            End Set
        End Property
    End Class
End Namespace