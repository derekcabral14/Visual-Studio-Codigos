Module Program
    Sub Main(args As String())
        Dim resistencia As Double
        Do
            Console.Write("Introduce el valor de la resistencia en ohmios (> 0): ")
            resistencia = Double.Parse(Console.ReadLine())
        Loop Until resistencia > 0

        Console.WriteLine("Resistencia guardada correctamente: " & resistencia & " Ω")
    End Sub
End Module
