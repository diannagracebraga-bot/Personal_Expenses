
Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Drawing

Public Class Form5

    '========================================
    ' LOAD EXPENSES FROM MYSQL
    '========================================
    Sub LoadExpensesData()

        Try
            openCon()

            Dim dt As New DataTable

            Using cmd As New MySqlCommand(
                "SELECT * FROM expenses ORDER BY expense_id DESC", con)

                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using

            End Using

            flpExpenses.SuspendLayout()
            flpExpenses.Controls.Clear()

            ' CREATE TABLE HEADER
            CreateTableHeader()

            ' CREATE TABLE ROWS
            For Each row As DataRow In dt.Rows
                CreateExpenseRow(row)
            Next

            flpExpenses.ResumeLayout()

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        Finally
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try

    End Sub


    '========================================
    ' GET TABLE WIDTH
    '========================================


    Function GetTableWidth() As Integer

        Return Math.Max(300,
        flpExpenses.ClientSize.Width -
        SystemInformation.VerticalScrollBarWidth - 20)

    End Function



    '========================================
    ' CREATE TABLE HEADER
    '========================================
    Sub CreateTableHeader()

        Dim tableWidth As Integer = GetTableWidth()

        Dim idWidth As Integer = CInt(tableWidth * 0.09)
        Dim categoryWidth As Integer = CInt(tableWidth * 0.15)
        Dim descriptionWidth As Integer = CInt(tableWidth * 0.24)
        Dim amountWidth As Integer = CInt(tableWidth * 0.13)
        Dim dateWidth As Integer = CInt(tableWidth * 0.17)

        Dim actionWidth As Integer = tableWidth -
            idWidth - categoryWidth - descriptionWidth -
            amountWidth - dateWidth

        Dim header As New Panel With {
            .Width = tableWidth,
            .Height = 42,
            .BackColor = Color.Gainsboro,
            .Margin = New Padding(0)
        }

        Dim x As Integer = 0

        AddTableLabel(header, "Expense ID", x, idWidth, True)
        x += idWidth

        AddTableLabel(header, "Category", x, categoryWidth, True)
        x += categoryWidth

        AddTableLabel(header, "Description", x, descriptionWidth, True)
        x += descriptionWidth

        AddTableLabel(header, "Amount", x, amountWidth, True)
        x += amountWidth

        AddTableLabel(header, "Expense Date", x, dateWidth, True)
        x += dateWidth

        AddTableLabel(header, "Actions", x, actionWidth, True)

        flpExpenses.Controls.Add(header)

    End Sub


    '========================================
    ' CREATE EXPENSE TABLE ROW
    '========================================
    Sub CreateExpenseRow(row As DataRow)

        Dim id As Integer = Convert.ToInt32(row("expense_id"))

        Dim category As String = row("category").ToString()

        Dim description As String = row("description").ToString()

        Dim amount As Decimal = 0

        If Not IsDBNull(row("amount")) Then
            amount = Convert.ToDecimal(row("amount"))
        End If

        Dim expenseDate As Date = Date.Today

        If Not IsDBNull(row("expense_date")) Then
            expenseDate = Convert.ToDateTime(row("expense_date"))
        End If

        Dim tableWidth As Integer = GetTableWidth()

        ' COLUMN WIDTHS

        Dim idWidth As Integer = CInt(tableWidth * 0.09)
        Dim categoryWidth As Integer = CInt(tableWidth * 0.15)
        Dim descriptionWidth As Integer = CInt(tableWidth * 0.22)
        Dim amountWidth As Integer = CInt(tableWidth * 0.13)
        Dim dateWidth As Integer = CInt(tableWidth * 0.17)

        Dim actionWidth As Integer = tableWidth -
    idWidth - categoryWidth - descriptionWidth -
    amountWidth - dateWidth

        ' ROW PANEL
        Dim rowPanel As New Panel With {
            .Width = tableWidth,
            .Height = 45,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle,
            .Margin = New Padding(0)
        }

        Dim x As Integer = 0

        ' EXPENSE ID
        AddTableLabel(rowPanel, id.ToString(), x, idWidth)
        x += idWidth

        ' CATEGORY
        AddTableLabel(rowPanel, category, x, categoryWidth)
        x += categoryWidth

        ' DESCRIPTION
        AddTableLabel(rowPanel, description, x, descriptionWidth)
        x += descriptionWidth

        ' AMOUNT
        AddTableLabel(rowPanel, "₱" & amount.ToString("N2"),
                      x, amountWidth)
        x += amountWidth

        ' DATE
        AddTableLabel(rowPanel,
                      expenseDate.ToString("MM/dd/yyyy"),
                      x, dateWidth)

        x += dateWidth

        '====================================
        ' UPDATE BUTTON
        '====================================
        Dim btnUpdate As New Button With {
            .Text = "Update",
            .Location = New Point(x + 8, 7),
            .Size = New Size(75, 28),
            .BackColor = Color.WhiteSmoke,
            .ForeColor = Color.Black,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }

        btnUpdate.FlatAppearance.BorderColor = Color.LightGray

        '====================================
        ' DELETE BUTTON
        '====================================
        Dim btnDelete As New Button With {
            .Text = "Delete",
            .Location = New Point(x + 90, 7),
            .Size = New Size(75, 28),
            .BackColor = Color.WhiteSmoke,
            .ForeColor = Color.Black,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }

        btnDelete.FlatAppearance.BorderColor = Color.LightGray

        ' UPDATE EVENT
        AddHandler btnUpdate.Click,
            Sub(sender, e)
                UpdateExpense(id, category, description,
                              amount, expenseDate)
            End Sub

        ' DELETE EVENT
        AddHandler btnDelete.Click,
            Sub(sender, e)
                DeleteExpense(id)
            End Sub

        rowPanel.Controls.Add(btnUpdate)
        rowPanel.Controls.Add(btnDelete)

        flpExpenses.Controls.Add(rowPanel)

    End Sub


    '========================================
    ' TABLE LABEL
    '========================================
    Sub AddTableLabel(parent As Panel,
                      value As String,
                      x As Integer,
                      width As Integer,
                      Optional bold As Boolean = False)

        Dim lbl As New Label With {
            .Text = value,
            .Location = New Point(x + 8, 10),
            .Width = Math.Max(10, width - 15),
            .Height = 25,
            .AutoEllipsis = True,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Font = New Font("Arial", 9,
                If(bold, FontStyle.Bold, FontStyle.Regular)),
            .ForeColor = Color.Black
        }

        parent.Controls.Add(lbl)

    End Sub


    '========================================
    ' UPDATE EXPENSE
    '========================================

    Sub UpdateExpense(id As Integer,
                  oldCategory As String,
                  oldDescription As String,
                  oldAmount As Decimal,
                  oldDate As Date)

        Dim editForm As New Form With {
        .Text = "Update Expense",
        .Size = New Size(380, 390),
        .StartPosition = FormStartPosition.CenterScreen
    }

        ' CATEGORY
        Dim lblCategory As New Label With {
        .Text = "Category:",
        .Location = New Point(20, 25),
        .AutoSize = True
    }

        Dim cmbCategory As New ComboBox With {
        .Location = New Point(120, 20),
        .Width = 160,
        .DropDownStyle = ComboBoxStyle.DropDownList
    }

        cmbCategory.Items.AddRange({
        "Housing",
        "Transportation",
        "Grocery",
        "Entertainment",
        "Personal Care",
        "Miscellaneous"
    })

        cmbCategory.SelectedItem = oldCategory

        If cmbCategory.SelectedIndex = -1 Then
            cmbCategory.SelectedIndex = 0
        End If

        ' DESCRIPTION
        Dim lblDescription As New Label With {
        .Text = "Description:",
        .Location = New Point(20, 75),
        .AutoSize = True
    }

        Dim txtDescription As New TextBox With {
        .Text = oldDescription,
        .Location = New Point(120, 70),
        .Width = 200
    }

        ' AMOUNT
        Dim lblAmount As New Label With {
        .Text = "Amount:",
        .Location = New Point(20, 125),
        .AutoSize = True
    }

        Dim txtAmount As New TextBox With {
        .Text = oldAmount.ToString("0.00"),
        .Location = New Point(120, 120),
        .Width = 200
    }

        ' DATE
        Dim lblDate As New Label With {
        .Text = "Date:",
        .Location = New Point(20, 175),
        .AutoSize = True
    }

        Dim datePicker As New DateTimePicker With {
        .Location = New Point(120, 170),
        .Width = 200,
        .Format = DateTimePickerFormat.Short,
        .Value = oldDate
    }

        ' SAVE BUTTON
        Dim btnSave As New Button With {
        .Text = "Save",
        .Location = New Point(70, 240),
        .Size = New Size(100, 35)
    }

        ' CANCEL BUTTON
        Dim btnCancel As New Button With {
        .Text = "Cancel",
        .Location = New Point(190, 240),
        .Size = New Size(100, 35)
    }

        ' SAVE
        AddHandler btnSave.Click,
        Sub(sender, e)

            Dim amount As Decimal

            If Not Decimal.TryParse(txtAmount.Text, amount) Then
                MessageBox.Show("Invalid amount!")
                Return
            End If

            Try
                openCon()

                Dim sql As String =
                    "UPDATE expenses SET category=@category, " &
                    "description=@description, amount=@amount, " &
                    "expense_date=@date WHERE expense_id=@id"

                Using cmd As New MySqlCommand(sql, con)

                    cmd.Parameters.AddWithValue("@category", cmbCategory.Text)
                    cmd.Parameters.AddWithValue("@description", txtDescription.Text)
                    cmd.Parameters.AddWithValue("@amount", amount)
                    cmd.Parameters.AddWithValue("@date", datePicker.Value.Date)
                    cmd.Parameters.AddWithValue("@id", id)

                    cmd.ExecuteNonQuery()

                End Using

                MessageBox.Show("Expense Updated!")

                editForm.DialogResult = DialogResult.OK
                editForm.Close()

            Catch ex As Exception
                MessageBox.Show(ex.Message)

            Finally
                If con.State = ConnectionState.Open Then
                    con.Close()
                End If
            End Try

        End Sub

        ' CANCEL
        AddHandler btnCancel.Click,
        Sub(sender, e)
            editForm.Close()
        End Sub

        ' ADD CONTROLS
        editForm.Controls.AddRange({
        lblCategory, cmbCategory,
        lblDescription, txtDescription,
        lblAmount, txtAmount,
        lblDate, datePicker,
        btnSave, btnCancel
    })

        If editForm.ShowDialog() = DialogResult.OK Then
            LoadExpensesData()
        End If

    End Sub



    '========================================
    ' DELETE EXPENSE
    '========================================
    Sub DeleteExpense(id As Integer)

        Dim result As DialogResult

        result = MessageBox.Show(
            "Are you sure you want to delete this expense?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If result = DialogResult.No Then
            Return
        End If

        Try
            openCon()

            Using cmd As New MySqlCommand(
                "DELETE FROM expenses WHERE expense_id=@id", con)

                cmd.Parameters.AddWithValue("@id", id)

                cmd.ExecuteNonQuery()

            End Using

            ' CLOSE CONNECTION BEFORE REFRESH
            If con.State = ConnectionState.Open Then
                con.Close()
            End If

            MessageBox.Show(
                "Expense deleted successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            ' REFRESH TABLE
            LoadExpensesData()

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        Finally
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try

    End Sub


    '========================================
    ' FORM LOAD
    '========================================
    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' FLOWLAYOUTPANEL SETTINGS
        flpExpenses.FlowDirection = FlowDirection.TopDown
        flpExpenses.WrapContents = False
        flpExpenses.AutoScroll = True
        flpExpenses.BackColor = Color.White
        flpExpenses.Padding = New Padding(5)

        LoadExpensesData()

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
    ' BUTTON 3 - ADD EXPENSE
    '========================================
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Form4.Show()
        Me.Hide()

    End Sub


    '========================================
    ' BUTTON 6 - REPORT
    '========================================
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click

        Form6.Show()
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

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Form7.Show()
        Me.Hide()
    End Sub

    Private Sub Form5_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize

        If Me.WindowState <> FormWindowState.Minimized Then
            LoadExpensesData()
        End If

    End Sub

End Class
