Module Program
    Sub Main(args As String())
        Dim salir As Boolean = False
        While salir = False
            Console.WriteLine("--- MENÚ ---")
            Console.WriteLine("1) Sumar")
            Console.WriteLine("2) Restar")
            Console.WriteLine("3) Salir")

            Dim op As String = Console.ReadLine()

            If op = "1" Then
                Console.WriteLine("Has seleccionado: Sumar")
            ElseIf op = "2" Then
                Console.WriteLine("Has seleccionado: Restar")
            ElseIf op = "3" Then
                salir = True
                Console.WriteLine("Saliendo del programa...")
            Else
                Console.WriteLine("Opción no válida, intenta de nuevo.")
            End If
        End While

        Console.WriteLine("Programa terminado")
    End Sub
End Module
