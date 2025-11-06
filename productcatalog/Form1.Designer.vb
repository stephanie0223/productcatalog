Imports MySql.Data.MySqlClient

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnRegister = New Button()
        Label1 = New Label()
        txtUser = New TextBox()
        txtPass = New TextBox()
        Label2 = New Label()
        txtFull = New TextBox()
        Label3 = New Label()
        Label4 = New Label()
        txtEmail = New TextBox()
        Label5 = New Label()
        btnBack = New Button()
        SuspendLayout()
        ' 
        ' btnRegister
        ' 
        btnRegister.Font = New Font("Arial", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnRegister.Location = New Point(199, 350)
        btnRegister.Name = "btnRegister"
        btnRegister.Size = New Size(137, 42)
        btnRegister.TabIndex = 0
        btnRegister.Text = "Register"
        btnRegister.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(199, 93)
        Label1.Name = "Label1"
        Label1.Size = New Size(86, 24)
        Label1.TabIndex = 1
        Label1.Text = "Username"
        ' 
        ' txtUser
        ' 
        txtUser.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtUser.Location = New Point(199, 120)
        txtUser.Multiline = True
        txtUser.Name = "txtUser"
        txtUser.PasswordChar = "*"c
        txtUser.Size = New Size(448, 34)
        txtUser.TabIndex = 2
        txtUser.UseSystemPasswordChar = True
        ' 
        ' txtPass
        ' 
        txtPass.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPass.Location = New Point(199, 182)
        txtPass.Multiline = True
        txtPass.Name = "txtPass"
        txtPass.PasswordChar = "*"c
        txtPass.Size = New Size(448, 34)
        txtPass.TabIndex = 3
        txtPass.UseSystemPasswordChar = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(199, 155)
        Label2.Name = "Label2"
        Label2.Size = New Size(82, 24)
        Label2.TabIndex = 4
        Label2.Text = "Password"
        ' 
        ' txtFull
        ' 
        txtFull.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtFull.Location = New Point(199, 246)
        txtFull.Multiline = True
        txtFull.Name = "txtFull"
        txtFull.PasswordChar = "*"c
        txtFull.Size = New Size(448, 34)
        txtFull.TabIndex = 5
        txtFull.UseSystemPasswordChar = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(199, 219)
        Label3.Name = "Label3"
        Label3.Size = New Size(85, 24)
        Label3.TabIndex = 6
        Label3.Text = "Full Name"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(199, 283)
        Label4.Name = "Label4"
        Label4.Size = New Size(51, 24)
        Label4.TabIndex = 7
        Label4.Text = "Email"
        ' 
        ' txtEmail
        ' 
        txtEmail.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtEmail.Location = New Point(199, 310)
        txtEmail.Multiline = True
        txtEmail.Name = "txtEmail"
        txtEmail.PasswordChar = "*"c
        txtEmail.Size = New Size(448, 34)
        txtEmail.TabIndex = 8
        txtEmail.UseSystemPasswordChar = True
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Arial", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(319, 30)
        Label5.Name = "Label5"
        Label5.Size = New Size(194, 33)
        Label5.TabIndex = 9
        Label5.Text = "CREATE ACC"
        ' 
        ' btnBack
        ' 
        btnBack.Font = New Font("Arial", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnBack.Location = New Point(450, 350)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(197, 42)
        btnBack.TabIndex = 10
        btnBack.Text = "Go to Login"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.GradientActiveCaption
        ClientSize = New Size(800, 450)
        Controls.Add(btnBack)
        Controls.Add(Label5)
        Controls.Add(txtEmail)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(txtFull)
        Controls.Add(Label2)
        Controls.Add(txtPass)
        Controls.Add(txtUser)
        Controls.Add(Label1)
        Controls.Add(btnRegister)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnRegister As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtUser As TextBox
    Friend WithEvents txtPass As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtFull As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents btnBack As Button

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles txtPass.TextChanged

    End Sub
End Class
