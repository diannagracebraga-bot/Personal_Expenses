<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form7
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
        Me.FileSystemWatcher6 = New System.IO.FileSystemWatcher()
        Me.FileSystemWatcher5 = New System.IO.FileSystemWatcher()
        Me.FileSystemWatcher4 = New System.IO.FileSystemWatcher()
        Me.FileSystemWatcher3 = New System.IO.FileSystemWatcher()
        Me.FileSystemWatcher2 = New System.IO.FileSystemWatcher()
        Me.FileSystemWatcher1 = New System.IO.FileSystemWatcher()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgvTransactionLogs = New System.Windows.Forms.DataGridView()
        CType(Me.FileSystemWatcher6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FileSystemWatcher5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FileSystemWatcher4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FileSystemWatcher3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FileSystemWatcher2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FileSystemWatcher1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.dgvTransactionLogs, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'FileSystemWatcher6
        '
        Me.FileSystemWatcher6.EnableRaisingEvents = True
        Me.FileSystemWatcher6.SynchronizingObject = Me
        '
        'FileSystemWatcher5
        '
        Me.FileSystemWatcher5.EnableRaisingEvents = True
        Me.FileSystemWatcher5.SynchronizingObject = Me
        '
        'FileSystemWatcher4
        '
        Me.FileSystemWatcher4.EnableRaisingEvents = True
        Me.FileSystemWatcher4.SynchronizingObject = Me
        '
        'FileSystemWatcher3
        '
        Me.FileSystemWatcher3.EnableRaisingEvents = True
        Me.FileSystemWatcher3.SynchronizingObject = Me
        '
        'FileSystemWatcher2
        '
        Me.FileSystemWatcher2.EnableRaisingEvents = True
        Me.FileSystemWatcher2.SynchronizingObject = Me
        '
        'FileSystemWatcher1
        '
        Me.FileSystemWatcher1.EnableRaisingEvents = True
        Me.FileSystemWatcher1.SynchronizingObject = Me
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(94, 231)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(86, 34)
        Me.Button3.TabIndex = 3
        Me.Button3.Text = "Expenses"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(77, 323)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(121, 34)
        Me.Button4.TabIndex = 4
        Me.Button4.Text = "Transaction"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(94, 130)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(86, 41)
        Me.Button2.TabIndex = 2
        Me.Button2.Text = "Income"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button5.Location = New System.Drawing.Point(12, 545)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(91, 35)
        Me.Button5.TabIndex = 5
        Me.Button5.Text = "Logout"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(94, 50)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(86, 37)
        Me.Button1.TabIndex = 1
        Me.Button1.Text = "Dashboard"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Button1)
        Me.Panel1.Controls.Add(Me.Button5)
        Me.Panel1.Controls.Add(Me.Button2)
        Me.Panel1.Controls.Add(Me.Button4)
        Me.Panel1.Controls.Add(Me.Button3)
        Me.Panel1.Location = New System.Drawing.Point(6, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(218, 593)
        Me.Panel1.TabIndex = 15
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.Label1.Location = New System.Drawing.Point(281, 25)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(600, 98)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "Transaction Logs"
        '
        'dgvTransactionLogs
        '
        Me.dgvTransactionLogs.AllowUserToAddRows = False
        Me.dgvTransactionLogs.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvTransactionLogs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvTransactionLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTransactionLogs.Location = New System.Drawing.Point(266, 186)
        Me.dgvTransactionLogs.Name = "dgvTransactionLogs"
        Me.dgvTransactionLogs.ReadOnly = True
        Me.dgvTransactionLogs.RowHeadersWidth = 51
        Me.dgvTransactionLogs.RowTemplate.Height = 24
        Me.dgvTransactionLogs.Size = New System.Drawing.Size(745, 369)
        Me.dgvTransactionLogs.TabIndex = 16
        '
        'Form7
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1095, 601)
        Me.Controls.Add(Me.dgvTransactionLogs)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "Form7"
        Me.Text = "Form7"
        CType(Me.FileSystemWatcher6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FileSystemWatcher5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FileSystemWatcher4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FileSystemWatcher3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FileSystemWatcher2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FileSystemWatcher1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.dgvTransactionLogs, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents FileSystemWatcher6 As IO.FileSystemWatcher
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button1 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents FileSystemWatcher5 As IO.FileSystemWatcher
    Friend WithEvents FileSystemWatcher4 As IO.FileSystemWatcher
    Friend WithEvents FileSystemWatcher3 As IO.FileSystemWatcher
    Friend WithEvents FileSystemWatcher2 As IO.FileSystemWatcher
    Friend WithEvents FileSystemWatcher1 As IO.FileSystemWatcher
    Friend WithEvents dgvTransactionLogs As DataGridView
End Class
