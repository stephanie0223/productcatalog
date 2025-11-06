Imports MySql.Data.MySqlClient

Public Class Form1
    Dim conn As New MySqlConnection("server=127.0.0.1;userid=root;password=;database=product_catalog")

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Try
            conn.Open()
            Dim query As String = "INSERT INTO users (username, password, fullname, email) VALUES (@u, @p, @f, @e)"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@u", txtUser.Text)
            cmd.Parameters.AddWithValue("@p", txtPass.Text)
            cmd.Parameters.AddWithValue("@f", txtFull.Text)
            cmd.Parameters.AddWithValue("@e", txtEmail.Text)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Account created successfully!", "Success")
            conn.Close()
            Me.Hide()
            FormLogin.Show()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Hide()
        FormLogin.Show()
    End Sub
End Class
