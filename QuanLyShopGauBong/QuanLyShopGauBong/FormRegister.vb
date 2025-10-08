
Imports System.Data.SqlClient

Public Class FormRegister
    Private connectionString As String = ("Server=ADMIN\SQLEXPRESS;Database=QuanLyGauBong;Integrated Security=True;")

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Dim cmd As New SqlCommand("INSERT INTO Users (Username, Password) VALUES (@u, @p)", conn)
            cmd.Parameters.AddWithValue("@u", txtUsername.Text)
            cmd.Parameters.AddWithValue("@p", txtPassword.Text)
            Try
                cmd.ExecuteNonQuery()
                MessageBox.Show("Đăng ký thành công!")
                Dim f As New FormLogin()
                f.Show()
                Me.Hide()
            Catch ex As Exception
                MessageBox.Show("Tên đăng nhập đã tồn tại!")
            End Try
        End Using
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Dim f As New FormLogin()
        f.Show()
        Me.Hide()
    End Sub

    Private Sub FormRegister_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
