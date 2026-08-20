Public Class FRM_FavDiagnosticosCie10
    Dim User As CLS_CodigoUser
    Dim FRM_REG As FRM_RegistroAtencion
    Dim controlador As CLS_Controlador
    Public descripcionPasar As String
    Public area As String
    Private codigoHospital As String
    Private numForm As String
    Private marca As Integer


    Sub New(_Users As CLS_CodigoUser, _controlador As CLS_Controlador)
        MyBase.New()
        InitializeComponent()
        User = _Users
        controlador = _controlador
    End Sub

    Private Sub FRM_FavDiagnosticosCie10_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lbTitulo.Text = "Lista de Favorito Diagnostico Cie 10 del Usuario: " + controlador.obtenerNombreProfesional(User.obtRutProf)
        ActualizarDataGriewCie10()
        marca = 0
    End Sub
    Sub ActualizarDataGriewCie10()
        Dim lista_favorito As List(Of Hashtable)
        lista_favorito = controlador.GetListaFavoritoCie10(User.obtCodigo)

        dgv_FavCie10.DataSource = Nothing
        dgv_FavCie10.Rows.Clear()
        If lista_favorito IsNot Nothing Then
            For i = 0 To lista_favorito.Count - 1
                Dim tupla As Hashtable = lista_favorito.Item(i)
                dgv_FavCie10.Rows.Add()
                dgv_FavCie10.Item("dgv_ciecodigo", i).Value = tupla.Item("codigo")
                dgv_FavCie10.Item("dgv_cieDetalle", i).Value = tupla.Item("descripcion")
            Next
            dgv_FavCie10.ClearSelection()
        End If
    End Sub

    Private Sub btn_deleteCie_Click(sender As Object, e As EventArgs) Handles btn_deleteCie.Click
        If dgv_FavCie10.SelectedCells.Count > 0 Then
            If dgv_FavCie10.CurrentRow.Cells(0).Value IsNot Nothing Then
                Dim respuesta As DialogResult = MessageBox.Show("¿Realmente desea eliminar el registro seleccionado?", "Aviso de Atención", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1)
                If respuesta = Windows.Forms.DialogResult.Yes Then
                    controlador.eliminarCie10Fav(dgv_FavCie10.CurrentRow.Cells(0).Value, User.obtCodigo)
                    dgv_FavCie10.Rows.Remove(dgv_FavCie10.CurrentRow)
                End If
            End If
        End If
    End Sub

    Private Sub btn_adjuntar_Click(sender As Object, e As EventArgs) Handles btn_adjuntar.Click
        If dgv_FavCie10.SelectedCells.Count > 0 Then
            If dgv_FavCie10.CurrentRow.Cells(0).Value IsNot Nothing Then
                For Each frm As Form In My.Application.OpenForms
                    If frm.Name.Equals("FRM_RegistroAtencion") Then
                        Dim obj As FRM_RegistroAtencion
                        obj = frm
                        If obj.RPA_FOR_NumerFormu.Text = "" Then
                            MsgBox("Debe Seleccionar Paciente", vbObjectError)
                            Exit Sub
                        End If
                        If obj.tieneEgreso = "S" Then
                            MsgBox("Paciente Egresado de Urgencias", vbObjectError)
                            Exit Sub
                        End If
                        obj.guardarDiagDesdeFav(User.obtCodigo, dgv_FavCie10.CurrentRow.Cells(0).Value)

                    End If
                Next
            End If
        End If
    End Sub

    Private Sub btn_salir_Click(sender As Object, e As EventArgs) Handles btn_salir.Click
        Me.Dispose()
    End Sub

    Private Sub btn_Cie10_Click(sender As Object, e As EventArgs) Handles btn_Cie10.Click
        Dim ObjetoDiagnostico As FRM_Diagnostico = New FRM_Diagnostico(controlador, Nothing, Me)
        ObjetoDiagnostico.Activate()
        ObjetoDiagnostico.BringToFront()
        ObjetoDiagnostico.ShowDialog()
    End Sub

    Public Sub guardarDiagFav(codigo As String)
        controlador.guardarCie10(codigo, User.obtCodigo)
        ActualizarDataGriewCie10()
    End Sub

    Private Sub btn_egreso_Click(sender As Object, e As EventArgs) Handles btn_egreso.Click
        If dgv_FavCie10.SelectedCells.Count > 0 Then
            If dgv_FavCie10.CurrentRow.Cells(0).Value IsNot Nothing Then
                For Each frm As Form In My.Application.OpenForms
                    If frm.Name.Equals("FRM_RegistroAtencion") Then
                        Dim obj As FRM_RegistroAtencion
                        obj = frm
                        If obj.RPA_FOR_NumerFormu.Text = "" Then
                            MsgBox("Debe Seleccionar Paciente", vbObjectError)
                            Exit Sub
                        End If
                        If obj.tieneEgreso = "S" Then
                            MsgBox("Paciente Egresado de Urgencias", vbObjectError)
                            Exit Sub
                        End If
                        obj.guardarDiagEgresoDesdeFav(dgv_FavCie10.CurrentRow.Cells(0).Value, dgv_FavCie10.CurrentRow.Cells(1).Value)

                    End If
                Next
            End If
        End If
    End Sub
End Class