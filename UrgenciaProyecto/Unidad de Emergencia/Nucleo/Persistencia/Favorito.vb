Public Class Favorito
    public id As String
    public titulo As String
    public descripcion As String
    public codUsuario As String
    public area As String

     Public Sub New(_id As String, _titulo As String, _desc As String, _area As  String, _codUsuario As String)
        id = _id
        titulo = _titulo
        descripcion = _desc
        area = _area
        codUsuario = _codUsuario
    End Sub

End Class
