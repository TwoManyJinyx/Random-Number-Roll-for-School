Public Class Form1
    Private Sub tbusername_TextChanged(sender As Object, e As EventArgs) Handles tbusername.TextChanged

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked Then
            tbpassword.PasswordChar = ControlChars.NullChar
        Else
            tbpassword.PasswordChar = "*"c
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Login.Click
        If tbusername.Text = "username" AndAlso tbpassword.Text = "password" Then
            ' Open new form
            Form2.Show()

            ' Optional: hide or close the login form
            Me.Hide()   ' or Me.Close()

        Else
            MessageBox.Show("Invalid username or password.", "Login Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Logout.Click
        Me.Close()
    End Sub
End Class
