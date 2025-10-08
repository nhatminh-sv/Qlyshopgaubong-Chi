
Imports System.Data.SqlClient

Public Class FormMain
    Private connectionString As String = ("Server=ADMIN\SQLEXPRESS;Database=QuanLyGauBong;Integrated Security=True;")

    Private Sub FormMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            LoadProducts()
            LoadCategories()
        End Sub

        Private Sub LoadProducts()
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim da As New SqlDataAdapter("SELECT * FROM Products", conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                dgvProducts.DataSource = dt

                ' Load vào combobox để sửa/xoá
                cboProducts.DisplayMember = "ProductName"
                cboProducts.ValueMember = "ProductID"
                cboProducts.DataSource = dt
            End Using
        End Sub

        Private Sub LoadCategories()
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim da As New SqlDataAdapter("SELECT * FROM Categories", conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                cboCategory.DisplayMember = "CategoryName"
                cboCategory.ValueMember = "CategoryID"
                cboCategory.DataSource = dt
            End Using
        End Sub

        Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim cmd As New SqlCommand("INSERT INTO Products (ProductName, CategoryID, Price) VALUES (@n, @c, @p)", conn)
                cmd.Parameters.AddWithValue("@n", txtName.Text)
                cmd.Parameters.AddWithValue("@c", cboCategory.SelectedValue)
                cmd.Parameters.AddWithValue("@p", Decimal.Parse(txtPrice.Text))
                cmd.ExecuteNonQuery()
            End Using
            LoadProducts()
        End Sub

        Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim cmd As New SqlCommand("UPDATE Products SET ProductName=@n, CategoryID=@c, Price=@p WHERE ProductID=@id", conn)
                cmd.Parameters.AddWithValue("@id", cboProducts.SelectedValue)
                cmd.Parameters.AddWithValue("@n", txtName.Text)
                cmd.Parameters.AddWithValue("@c", cboCategory.SelectedValue)
                cmd.Parameters.AddWithValue("@p", Decimal.Parse(txtPrice.Text))
                cmd.ExecuteNonQuery()
            End Using
            LoadProducts()
        End Sub

        Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim cmd As New SqlCommand("DELETE FROM Products WHERE ProductID=@id", conn)
                cmd.Parameters.AddWithValue("@id", cboProducts.SelectedValue)
                cmd.ExecuteNonQuery()
            End Using
            LoadProducts()
        End Sub

        Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            LoadProducts()
        End Sub
    End Class

