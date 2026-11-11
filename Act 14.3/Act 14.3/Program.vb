Module Program
    Sub Main(args As String())

        Dim componentes As New List(Of String)
        componentes.Add("Resistencia")
        componentes.Add("Capacitor")
        componentes.Add("Protobard")
        componentes.Remove("Jumpers")
        For Each n As String In componentes
            Console.ForegroundColor = ConsoleColor.Red
            Console.WriteLine(n)
            Console.ResetColor()
        Next
    End Sub
End Module
