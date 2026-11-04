Imports System
Imports System.Runtime.Serialization

Module Program
    Sub Main(args As String())
        Dim n1, n2, resultado As Double
        Dim Encendido As Boolean = True
        While Encendido = True

            'Decoración de la calculadora
            Console.WriteLine(" ------------------------------------------")
            Console.Write(" |")
            Console.BackgroundColor = ConsoleColor.White
            Console.Write("             ")
            Console.ForegroundColor = ConsoleColor.Black
            Console.Write("CALCULADORA")
            Console.Write("                ")
            Console.ResetColor()
            Console.WriteLine("|")
            Console.WriteLine(" ------------------------------------------")


            Console.WriteLine(" Seleccionar un modo")
            Console.WriteLine(" 1.- Sumar")
            Console.WriteLine(" 2.- Restar")
            Console.WriteLine(" 3.- Dividir")
            Console.WriteLine(" 4.- Multiplicar")
            Console.WriteLine(" 5.- Potencia")
            Console.WriteLine(" 6.- Raiz cuadrada")
            Console.WriteLine(" 7.- Convertir")
            Console.WriteLine(" 8.- Salir")
            Console.WriteLine(" ")
            Console.Write(" Modo: ")


            Dim Modo As String = Console.ReadLine()
            Select Case Modo
                Case "1", "2", "3", "4", "5"
                    Console.Write(" n1: ")
                    n1 = CDbl(Console.ReadLine())
                    Console.Write(" n2: ")
                    n2 = CDbl(Console.ReadLine())
                Case "6"
                    Console.Write(" n1: ")
                    n1 = CDbl(Console.ReadLine())

            End Select
            Select Case Modo
                Case "1"
                    resultado = n1 + n2
                    Console.ForegroundColor = ConsoleColor.Blue
                    Console.WriteLine($" Resultado: {resultado}")
                    Console.ResetColor()
                Case "2"
                    resultado = n1 - n2
                    Console.ForegroundColor = ConsoleColor.Blue
                    Console.WriteLine($" Resultado: {resultado}")
                    Console.ResetColor()
                Case "3"
                    If n2 = 0 Then
                        Console.ForegroundColor = ConsoleColor.Blue
                        Console.WriteLine($" n2 no puede ser cero")
                        Console.ResetColor()
                    Else
                        resultado = n1 / n2
                        Console.ForegroundColor = ConsoleColor.Blue
                        Console.WriteLine($" Resultado: {resultado:F5}")
                        Console.ResetColor()
                    End If
                Case "4"
                    resultado = n1 * n2
                    Console.ForegroundColor = ConsoleColor.Blue
                    Console.WriteLine($" Resultado: {resultado}")
                    Console.ResetColor()
                Case "5"
                    resultado = (n1 ^ n2)
                    Console.ForegroundColor = ConsoleColor.Blue
                    Console.WriteLine($" Resultado: {resultado}")
                    Console.ResetColor()
                Case "6"
                    resultado = Math.Sqrt(n1)
                    Console.ForegroundColor = ConsoleColor.Blue
                    Console.WriteLine($" Resultado: {resultado}")
                    Console.ResetColor()
                Case "7"
                    Console.Clear()
                    Console.WriteLine(" ------------------------------------------")
                    Console.Write(" |")
                    Console.BackgroundColor = ConsoleColor.White
                    Console.Write("             ")
                    Console.ForegroundColor = ConsoleColor.Black
                    Console.Write("Conversiones")
                    Console.Write("                ")
                    Console.ResetColor()
                    Console.WriteLine("|")
                    Console.WriteLine(" ------------------------------------------")


                    Console.WriteLine(" 1.- Binario")
                    Console.WriteLine(" 2.- Hexadecimal")
                    Console.WriteLine(" 3.- Octal")
                    Console.Write(" Conversion: ")

                    Dim Opcion As String = Console.ReadLine()
                    Dim b As Integer = 0
                    Select Case Opcion
                        Case "1"
                            b = 2
                        Case "2"
                            b = 16
                        Case "3"
                            b = 8
                        Case Else
                            Console.ForegroundColor = ConsoleColor.Red
                            Console.WriteLine(" Opción no válida")
                            Console.ResetColor()
                    End Select
                    If b = 2 Or b = 16 Or b = 8 Then
                        Console.Write(" n1: ")
                        n1 = CDbl(Console.ReadLine())

                        Dim numero As Integer = CInt(n1)
                        Dim texto As String = ""
                        Dim residuo As Integer

                        If numero = 0 Then
                            texto = "0"
                        End If

                        While numero > 0
                            residuo = numero Mod b
                            Select Case residuo

                                Case 10
                                    texto = "A" & texto
                                Case 11
                                    texto = "B" & texto
                                Case 12
                                    texto = "C" & texto
                                Case 13
                                    texto = "D" & texto
                                Case 14
                                    texto = "E" & texto
                                Case 15
                                    texto = "F" & texto
                                Case Else
                                    texto = residuo & texto
                            End Select
                            numero = numero \ b
                        End While
                        Console.ForegroundColor = ConsoleColor.Blue
                        Console.WriteLine($" Resultado: {texto}")
                        Console.ResetColor()
                    End If
                Case "8"
                    Console.ForegroundColor = ConsoleColor.Red
                    Console.WriteLine(" Turning OFF")
                    Console.ResetColor()
                    Encendido = False
                Case Else
                    Console.ForegroundColor = ConsoleColor.Red
                    Console.WriteLine(" Opción no válida")
                    Console.ResetColor()

                    'Numero raro
            End Select
            If Modo <> "8" Then
                Console.WriteLine(" ------------------------------------------")
                Console.Write(" ¿Otro cálculo? (s/n): ")
                Dim OtroCalculo As String = Console.ReadLine()
                If OtroCalculo = "n" Or OtroCalculo = "N" Then
                    Encendido = False
                End If
                If OtroCalculo = "s" Or OtroCalculo = "S" Then
                    Console.Clear()
                End If
            End If
        End While
        Console.ReadKey()
    End Sub
End Module
