Module Program
    Sub Main(args As String())
        Dim v1, v2 As Double
        Dim T(1) As String
        For N As Integer = 0 To 1
            Console.Write(" V" & N & ":")
            T(N) = Console.ReadLine()
        Next
        If Double.TryParse(T(0), v1) And Double.TryParse(T(1), v2) Then
            Console.WriteLine("Suma:" & (v1 + v2) & "v")
        End If
    End Sub
End Module
