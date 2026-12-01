Imports MySql.Data.MySqlClient
Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            openCon()
            cmd = New MySqlCommand("SELECT * FROM users WHERE username = '" & txtUsername.Text & "' AND password = '" & txtPassword.Text & "'", con)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                MessageBox.Show("Login Successful!")
                reader.Close()

                Form2.Show()
                Me.Hide()

            Else
                MessageBox.Show("Invalid Username or Password!")
                reader.Close()
            End If

            con.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            con.Close()
        End Try
    End Sub

    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox2.CheckedChanged

        If txtPassword.PasswordChar = "*" Then
            txtPassword.PasswordChar = ""
        Else
            txtPassword.PasswordChar = "*"
        End If

    End Sub
End Class
