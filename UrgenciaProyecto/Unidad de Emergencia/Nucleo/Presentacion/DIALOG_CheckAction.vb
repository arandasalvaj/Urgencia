Imports System.Windows.Forms

Public Class DIALOG_CheckAction
    Private placeholder As String = "Ingrese el número"
    Private correctAnswer As String

    Public Sub New(formName As String, title As String, subtitle As String, txtButtonOk As String, txtButtonCancel As String)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        Text = formName
        Me.title.Text = title
        Me.subtitle.Text = subtitle
        txtNumber.Text = placeholder
        Dim rdm As New Random()
        correctAnswer = rdm.Next(0, 10000).ToString("0000")
        lblNumber.Text = correctAnswer
        Cancel_Button.Text = txtButtonCancel
        OK_Button.Text = txtButtonOk
    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

#Region "validate"
    Private Sub validateForm()
        If (Not correctAnswer.Trim().Equals(txtNumber.Text)) Then
            MessageBox.Show("El número ingresado no corresponde, favor valide que el valor concuerde")
            Return
        End If
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click
        validateForm()
    End Sub

    Private Sub txtNumber_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNumber.KeyDown
        If (e.KeyCode = Keys.Enter) Then
            validateForm()
        End If
    End Sub
#End Region

#Region "Text placeholder"
    Private Sub txtNumber_Enter(sender As Object, e As EventArgs) Handles txtNumber.Enter
        If (txtNumber.Text.Trim().Equals(placeholder)) Then
            txtNumber.Text = ""
        End If
    End Sub

    Private Sub txtNumber_Leave(sender As Object, e As EventArgs) Handles txtNumber.Leave
        If (txtNumber.Text.Trim().Equals("")) Then
            txtNumber.Text = placeholder
        End If
    End Sub

#End Region
End Class
