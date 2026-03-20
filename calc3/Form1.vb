
Public Class Form1
    'Set up global variable
    Dim number1 As Integer
    Dim number2 As Integer
    Dim result As Integer
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        number1 = CInt(txtNumber1.Text)
        number2 = CInt(txtNumber2.Text)
        AddNumbers(number1, number2)
        txtResult.Text = result
    End Sub
    Private Sub btnSubtract_Click(sender As Object, e As EventArgs) Handles btnSubtract.Click
        number1 = CInt(txtNumber1.Text)
        number2 = CInt(txtNumber2.Text)
        SubtractNumbers(number1, number2)
        txtResult.Text = result
    End Sub
    Private Sub btnMultiply_Click(sender As Object, e As EventArgs) Handles btnMultiply.Click
        number1 = CInt(txtNumber1.Text)
        number2 = CInt(txtNumber2.Text)
        MultiplyNumbers(number1, number2)
        txtResult.Text = result
    End Sub
    Private Sub btnDivide_Click(sender As Object, e As EventArgs) Handles btnDivide.Click
        number1 = CInt(txtNumber1.Text)
        number2 = CInt(txtNumber2.Text)
        DivideNumbers(number1, number2)
        txtResult.Text = result
    End Sub
    Private Sub AddNumbers(number1, number2)
        result = number1 + number2

    End Sub
    Private Sub SubtractNumbers(number1, number2)
        result = number1 - number2

    End Sub
    Private Sub MultiplyNumbers(number1, number2)
        result = number1 * number2

    End Sub
    Private Sub DivideNumbers(number1, number2)
        result = number1 / number2

    End Sub

End Class


