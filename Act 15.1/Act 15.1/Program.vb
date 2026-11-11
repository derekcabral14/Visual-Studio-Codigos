
Module Program
    Function ohm(I As Double, R As Double) As Double
        Return I * R

    End Function
    Sub main()
        Dim N1 As Double = CDbl(Console.ReadLine())
        Dim N2 As Double = CDbl(Console.ReadLine())
        Console.WriteLine(ohm(N1, N2) & "V")
    End Sub
End Module
