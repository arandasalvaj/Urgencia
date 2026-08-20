Public Class MapaDeCama

    Public Sub cargarData()
        cmbBuscadorArea.DataSource = New BindingSource(interfaz.getBloques(), Nothing)
        cmbBuscadorArea.DisplayMember = "Value"
        cmbBuscadorArea.ValueMember = "Key"
        cmbBuscadorArea.SelectedIndex = -1
    End Sub

    Private Sub MapaDeCama_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub cmbBuscadorArea_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbBuscadorArea.SelectedIndexChanged
        Dim key As String = ""
        Try
            key = cmbBuscadorArea.SelectedValue
        Catch ex As Exception
            Return
        End Try

        If key <> Nothing Then
            If Not key.Equals("") Then
                cmbBuscadorPiso.DataSource = New BindingSource(interfaz.getPisoXBloques(key), Nothing)
                cmbBuscadorPiso.DisplayMember = "Value"
                cmbBuscadorPiso.ValueMember = "Key"
                Try
                    cmbBuscadorPiso.SelectedIndex = 1
                Catch ex As Exception
                    cmbBuscadorPiso.SelectedIndex = -1
                End Try
            End If
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim listaSeccionesCama As List(Of CLS_MapaCamaCantidadSalaBloque) = _
            interfaz.buscarCantidadSalaBloque(cmbBuscadorArea.SelectedValue, cmbBuscadorPiso.SelectedValue)
        Dim numeroSalas As Integer = interfaz.getCantidadCamasSalasBloque( _
            cmbBuscadorArea.SelectedValue, cmbBuscadorPiso.SelectedValue)
        fpnlCamasxAreaxPiso.Controls.Clear()
        For Each salabloque As CLS_MapaCamaCantidadSalaBloque In listaSeccionesCama
            Dim nuevaSalaCama As New SalaDeCamas()
            nuevaSalaCama.cargarData(salabloque.numeroPieza, salabloque.tipoCama, _
                                     cmbBuscadorArea.SelectedValue, cmbBuscadorPiso.SelectedValue)
            fpnlCamasxAreaxPiso.Controls.Add(nuevaSalaCama)
        Next
    End Sub
End Class
