
Imports MySql.Data.MySqlClient
Imports System.Data

Public Class Form7

    '========================================
    ' LOAD TRANSACTION LOGS
    '========================================
    Public Sub LoadTransactionLogs()

        Try
            openCon()

            Dim dt As New DataTable

            Dim query As String =
                "SELECT 'Income' AS Type, " &
                "income_id AS ID, " &
                "income_date AS TransactionDate, " &
                "category, description, amount " &
                "FROM income " &
                "UNION ALL " &
                "SELECT 'Expense' AS Type, " &
                "expense_id AS ID, " &
                "expense_date AS TransactionDate, " &
                "category, description, amount " &
                "FROM expenses " &
                "ORDER BY TransactionDate DESC"

            Using cmd As New MySqlCommand(query, con)

                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using

            End Using

            ' DISPLAY DATA
            dgvTransactionLogs.DataSource = dt

            '====================================
            ' DATAGRIDVIEW SETTINGS
            '====================================
            dgvTransactionLogs.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill

            dgvTransactionLogs.ReadOnly = True
            dgvTransactionLogs.AllowUserToAddRows = False
            dgvTransactionLogs.AllowUserToDeleteRows = False
            dgvTransactionLogs.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect

            dgvTransactionLogs.MultiSelect = False
            dgvTransactionLogs.RowHeadersVisible = False

            '====================================
            ' COLUMN HEADERS
            '====================================
            dgvTransactionLogs.Columns("Type").HeaderText =
                "Transaction Type"

            dgvTransactionLogs.Columns("ID").HeaderText =
                "ID"

            dgvTransactionLogs.Columns("TransactionDate").HeaderText =
                "Date"

            dgvTransactionLogs.Columns("category").HeaderText =
                "Category"

            dgvTransactionLogs.Columns("description").HeaderText =
                "Description"

            dgvTransactionLogs.Columns("amount").HeaderText =
                "Amount"

            '====================================
            ' FORMAT DATE AND AMOUNT
            '====================================
            dgvTransactionLogs.Columns("TransactionDate").DefaultCellStyle.Format =
                "MM/dd/yyyy"

            dgvTransactionLogs.Columns("amount").DefaultCellStyle.Format =
                "₱#,##0.00"

            dgvTransactionLogs.Columns("Type").DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter

            dgvTransactionLogs.Columns("amount").DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight

        Catch ex As Exception

            MessageBox.Show(
                "Unable to load transaction logs: " & ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        Finally

            If con.State = ConnectionState.Open Then
                con.Close()
            End If

        End Try

    End Sub


    '========================================
    ' FORM LOAD
    '========================================
    Private Sub Form7_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' DATAGRIDVIEW SETTINGS
        dgvTransactionLogs.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill

        dgvTransactionLogs.ReadOnly = True
        dgvTransactionLogs.AllowUserToAddRows = False
        dgvTransactionLogs.AllowUserToDeleteRows = False

        dgvTransactionLogs.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect

        dgvTransactionLogs.MultiSelect = False
        dgvTransactionLogs.RowHeadersVisible = False

        LoadTransactionLogs()

    End Sub


    '========================================
    ' REFRESH WHEN FORM BECOMES ACTIVE
    '========================================
    Private Sub Form7_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated

        LoadTransactionLogs()

    End Sub


    '========================================
    ' BUTTON 1 - DASHBOARD
    '========================================
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Form2.Show()
        Me.Hide()

    End Sub


    '========================================
    ' BUTTON 2 - INCOME
    '========================================
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Form3.Show()
        Me.Hide()

    End Sub


    '========================================
    ' BUTTON 3 - EXPENSES
    '========================================
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Form5.Show()
        Me.Hide()

    End Sub


    '========================================
    ' BUTTON 5 - LOGOUT
    '========================================
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click

        Dim result As DialogResult

        result = MessageBox.Show(
            "Are you sure you want to log out?",
            "Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            Form1.Show()
            Me.Hide()

        End If

    End Sub

End Class
