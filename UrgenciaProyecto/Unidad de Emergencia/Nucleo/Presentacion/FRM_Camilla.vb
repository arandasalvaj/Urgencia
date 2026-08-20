Public Class FRM_Camilla
    Dim LightBack As Color = Color.FromArgb(239, 243, 255)
    Dim DarkBack As Color = Color.FromArgb(32, 88, 200)
    Dim BluePen As New Pen(Color.FromArgb(32, 88, 200), 1)
    Dim Expanded As Boolean = True
    Dim OldHeight As Decimal
    Private controlador As CLS_Controlador
    Private dau As CLS_Dau
    Private numForm As String
    Public Sub New(ByVal _controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
    End Sub
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        OldHeight = Panel4.Height

        controlador.LlenarCombo(CLS_Combo.tipoCombo.boxAtencion, Nothing, cmbLugarCamillas)
        cmbLugarCamillas.SelectedIndex = 0
    End Sub

    Private Sub Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Panel4.Paint

        Dim BorderRect As New Rectangle(0, 0, Panel4.Width - 1, Panel4.Height - 1)
        e.Graphics.DrawRectangle(BluePen, BorderRect)
        e.Dispose()

    End Sub

  
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If Expanded = True Then
            Expanded = False
            'Button1.Image = ImageList1.Images(1)
            Panel4.Height = Panel5.Height
        Else
            Expanded = True
            'Button1.Image = ImageList1.Images(0)
            Panel4.Height = OldHeight
            SplitContainer1.Visible = False
            'SplitContainer2.Visible = False
        End If

    End Sub

    Private Sub Button1_MouseEnter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.MouseEnter
        Button1.FlatAppearance.BorderColor = Color.Blue
    End Sub

    Private Sub Button1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.MouseLeave
        Button1.FlatAppearance.BorderColor = DarkBack
    End Sub

    Private Sub cmbLugarCamillas_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles cmbLugarCamillas.SelectedIndexChanged
        Dim param As List(Of String) = New List(Of String)
        Dim _clsCombo As CLS_Combo
        If Not cmbLugarCamillas.SelectedItem Is Nothing Then
            _clsCombo = cmbLugarCamillas.SelectedItem
            param.Add(_clsCombo.value)
            Dim _ListaCombo As List(Of CLS_Combo)
            _ListaCombo = controlador.LlenarCombo(CLS_Combo.tipoCombo.camillas, param)
            ElementHost1.Child = New UserControl1(_ListaCombo, controlador)
        End If
    End Sub

    Private Sub BTN_Asignar_Click(sender As System.Object, e As System.EventArgs) Handles BTN_Asignar.Click
        SplitContainer2.Visible = True
        SplitContainer1.Visible = True
        SplitContainer1.Panel1Collapsed = True
        SplitContainer1.Panel2Collapsed = False
        SplitContainer2.Panel1Collapsed = True
        SplitContainer2.Panel2Collapsed = False
        RPA_FOR_NumerFormu.Text = ""
        lblNombreCompleto.Text = ""
        BTN_AsignarR.Enabled = False

        Dim param As List(Of String) = New List(Of String)
        param.Add(cmbLugarCamillas.SelectedValue.ToString)
        param.Add(0)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.camillasDisponibilidad, param, CMB_CamillaDisponible)

        If CMB_CamillaDisponible.Items.Count > 0 Then
            CMB_CamillaDisponible.SelectedIndex = 0
        End If
    End Sub

    Private Sub BTN_Alta_Click(sender As System.Object, e As System.EventArgs) Handles BTN_Alta.Click
        SplitContainer2.Visible = False
        SplitContainer1.Visible = True
        SplitContainer1.Panel1Collapsed = False
        SplitContainer1.Panel2Collapsed = True
        Dim param As List(Of String) = New List(Of String)
        param.Add(cmbLugarCamillas.SelectedValue.ToString)
        param.Add(1)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.camillasDisponibilidad, param, CMB_CamillaAlta)
        If CMB_CamillaAlta.Items.Count > 0 Then
            CMB_CamillaAlta.SelectedIndex = 0
        End If
    End Sub


    Private Sub BTN_Cancelar_Click(sender As System.Object, e As System.EventArgs) Handles BTN_Cancelar.Click
        SplitContainer1.Visible = False
    End Sub


    Private Sub BTN_Cancelar2_Click(sender As System.Object, e As System.EventArgs) Handles BTN_Cancelar2.Click
        SplitContainer1.Visible = False
        RPA_FOR_NumerFormu.Text = ""
        lblNombreCompleto.Text = ""
        BTN_AsignarR.Enabled = False
    End Sub

    Private Sub RPA_FOR_NumerFormu_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles RPA_FOR_NumerFormu.KeyPress


        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            numForm = Trim(RPA_FOR_NumerFormu.Text)
            EnterNumerForm()

        Else
            If InStr(1, "0123456789" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If
    End Sub
    Private Sub EnterNumerForm()
        Dim existeDau As String = controlador.VBG_SC_URG_ValidaExisteDAU_Exec(numForm)
        If existeDau = "si" Then
            dau = controlador.cargaRegAtencionUrgencia(numForm)
            If dau.obtVigencia = "N" Then
                MsgBox("DAU No Vigente...", vbOKOnly, "Aviso de Atención")
                BTN_AsignarR.Enabled = False
                Exit Sub
            End If
            lblNombreCompleto.Text = dau.obtPaciente.obtNombreCompleto
            BTN_AsignarR.Enabled = True
        End If

    End Sub

    Private Sub Btn_BuscarDau_Click(sender As System.Object, e As System.EventArgs) Handles Btn_BuscarDau.Click
        Dim buscarDau As FRM_BuscaFoliosPorPaciente = New FRM_BuscaFoliosPorPaciente(0, controlador)
        CLS_Controlador.Abrir_Formulario(buscarDau, True)
        numForm = buscarDau.numForm
        EnterNumerForm()
    End Sub

    Private Sub CMB_CamillaAlta_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles CMB_CamillaAlta.SelectedIndexChanged

    End Sub

    Private Sub BTN_AltaR_Click(sender As System.Object, e As System.EventArgs) Handles BTN_AltaR.Click
        Dim _clsComboCamillaAlta, _clsComboLugarCamilla As CLS_Combo
        Dim param As List(Of String) = New List(Of String)
        If Not CMB_CamillaAlta.SelectedItem Is Nothing Then
            _clsComboCamillaAlta = CMB_CamillaAlta.SelectedItem
            Dim _dau As String
            _dau = controlador.GetDauDeCamilla(_clsComboCamillaAlta.value)

            controlador.AltaCamilla(_clsComboCamillaAlta.value)

            Dim _evento As String
            _evento = "Se dió de alta a DAU " & _dau & " de camilla " & _clsComboCamillaAlta.value
            controlador.SetLogCamilla(_clsComboCamillaAlta.value, _dau, _evento)

            _clsComboLugarCamilla = cmbLugarCamillas.SelectedItem
            param.Add(_clsComboLugarCamilla.value)
            Dim _ListaCombo As List(Of CLS_Combo)
            _ListaCombo = controlador.LlenarCombo(CLS_Combo.tipoCombo.camillas, param)
            ElementHost1.Child = New UserControl1(_ListaCombo, controlador)

            MsgBox("Paciente dado de Alta, Camilla está Disponible")
            BTN_Alta_Click(sender, e)
        End If
    End Sub

    Private Sub BTN_AsignarR_Click(sender As System.Object, e As System.EventArgs) Handles BTN_AsignarR.Click
        Dim existeDau As String = controlador.ExisteDauEnCamilla(RPA_FOR_NumerFormu.Text)
        If existeDau = "no" Then
            Dim _clsComboCamillaAsignar, _clsComboLugarCamilla As CLS_Combo
            Dim param As List(Of String) = New List(Of String)

            _clsComboCamillaAsignar = CMB_CamillaDisponible.SelectedItem
            controlador.AsignarDauEnCamilla(RPA_FOR_NumerFormu.Text, _clsComboCamillaAsignar.value)

            Dim _evento As String
            _evento = "Se asignó camilla " & _clsComboCamillaAsignar.value & " a DAU " & RPA_FOR_NumerFormu.Text
            controlador.SetLogCamilla(_clsComboCamillaAsignar.value, RPA_FOR_NumerFormu.Text, _evento)

            _clsComboLugarCamilla = cmbLugarCamillas.SelectedItem
            param.Add(_clsComboLugarCamilla.value)
            Dim _ListaCombo As List(Of CLS_Combo)
            _ListaCombo = controlador.LlenarCombo(CLS_Combo.tipoCombo.camillas, param)
            ElementHost1.Child = New UserControl1(_ListaCombo, controlador)


            MsgBox("Paciente asignado a Camilla")
            BTN_Asignar_Click(sender, e)
        Else
            MsgBox("Paciente tiene asignado camilla")
        End If
    End Sub

    Private Sub BTN_CancelarTraslado_Click(sender As System.Object, e As System.EventArgs) Handles BTN_CancelarTraslado.Click
        SplitContainer1.Visible = False

    End Sub

    Private Sub BTN_Trasladar_Click(sender As System.Object, e As System.EventArgs) Handles BTN_Trasladar.Click
        SplitContainer2.Visible = True
        SplitContainer1.Visible = True
        SplitContainer1.Panel1Collapsed = True
        SplitContainer1.Panel2Collapsed = False
        SplitContainer2.Panel1Collapsed = False
        SplitContainer2.Panel2Collapsed = True

        Dim param As List(Of String) = New List(Of String)
        Dim paramTraslado As List(Of String) = New List(Of String)
        LBL_BoxLugar.Text = cmbLugarCamillas.Text

        paramTraslado.Add(cmbLugarCamillas.SelectedValue.ToString)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.boxAtencionTraslado, paramTraslado, CMB_LugarTraslado)
 
        CMB_LugarTraslado.SelectedIndex = 0

        param.Add(cmbLugarCamillas.SelectedValue.ToString)
        param.Add(2)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.camillasDisponibilidad, param, CMB_CamillaTraslado)
        If CMB_CamillaTraslado.Items.Count > 0 Then
            CMB_CamillaTraslado.SelectedIndex = 0
        End If

    End Sub

    Private Sub BTN_TrasladarR_Click(sender As System.Object, e As System.EventArgs) Handles BTN_TrasladarR.Click


        Dim _clsComboLugarCamilla As CLS_Combo
        Dim param As List(Of String) = New List(Of String)


        Dim _evento As String
        _evento = "Se trasladó camilla " & CMB_CamillaTraslado.SelectedValue.ToString & " a " & CMB_LugarTraslado.Text
        controlador.SetLogCamilla(CMB_CamillaTraslado.SelectedValue.ToString, 0, _evento)

        controlador.TrasladarCamilla(CMB_LugarTraslado.SelectedValue.ToString, CMB_CamillaTraslado.SelectedValue.ToString)

        _clsComboLugarCamilla = cmbLugarCamillas.SelectedItem
        param.Add(_clsComboLugarCamilla.value)
        Dim _ListaCombo As List(Of CLS_Combo)
        _ListaCombo = controlador.LlenarCombo(CLS_Combo.tipoCombo.camillas, param)
        ElementHost1.Child = New UserControl1(_ListaCombo, controlador)


        MsgBox("Camilla Trasladada")
        BTN_CancelarTraslado_Click(sender, e)
    End Sub
End Class