Module Program
    Sub Main(args As String())
        Dim cont As Integer = 1
        While cont <= 5
            Console.WriteLine("Número: " & cont)
            cont = cont + 1
        End While
        Console.WriteLine("Fin del bucle")
    End Sub
End Module