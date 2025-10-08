
Imports System.Data.SqlClient

Public Class FormLogin
    Private connectionString As String = ("Server=ADMIN\SQLEXPRESS;Database=QuanLyGauBong;Integrated Security=True;")

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim cmd As New SqlCommand("SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p", conn)
                cmd.Parameters.AddWithValue("@u", txtUsername.Text)
                cmd.Parameters.AddWithValue("@p", txtPassword.Text)
                If Convert.ToInt32(cmd.ExecuteScalar()) > 0 Then
                    MessageBox.Show("Đăng nhập thành công!")
                    Dim f As New FormMain()
                    f.Show()
                    Me.Hide()
                Else
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu")
                End If
            End Using
        End Sub

        Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
            Dim f As New FormRegister()
            f.Show()
            Me.Hide()
        End Sub

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class


