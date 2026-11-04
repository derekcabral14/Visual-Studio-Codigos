Imports System

Module Program
    Sub Main(args As String())
        For i As Integer = 100 To 1 Step -2
            Console.Write(i & " ")
        Next
        Console.WriteLine()
        For i As Integer = 5 To 1 Step -1
            Console.WriteLine("Faltan " & i)
        Next
        Console.WriteLine("Despegue")
    End Sub
End Module
