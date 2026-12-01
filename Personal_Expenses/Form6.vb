Imports MySql.Data.MySqlClient
Public Class Form6
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            openCon()
            cmd = New MySqlCommand("INSERT INTO expenses (expense_date, amount, category, description) VALUES ('" & dtpExpenseDate.Value.ToString("yyyy-MM-dd") & "', '" & txtAmount.Text & "', '" & cmbCategory.Text & "', '" & txtDescription.Text & "')", con)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Expenses Successfully Added!")

            con.Close()

            Form5.LoadExpensesData()
            Form5.Show()
            Me.Hide()

        Catch ex As Exception

            MessageBox.Show(ex.Message)
            con.Close()

        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form5.Show()
        Me.Hide()
    End Sub
End Class