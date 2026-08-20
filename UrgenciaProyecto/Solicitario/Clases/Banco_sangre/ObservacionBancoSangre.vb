Imports System.Data.SqlClient

Namespace Clases.Banco_sangre

    Public Class ObservacionBancoSangre
        Property Id() As Integer
        Property EdadMeses() As Integer
        Property EsOtraIndicacion() As Boolean
        Property Estado() As Boolean
        Property IdComponente() As String
        Property DescripcionCorta() As String
        Property Descripcion() As String
        Property LargoObservacionMaximo() As Integer
        Property LlenadoPorClinico() As String
        Property Val1() As Double?
        Property Val2() As Double?
        Property NombreVal1() As String
        Property NombreVal2() As String

        Public Function CaracteresObservacionLibre() As Integer
            Return LargoObservacionMaximo - DescripcionCorta.Length
        End Function

        Public Sub New(id As Integer, esOtraIndicacion As Boolean, idComponente As String, descripcionCorta As String, descripcion As String, largoObservacionMaximo As Integer, llenadoPorClinico As String, val1 As Double?, val2 As Double?, nombreVal1 As String, nombreVal2 As String)
            Me.Id = id
            Me.EsOtraIndicacion = esOtraIndicacion
            Me.IdComponente = idComponente
            Me.DescripcionCorta = descripcionCorta
            Me.Descripcion = descripcion
            Me.LargoObservacionMaximo = largoObservacionMaximo
            Me.LlenadoPorClinico = llenadoPorClinico
            Me.Val1 = val1
            Me.Val2 = val2
            Me.NombreVal1 = nombreVal1
            Me.NombreVal2 = nombreVal2
        End Sub

        Public Sub New (lector As SqlDataReader)
            Id = lector("id")
            EdadMeses = lector("EdadMeses")
            EsOtraIndicacion = lector("EsOtraIndicaciones")
            Estado = lector("Estado")
            IdComponente = lector("IdComponente")
            DescripcionCorta = lector("DescripcionCorta")
            Try
                Descripcion = lector("Descripcion")
            Catch ex As Exception
                Descripcion = ""
            End Try
            Try
                LargoObservacionMaximo = lector("LargoMaximo")
            Catch ex As Exception
                LargoObservacionMaximo = ""
            End Try
        End Sub

        Public Overloads Function ToString() As String
            Return Descripcion.ToString()
        End Function
    End Class
End NameSpace