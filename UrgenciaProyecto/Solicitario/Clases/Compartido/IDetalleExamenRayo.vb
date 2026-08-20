Namespace Clases.Compartido
    Public Interface IDetalleSolicitud
        Function ToString() As String
        Function ToXml() As String
        Function SoyEditable() As Boolean
        Function Equals(comparando As IDetalleSolicitud) As Boolean
    End Interface
End NameSpace