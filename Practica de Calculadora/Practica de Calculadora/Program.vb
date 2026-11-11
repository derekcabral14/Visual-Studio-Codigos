Imports System
Imports System.IO
Imports System.Threading

Module Program
    Sub Main(args As String())
        Dim n1, n2, resultado As Double
        Dim Encendido As Boolean = True
        While Encendido = True 'Activado de la calculadora

            'Decoración de la calculadora
            Console.WriteLine(" ------------------------------------------")
            Console.Write(" |")
            Console.BackgroundColor = ConsoleColor.White
            Console.Write("              ")
            Console.ForegroundColor = ConsoleColor.Black
            Console.Write("CALCULADORA")
            Console.Write("               ")
            Console.ResetColor()
            Console.WriteLine("|")
            Console.WriteLine(" ------------------------------------------")

            'Pantalla de selección de modo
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

            'Lectura de modo y selección de números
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
            Select Case Modo 'Proceso de las operaciones
                Case "1"
                    resultado = n1 + n2
                Case "2"
                    resultado = n1 - n2
                Case "3" 'Proceso especial para la división
                    If n2 = 0 Then 'Anti-división por cero
                        Console.ForegroundColor = ConsoleColor.Red
                        Console.WriteLine($" n2 no puede ser cero")
                    Else
                        resultado = n1 / n2
                        Console.ForegroundColor = ConsoleColor.Blue
                        Console.WriteLine($" Resultado: {resultado:F5}")
                    End If
                    Console.ResetColor()
                Case "4"
                    resultado = n1 * n2
                Case "5"
                    resultado = (n1 ^ n2)
                Case "6"
                    resultado = Math.Sqrt(n1)
                Case "7"   'Decoración de la pantalla de conversiones
                    Console.Clear()
                    Console.WriteLine(" ------------------------------------------")
                    Console.Write(" |")
                    Console.BackgroundColor = ConsoleColor.White
                    Console.Write("              ")
                    Console.ForegroundColor = ConsoleColor.Black
                    Console.Write("Conversiones")
                    Console.Write("              ")
                    Console.ResetColor()
                    Console.WriteLine("|")
                    Console.WriteLine(" ------------------------------------------")
                    Console.WriteLine(" 1.- Binario")
                    Console.WriteLine(" 2.- Hexadecimal")
                    Console.WriteLine(" 3.- Octal")
                    Console.WriteLine(" 4.- Volver al menu principal") ' Arreglar
                    Console.Write(" Conversion: ")

                    'Lectura de la opción de conversión
                    Dim Opcion As String = Console.ReadLine()
                    Dim b As Integer = 0
                    Select Case Opcion
                        Case "1"
                            b = 2 'Binario
                        Case "2"
                            b = 16 'Hexadecimal
                        Case "3"
                            b = 8 'Octal
                        Case "4"
                            Encendido = False
                            Console.Clear()
                            Encendido = True
                            Continue While
                        Case Else
                            Console.ForegroundColor = ConsoleColor.Red
                            Console.WriteLine(" Opción no válida")
                            Console.ResetColor()
                    End Select

                    Select Case b
                        Case 2, 16, 8
                            Console.Write(" n1: ")
                            n1 = CDbl(Console.ReadLine()) 'Recibiendo el número a convertir

                            Dim numero As Integer = CInt(n1)
                            Dim texto As String = ""
                            Dim residuo As Integer

                            Dim negativo As Boolean = False 'Control de números negativos
                            If numero < 0 Then
                                negativo = True
                                numero = -numero 'Invirtiendo el número para convertirlo
                            End If

                            If numero = 0 Then
                                texto = "0"
                            End If

                            While numero > 0
                                residuo = numero Mod b 'Obteniendo el residuo

                                Select Case residuo 'Caso de hex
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
                                    Case Else 'Preparando el resultado
                                        texto = residuo & texto
                                End Select

                                numero = numero \ b
                            End While

                            'Agregando el - al numero si es negativo
                            If negativo = True Then
                                texto = "-" & texto
                            End If

                            'Resultado de la conversión
                            Console.ForegroundColor = ConsoleColor.Blue
                            Console.WriteLine($" Resultado: {texto}")
                            Console.ResetColor()
                    End Select
                Case "8"
                    Console.ForegroundColor = ConsoleColor.Red
                    Console.WriteLine(" Turning OFF")
                    Console.ResetColor()
                    Thread.Sleep(500)
                    Encendido = False

                Case Else 'Numero raro
                    Console.ForegroundColor = ConsoleColor.Red
                    Console.WriteLine(" Opción no válida")
                    Console.ResetColor()
            End Select
            'Mostrando el resultado de las operaciones
            Select Case Modo
                Case "1", "2", "4", "5", "6"
                    Console.ForegroundColor = ConsoleColor.Blue
                    Console.WriteLine($" Resultado: {resultado}")
                    Console.ResetColor()
            End Select
            If Modo <> "8" Then 'Otro calculo
                Console.WriteLine(" ------------------------------------------")
                Console.Write(" ¿Otro cálculo? (s/n): ")
                Dim OtroCalculo As String = Console.ReadLine()
                If OtroCalculo = "n" Or OtroCalculo = "N" Then
                    Encendido = False
                ElseIf OtroCalculo = "s" Or OtroCalculo = "S" Then
                    Encendido = True
                    Console.Clear()
                Else
                    Encendido = True
                    Console.ForegroundColor = ConsoleColor.Red
                    Console.WriteLine(" Opción no válida")
                    Console.ResetColor()
                    Thread.Sleep(750)
                    Console.Clear()
                End If
            End If
        End While

    End Sub
End Module
