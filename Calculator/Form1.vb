Public Class Form1
    Private Sub ButtonClick(sender As Object, e As EventArgs) Handles btn7.Click, btn8.Click, btn9.Click, btnDiv.Click, btn4.Click, btn5.Click, btn6.Click, btn1.Click, btn2.Click, btn3.Click, btn0.Click, btnEqu.Click, btnAdd.Click, btnSub.Click, btnMul.Click, btnDot.Click, btnClear.Click
        Dim button As Button = CType(sender, Button)
        If button.Name = "btn1" Then
            TxtDisplay.Text += "1"
        End If
        If button.Name = "btn2" Then
            TxtDisplay.Text += "2"
        End If
        If button.Name = "btn3" Then
            TxtDisplay.Text += "3"
        End If
        If button.Name = "btn4" Then
            TxtDisplay.Text += "4"
        End If
        If button.Name = "btn5" Then
            TxtDisplay.Text += "5"
        End If
        If button.Name = "btn6" Then
            TxtDisplay.Text += "6"
        End If
        If button.Name = "btn7" Then
            TxtDisplay.Text += "7"
        End If
        If button.Name = "btn8" Then
            TxtDisplay.Text += "8"
        End If
        If button.Name = "btn9" Then
            TxtDisplay.Text += "9"
        End If
        If button.Name = "btn0" Then
            TxtDisplay.Text += "0"
        End If
        If button.Name = "btnDiv" Then
            TxtDisplay.Text += "/"
        End If
        If button.Name = "btnMul" Then
            TxtDisplay.Text += "*"
        End If
        If button.Name = "btnSub" Then
            TxtDisplay.Text += "-"
        End If
        If button.Name = "btnAdd" Then
            TxtDisplay.Text += "+"
        End If
        If button.Name = "btnDot" Then
            TxtDisplay.Text += "."
        End If
        If button.Name = "btnClear" Then
            TxtDisplay.Text = ""
        End If
        If button.Name = "btnEqu" Then
            Dim str As String = TxtDisplay.Text
            Dim result = New DataTable().Compute(str, Nothing)
            TxtDisplay.Text = result
        End If
    End Sub
End Class