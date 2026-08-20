Imports System.Windows
Imports Unidad_de_Emergencia

Public Class FRM_ListaFavorito

    Dim ListFavo As List(Of Favorito)
    Dim User As CLS_CodigoUser
    Dim FRM_REG As FRM_RegistroAtencion
    Dim controlador As CLS_Controlador
    Public descripcionPasar As String
    Public area As String
    Private codigoHospital As String
    Private numForm As String

    Sub New(_listFavorito As IList(Of Favorito), _Users As CLS_CodigoUser, _controlador As CLS_Controlador)
        MyBase.New()
        InitializeComponent()
        ListFavo = _listFavorito
        User = _Users
        controlador = _controlador
    End Sub

    Private Sub FRM_ListaFavorito_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'cargar el data con la  infomación.
        lbTitulo.Text = "Lista de Favorito del Usuario: " + controlador.obtenerNombreProfesional(User.obtRutProf)
        cbArea.Text = "--INGRESE AREA--"
        'Cargar el listado dg
        LimpiarGrilla(dg_Favorito)
        ActualizarDataGriew(dg_Favorito, ListFavo)
        'Adjuntar el datagrid

    End Sub
    Private Sub LimpiarGrilla(obj_Grilla As DataGridView)
        obj_Grilla.Columns.Clear()
        obj_Grilla.Rows.Clear()
    End Sub
    Private Sub btn_grEgreso_Click(sender As Object, e As EventArgs) Handles btn_grEgreso.Click
        'grabar su lista de favorito.
        'Validar la información si es vacia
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

        If (dg_Favorito.CurrentRow.Cells(0).Value IsNot Nothing) Then
            id = dg_Favorito.CurrentRow.Cells(0).Value.ToString().Trim()
        End If

        Dim newFavorito = New Favorito("", Trim(tbTitulo.Text), Trim(tbDescrion.Text), Trim(cbArea.Text), User.obtCodigo)

        If Len(id) > 0 Then
            newFavorito = New Favorito(id, Trim(tbTitulo.Text), Trim(tbDescrion.Text), Trim(cbArea.Text), User.obtCodigo)
        End If

        'GUARDAR EL FAVORITO..
        Dim resp = controlador.SaveFavorito(newFavorito)
        If resp Then
            'pedir la lista actualizada
            '   ListFavo = controlador.GetListaFavorito(User.obtCodigo)
            'actualizar el datagriew
            MsgBox("SE GUARDO CON EXITO", MsgBoxStyle.Information)
            LimpiarGrilla(dg_Favorito)
            LimpiarCampos()
            ActualizarDataGriew(dg_Favorito, ListFavo)
        Else
            'Mensaje de error...'
            MsgBox("ERROR: INTENTE MAS TARDE..", MsgBoxStyle.MsgBoxHelp)
        End If

    End Sub

    Private Sub LimpiarCampos()
        tbTitulo.Clear()
        tbDescrion.Clear()
        cbArea.Text = "--INGRESE AREA--"
    End Sub

    Private Sub ActualizarDataGriew(dg_Favorito As DataGridView, listFavo As List(Of Favorito))

        dg_Favorito.Columns.Add("numero", "Código")
        dg_Favorito.Columns.Add("titulo", "Titulo")
        dg_Favorito.Columns.Add("descr", "Descripción")
        dg_Favorito.Columns.Add("area", "Area")

        For Each item As Favorito In listFavo
            dg_Favorito.Rows.Add(Trim(item.id), Trim(item.titulo), Trim(item.descripcion), Trim(item.area))
        Next

        Dim nRowIndex = listFavo.Count
        dg_Favorito.Rows(nRowIndex).Selected = True
        dg_Favorito.Rows(nRowIndex).Cells(0).Selected = True
        'adjuntar la  lista y colocares el color.
        alternarColorFilasDatagridview(dg_Favorito)
        dg_Favorito.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(175, 245, 224)
        dg_Favorito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

    End Sub

    Private Sub dg_Favorito_KeyDown(sender As Object, e As KeyEventArgs) Handles dg_Favorito.KeyDown
        'capturar el enter.
        If e.KeyCode = Keys.Enter Then
            'capturar el favorito
            descripcionPasar = dg_Favorito.CurrentRow.Cells(2).Value.ToString()
            'Identificar el panel
            area = dg_Favorito.CurrentRow.Cells(3).Value.ToString()
            Dim panel = getPanel(area)
            'detectar el formulario abierto FRM_RegistroAtencion
            For Each frm As Form In My.Application.OpenForms
                If frm.Name.Equals("FRM_RegistroAtencion") Then
                    Dim obj As FRM_RegistroAtencion
                    obj = frm
                    'identificar el AREA donde se va a colocar
                    If obj.anamnesis.Name.Equals(panel) Then
                        obj.txt_anamnesis.Text = descripcionPasar
                        MsgBox("Se Agrego Correctamente su favorito", MsgBoxStyle.Information)
                    End If
                    If obj.tpExamenFisico.Name.Equals(panel) Then
                        obj.txtExamenFisico.Text = descripcionPasar
                        MsgBox("Se Agrego Correctamente su favorito", MsgBoxStyle.Information)
                    End If
                    'Tiene dos txt
                    If panel.Equals("alta") Then
                        obj.txt_indicacionesAlta.Text = descripcionPasar
                        MsgBox("Se Agrego Correctamente su favorito", MsgBoxStyle.Information)
                    End If
                    If panel.Equals("medi") Then
                        obj.txt_recetamedicamentos.Text = descripcionPasar
                        MsgBox("Se Agrego Correctamente su favorito", MsgBoxStyle.Information)
                    End If
                Else
                End If
            Next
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


    Private Sub alternarColorFilasDatagridview(data As DataGridView)
        data.RowsDefaultCellStyle.BackColor = Color.LightBlue
        data.AlternatingRowsDefaultCellStyle.BackColor = Color.White
    End Sub

    Private Sub ExportarFav(sender As Object, e As EventArgs) Handles btn_ExportarFav.Click

        Dim id As Integer

        id = dg_Favorito.CurrentRow.Cells(0).Value.ToString.Trim

        descripcionPasar = dg_Favorito.CurrentRow.Cells(2).Value.ToString()
        'Identificar el panel
        area = dg_Favorito.CurrentRow.Cells(3).Value.ToString()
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



    End Sub



    Private Sub dg_favoritos_click(sender As Object, e As EventArgs) Handles dg_Favorito.CellClick

        If (dg_Favorito.CurrentRow.Cells(1).Value IsNot Nothing) Then
            tbTitulo.Text = dg_Favorito.CurrentRow.Cells(1).Value.ToString()
        Else
            tbTitulo.Text = ""
        End If

        If dg_Favorito.CurrentRow.Cells(3).Value IsNot Nothing Then
            area = dg_Favorito.CurrentRow.Cells(3).Value.ToString()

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

        If dg_Favorito.CurrentRow.Cells(2).Value IsNot Nothing Then
            tbDescrion.Text = dg_Favorito.CurrentRow.Cells(2).Value.ToString()
        Else
            tbDescrion.Text = ""
        End If

    End Sub

    Private Sub btn_Salir_Click(sender As Object, e As EventArgs) Handles btn_Salir.Click
        Me.Dispose()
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


    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim id As Integer
        id = dg_Favorito.CurrentRow.Cells(0).Value.ToString.Trim
        Dim resp = controlador.DeleteFavorito(id)
        If resp Then
            'pedir la lista actualizada
            '       ListFavo = controlador.GetListaFavorito(User.obtCodigo)
            'actualizar el datagriew
            MsgBox("SE ELIMINO CON EXITO", MsgBoxStyle.Information)
            LimpiarGrilla(dg_Favorito)
            LimpiarCampos()
            ActualizarDataGriew(dg_Favorito, ListFavo)
        Else
            'Mensaje de error...'
            MsgBox("ERROR: INTENTE MAS TARDE..", MsgBoxStyle.MsgBoxHelp)
        End If

    End Sub


End Class