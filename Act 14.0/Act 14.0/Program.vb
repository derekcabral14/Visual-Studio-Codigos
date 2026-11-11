
Imports System

Module Program
    Sub Main(args As String())
        Dim notas(4) As Integer
        notas(0) = 90
        notas(1) = 85
        notas(2) = 78
        notas(3) = 95
        notas(4) = 60

        Dim Nombres(4) As String
        Nombres(0) = "Angelo"
        Nombres(1) = "Dearwin"
        Nombres(2) = "Yagency"
        Nombres(3) = "Brailin"
        Nombres(4) = "Derek"

        For i As Integer = 0 To 4
            Console.WriteLine(Nombres(i) & " tiene una nota de " & notas(i))
        Next
    End Sub
End Module
