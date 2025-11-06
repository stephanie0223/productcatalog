<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDashboard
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
        lblWelcome = New Label()
        btnProducts = New Button()
        btnLogout = New Button()
        SuspendLayout()
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Arial Narrow", 24F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblWelcome.Location = New Point(231, 123)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(199, 46)
        lblWelcome.TabIndex = 0
        lblWelcome.Text = "WELCOME "
        ' 
        ' btnProducts
        ' 
        btnProducts.Font = New Font("Arial", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnProducts.Location = New Point(290, 184)
        btnProducts.Name = "btnProducts"
        btnProducts.Size = New Size(204, 49)
        btnProducts.TabIndex = 1
        btnProducts.Text = "Manage Products"
        btnProducts.UseVisualStyleBackColor = True
        ' 
        ' btnLogout
        ' 
        btnLogout.Font = New Font("Arial", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnLogout.Location = New Point(324, 251)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(124, 46)
        btnLogout.TabIndex = 2
        btnLogout.Text = "Log out"
        btnLogout.UseVisualStyleBackColor = True
        ' 
        ' FormDashboard
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaption
        ClientSize = New Size(800, 450)
        Controls.Add(btnLogout)
        Controls.Add(btnProducts)
        Controls.Add(lblWelcome)
        Name = "FormDashboard"
        Text = "FormDashboard"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblWelcome As Label
    Friend WithEvents btnProducts As Button
    Friend WithEvents btnLogout As Button
End Class
