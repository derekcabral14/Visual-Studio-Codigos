Module Program
    Sub Main()
        Dim texto As String
        Dim edad As Integer
        Console.Write("Escribe tu edad: ")
        texto = Console.ReadLine()
        If Integer.TryParse(texto, edad) Then
            Console.WriteLine("Tu edad es " & edad)
        Else
            Console.WriteLine("Eso no es un número entero")
        End If
    End Sub
End Module