Public Class FRM_FavoritosMedicos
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

    Private Sub FRM_FavoritosMedicos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'cargar el data con la  infomación.
        lbTitulo.Text = "Lista de Favorito del Usuario: " + controlador.obtenerNombreProfesional(User.obtRutProf)
        cbArea.Text = "--INGRESE AREA--"
        'Cargar el listado dg
        ActualizarDataGriew()
        marca = 0
    End Sub
    Sub ActualizarDataGriew()
        Dim lista_favorito As List(Of Hashtable)
        lista_favorito = controlador.GetListaFavorito(User.obtCodigo)

        dgvFavorito.DataSource = Nothing
        dgvFavorito.Rows.Clear()
        If lista_favorito IsNot Nothing Then
            For i = 0 To lista_favorito.Count - 1
                Dim tupla As Hashtable = lista_favorito.Item(i)
                dgvFavorito.Rows.Add()
                dgvFavorito.Item("dgv_codigo", i).Value = tupla.Item("IdFavorito")
                dgvFavorito.Item("dgv_titulo", i).Value = tupla.Item("Titulo")
                dgvFavorito.Item("dgv_descripcion", i).Value = tupla.Item("Descripcion")
                dgvFavorito.Item("dgv_area", i).Value = tupla.Item("Area")
            Next
            dgvFavorito.ClearSelection()
        End If
    End Sub

    Private Sub btn_Salir_Click(sender As Object, e As EventArgs) Handles btn_Salir.Click
        Me.Dispose()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim id As Integer
        id = dgvFavorito.CurrentRow.Cells(0).Value.ToString.Trim
        If Len(id) > 0 And marca = 1 Then
            Dim resp = controlador.DeleteFavorito(id)
            If resp Then
                MsgBox("SE ELIMINO CON EXITO", MsgBoxStyle.Information)
                LimpiarCampos()
                ActualizarDataGriew()
            Else
                MsgBox("ERROR: INTENTE MAS TARDE..", MsgBoxStyle.MsgBoxHelp)
            End If
        Else
            MsgBox("DEBE SELECCIONAR REGISTRO..", MsgBoxStyle.MsgBoxHelp)
        End If


    End Sub
    Private Sub LimpiarCampos()
        tbTitulo.Clear()
        tbDescrion.Clear()
        cbArea.Text = "--INGRESE AREA--"
        marca = 0
    End Sub

    Private Sub dgvFavorito_CellContentDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvFavorito.CellContentDoubleClick
        If dgvFavorito.CurrentCellAddress.X >= 0 Then
            marca = 1
            If (dgvFavorito.CurrentRow.Cells(1).Value IsNot Nothing) Then
                tbTitulo.Text = RTrim(dgvFavorito.CurrentRow.Cells(1).Value.ToString())
            Else
                tbTitulo.Text = ""
            End If
            If dgvFavorito.CurrentRow.Cells(3).Value IsNot Nothing Then
                area = RTrim(dgvFavorito.CurrentRow.Cells(3).Value.ToString())

                If area.ToUpper.Equals("ALTA") Then
                    cbArea.SelectedIndex = 1
                ElseIf area.ToUpper.Equals("ANAMNESIS") Then
                    cbArea.SelectedIndex = 2
                ElseIf area.ToUpper.Equals("EXAMEN FISICO") Then
                    cbArea.SelectedIndex = 3
                ElseIf area.ToUpper.Equals("MEDICAMENTOS") Then
                    cbArea.SelectedIndex = 4
                End If
            Else
                cbArea.SelectedIndex = 0
            End If
            If dgvFavorito.CurrentRow.Cells(2).Value IsNot Nothing Then
                tbDescrion.Text = RTrim(dgvFavorito.CurrentRow.Cells(2).Value.ToString())
            Else
                tbDescrion.Text = ""
            End If
        End If
    End Sub

    Private Sub btn_Grabar_Click(sender As Object, e As EventArgs) Handles btn_Grabar.Click
        Dim id As Integer
        If String.IsNullOrEmpty(tbTitulo.Text) Then
            MsgBox("Debe Ingresar el Titulo del Favorito", MsgBoxStyle.Exclamation, "ALERTA")
            Return
        End If
        If String.IsNullOrEmpty(tbDescrion.Text) Then
            MsgBox("Debe Ingresar la descripción del Favorito", MsgBoxStyle.Exclamation, "ALERTA")
            Return
        End If
        If String.IsNullOrEmpty(cbArea.Text) And cbArea.Text.Equals("--INGRESE AREA--") Then
            MsgBox("Debe Ingresar el Titulo del Favorito", MsgBoxStyle.Exclamation, "ALERTA")
            Return
        End If

        If (dgvFavorito.CurrentRow.Cells(0).Value IsNot Nothing) Then
            id = dgvFavorito.CurrentRow.Cells(0).Value.ToString().Trim()
        End If

        Dim newFavorito = New Favorito("", Trim(tbTitulo.Text), Trim(tbDescrion.Text), Trim(cbArea.Text), User.obtCodigo)

        If Len(id) > 0 And marca = 1 Then
            newFavorito = New Favorito(id, Trim(tbTitulo.Text), Trim(tbDescrion.Text), Trim(cbArea.Text), User.obtCodigo)
        End If

        Dim resp = controlador.SaveFavorito(newFavorito)
        If resp Then
            MsgBox("SE GUARDO CON EXITO", MsgBoxStyle.Information)
            LimpiarCampos()
            ActualizarDataGriew()
        Else
            'Mensaje de error...'
            MsgBox("ERROR: INTENTE MAS TARDE..", MsgBoxStyle.MsgBoxHelp)
        End If

    End Sub




    Private Sub cbArea_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbArea.SelectedIndexChanged
        tbDescrion.Text = ""
        lblmaxCaracteres.Text = ""
        Dim value As String = Trim(cbArea.Text)

        ' Handle first letter.
        Select Case value
            Case "MEDICAMENTOS"
                tbDescrion.MaxLength = 300
                lblmaxCaracteres.Text = "Máx. Caracteres 300"

            Case "ALTA"
                tbDescrion.MaxLength = 250
                lblmaxCaracteres.Text = "Máx. Caracteres 250"
            Case "ANAMNESIS"
                tbDescrion.MaxLength = 3000
                lblmaxCaracteres.Text = "Máx. Caracteres 3000"
            Case "EXAMEN FISICO"
                tbDescrion.MaxLength = 3000
                lblmaxCaracteres.Text = "Máx. Caracteres 3000"
            Case Else
                lblmaxCaracteres.Text = ""
                tbDescrion.MaxLength = 0
        End Select
    End Sub

    Private Sub btn_ExportarFav_Click(sender As Object, e As EventArgs) Handles btn_ExportarFav.Click
        Dim id As Integer

        id = dgvFavorito.CurrentRow.Cells(0).Value.ToString.Trim

        If Len(id) > 0 And marca = 1 Then
            descripcionPasar = dgvFavorito.CurrentRow.Cells(2).Value.ToString()
            'Identificar el panel
            area = RTrim(dgvFavorito.CurrentRow.Cells(3).Value.ToString())
            Dim panel = getPanel(area)
            'detectar el formulario abierto FRM_RegistroAtencion
            For Each frm As Form In My.Application.OpenForms
                If frm.Name.Equals("FRM_RegistroAtencion") Then
                    Dim obj As FRM_RegistroAtencion
                    obj = frm

                    'ANAMNESIS
                    If obj.anamnesis.Name.Equals(panel) Then

                        obj.txt_anamnesis.Text = descripcionPasar

                        Dim text = obj.txt_anamnesis.Text
                        If obj.RPA_FOR_NumerFormu.Text = "" Then
                            MsgBox("Debe Seleccionar Paciente", vbObjectError)
                            Exit Sub
                        End If
                        If obj.tieneEgreso = "S" Then
                            MsgBox("Paciente Egresado de Urgencias", vbObjectError)
                            Exit Sub
                        End If
                        If RTrim(text) = "" Then
                            MsgBox("Campo de datos vacío, debe ingresar detalle de anamnesis", vbObjectError)
                            Exit Sub
                        End If

                        obj.guardarDesdeFav(User.obtCodigo, "1", text)
                    End If

                    'EXAMEN FISICO
                    If obj.tpExamenFisico.Name.Equals(panel) Then
                        obj.txtExamenFisico.Text = descripcionPasar

                        Dim text = obj.txtExamenFisico.Text
                        If obj.RPA_FOR_NumerFormu.Text = "" Then
                            MsgBox("Debe Seleccionar Paciente", vbObjectError)
                            Exit Sub
                        End If
                        If obj.tieneEgreso = "S" Then
                            MsgBox("Paciente Egresado de Urgencias", vbObjectError)
                            Exit Sub
                        End If
                        If RTrim(text) = "" Then
                            MsgBox("Campo de datos vacío, debe ingresar detalle de examen físico", vbObjectError)
                            Exit Sub
                        End If
                        obj.guardarDesdeFav(User.obtCodigo, "2", text)
                    End If

                    'ALTA
                    If panel.Equals("alta") Then
                        obj.txt_indicacionesAlta.Text = descripcionPasar
                        MsgBox("Favorito agregado correctamente", MsgBoxStyle.Information)
                    End If
                    If panel.Equals("medi") Then
                        obj.txt_recetamedicamentos.Text = descripcionPasar
                        MsgBox("Favorito agregado correctamente", MsgBoxStyle.Information)
                    End If
                Else
                End If
            Next
        Else
            MsgBox("DEBE SELECCIONAR REGISTRO..", MsgBoxStyle.MsgBoxHelp)
        End If


    End Sub
    Private Function getPanel(area As String) As String
        If String.IsNullOrWhiteSpace(area) Then
            Throw New ArgumentException("El parámetro area no puede ser vacío.", NameOf(area))
        End If

        Select Case area.Trim().ToUpperInvariant()
            Case "ANAMNESIS"
                Return "anamnesis"
            Case "EXAMEN FISICO"
                Return "tpExamenFisico"
            Case "ALTA"
                Return "alta"
            Case "MEDICAMENTOS"
                Return "medi"
            Case Else
                Throw New KeyNotFoundException($"Área desconocida: '{area}'")
        End Select
    End Function


    Private Sub btn_limpiar_Click(sender As Object, e As EventArgs) Handles btn_limpiar.Click
        LimpiarCampos()
    End Sub




End Class