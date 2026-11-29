Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class F
    Dim n1, n2 As Double
    Dim operacion As String = ""
    Dim OP As Boolean
    Dim Resultado As Double

    Private Sub F_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub B0_Click(sender As Object, e As EventArgs) Handles B0.Click
        Mostrar_Numero(0)
    End Sub

    Private Sub B1_Click(sender As Object, e As EventArgs) Handles B1.Click
        Mostrar_Numero(1)
    End Sub

    Private Sub B2_Click(sender As Object, e As EventArgs) Handles B2.Click
        Mostrar_Numero(2)
    End Sub

    Private Sub B3_Click(sender As Object, e As EventArgs) Handles B3.Click
        Mostrar_Numero(3)
    End Sub
    Private Sub B4_Click(sender As Object, e As EventArgs) Handles B4.Click
        Mostrar_Numero(4)
    End Sub
    Private Sub B5_Click(sender As Object, e As EventArgs) Handles B5.Click
        Mostrar_Numero(5)
    End Sub
    Private Sub B6_Click(sender As Object, e As EventArgs) Handles B6.Click
        Mostrar_Numero(6)
    End Sub
    Private Sub B7_Click(sender As Object, e As EventArgs) Handles B7.Click
        Mostrar_Numero(7)
    End Sub
    Private Sub B8_Click(sender As Object, e As EventArgs) Handles B8.Click
        Mostrar_Numero(8)
    End Sub
    Private Sub B9_Click(sender As Object, e As EventArgs) Handles B9.Click
        Mostrar_Numero(9)
    End Sub

    Sub Mostrar_Numero(T As Integer)
        If OP = False Then
            n1 = (n1 * 10) + T
            TextBox1.Text = n1.ToString
        Else
            n2 = (n2 * 10) + T
            TextBox1.Text = n2.ToString
        End If
    End Sub

    Private Sub B_AC_Click(sender As Object, e As EventArgs) Handles B_AC.Click
        TextBox1.Text = ""
        n1 = 0
        n2 = 0
        OP = False
    End Sub

    Private Sub B_DEL_Click(sender As Object, e As EventArgs) Handles B_DEL.Click
        If OP = False Then

        Else

        End If
    End Sub

    Sub Poner_operacion(ope As String)
        OP = True
        n2 = 0
        operacion = ope
        TextBox1.Text = n1 & ope
    End Sub

    Private Sub B_Suma_Click(sender As Object, e As EventArgs) Handles B_Suma.Click
        Poner_operacion(" + ")
    End Sub

    Private Sub B_Resta_Click(sender As Object, e As EventArgs) Handles B_Resta.Click
        Poner_operacion(" - ")
    End Sub

    Private Sub B_Por_Click(sender As Object, e As EventArgs) Handles B_Por.Click
        Poner_operacion(" x ")
    End Sub

    Private Sub B_Dividir_Click(sender As Object, e As EventArgs) Handles B_Dividir.Click
        Poner_operacion(" / ")
    End Sub

    Private Sub B_Elevar_Click(sender As Object, e As EventArgs) Handles B_Elevar.Click
        Poner_operacion(" ^ ")
    End Sub

    Private Sub B_Raiz_Click(sender As Object, e As EventArgs) Handles B_Raiz.Click
        Poner_operacion(" RAIZ ")
    End Sub

    Private Sub B_Igual_Click(sender As Object, e As EventArgs) Handles B_Igual.Click
        Resultado = Result(n1, n2, operacion)
        TextBox1.Text = Convert.ToString(Resultado)
        n1 = 0
        n2 = 0
        OP = False

    End Sub
    Function Result(N1 As Double, N2 As Double, op As String) As Double

        Select Case op
            Case " + "
                Return (N1 + N2)
            Case " - "
                Return (N1 - N2)
            Case " x "
                Return (N1 * N2)
            Case " / "
                Return (N1 / N2)
            Case " ^ "
                Return (N1 ^ N2)
            Case " RAIZ "
                Return Math.Sqrt(N1)
            Case Else
                Return N1
        End Select
    End Function

    Private Sub B_Bin_Click(sender As Object, e As EventArgs) Handles B_Bin.Click
        If OP = False Then
            Convertir(n1, 2)
        Else OP = True
            Convertir(n2, 2)
        End If
    End Sub

    Private Sub B_HEX_Click(sender As Object, e As EventArgs) Handles B_HEX.Click
        Convertir(n1, 16)
    End Sub

    Private Sub B_OCT_Click(sender As Object, e As EventArgs) Handles B_OCT.Click
        If OP = False Then
            Convertir(n1, 8)
        Else OP = True
            Convertir(n2, 8)
        End If
    End Sub
    Sub Convertir(N As Double, Base As Integer)
        Dim numero As Integer = CInt(N)
        Dim texto As String = ""
        Dim residuo As Integer
        While numero > 0
            residuo = numero Mod Base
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

            numero = numero \ Base
        End While
        TextBox1.Text = texto
    End Sub
    Sub Reset()
        TextBox1.Text = ""
        n1 = 0
        n2 = 0
        OP = False
    End Sub
End Class