
Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Drawing

Public Class Form3

    ' LOAD INCOME DATA
    Sub LoadIncomeData()

        Try
            openCon()

            Dim dt As New DataTable

            Using cmd As New MySqlCommand(
                "SELECT income_id, income_date, category, description, amount FROM income ORDER BY income_id DESC", con)

                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using

            End Using

            flpIncome.Controls.Clear()

            CreateTableHeader()

            For Each row As DataRow In dt.Rows
                CreateIncomeRow(row)
            Next

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        Finally
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try

    End Sub


    ' CREATE TABLE HEADER
    Sub CreateTableHeader()




        Dim tableWidth As Integer = GetTableWidth()

        Dim idWidth As Integer = CInt(tableWidth * 0.1)
        Dim dateWidth As Integer = CInt(tableWidth * 0.15)
        Dim categoryWidth As Integer = CInt(tableWidth * 0.17)
        Dim descriptionWidth As Integer = CInt(tableWidth * 0.22)
        Dim amountWidth As Integer = CInt(tableWidth * 0.14)

        Dim actionWidth As Integer = tableWidth -
    idWidth - dateWidth - categoryWidth -
    descriptionWidth - amountWidth



        Dim header As New Panel With {
            .Width = tableWidth,
            .Height = 42,
            .BackColor = Color.Gainsboro,
            .Margin = New Padding(0)
        }

        Dim x As Integer = 0

        AddTableLabel(header, "Income ID", x, idWidth, True)
        x += idWidth

        AddTableLabel(header, "Date", x, dateWidth, True)
        x += dateWidth

        AddTableLabel(header, "Category", x, categoryWidth, True)
        x += categoryWidth

        AddTableLabel(header, "Description", x, descriptionWidth, True)
        x += descriptionWidth

        AddTableLabel(header, "Amount", x, amountWidth, True)
        x += amountWidth

        AddTableLabel(header, "Actions", x, actionWidth, True)

        flpIncome.Controls.Add(header)

    End Sub


    ' GET TABLE WIDTH

    Function GetTableWidth() As Integer

        Return Math.Max(300,
        flpIncome.ClientSize.Width -
        SystemInformation.VerticalScrollBarWidth - 20)

    End Function


    ' CREATE INCOME ROW
    Sub CreateIncomeRow(row As DataRow)

        Dim id As Integer = Convert.ToInt32(row("income_id"))
        Dim category As String = row("category").ToString()
        Dim description As String = row("description").ToString()

        Dim amount As Decimal = 0

        If Not IsDBNull(row("amount")) Then
            amount = Convert.ToDecimal(row("amount"))
        End If

        Dim incomeDate As Date = Date.Today

        If Not IsDBNull(row("income_date")) Then
            incomeDate = Convert.ToDateTime(row("income_date"))
        End If

        Dim tableWidth As Integer = GetTableWidth()


        Dim idWidth As Integer = CInt(tableWidth * 0.1)
        Dim dateWidth As Integer = CInt(tableWidth * 0.15)
        Dim categoryWidth As Integer = CInt(tableWidth * 0.17)
        Dim descriptionWidth As Integer = CInt(tableWidth * 0.22)
        Dim amountWidth As Integer = CInt(tableWidth * 0.14)

        Dim actionWidth As Integer = tableWidth -
    idWidth - dateWidth - categoryWidth -
    descriptionWidth - amountWidth

        Dim rowPanel As New Panel With {
            .Width = tableWidth,
            .Height = 45,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle,
            .Margin = New Padding(0)
        }

        Dim x As Integer = 0

        AddTableLabel(rowPanel, id.ToString(), x, idWidth)
        x += idWidth

        AddTableLabel(rowPanel, incomeDate.ToString("MM/dd/yyyy"), x, dateWidth)
        x += dateWidth

        AddTableLabel(rowPanel, category, x, categoryWidth)
        x += categoryWidth

        AddTableLabel(rowPanel, description, x, descriptionWidth)
        x += descriptionWidth

        AddTableLabel(rowPanel, "₱" & amount.ToString("N2"), x, amountWidth)
        x += amountWidth



        '====================================
        ' ACTIONS
        '====================================

        Dim btnUpdate As New Button With {
            .Text = "Update",
            .Size = New Size(65, 28),
            .BackColor = Color.WhiteSmoke,
            .FlatStyle = FlatStyle.Flat
        }

        Dim btnDelete As New Button With {
            .Text = "Delete",
            .Size = New Size(65, 28),
            .BackColor = Color.WhiteSmoke,
            .FlatStyle = FlatStyle.Flat
        }

        Dim actionStart As Integer = x + 5

        btnUpdate.Location = New Point(actionStart, 7)
        btnDelete.Location = New Point(actionStart + 70, 7)

        btnUpdate.FlatAppearance.BorderColor = Color.LightGray
        btnDelete.FlatAppearance.BorderColor = Color.LightGray

        ' UPDATE EVENT - ONLY ONCE
        AddHandler btnUpdate.Click,
            Sub(sender, e)
                UpdateIncome(id, category, description, amount, incomeDate)
            End Sub

        ' DELETE EVENT - ONLY ONCE
        AddHandler btnDelete.Click,
            Sub(sender, e)
                DeleteIncome(id)
            End Sub

        ' ADD BUTTONS - ONLY ONCE
        rowPanel.Controls.Add(btnUpdate)
        rowPanel.Controls.Add(btnDelete)

        flpIncome.Controls.Add(rowPanel)


    End Sub


    ' TABLE LABEL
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


    ' UPDATE INCOME
    Sub UpdateIncome(id As Integer,
                     oldCategory As String,
                     oldDescription As String,
                     oldAmount As Decimal,
                     oldDate As Date)

        Dim editForm As New Form With {
            .Text = "Update Income",
            .Size = New Size(380, 390),
            .StartPosition = FormStartPosition.CenterParent,
            .FormBorderStyle = FormBorderStyle.FixedDialog,
            .MaximizeBox = False,
            .MinimizeBox = False
        }

        ' CATEGORY
        Dim lblCategory As New Label With {
            .Text = "Category:",
            .Location = New Point(20, 25),
            .AutoSize = True
        }

        Dim cmbCategory As New ComboBox With {
            .Location = New Point(120, 20),
            .Width = 200,
            .DropDownStyle = ComboBoxStyle.DropDownList
        }

        cmbCategory.Items.AddRange({
            "Salary",
            "Business",
            "Allowance",
            "Investment",
            "Gift",
            "Other"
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

        ' SAVE CHANGES
        AddHandler btnSave.Click,
            Sub(sender, e)

                Dim newAmount As Decimal

                If cmbCategory.SelectedIndex = -1 Then
                    MessageBox.Show("Please select a category.")
                    Return
                End If

                If Not Decimal.TryParse(txtAmount.Text, newAmount) OrElse newAmount < 0 Then
                    MessageBox.Show("Invalid amount!")
                    Return
                End If

                Try
                    openCon()

                    Dim sql As String =
                        "UPDATE income SET category=@category, " &
                        "description=@description, amount=@amount, " &
                        "income_date=@date WHERE income_id=@id"

                    Using cmd As New MySqlCommand(sql, con)

                        cmd.Parameters.AddWithValue("@category", cmbCategory.Text)
                        cmd.Parameters.AddWithValue("@description", txtDescription.Text)
                        cmd.Parameters.AddWithValue("@amount", newAmount)
                        cmd.Parameters.AddWithValue("@date", datePicker.Value.Date)
                        cmd.Parameters.AddWithValue("@id", id)

                        cmd.ExecuteNonQuery()

                    End Using

                    MessageBox.Show("Income Updated!")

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

        editForm.Controls.AddRange({
            lblCategory, cmbCategory,
            lblDescription, txtDescription,
            lblAmount, txtAmount,
            lblDate, datePicker,
            btnSave, btnCancel
        })

        If editForm.ShowDialog(Me) = DialogResult.OK Then
            LoadIncomeData()
        End If

    End Sub


    ' DELETE INCOME
    Sub DeleteIncome(id As Integer)

        If MessageBox.Show(
            "Are you sure you want to delete this income?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) = DialogResult.Yes Then

            Try
                openCon()

                Using cmd As New MySqlCommand(
                    "DELETE FROM income WHERE income_id=@id", con)

                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.ExecuteNonQuery()

                End Using

                MessageBox.Show("Income Deleted!")

            Catch ex As Exception
                MessageBox.Show(ex.Message)

            Finally
                If con.State = ConnectionState.Open Then
                    con.Close()
                End If
            End Try

            LoadIncomeData()

        End If

    End Sub


    ' FORM LOAD

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        flpIncome.FlowDirection = FlowDirection.TopDown
        flpIncome.WrapContents = False
        flpIncome.AutoScroll = True
        flpIncome.BackColor = Color.White
        flpIncome.Padding = New Padding(5)

        LoadIncomeData()

        flpIncome.AutoScrollPosition = New Point(0, 0)

    End Sub


    ' DASHBOARD
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Form2.Show()
        Me.Hide()

    End Sub


    ' INCOME
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

    End Sub


    ' EXPENSE
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Form5.Show()
        Me.Hide()

    End Sub


    ' ADD INCOME
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click

        Form4.Show()
        Me.Hide()

    End Sub


    ' LOGOUT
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


    Private Sub Form3_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize

        If Me.WindowState <> FormWindowState.Minimized Then
            LoadIncomeData()
        End If

    End Sub



    ' REFRESH INCOME WHEN FORM BECOMES ACTIVE
    Private Sub Form3_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated

        LoadIncomeData()

    End Sub

End Class
