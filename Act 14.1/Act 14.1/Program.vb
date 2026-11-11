Imports System

Module Program
    Sub Main(args As String())
        Dim voltajes() As Double = {3.3, 5, 9, 12}
        Console.WriteLine("El tercer voltaje es " & voltajes(2))
        otraforma() 'Intento de hacer un sub
    End Sub
    Sub otraforma()
        Dim voltajs(3) As Double
        voltajs(0) = 3.3
        voltajs(1) = 5
        voltajs(2) = 9
        voltajs(3) = 12
        Console.WriteLine("El tercer voltaje es " & voltajs(2))
    End Sub
End Module

