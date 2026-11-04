Imports System

Module Program
    Sub Main(args As String())
        Dim cont As Integer = 1
        While cont <= 3
            Console.WriteLine("Vuelta " & cont)
            cont = cont + 1
        End While
        Console.WriteLine("Salí del While")
    End Sub
End Module
