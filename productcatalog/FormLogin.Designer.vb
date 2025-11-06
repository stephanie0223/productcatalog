<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormLogin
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
        Label3 = New Label()
        Label2 = New Label()
        txtPass = New TextBox()
        txtUser = New TextBox()
        Label1 = New Label()
        btnLogin = New Button()
        btnSignup = New Button()
        SuspendLayout()
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Arial", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(322, 57)
        Label3.Name = "Label3"
        Label3.Size = New Size(118, 40)
        Label3.TabIndex = 11
        Label3.Text = "Log In"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(240, 212)
        Label2.Name = "Label2"
        Label2.Size = New Size(82, 24)
        Label2.TabIndex = 10
        Label2.Text = "Password"
        ' 
        ' txtPass
        ' 
        txtPass.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPass.Location = New Point(240, 239)
        txtPass.Multiline = True
        txtPass.Name = "txtPass"
        txtPass.PasswordChar = "*"c
        txtPass.Size = New Size(264, 34)
        txtPass.TabIndex = 9
        txtPass.UseSystemPasswordChar = True
        ' 
        ' txtUser
        ' 
        txtUser.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtUser.Location = New Point(240, 177)
        txtUser.Multiline = True
        txtUser.Name = "txtUser"
        txtUser.PasswordChar = "*"c
        txtUser.Size = New Size(264, 34)
        txtUser.TabIndex = 8
        txtUser.UseSystemPasswordChar = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(240, 150)
        Label1.Name = "Label1"
        Label1.Size = New Size(86, 24)
        Label1.TabIndex = 7
        Label1.Text = "Username"
        ' 
        ' btnLogin
        ' 
        btnLogin.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnLogin.Location = New Point(240, 289)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(94, 43)
        btnLogin.TabIndex = 12
        btnLogin.Text = "Log in"
        btnLogin.UseVisualStyleBackColor = True
        ' 
        ' btnSignup
        ' 
        btnSignup.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSignup.Location = New Point(410, 289)
        btnSignup.Name = "btnSignup"
        btnSignup.Size = New Size(94, 43)
        btnSignup.TabIndex = 13
        btnSignup.Text = "Sign up"
        btnSignup.UseVisualStyleBackColor = True
        ' 
        ' FormLogin
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.GradientActiveCaption
        ClientSize = New Size(800, 450)
        Controls.Add(btnSignup)
        Controls.Add(btnLogin)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(txtPass)
        Controls.Add(txtUser)
        Controls.Add(Label1)
        Name = "FormLogin"
        Text = "FormLogin"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtPass As TextBox
    Friend WithEvents txtUser As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnLogin As Button
    Friend WithEvents btnSignup As Button
End Class
