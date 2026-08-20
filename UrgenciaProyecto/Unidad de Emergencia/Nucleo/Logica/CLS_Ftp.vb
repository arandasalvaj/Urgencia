Public Class CLS_Ftp

    Private _host As String
    Public ReadOnly Property host() As String
        Get
            Return _host
        End Get
    End Property

    Private _rutaArchivo As String
    Public Property rutaArchivo() As String
        Get
            Return _rutaArchivo
        End Get
        Set(ByVal value As String)
            Me._rutaArchivo = value
        End Set
    End Property

    Private _userName As String
    Public ReadOnly Property userName() As String
        Get
            Return _userName
        End Get
    End Property

    Private _password As String
    Public ReadOnly Property password() As String
        Get
            Return _password
        End Get
    End Property

    Public Sub New(ByVal host As String, ByVal rutaArchivo As String, ByVal userName As String, ByVal password As String)
        Me._host = host
        Me._rutaArchivo = rutaArchivo
        Me._userName = userName
        Me._password = password
    End Sub

    Public Sub New(ByVal host As String, ByVal userName As String, ByVal password As String)
        Me._host = host
        Me._userName = userName
        Me._password = password
    End Sub

    Public Function getSizeFile() As Integer
        'Dim retorno As Image
        '1. Create a request: must be in ftp://hostname format, 
        '   not just ftp.myhost.com
        Dim URI As String = Me.host & Me.rutaArchivo
        Dim ftp As System.Net.FtpWebRequest = _
            CType(Net.FtpWebRequest.Create(URI), Net.FtpWebRequest)

        '2. Set credentials
        ftp.Credentials = New  _
            System.Net.NetworkCredential(Me.userName, Me.password)

        '3. Settings and action
        ftp.KeepAlive = False
        'we want a binary transfer, not textual data
        ftp.UseBinary = True
        'Define the action required (in this case, download a file)
        ftp.Method = System.Net.WebRequestMethods.Ftp.GetFileSize

        Dim response As System.Net.FtpWebResponse = ftp.GetResponse

        'FileSize = ftp.ContentLength
    End Function

    Public Function getFile() As Byte()
        'Dim retorno As Image
        '1. Create a request: must be in ftp://hostname format, 
        '   not just ftp.myhost.com
        Dim URI As String
        If ((Not host.EndsWith("/")) And (Not rutaArchivo.StartsWith("/"))) Then
            URI = Me.host & "/" & Me.rutaArchivo
        Else
            URI = Me.host & Me.rutaArchivo
        End If
        Dim ftp As System.Net.FtpWebRequest =
            CType(Net.FtpWebRequest.Create(URI), Net.FtpWebRequest)

        '2. Set credentials
        ftp.Credentials = New _
            System.Net.NetworkCredential(Me.userName, Me.password)

        '3. Settings and action
        ftp.KeepAlive = False
        'we want a binary transfer, not textual data
        ftp.UseBinary = True
        'Define the action required (in this case, download a file)
        ftp.Method = System.Net.WebRequestMethods.Ftp.DownloadFile

        ftp.EnableSsl = False

        '4. If we were using a method that uploads data e.g. UploadFile
        '   we would open the ftp.GetRequestStream here an send the data
        Dim retorno() As Byte
        '5. Get the response to the Ftp request and the associated stream
        Using response As System.Net.FtpWebResponse =
              CType(ftp.GetResponse, System.Net.FtpWebResponse)
            Using responseStream As IO.Stream = response.GetResponseStream
                retorno = StreamHelper.CopyStreamToByte(responseStream, response.ContentLength)
                responseStream.Close()
            End Using
            response.Close()
        End Using

        '6. Done! the Close happens because ftp goes out of scope
        '   There is no .Close or .Dispose for FtpWebRequest
        Return retorno
    End Function

    Public Function transformarArchivoADatos(ByVal rutaArchivo As String) As Byte()
        Dim sourceStream As New IO.StreamReader(rutaArchivo)
        Dim memstream As New IO.MemoryStream()
        memstream = sourceStream.BaseStream
        'sourceStream.BaseStream.CopyTo(memstream)
        Dim fileContents As Byte() = memstream.ToArray() 'sourceStream.ReadToEnd
        sourceStream.Close()
        Return fileContents
    End Function

    Public Function transformarImagenADatos(ByVal imagen As Image)
        Dim memstream As New IO.MemoryStream()
        imagen.Save(memstream, System.Drawing.Imaging.ImageFormat.Jpeg)
        Dim fileContents As Byte() = memstream.ToArray() 'sourceStream.ReadToEnd
        Return fileContents
    End Function

    Public Function save(ByVal fileContents As Byte()) As Integer

        '1. Create a request: must be in ftp://hostname format, 
        '   not just ftp.myhost.com
        Dim URI As String = Me.host & Me.rutaArchivo
        Dim ftp As System.Net.FtpWebRequest = _
            CType(Net.FtpWebRequest.Create(URI), Net.FtpWebRequest)

        '2. Set credentials
        ftp.Credentials = New  _
            System.Net.NetworkCredential(userName, password)

        '3. Settings and action
        ftp.KeepAlive = False
        'we want a binary transfer, not textual data
        ftp.UseBinary = True
        'Define the action required (in this case, download a file)
        ftp.Method = System.Net.WebRequestMethods.Ftp.UploadFile

        '4. If we were using a method that uploads data e.g. UploadFile
        '   we would open the ftp.GetRequestStream here an send the data

        '5. Get the response to the Ftp request and the associated stream
        ftp.ContentLength = fileContents.Length

        Dim requestStream As IO.Stream = ftp.GetRequestStream()
        requestStream.Write(fileContents, 0, fileContents.Length)
        requestStream.Close()

        Dim response As Net.FtpWebResponse = ftp.GetResponse()

        Console.WriteLine("Upload File Complete, " & response.StatusDescription)
        '6. Done! the Close happens because ftp goes out of scope
        '   There is no .Close or .Dispose for FtpWebRequest
        Return response.StatusCode
    End Function

    Public Function makeDir()
        '1. Create a request: must be in ftp://hostname format, 
        '   not just ftp.myhost.com
        Dim URI As String = Me.host & Me.rutaArchivo
        Dim ftp As System.Net.FtpWebRequest = _
            CType(Net.FtpWebRequest.Create(URI), Net.FtpWebRequest)

        '2. Set credentials
        ftp.Credentials = New  _
            System.Net.NetworkCredential(userName, password)

        '3. Settings and action
        ftp.KeepAlive = False
        'we want a binary transfer, not textual data
        ftp.UseBinary = True
        'Define the action required (in this case, download a file)
        ftp.Method = System.Net.WebRequestMethods.Ftp.MakeDirectory
        Dim response As Net.FtpWebResponse = ftp.GetResponse()
        response = ftp.GetResponse()
        Return response.StatusCode
    End Function
End Class
