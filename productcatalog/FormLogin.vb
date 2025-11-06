Imports MySql.Data.MySqlClient

Public Class FormLogin
    Dim conn As New MySqlConnection("server=127.0.0.1;userid=root;password=;database=product_catalog")

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            conn.Open()
            Dim query As String = "SELECT * FROM users WHERE username=@u AND password=@p"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@u", txtUser.Text)
            cmd.Parameters.AddWithValue("@p", txtPass.Text)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()
            If reader.HasRows Then
                MessageBox.Show("Login successful!", "Welcome")
                conn.Close()
                Me.Hide()
                FormDashboard.lblWelcome.Text = "Welcome, " & txtUser.Text
                FormDashboard.Show()
            Else
                MessageBox.Show("Invalid username or password!", "Error")
            End If
            conn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSignup_Click(sender As Object, e As EventArgs) Handles btnSignup.Click
        Me.Hide()
        Form1.Show()
    End Sub
End Class
