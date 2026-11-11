Module Program
    Sub Linea()
        Console.WriteLine(" ----------------")
    End Sub
    Sub Raya()
        Console.Write("|")
    End Sub

    Sub Titulo()
        Linea()
        Console.Write(" ")
        Raya()
        Console.BackgroundColor = ConsoleColor.White
        Console.ForegroundColor = ConsoleColor.Black
        Console.Write("   4to ELCA   ")
        Console.ResetColor()
        Raya()
        Console.WriteLine("")
        Linea()
    End Sub

    Sub Main()
        Titulo()
    End Sub
End Module