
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


            '========================================
            ' TOTAL TRANSACTION COUNT
            '========================================
            Dim transactionCount As Integer = 0

            Using cmd As New MySqlCommand(
    "SELECT " &
    "(SELECT COUNT(*) FROM income) + " &
    "(SELECT COUNT(*) FROM expenses)", con)

                transactionCount = Convert.ToInt32(cmd.ExecuteScalar())

            End Using

            lblTransactionCount.Text = transactionCount.ToString()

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

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Form7.Show()
        Form7.LoadTransactionLogs()
        Me.Hide()
    End Sub


    Private Sub Form2_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated

        LoadDashboardData()

    End Sub


    Private Sub Form2_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize

        Dim contentWidth As Integer = Me.ClientSize.Width - Panel1.Width

        Dim totalCardsWidth As Integer =
        Panel2.Width + Panel3.Width + Panel4.Width + 40

        Dim startX As Integer =
        Panel1.Width + (contentWidth - totalCardsWidth) \ 2

        Panel2.Left = startX
        Panel3.Left = Panel2.Right + 20
        Panel4.Left = Panel3.Right + 20

    End Sub


End Class
