Public Class CLS_LugarAtencion
    Private camilla As String
    Private lugar As String
    Private box As String
    Private sala As String
    Private codbox As String
    Private codCamilla As String
    Private estadoCamilla As String
    Sub New(atencion As CLS_LugarAtencionBD)
        If atencion Is Nothing Then
            Exit Sub
        End If

        codbox = atencion.getCodboxBD
        box = atencion.getBoxBD
        lugar = atencion.getLugarBD
        codCamilla = atencion.getCamillaBD
        camilla = atencion.getCamillaBD
        sala = atencion.getSalaBD
        estadoCamilla = atencion.getEstadoCamillaBD
    End Sub

    Public Property getCamilla As String
        Get
            Return camilla
        End Get
        Set(value As String)
            camilla = value
        End Set
    End Property

    Public Property getLugar As String
        Get
            Return lugar
        End Get
        Set(value As String)
            lugar = value
        End Set
    End Property

    Public Property getBox As String
        Get
            Return box
        End Get
        Set(value As String)
            box = value
        End Set
    End Property

    Public Property getSala As String
        Get
            Return sala
        End Get
        Set(value As String)
            sala = value
        End Set
    End Property

    Public Property getCodbox As String
        Get
            Return codbox
        End Get
        Set(value As String)
            codbox = value
        End Set
    End Property

    Public Property getCodCamilla As String
        Get
            Return codCamilla
        End Get
        Set(value As String)
            codCamilla = value
        End Set
    End Property
    Public Property getEstadoCamilla As String
        Get
            Return estadoCamilla
        End Get
        Set(value As String)
            estadoCamilla = value
        End Set
    End Property
End Class
