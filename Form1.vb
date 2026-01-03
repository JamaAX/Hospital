Imports System.Data.SqlClient

Public Class Form1
    Dim Id As Integer
    Private connectionString As String = "Data Source=ABDULAHI-PC\SQLEXPRESS;Initial Catalog=school;Integrated Security=True;Encrypt=False;TrustServerCertificate=True"


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ReadData()   ' Load table when form opens
    End Sub

    Private Sub saveBtn_Click(sender As Object, e As EventArgs) Handles saveBtn.Click
        Using connection As New SqlConnection(connectionString)

            connection.Open()

            ' Use parameters (prevents SQL injection & crashes)
            Dim cmd As New SqlCommand("INSERT INTO students (name, gender, age) VALUES (@name, @gender, @age)", connection)
            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@gender", txtGender.Text)
            cmd.Parameters.AddWithValue("@age", txtAge.Text)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Saved successfully")
        End Using

        ReadData()   ' Refresh table after saving
    End Sub


    Private Sub resetBtn_Click(sender As Object, e As EventArgs) Handles resetBtn.Click
        txtId.Clear()
        txtName.Clear()
        txtGender.Clear()
        txtAge.Clear()
    End Sub


    Private Sub ReadData()
        Using connection As New SqlConnection(connectionString)

            Try
                connection.Open()

                Dim readCmd As New SqlCommand("SELECT * FROM students", connection)
                Dim reader As SqlDataReader = readCmd.ExecuteReader()

                Dim table As New DataTable()
                table.Load(reader)

                PatientTable.DataSource = table

            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            End Try

        End Using
    End Sub

    Private Sub PatientTable_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles PatientTable.CellContentClick
        Dim index As Integer
        index = e.RowIndex
        Id = index
        Dim selectedRow As DataGridViewRow
        selectedRow = PatientTable.Rows(index)
        txtId.Text = selectedRow.Cells(0).Value.ToString()
        txtName.Text = selectedRow.Cells(1).Value.ToString()
        txtGender.Text = selectedRow.Cells(2).Value.ToString()
        txtAge.Text = selectedRow.Cells(3).Value.ToString()
    End Sub

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        Using connection As New SqlConnection(connectionString)
            Try
                connection.Open()
                Dim delCmd As New SqlCommand("delete from students where id=@id", connection)
                delCmd.Parameters.AddWithValue("@id", txtId.Text)
                delCmd.ExecuteNonQuery()

                MessageBox.Show("Deleted successfully")
            Catch ex As Exception

            End Try
        End Using
    End Sub
End Class
