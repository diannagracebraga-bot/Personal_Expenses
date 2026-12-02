Imports MySql.Data.MySqlClient
Public Class Form4
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Try
            openCon()

            cmd = New MySqlCommand("INSERT INTO income (income_date, amount, category, description) VALUES ('" & dtpIncomeDate.Value.ToString("yyyy-MM-dd") & "', '" & txtAmount.Text & "', '" & cmbCategory.Text & "', '" & txtDescription.Text & "')", con)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Income Successfully Added!")

            con.Close()

            Form2.LoadDashboardData()

            Form3.Show()
            Me.Hide()

        Catch ex As Exception

            MessageBox.Show(ex.Message)
            con.Close()

        End Try

    End Sub




    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form3.Show()
        Me.Hide()
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class