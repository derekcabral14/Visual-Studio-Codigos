Imports System
Imports System.Threading

Module Program
    Sub Main(args As String())
        Dim n1, n2, resultado As Double
        Dim Encendido As Boolean = True
        While Encendido = True 'Activado de la calculadora

            'Decoracion de la calculadora
            Linea()
            Titulo("CALCULADORA")
            Linea()
            'Pantalla de selección de modo de la calculadora
            Console.WriteLine(" Seleccionar un modo")
            Console.WriteLine(" 1.- Sumar")
            Console.WriteLine(" 2.- Restar")
            Console.WriteLine(" 3.- Dividir")
            Console.WriteLine(" 4.- Multiplicar")
            Console.WriteLine(" 5.- Potencia")
            Console.WriteLine(" 6.- Raiz cuadrada")
            Console.WriteLine(" 7.- Convertir")
            Console.WriteLine(" 8.- Salir")
            Linea()
            Console.Write(" Modo: ")
            'Lectura de modo y seleccion de numeros
            Dim Modo As String = Console.ReadLine()
            Select Case Modo
                Case "1", "2", "3", "4", "5"
                    n1 = LeerNumero(" n1: ")
                    n2 = LeerNumero(" n2: ")
                Case "6"
                    n1 = LeerNumero(" n1: ")

            End Select
            'Proceso de las operaciones
            Select Case Modo
                Case "1", "2", "3", "4", "5", "6"
                    resultado = Calcular(n1, n2, Modo)
                Case "7" 'PROCESO
                    Console.Clear()
                    Linea()
                    Titulo("Conversiones")
                    Linea()
                    Console.WriteLine(" 1.- Binario")
                    Console.WriteLine(" 2.- Hexadecimal")
                    Console.WriteLine(" 3.- Octal")
                    Console.WriteLine(" 4.- Volver al menu principal")
                    Linea()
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
                            Color(" Opción no válida", ConsoleColor.Red)
                    End Select
                    Select Case b
                        Case 2, 16, 8
                            n1 = LeerNumero(" n1:")
                            Dim numero As Integer = CInt(n1)
                            Dim texto As String = ""
                            Dim residuo As Integer
                            'Control de números negativos
                            Dim negativo As Boolean = False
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
                Case "8" 'Salir
                    Color("Turning OFF", ConsoleColor.Red)
                    Thread.Sleep(500)
                    Encendido = False
                Case Else 'Numero raro
                    Color(" Opción no válida", ConsoleColor.Red)
            End Select
            'Mostrando el resultado de las operaciones
            Select Case Modo
                Case "1", "2", "4", "5", "6"
                    Console.ForegroundColor = ConsoleColor.Blue
                    Console.WriteLine($" Resultado: {resultado}")
                    Console.ResetColor()
            End Select
            If Modo <> "8" Then 'Otro calculo
                Linea()
                Console.Write(" ¿Otro cálculo? (s/n): ")
                Dim OtroCalculo As String = Console.ReadLine()
                If OtroCalculo = "n" Or OtroCalculo = "N" Then
                    Encendido = False
                ElseIf OtroCalculo = "s" Or OtroCalculo = "S" Then
                    Encendido = True
                    Console.Clear()
                Else
                    Encendido = True
                    Console.Clear()
                End If
            End If
        End While
    End Sub
    Sub Linea()
        Console.WriteLine(" ------------------------------------------")
    End Sub
    Sub Titulo(texto As String)
        Console.Write(" |")
        Console.BackgroundColor = ConsoleColor.White
        Console.Write("             ")
        Console.ForegroundColor = ConsoleColor.Black
        Console.Write(texto)
        Console.Write("                ")
        Console.ResetColor()
        Console.WriteLine("|")
    End Sub
    Function LeerNumero(mensaje As String) As Double
        Console.Write(mensaje)
        Return CDbl(Console.ReadLine())
    End Function
    Function Calcular(n1 As Double, n2 As Double, Modo As String) As Double
        Dim Result As Double
        Select Case Modo
            Case "1" 'suma
                Result = n1 + n2
            Case "2" 'resta
                Result = n1 - n2
            Case "3" 'Proceso especial para la división
                If n2 = 0 Then 'Anti-división por cero
                    Console.ForegroundColor = ConsoleColor.Red
                    Console.WriteLine($" n2 no puede ser cero")
                Else
                    Result = n1 / n2
                    Console.ForegroundColor = ConsoleColor.Blue
                    Console.WriteLine($" Resultado: {Result:F5}")
                End If
                Console.ResetColor()
            Case "4" 'multiplicacion
                Result = n1 * n2
            Case "5" 'potencia
                Result = (n1 ^ n2)
            Case "6" 'raiz cuadrada
                Result = Math.Sqrt(n1)
        End Select
        Return Result
        'Explicación para derek perdido:
        'En pocas palabras lo que hace la función es cojer las variables n1 y n2
        'y cojer el modo, mandar lo que dio como la variable Result y devolverlo.
    End Function
    Sub Color(mensaje As String, color As ConsoleColor)
        Console.ForegroundColor = color
        Console.WriteLine(mensaje)
        Console.ResetColor()
    End Sub
End Module
