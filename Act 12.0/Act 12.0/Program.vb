
Imports System

Module Program
    Sub Main(args As String())
        For i As Integer = 3 To 9
            Console.WriteLine(i)
            System.Threading.Thread.Sleep(500)
        Next
        Console.WriteLine("Fin del conteo")
    End Sub
End Module
