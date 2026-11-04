Imports System

Module Program
    Sub Main(args As String())
        Dim total As Integer = 0
        For i As Integer = 1 To 5
            Console.WriteLine("Ingrese el precio numero: " & i & " en RD$: ")
            total = total + Integer.Parse(Console.ReadLine())
        Next
        Console.Write("El total gastado es: RD$ ")
        Console.ForegroundColor = ConsoleColor.Yellow
        Console.WriteLine(total)
    End Sub

End Module
