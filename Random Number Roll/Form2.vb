Public Class Form2

    Dim rnd As New Random()
    Dim rollCount As Integer = 0
    Dim maxRolls As Integer = 20 ' how long it rolls

    Private Sub btnRoll_Click(sender As Object, e As EventArgs) Handles Button1.Click
        rollCount = 0
        Timer1.Start()
    End Sub

    Private Sub tmrRoll_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        ' Roll numbers from 0 to 9
        Label1.Text = rnd.Next(0, 10).ToString()
        Label2.Text = rnd.Next(0, 10).ToString()
        Label3.Text = rnd.Next(0, 10).ToString()

        rollCount += 1

        ' Stop rolling after a short time
        If rollCount >= maxRolls Then
            Timer1.Stop()
        End If
    End Sub

End Class