Imports MySql.Data.MySqlClient
Imports System.IO

Public Class FormProduct
    Dim conn As New MySqlConnection("server=127.0.0.1;userid=root;password=;database=product_catalog")
    Dim cmd As MySqlCommand
    Dim adapter As MySqlDataAdapter
    Dim dt As DataTable

    Private Sub FormProduct_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' ✅ Use BackgroundImage and make it stretch
        picProduct.BackgroundImageLayout = ImageLayout.Stretch
        LoadData()
    End Sub

    Private Sub LoadData()
        Try
            conn.Open()
            adapter = New MySqlDataAdapter("SELECT * FROM products", conn)
            dt = New DataTable()
            adapter.Fill(dt)
            dgvProducts.DataSource = dt
            conn.Close()

            If dgvProducts.Columns.Contains("id") Then
                dgvProducts.Columns("id").Visible = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Dim Openfile As New OpenFileDialog()
        Openfile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
        If Openfile.ShowDialog() = DialogResult.OK Then
            ' ✅ Use BackgroundImage instead of Image
            picProduct.BackgroundImage = Image.FromFile(Openfile.FileName)
            picProduct.Tag = Openfile.FileName
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            Dim imgFileName As String = ""
            If picProduct.Tag IsNot Nothing Then
                Dim folder As String = Application.StartupPath & "\images\"
                If Not Directory.Exists(folder) Then Directory.CreateDirectory(folder)

                imgFileName = Path.GetFileName(picProduct.Tag)
                Dim imgPath As String = Path.Combine(folder, imgFileName)
                File.Copy(picProduct.Tag, imgPath, True)
            End If

            conn.Open()
            Dim query As String = "INSERT INTO products (sku, name, description, price, quantity, image) VALUES (@sku, @name, @desc, @price, @qty, @img)"
            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@sku", txtSKU.Text)
            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@desc", txtDesc.Text)
            cmd.Parameters.AddWithValue("@price", txtPrice.Text)
            cmd.Parameters.AddWithValue("@qty", txtQty.Text)
            cmd.Parameters.AddWithValue("@img", imgFileName)
            cmd.ExecuteNonQuery()
            conn.Close()

            MessageBox.Show("✅ Product added successfully!")
            ClearFields()
            LoadData()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If dgvProducts.CurrentRow Is Nothing Then
                MessageBox.Show("Please select a product first.")
                Exit Sub
            End If

            Dim id As Integer = Convert.ToInt32(dgvProducts.CurrentRow.Cells("id").Value)
            Dim imgFileName As String = dgvProducts.CurrentRow.Cells("image").Value.ToString()

            If picProduct.Tag IsNot Nothing Then
                Dim folder As String = Application.StartupPath & "\images\"
                If Not Directory.Exists(folder) Then Directory.CreateDirectory(folder)

                imgFileName = Path.GetFileName(picProduct.Tag)
                Dim imgPath As String = Path.Combine(folder, imgFileName)
                File.Copy(picProduct.Tag, imgPath, True)
            End If

            conn.Open()
            Dim query As String = "UPDATE products SET sku=@sku, name=@name, description=@desc, price=@price, quantity=@qty, image=@img WHERE id=@id"
            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@sku", txtSKU.Text)
            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@desc", txtDesc.Text)
            cmd.Parameters.AddWithValue("@price", txtPrice.Text)
            cmd.Parameters.AddWithValue("@qty", txtQty.Text)
            cmd.Parameters.AddWithValue("@img", imgFileName)
            cmd.Parameters.AddWithValue("@id", id)
            cmd.ExecuteNonQuery()
            conn.Close()

            MessageBox.Show("✅ Product updated successfully!")
            ClearFields()
            LoadData()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If dgvProducts.CurrentRow Is Nothing Then
                MessageBox.Show("Please select a product first.")
                Exit Sub
            End If

            Dim id As Integer = Convert.ToInt32(dgvProducts.CurrentRow.Cells("id").Value)
            Dim result = MessageBox.Show("Are you sure you want to delete this product?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If result = DialogResult.No Then Exit Sub

            conn.Open()
            Dim query As String = "DELETE FROM products WHERE id=@id"
            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", id)
            cmd.ExecuteNonQuery()
            conn.Close()

            MessageBox.Show("🗑️ Product deleted successfully!")
            ClearFields()
            LoadData()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub dgvProducts_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProducts.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvProducts.Rows(e.RowIndex)
            txtSKU.Text = row.Cells("sku").Value.ToString()
            txtName.Text = row.Cells("name").Value.ToString()
            txtDesc.Text = row.Cells("description").Value.ToString()
            txtPrice.Text = row.Cells("price").Value.ToString()
            txtQty.Text = row.Cells("quantity").Value.ToString()

            Dim folder As String = Application.StartupPath & "\images\"
            Dim fileName As String = row.Cells("image").Value.ToString()
            Dim imgPath As String = Path.Combine(folder, fileName)

            If File.Exists(imgPath) Then
                Try
                    Dim imgBytes() As Byte = File.ReadAllBytes(imgPath)
                    Using ms As New MemoryStream(imgBytes)
                        picProduct.BackgroundImage = Image.FromStream(ms)
                    End Using
                    picProduct.Tag = imgPath
                Catch
                    picProduct.BackgroundImage = Nothing
                    picProduct.Tag = Nothing
                End Try
            Else
                picProduct.BackgroundImage = Nothing
                picProduct.Tag = Nothing
            End If
        End If
    End Sub

    Private Sub ClearFields()
        txtSKU.Clear()
        txtName.Clear()
        txtDesc.Clear()
        txtPrice.Clear()
        txtQty.Clear()
        picProduct.BackgroundImage = Nothing
        picProduct.Tag = Nothing
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Hide()
        FormDashboard.Show()
    End Sub
End Class
