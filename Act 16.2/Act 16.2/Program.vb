
Module Program
    Sub main()
        Dim n(2) As Integer
        Dim T(2) As String
        For i = 1 To 2
            Console.Write(" V" & i & ": ")
            T(i) = Console.ReadLine()
        Next
        Try
            If Integer.TryParse(T(1), n(1)) And Integer.TryParse(T(2), n(2)) Then
                Console.WriteLine(n(1) \ n(2))
            End If
        Catch ex As Exception
            Console.WriteLine(" No se puede dividir entre cero")
        End Try
        Console.WriteLine(" El programa sigue vivo")
    End Sub
End Module