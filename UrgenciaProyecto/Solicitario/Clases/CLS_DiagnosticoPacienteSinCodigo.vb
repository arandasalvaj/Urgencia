Namespace Clases
    Public Class CLS_DiagnosticoPacienteSinCodigo
        Private ATC_EST_FechaReg As String
        Private ATC_EST_Usuario As String
        Private ATC_EST_TipoDiagnostico As String
        Private ATC_EST_Diagnostico As String
        Private ATC_EST_ID_Diagnostico As String
        Private ATC_EST_ObservacionesDiagn As String
        Private ATC_EST_FechaDiag As String
        Private TAB_Text As String

        Public Sub New(ByVal atcEstFechaReg As String, ByVal atcEstUsuario As String, ByVal atcEstTipoDiagnostico As String, ByVal atcEstDiagnostico As String, ByVal atcEstIdDiagnostico As String, ByVal atcEstFechaDiag As String, ByVal tabText As String, ByVal atcEstObsDiagn As String)
            ATC_EST_FechaReg = atcEstFechaReg
            ATC_EST_Usuario = atcEstUsuario
            ATC_EST_TipoDiagnostico = atcEstTipoDiagnostico
            ATC_EST_Diagnostico = atcEstDiagnostico
            ATC_EST_ID_Diagnostico = atcEstIdDiagnostico
            ATC_EST_ObservacionesDiagn = atcEstObsDiagn
            ATC_EST_FechaDiag = atcEstFechaDiag
            TAB_Text = tabText
        End Sub

        Public Sub New()
        End Sub

        Public Property AtcEstFechaReg() As String
            Get
                Return ATC_EST_FechaReg
            End Get
            Set(ByVal value As String)
                ATC_EST_FechaReg = value
            End Set
        End Property

        Public Property AtcEstUsuario() As String
            Get
                Return ATC_EST_Usuario
            End Get
            Set(ByVal value As String)
                ATC_EST_Usuario = value
            End Set
        End Property

        Public Property AtcEstTipoDiagnostico() As String
            Get
                Return ATC_EST_TipoDiagnostico
            End Get
            Set(ByVal value As String)
                ATC_EST_TipoDiagnostico = value
            End Set
        End Property

        Public Property AtcEstDiagnostico() As String
            Get
                Return ATC_EST_Diagnostico
            End Get
            Set(ByVal value As String)
                ATC_EST_Diagnostico = value
            End Set
        End Property

        Public Property atcEstObsDiagn() As String
            Get
                Return ATC_EST_ObservacionesDiagn
            End Get
            Set(ByVal value As String)
                ATC_EST_ObservacionesDiagn = value
            End Set
        End Property

        Public Property AtcEstIdDiagnostico() As String
            Get
                Return ATC_EST_ID_Diagnostico
            End Get
            Set(ByVal value As String)
                ATC_EST_ID_Diagnostico = value
            End Set
        End Property

        Public Property AtcEstFechaDiag() As String
            Get
                Return ATC_EST_FechaDiag
            End Get
            Set(ByVal value As String)
                ATC_EST_FechaDiag = value
            End Set
        End Property

        Public Property TabText() As String
            Get
                Return TAB_Text
            End Get
            Set(ByVal value As String)
                TAB_Text = value
            End Set
        End Property
    End Class
End Namespace