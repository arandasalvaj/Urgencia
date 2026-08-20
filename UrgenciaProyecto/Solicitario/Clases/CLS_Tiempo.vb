Public Class CLS_Tiempo
    Private _fecha As Date
    Private _hora As Date
    Sub New(ByVal _tiempoBD As CLS_TiempoBD)
        Try
            _fecha = _tiempoBD.getFechaBD
            _hora = _tiempoBD.getHoraBD
        Catch ex As Exception

        End Try
    End Sub
    Property getFecha()
        Get
            Return _fecha
        End Get
        Set(ByVal value)

        End Set
    End Property
    Property getHora()
        Get
            Return _hora
        End Get
        Set(ByVal value)

        End Set
    End Property

End Class
