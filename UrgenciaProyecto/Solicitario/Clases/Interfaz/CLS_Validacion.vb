Public Class CLS_Validacion
    Public Shared Sub ValidaRegistro(ByVal Var_Estado As String)
        Select Case Var_Estado
            Case "S"
                MessageBox.Show("Se Ha Registrado la Información de Forma Correcta !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)


            Case "N"
                MessageBox.Show("Error al Registrar, Verifique Información !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Select

    End Sub

    Public Shared Sub ValidaEliminacion(ByVal Var_Estado As String)
        Select Case Var_Estado
            Case "S"
                MessageBox.Show("Se Ha Eliminado la Información de Forma Correcta !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Case "N"
                MessageBox.Show("Error al Eliminar, Verifique Información !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Select
    End Sub

    Public Shared Sub ValidaActualizacion(ByVal Var_Estado As String)
        Select Case Var_Estado
            Case "S"
                MessageBox.Show("Se Ha Actualizado la Información de Forma Correcta !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Case "N"
                MessageBox.Show("Error al Actualizar, Verifique Información !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Select
    End Sub

    Public Shared Sub ValidaExistencia(ByVal Var_Estado As String)
        Select Case Var_Estado
            Case "S"
                MessageBox.Show("Se Ha Actualizado la Información de Forma Correcta !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Case "N"
                MessageBox.Show("No se Han Encontrado Registros Con Información Indicada !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Select
    End Sub
End Class
