Imports System

Module Program
    Sub Main(args As String())
        Console.WriteLine("Ingrese un número: ")
        Console.Write(Doble(CDbl(Console.ReadLine())))


    End Sub
    Function Doble(n As Double) As Double
        Return n * 2
    End Function
End Module

