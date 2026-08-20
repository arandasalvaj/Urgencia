Namespace Clases
    Public Class CLS_Fechas
        Private FechaEgreso As String
        Private HoraEgresos As String

        Public Sub New()
        End Sub

        Public Sub New(ByVal fechaEgreso As String, ByVal horaEgresos As String)
            Me.FechaEgreso = fechaEgreso
            Me.HoraEgresos = horaEgresos
        End Sub

        Public Property FechaEgresoProperty() As String
            Get
                Return FechaEgreso
            End Get
            Set(ByVal value As String)
                FechaEgreso = value
            End Set
        End Property

        Public Property HoraEgresosProperty() As String
            Get
                Return HoraEgresos
            End Get
            Set(ByVal value As String)
                HoraEgresos = value
            End Set
        End Property
    End Class
End Namespace