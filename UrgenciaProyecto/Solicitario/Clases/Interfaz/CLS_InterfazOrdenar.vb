Public Class CLS_InterfazOrdenar(Of typ As IComparable(Of typ))
    Implements IComparer(Of typ)
    Public Function CompareTo(ByVal datoA As typ, ByVal datoB As typ) As Integer Implements System.Collections.Generic. _
          IComparer(Of typ).Compare
        Return datoB.CompareTo(datoA)
    End Function


End Class
