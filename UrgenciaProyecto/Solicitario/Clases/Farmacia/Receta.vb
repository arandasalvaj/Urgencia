Namespace Clases.Farmacia
    Public Class Receta
        Property FechaDigitacion As Date
        Property FechaEntrega As Date
        Property NumeroReceta As String
        Property TipoReceta As String
        Property CodigoFarmaco As String
        Property DescripcionFarmaco As String
        Property CantidadSolicitada As Integer
        Property CantidadDespachada As Integer
        Property CantidadPendiente As Integer
        Property Observacion As String
        Property Dosis As Double
        Property Fraccion As String
        Property Dias As Integer
        Property Unidad As String
        Property DosisUnitaria As String
        Property Via As String
        Property Comentario As String

        Public Sub New(ByVal registro As SqlClient.SqlDataReader)
            Try
                _fechaDigitacion = registro("Fld_FechaDigit")
            Catch ex As Exception
                _fechaDigitacion = #1/1/1900#
            End Try
            FechaEntrega = registro("Fld_FechaEntrega")
            NumeroReceta = registro("Fld_NroReceta")
            TipoReceta = registro("Fld_TipoRecet")
            CodigoFarmaco = registro("Fld_CodFarmaco")
            DescripcionFarmaco = registro("Fld_DescFarmaco")
            CantidadSolicitada = registro("Fld_CantSol")
            CantidadDespachada = registro("Fld_CantDespachada")
            CantidadPendiente = registro("Fld_CantPendiente")
            Observacion = registro("observacion")
            Dosis = registro("Dosis")
            Fraccion = registro("Fraccion")
            Dias = registro("Dias")
            DosisUnitaria = registro("DosisUnitaria")
            Via = registro("Via")
        End Sub

        Public Sub New(ByVal registro As SqlClient.SqlDataReader, ByVal var_numeroReceta As String, ByVal var_tipoReceta As String)
            NumeroReceta = var_numeroReceta
            TipoReceta = var_tipoReceta
            CodigoFarmaco = registro("Fld_CodFarmaco")
            DescripcionFarmaco = registro("Fld_DescFarmaco")
            CantidadSolicitada = registro("Fld_CantSol")
            CantidadDespachada = registro("Fld_CantDespachada")
            CantidadPendiente = registro("Fld_CantPendiente")
            Dosis = registro("Fld_Dosis")
            Dias = registro("Fld_Dias")
            Unidad = registro("Fld_UnidadDesp")
            Via = registro("Via")
            Try
                Comentario = registro("comentarioSiclope")
            Catch ex As Exception
                Comentario = ""
            End Try
            Fraccion = registro("Fld_CantDias")
        End Sub
    End Class
End NameSpace