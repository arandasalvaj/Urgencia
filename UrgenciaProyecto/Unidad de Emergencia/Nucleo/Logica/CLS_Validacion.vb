Public Class CLS_Validacion


    Public Shared Sub ValidaRegistro(Var_Estado As String)
        Select Case Var_Estado
            Case "S"
                MessageBox.Show("Se Ha Registrado la Información de Forma Correcta !!!", "UCA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)


            Case "N"
                MessageBox.Show("Error al Registrar, Verifique Información !!!", "UCA", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Select

    End Sub

    Public Shared Sub ValidaEliminacion(Var_Estado As String)
        Select Case Var_Estado
            Case "S"
                MessageBox.Show("Se Ha Eliminado la Información de Forma Correcta !!!", "UCA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Case "N"
                MessageBox.Show("Error al Eliminar, Verifique Información !!!", "UCA", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Select
    End Sub

    Public Shared Sub ValidaActualizacion(Var_Estado As String)
        Select Case Var_Estado
            Case "S"
                MessageBox.Show("Se Ha Actualizado la Información de Forma Correcta !!!", "UCA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Case "N"
                MessageBox.Show("Error al Actualizar, Verifique Información !!!", "UCA", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Select
    End Sub

    Public Shared Sub ValidaExistencia(Var_Estado As String)
        Select Case Var_Estado
            Case "S"
                MessageBox.Show("Se Ha Actualizado la Información de Forma Correcta !!!", "UCA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Case "N"
                MessageBox.Show("No se Han Encontrado Registros Con Información Indicada !!!", "UCA", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Select
    End Sub

End Class
