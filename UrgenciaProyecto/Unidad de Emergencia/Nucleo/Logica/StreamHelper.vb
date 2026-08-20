Imports System.IO

Public Class StreamHelper
    ''' <summary>
    ''' Reads all the bytes from the current stream and writes them to the destination stream.
    ''' </summary>
    ''' <param name="original">The original stream.</param>
    ''' <param name="destination">The stream that will contain the contents of the current stream.</param>
    ''' <exception cref="System.ArgumentNullException">Destination is null.</exception>
    ''' <exception cref="System.NotSupportedException">The current stream does not support reading.-or-destination does not support Writing.</exception>
    ''' <exception cref="System.ObjectDisposedException">Either the current stream or destination were closed before the System.IO.Stream.CopyTo(System.IO.Stream) method was called.</exception>
    ''' <exception cref="System.IO.IOException">An I/O error occurred.</exception>
    Public Shared Sub CopyStreamTo(ByVal original As Stream, ByRef destination As Stream)
        If destination Is Nothing Then
            Throw New ArgumentNullException("destination")
        End If
        If Not original.CanRead AndAlso Not original.CanWrite Then
            Throw New ObjectDisposedException("ObjectDisposedException")
        End If
        If Not destination.CanRead AndAlso Not destination.CanWrite Then
            Throw New ObjectDisposedException("ObjectDisposedException")
        End If
        If Not original.CanRead Then
            Throw New NotSupportedException("NotSupportedException source")
        End If
        If Not destination.CanWrite Then
            Throw New NotSupportedException("NotSupportedException destination")
        End If

        Dim array As Byte() = New Byte(4095) {}
        Dim count As Integer
        While (InlineAssignHelper(count, original.Read(array, 0, array.Length))) <> 0
            destination.Write(array, 0, count)
        End While
    End Sub

    Public Shared Function CopyStreamToByte(ByVal original As Stream, ByVal size As Integer) As Byte()
        Dim destination As New MemoryStream()
        Dim array As Byte() = New Byte(4095) {}
        Dim count As Integer
        'original.Write(array, 0, array.Length)
        While (InlineAssignHelper(count, original.Read(array, 0, 4095))) <> 0
            destination.Write(array, 0, count)
        End While
        Dim array2 As Byte() = New Byte(size) {}
        array2 = destination.ToArray()
        Return (array2)
    End Function
    Private Shared Function InlineAssignHelper(Of T)(ByRef target As T, ByVal value As T) As T
        target = value
        Return value
    End Function
End Class
