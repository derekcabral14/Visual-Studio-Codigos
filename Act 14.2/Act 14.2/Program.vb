Imports System

Module Program
    Sub Main(args As String())
        Dim notas() As Integer = {90, 85, 78, 95, 60}
        Dim suma As Integer = 0
        For i As Integer = 0 To 4
            suma = suma + notas(i)
        Next
        Dim promedio As Double = suma / 5
        Console.WriteLine("El promedio es " & promedio)
    End Sub
End Module
