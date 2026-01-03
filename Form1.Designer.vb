<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label3 = New Label()
        Label1 = New Label()
        Label2 = New Label()
        Label4 = New Label()
        txtId = New TextBox()
        txtName = New TextBox()
        txtGender = New TextBox()
        txtAge = New TextBox()
        saveBtn = New Button()
        updateBtn = New Button()
        resetBtn = New Button()
        PatientTable = New DataGridView()
        btnDel = New Button()
        CType(PatientTable, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.Silver
        Label3.Location = New Point(21, 57)
        Label3.Name = "Label3"
        Label3.Size = New Size(166, 41)
        Label3.TabIndex = 2
        Label3.Text = "Student Id"
        Label3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Silver
        Label1.Location = New Point(21, 198)
        Label1.Name = "Label1"
        Label1.Size = New Size(166, 41)
        Label1.TabIndex = 3
        Label1.Text = "Gender"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.Silver
        Label2.Location = New Point(21, 127)
        Label2.Name = "Label2"
        Label2.Size = New Size(166, 41)
        Label2.TabIndex = 4
        Label2.Text = "Student name"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.Silver
        Label4.Location = New Point(21, 270)
        Label4.Name = "Label4"
        Label4.Size = New Size(166, 41)
        Label4.TabIndex = 5
        Label4.Text = "Age"
        Label4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtId
        ' 
        txtId.Location = New Point(258, 54)
        txtId.Multiline = True
        txtId.Name = "txtId"
        txtId.Size = New Size(212, 41)
        txtId.TabIndex = 6
        ' 
        ' txtName
        ' 
        txtName.Location = New Point(258, 127)
        txtName.Multiline = True
        txtName.Name = "txtName"
        txtName.Size = New Size(212, 41)
        txtName.TabIndex = 7
        ' 
        ' txtGender
        ' 
        txtGender.Location = New Point(258, 198)
        txtGender.Multiline = True
        txtGender.Name = "txtGender"
        txtGender.Size = New Size(212, 41)
        txtGender.TabIndex = 8
        ' 
        ' txtAge
        ' 
        txtAge.Location = New Point(258, 267)
        txtAge.Multiline = True
        txtAge.Name = "txtAge"
        txtAge.Size = New Size(212, 41)
        txtAge.TabIndex = 9
        ' 
        ' saveBtn
        ' 
        saveBtn.BackColor = Color.Silver
        saveBtn.Location = New Point(207, 405)
        saveBtn.Name = "saveBtn"
        saveBtn.Size = New Size(75, 23)
        saveBtn.TabIndex = 10
        saveBtn.Text = "Save"
        saveBtn.UseVisualStyleBackColor = False
        ' 
        ' updateBtn
        ' 
        updateBtn.BackColor = Color.Silver
        updateBtn.Location = New Point(207, 365)
        updateBtn.Name = "updateBtn"
        updateBtn.Size = New Size(75, 23)
        updateBtn.TabIndex = 11
        updateBtn.Text = "Update"
        updateBtn.UseVisualStyleBackColor = False
        ' 
        ' resetBtn
        ' 
        resetBtn.BackColor = Color.Silver
        resetBtn.Location = New Point(424, 365)
        resetBtn.Name = "resetBtn"
        resetBtn.Size = New Size(75, 23)
        resetBtn.TabIndex = 12
        resetBtn.Text = "Reset"
        resetBtn.UseVisualStyleBackColor = False
        ' 
        ' PatientTable
        ' 
        PatientTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        PatientTable.Location = New Point(507, 57)
        PatientTable.Name = "PatientTable"
        PatientTable.Size = New Size(443, 264)
        PatientTable.TabIndex = 13
        ' 
        ' btnDel
        ' 
        btnDel.BackColor = Color.Silver
        btnDel.Location = New Point(424, 405)
        btnDel.Name = "btnDel"
        btnDel.Size = New Size(75, 23)
        btnDel.TabIndex = 14
        btnDel.Text = "Delete"
        btnDel.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.LightGray
        ClientSize = New Size(1023, 450)
        Controls.Add(btnDel)
        Controls.Add(PatientTable)
        Controls.Add(resetBtn)
        Controls.Add(updateBtn)
        Controls.Add(saveBtn)
        Controls.Add(txtAge)
        Controls.Add(txtGender)
        Controls.Add(txtName)
        Controls.Add(txtId)
        Controls.Add(Label4)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(Label3)
        Name = "Form1"
        Text = "Form1"
        CType(PatientTable, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtId As TextBox
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtGender As TextBox
    Friend WithEvents txtAge As TextBox
    Friend WithEvents saveBtn As Button
    Friend WithEvents updateBtn As Button
    Friend WithEvents resetBtn As Button
    Friend WithEvents PatientTable As DataGridView
    Friend WithEvents btnDel As Button

End Class
