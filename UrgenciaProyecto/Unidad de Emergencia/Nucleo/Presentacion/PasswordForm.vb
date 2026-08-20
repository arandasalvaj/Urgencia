Imports System.Windows.Forms

Public Class PasswordForm
    Inherits Form

    Private labelPassword As New Label()
    Private labelUsuario As New Label()
    Private txtPassword As New TextBox()
    Private txtUsuario As New TextBox()
    Private btnOK As New Button()
    Private btnCancel As New Button()

    Public Sub New()
        Me.Text = "Login sistema registro de enfermeria"
        Me.Size = New Size(300, 200)
        Me.StartPosition = FormStartPosition.CenterScreen

        labelUsuario.Text = "Usuario"
        labelUsuario.Location = New Point(10, 10)

        txtUsuario.Location = New Point(10, 32)
        txtUsuario.Size = New Size(260, 20)

        labelPassword.Text = "Contraseña"
        labelPassword.Location = New Point(10, 60)

        txtPassword.PasswordChar = "*"c
        txtPassword.Location = New Point(10, 82)
        txtPassword.Size = New Size(260, 20)

        btnOK.Text = "OK"
        btnOK.DialogResult = DialogResult.OK
        btnOK.Location = New Point(40, 110)

        btnCancel.Text = "Cancelar"
        btnCancel.DialogResult = DialogResult.Cancel
        btnCancel.Location = New Point(150, 110)

        Me.Controls.Add(labelUsuario)
        Me.Controls.Add(txtUsuario)
        Me.Controls.Add(labelPassword)
        Me.Controls.Add(txtPassword)
        Me.Controls.Add(btnOK)
        Me.Controls.Add(btnCancel)

        Me.AcceptButton = btnOK
        Me.CancelButton = btnCancel
    End Sub

    Public Function GetPassword() As String
        Return txtPassword.Text
    End Function

    Public Function GetUser() As String
        Return txtUsuario.Text()
    End Function

End Class