Public Class Form2

    Dim rnd As New Random()
    Dim rollCount As Integer = 0
    Dim maxRolls As Integer = 20 ' how long it rolls

    Dim images() As Image = {
        My.Resources.Card_1,
        My.Resources.Card_2,
        My.Resources.Card_3
    }

    Private Sub ShowResult()
        If PictureBox1.Image Is PictureBox2.Image AndAlso
        PictureBox2.Image Is PictureBox3.Image Then
            MessageBox.Show("You Win!!!", "Result", MessageBoxButtons.OK)
        Else
            MessageBox.Show("You Lost...\nTry Again?", "Result", MessageBoxButtons.OK)
        End If
    End Sub



    Private Sub btnRoll_Click(sender As Object, e As EventArgs) Handles Button1.Click
        rollCount = 0
        Timer1.Start()
    End Sub

    Private Sub tmrRoll_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        PictureBox1.Image = images(rnd.Next(images.Length))
        PictureBox2.Image = images(rnd.Next(images.Length))
        PictureBox3.Image = images(rnd.Next(images.Length))


        rollCount += 1

        ' Stop rolling after a short time
        If rollCount >= maxRolls Then
            Timer1.Stop()
            ShowResult()
        End If


    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs)

    End Sub
End Class