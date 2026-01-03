Imports System.Data.SqlClient

Public Class Login
    Dim conn As New SqlConnection("Data Source=JASOUR\SQLEXPRESS;Initial Catalog=School;Integrated Security=True;Encrypt=True;TrustServerCertificate=True")
    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.PasswordChar = "*"
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        conn.Open()
        Dim cmd As New SqlCommand("SELECT * FROM users WHERE username = '" & txtUsername.Text & "' and password = '" & txtPassword.Text & "'and role = '" & cmbRole.SelectedItem & "'", conn)

        Dim sda As New SqlDataAdapter(cmd)

        Dim dt As New DataTable

        sda.Fill(dt)

        If (dt.Rows.Count > 0) Then
            If (cmbRole.SelectedItem = "Admin") Then
                Me.Hide()
                Admin.Show()
            Else
                Me.Hide()
                Sellerdashboard.Show()
            End If
        Else
            MessageBox.Show("Incorrect username or password")
        End If
        conn.Close()
    End Sub
End Class