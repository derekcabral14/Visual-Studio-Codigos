Imports System

Module Program
    Sub Main(args As String())
        Dim total As Integer = 0
        For i As Integer = 1 To 5
            Console.Write("Ingrese el precio " & i & " en RD$: ")
            total = total + Integer.Parse(Console.ReadLine())
        Next
        Console.WriteLine("El total gastado es: RD$ " & total)
    End Sub
End Module
