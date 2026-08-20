Public Class FRM_BuscarRegistro
    Private tipo As String
    Private _returnValue As KeyValuePair(Of String, String)?
    Public Property returnValue() As KeyValuePair(Of String, String)?
        Get
            Return _returnValue
        End Get
        Set(ByVal value As KeyValuePair(Of String, String)?)
            _returnValue = value
        End Set
    End Property

    Private Sub txtABuscar_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtABuscar.KeyUp
        If e.KeyCode = Keys.Enter Then
            Me.dgvResultados.Rows.Clear()
            Dim lista As New List(Of KeyValuePair(Of String, String))
            If tipo.Equals("CIE10") Then
                lista = interfaz.getSearchCie10(Me.txtABuscar.Text)
            End If
            If tipo.Equals("INTERVENCIONES") Then
                lista = interfaz.getPrestacionesSmart(Me.txtABuscar.Text)
            End If
            For Each resultado As KeyValuePair(Of String, String) In lista
                Me.dgvResultados.Rows.Add(resultado.Key, resultado.Value)
            Next
        End If
    End Sub

    Private Sub FRM_BuscarRegistro_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.returnValue = Nothing
    End Sub

    Private Sub dgvResultados_CellDoubleClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvResultados.CellDoubleClick
        If Not Me.dgvResultados.Rows(e.RowIndex).Cells(0).Value.ToString.Trim.Equals("") Then
            Me.returnValue = New KeyValuePair(Of String, String)(Me.dgvResultados.Rows(e.RowIndex).Cells(0).Value.ToString.Trim, _
                                                                 Me.dgvResultados.Rows(e.RowIndex).Cells(1).Value.ToString.Trim)
            Me.Close()
        End If
    End Sub

    Public Sub New(ByVal tipo As String)
        Call InitializeComponent()

        Me.tipo = tipo
    End Sub
End Class