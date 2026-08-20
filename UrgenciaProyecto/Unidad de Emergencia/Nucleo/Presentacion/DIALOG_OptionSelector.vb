Imports System.Windows.Forms

Public Class DIALOG_OptionSelector
    Public selectedOption As String

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub handlerOfselectButtonOption(ByVal sender As Control, ByVal e As System.EventArgs)
        selectedOption = sender.Tag
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub

    Private Function generateOption(key As String, value As String)
        Dim newOptionControl As New Button()
        newOptionControl.Text = value
        newOptionControl.Tag = key
        newOptionControl.Dock = DockStyle.Top
        AddHandler newOptionControl.Click, AddressOf Me.handlerOfselectButtonOption
        Return newOptionControl
    End Function

    Private Sub generateRow(table As TableLayoutPanel, control As Control)
        table.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        table.RowCount = table.RowCount + 1
        table.Controls.Add(control)
    End Sub

    Public Sub New(title As String, list As Dictionary(Of String, String))

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        lblTitle.Text = title
        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        For Each keyValuePair In list
            Dim newRadioButton = generateOption(keyValuePair.Key, keyValuePair.Value)
            generateRow(tlpOptions, newRadioButton)
        Next
    End Sub

    Public Sub New(title As String, list As List(Of String))

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        lblTitle.Text = title
        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        For Each item In list
            Dim newRadioButton = generateOption(item, item)
            generateRow(tlpOptions, newRadioButton)
        Next
    End Sub
End Class
