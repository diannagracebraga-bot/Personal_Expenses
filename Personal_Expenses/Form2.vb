
Imports MySql.Data.MySqlClient

Public Class Form2
    Sub LoadDashboardData()

        Try
            openCon()

            cmd = New MySqlCommand("SELECT SUM(amount) FROM income", con)

            Dim total As Object = cmd.ExecuteScalar()

            If IsDBNull(total) Then
                lblTotalIncome.Text = "₱0.00"
            Else
                lblTotalIncome.Text = "₱" & Convert.ToDecimal(total).ToString("N2")
            End If

            cmd = New MySqlCommand("SELECT SUM(amount) FROM expenses", con)

            Dim totalExpenses As Object = cmd.ExecuteScalar()

            If IsDBNull(totalExpenses) Then
                lblTotalExpenses.Text = "₱0.00"
            Else
                lblTotalExpenses.Text = "₱" & Convert.ToDecimal(totalExpenses).ToString("N2")
            End If
            con.Close()



        Catch ex As Exception
            MessageBox.Show(ex.Message)
            con.Close()
        End Try

    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form3.Show()
        Me.Hide()
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form5.Show()
        Me.Hide()
    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDashboardData()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to log out?",
                             "Logout",
                             MessageBoxButtons.YesNo,
                             MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Form1.Show()
            Me.Hide()

        End If

    End Sub
End Class
