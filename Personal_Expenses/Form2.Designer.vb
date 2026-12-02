<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblTotalExpenses = New System.Windows.Forms.Label()
        Me.total = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lblTotalIncome = New System.Windows.Forms.Label()
        Me.totalIncome = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.lblTransaction = New System.Windows.Forms.Label()
        Me.lblTransactionCount = New System.Windows.Forms.Label()
        Me.transaction = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.BackColor = System.Drawing.Color.Honeydew
        Me.Label1.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(214, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(778, 81)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Dashboard"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(11, 43)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(178, 38)
        Me.Button1.TabIndex = 1
        Me.Button1.Text = "Dashboard"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(11, 116)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(180, 36)
        Me.Button2.TabIndex = 2
        Me.Button2.Text = "Income"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(11, 214)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(180, 34)
        Me.Button3.TabIndex = 3
        Me.Button3.Text = "Expenses"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(11, 315)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(180, 39)
        Me.Button4.TabIndex = 4
        Me.Button4.Text = "Transaction"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.Location = New System.Drawing.Point(11, 537)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(97, 47)
        Me.Button5.TabIndex = 5
        Me.Button5.Text = "Logout"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.DarkSlateGray
        Me.Panel1.Controls.Add(Me.Button1)
        Me.Panel1.Controls.Add(Me.Button5)
        Me.Panel1.Controls.Add(Me.Button2)
        Me.Panel1.Controls.Add(Me.Button4)
        Me.Panel1.Controls.Add(Me.Button3)
        Me.Panel1.Location = New System.Drawing.Point(1, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(218, 593)
        Me.Panel1.TabIndex = 6
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.lblTotalExpenses)
        Me.Panel2.Controls.Add(Me.total)
        Me.Panel2.Font = New System.Drawing.Font("Arial Narrow", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel2.Location = New System.Drawing.Point(504, 148)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(209, 117)
        Me.Panel2.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(23, 84)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(100, 22)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "All Expenses"
        '
        'lblTotalExpenses
        '
        Me.lblTotalExpenses.AutoSize = True
        Me.lblTotalExpenses.Location = New System.Drawing.Point(35, 49)
        Me.lblTotalExpenses.Name = "lblTotalExpenses"
        Me.lblTotalExpenses.Size = New System.Drawing.Size(18, 22)
        Me.lblTotalExpenses.TabIndex = 1
        Me.lblTotalExpenses.Text = "0"
        '
        'total
        '
        Me.total.AutoSize = True
        Me.total.Location = New System.Drawing.Point(4, 18)
        Me.total.Name = "total"
        Me.total.Size = New System.Drawing.Size(116, 22)
        Me.total.TabIndex = 0
        Me.total.Text = "Total Expenses"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Label6)
        Me.Panel3.Controls.Add(Me.lblTotalIncome)
        Me.Panel3.Controls.Add(Me.totalIncome)
        Me.Panel3.Font = New System.Drawing.Font("Arial Narrow", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel3.Location = New System.Drawing.Point(264, 148)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(207, 117)
        Me.Panel3.TabIndex = 8
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(22, 84)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(83, 22)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "All Income"
        '
        'lblTotalIncome
        '
        Me.lblTotalIncome.AutoSize = True
        Me.lblTotalIncome.Location = New System.Drawing.Point(19, 48)
        Me.lblTotalIncome.Name = "lblTotalIncome"
        Me.lblTotalIncome.Size = New System.Drawing.Size(18, 22)
        Me.lblTotalIncome.TabIndex = 1
        Me.lblTotalIncome.Text = "0"
        '
        'totalIncome
        '
        Me.totalIncome.AutoSize = True
        Me.totalIncome.Location = New System.Drawing.Point(4, 18)
        Me.totalIncome.Name = "totalIncome"
        Me.totalIncome.Size = New System.Drawing.Size(99, 22)
        Me.totalIncome.TabIndex = 0
        Me.totalIncome.Text = "Total Income"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.lblTransaction)
        Me.Panel4.Controls.Add(Me.lblTransactionCount)
        Me.Panel4.Controls.Add(Me.transaction)
        Me.Panel4.Font = New System.Drawing.Font("Arial Narrow", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel4.Location = New System.Drawing.Point(748, 148)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(205, 117)
        Me.Panel4.TabIndex = 9
        '
        'lblTransaction
        '
        Me.lblTransaction.AutoSize = True
        Me.lblTransaction.Location = New System.Drawing.Point(25, 83)
        Me.lblTransaction.Name = "lblTransaction"
        Me.lblTransaction.Size = New System.Drawing.Size(69, 22)
        Me.lblTransaction.TabIndex = 2
        Me.lblTransaction.Text = "Records"
        '
        'lblTransactionCount
        '
        Me.lblTransactionCount.AutoSize = True
        Me.lblTransactionCount.Location = New System.Drawing.Point(22, 48)
        Me.lblTransactionCount.Name = "lblTransactionCount"
        Me.lblTransactionCount.Size = New System.Drawing.Size(18, 22)
        Me.lblTransactionCount.TabIndex = 1
        Me.lblTransactionCount.Text = "0"
        '
        'transaction
        '
        Me.transaction.AutoSize = True
        Me.transaction.Location = New System.Drawing.Point(4, 18)
        Me.transaction.Name = "transaction"
        Me.transaction.Size = New System.Drawing.Size(93, 22)
        Me.transaction.TabIndex = 0
        Me.transaction.Text = "Transaction"
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Teal
        Me.ClientSize = New System.Drawing.Size(986, 596)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form2"
        Me.Text = "Form2"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents total As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents totalIncome As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents transaction As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents lblTotalExpenses As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblTotalIncome As Label
    Friend WithEvents lblTransaction As Label
    Friend WithEvents lblTransactionCount As Label
End Class
