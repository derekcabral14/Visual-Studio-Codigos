Imports System

Module Program
    Sub Main(args As String())
        Dim tabla As Integer = 9
        For i As Integer = 1 To 10
            Console.WriteLine(tabla & " x " & i & " = " & tabla * i)
        Next
        Console.WriteLine("Fin de la tabla")
    End Sub
End Module