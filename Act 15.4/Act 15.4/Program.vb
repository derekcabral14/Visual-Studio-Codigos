'Escribe una Function Area(b As Double, h As Double) As Double que devuelva el área de un rectángulo, y úsala en Sub Main().
Module Program
    Sub Main(args As String())
        Console.WriteLine("Introduce la base y la altura del rectángulo:")
        Dim N1 As Double = Console.ReadLine()
        Dim N2 As Double = Console.ReadLine()
        Console.Write("El área del rectángulo es: ")
        Console.WriteLine(Area(N1, N2))
    End Sub
    Function Area(b As Double, h As Double) As Double
        Return b * h
    End Function
End Module
