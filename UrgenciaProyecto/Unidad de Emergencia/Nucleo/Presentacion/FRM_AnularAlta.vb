Public Class FRM_AnularAlta
    Dim controlador As CLS_Controlador
    Dim usuario As String

    Sub New(_controlador As CLS_Controlador, _usuario As String)
        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
        usuario = _usuario
    End Sub

    Private Sub FRM_AnularAlta_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblUsuario.Text = usuario
        controlador.LlenarCombo(CLS_Combo.tipoCombo.causaAnulacionEgreso, Nothing, Cmb_CausaAnulacion)
    End Sub

    Private Sub btn_grIngreso_Click(sender As Object, e As EventArgs) Handles btn_grIngreso.Click
        Dim mensaje As String
        Dim numForm As String

        If RPA_FOR_NumerFormu.Text = "" Then
            MessageBox.Show("Error: Debe Ingresar Número de DAU", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error,
                               MessageBoxDefaultButton.Button1)
            Exit Sub
        End If

        If Cmb_CausaAnulacion.SelectedIndex = -1 Then
            MessageBox.Show("Error: Debe seleccionar Causa...", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error,
                               MessageBoxDefaultButton.Button1)
            Exit Sub
        End If

        numForm = Trim(RPA_FOR_NumerFormu.Text)

        mensaje = controlador.anularEgresoUrgencias(numForm, usuario, Cmb_CausaAnulacion.SelectedValue)

        Select Case mensaje
            Case "er"
                MessageBox.Show("¡ Problemas al anular egreso de urgencia !", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error,
                               MessageBoxDefaultButton.Button1)
                Exit Sub
            Case "nv"
                MessageBox.Show("El número de Dau no está vigente", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning,
                                MessageBoxDefaultButton.Button1)
            Case "si"
                MessageBox.Show("Se ha anulado egreso de urgencias.", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Information,
                               MessageBoxDefaultButton.Button1)
            Case "ne"
                MessageBox.Show("No existe Dau ingresado, Contactarse con Informática.", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Information,
                               MessageBoxDefaultButton.Button1)
            Case Else
                MessageBox.Show("¡ Problemas al anular egreso de urgencia !", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error,
                                MessageBoxDefaultButton.Button1)
                Exit Sub
        End Select

    End Sub

    Private Sub Cmd_Salir_Click(sender As Object, e As EventArgs) Handles Cmd_Salir.Click
        Me.Dispose()
    End Sub
End Class