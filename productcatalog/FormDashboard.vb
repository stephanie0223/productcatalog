Public Class FormDashboard
    Private Sub btnProducts_Click(sender As Object, e As EventArgs) Handles btnProducts.Click
        FormProduct.Show()
        Me.Hide()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Me.Hide()
        FormLogin.Show()
    End Sub
End Class
