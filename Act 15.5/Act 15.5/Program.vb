Imports System
'Escribe una Function Ohm(i, r) y muéstrala funcionando con tres pares de valores distintos. 
Module Program
    Sub Main(args As String())
        For n As Integer = 0 To 2
            Console.Write("Valor de (I):")
            Dim N1 As Double = CDbl(Console.ReadLine())
            Console.Write("Valor de (R):")
            Dim N2 As Double = CDbl(Console.ReadLine())
            Console.ForegroundColor = ConsoleColor.Blue
            Console.WriteLine(Ohm(N1, N2) & "V")
            Console.ResetColor()
            Console.WriteLine(" ")
        Next
        Console.WriteLine(":)")
    End Sub
    Function Ohm(I As Double, R As Double) As Double
        Return (I * R)
    End Function
End Module
