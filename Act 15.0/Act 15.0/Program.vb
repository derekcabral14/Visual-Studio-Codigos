'
Module Program


    Sub main()
        Dim N1, N2, N3 As Double
        Console.WriteLine("Ingrese los 3 numeros uno por uno")
        N1 = Console.ReadLine()
        N2 = Console.ReadLine()
        N3 = Console.ReadLine()
        Console.Write(Promedio(N1, N2, N3))
    End Sub
    Function Promedio(A As Double, B As Double, C As Double) As Double
        Return (A + B + C) / 3
    End Function
End Module
