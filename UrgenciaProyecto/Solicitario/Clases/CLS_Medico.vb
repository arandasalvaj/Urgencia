Namespace Clases
    Public Class CLS_Medico
        Private RutMedico As String
        Private MedResponsGlosa As String
        Private Ser_Pro_ApellPater As String

        Public Sub New(ByVal rutMedico As String, ByVal medResponsGlosa As String, ByVal serProApellPater As String)
            Me.RutMedico = rutMedico
            Me.MedResponsGlosa = medResponsGlosa
            Ser_Pro_ApellPater = serProApellPater
        End Sub

        Public Sub New()
        End Sub

        Public Property RutMedicoProperty() As String
            Get
                Return RutMedico
            End Get
            Set(ByVal value As String)
                RutMedico = value
            End Set
        End Property

        Public Property MedResponsGlosaProperty() As String
            Get
                Return MedResponsGlosa
            End Get
            Set(ByVal value As String)
                MedResponsGlosa = value
            End Set
        End Property

        Public Property SerProApellPater() As String
            Get
                Return Ser_Pro_ApellPater
            End Get
            Set(ByVal value As String)
                Ser_Pro_ApellPater = value
            End Set
        End Property
    End Class
End Namespace