<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DatabaseForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        PanelLeft = New Panel()
        ButtonTest = New Button()
        LabelStatus = New Label()
        LabelCreate = New Label()
        txtCreateFirstName = New TextBox()
        TextBoxCreateLastName = New TextBox()
        btnCreateSubmit = New Button()
        LabelUpdate = New Label()
        txtUpdateID = New TextBox()
        txtUpdateFirstName = New TextBox()
        txtUpdateLastName = New TextBox()
        btnUpdate = New Button()
        LabelDelete = New Label()
        TextBoxDeleteID = New TextBox()
        TextBoxDeleteFirstName = New TextBox()
        TextBoxDeleteLastName = New TextBox()
        ButtonDelete = New Button()
        PanelMain = New Panel()
        LabelRetrieve = New Label()
        PanelRetrieve = New Panel()
        LabelDatabaseForm = New Label()
        TextBoxSearch = New TextBox()
        ButtonSearch = New Button()
        ButtonShow = New Button()
        PanelRight = New Panel()
        LabelGender = New Label()
        LabelAge = New Label()
        LabelStudentID = New Label()
        LabelYearLevel = New Label()
        LabelEmail = New Label()
        LabelPassword = New Label()
        LabelOrganization = New Label()
        PanelLeft.SuspendLayout()
        PanelMain.SuspendLayout()
        PanelRight.SuspendLayout()
        SuspendLayout()
        ' 
        ' PanelLeft
        ' 
        PanelLeft.BackColor = Color.White
        PanelLeft.Controls.Add(ButtonTest)
        PanelLeft.Controls.Add(LabelStatus)
        PanelLeft.Controls.Add(LabelCreate)
        PanelLeft.Controls.Add(txtCreateFirstName)
        PanelLeft.Controls.Add(TextBoxCreateLastName)
        PanelLeft.Controls.Add(btnCreateSubmit)
        PanelLeft.Controls.Add(LabelUpdate)
        PanelLeft.Controls.Add(txtUpdateID)
        PanelLeft.Controls.Add(txtUpdateFirstName)
        PanelLeft.Controls.Add(txtUpdateLastName)
        PanelLeft.Controls.Add(btnUpdate)
        PanelLeft.Controls.Add(LabelDelete)
        PanelLeft.Controls.Add(TextBoxDeleteID)
        PanelLeft.Controls.Add(TextBoxDeleteFirstName)
        PanelLeft.Controls.Add(TextBoxDeleteLastName)
        PanelLeft.Controls.Add(ButtonDelete)
        PanelLeft.Location = New Point(11, 13)
        PanelLeft.Margin = New Padding(3, 4, 3, 4)
        PanelLeft.Name = "PanelLeft"
        PanelLeft.Size = New Size(251, 627)
        PanelLeft.TabIndex = 0
        ' 
        ' ButtonTest
        ' 
        ButtonTest.Location = New Point(11, 13)
        ButtonTest.Margin = New Padding(3, 4, 3, 4)
        ButtonTest.Name = "ButtonTest"
        ButtonTest.Size = New Size(69, 33)
        ButtonTest.TabIndex = 0
        ButtonTest.Text = "Test"
        ButtonTest.UseVisualStyleBackColor = True
        ' 
        ' LabelStatus
        ' 
        LabelStatus.AutoSize = True
        LabelStatus.Location = New Point(91, 20)
        LabelStatus.Name = "LabelStatus"
        LabelStatus.Size = New Size(49, 20)
        LabelStatus.TabIndex = 1
        LabelStatus.Text = "Status"
        ' 
        ' LabelCreate
        ' 
        LabelCreate.AutoSize = True
        LabelCreate.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        LabelCreate.Location = New Point(11, 67)
        LabelCreate.Name = "LabelCreate"
        LabelCreate.Size = New Size(71, 23)
        LabelCreate.TabIndex = 2
        LabelCreate.Text = "CREATE"
        ' 
        ' txtCreateFirstName
        ' 
        txtCreateFirstName.Location = New Point(11, 100)
        txtCreateFirstName.Margin = New Padding(3, 4, 3, 4)
        txtCreateFirstName.Name = "txtCreateFirstName"
        txtCreateFirstName.PlaceholderText = "First Name"
        txtCreateFirstName.ReadOnly = True
        txtCreateFirstName.ScrollBars = ScrollBars.Vertical
        txtCreateFirstName.Size = New Size(228, 27)
        txtCreateFirstName.TabIndex = 3
        txtCreateFirstName.UseSystemPasswordChar = True
        ' 
        ' TextBoxCreateLastName
        ' 
        TextBoxCreateLastName.Location = New Point(11, 140)
        TextBoxCreateLastName.Margin = New Padding(3, 4, 3, 4)
        TextBoxCreateLastName.Name = "TextBoxCreateLastName"
        TextBoxCreateLastName.PlaceholderText = "Last Name"
        TextBoxCreateLastName.Size = New Size(228, 27)
        TextBoxCreateLastName.TabIndex = 4
        ' 
        ' btnCreateSubmit
        ' 
        btnCreateSubmit.BackColor = Color.Teal
        btnCreateSubmit.FlatStyle = FlatStyle.Flat
        btnCreateSubmit.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnCreateSubmit.ForeColor = Color.White
        btnCreateSubmit.Location = New Point(11, 180)
        btnCreateSubmit.Margin = New Padding(3, 4, 3, 4)
        btnCreateSubmit.Name = "btnCreateSubmit"
        btnCreateSubmit.Size = New Size(229, 37)
        btnCreateSubmit.TabIndex = 5
        btnCreateSubmit.Text = "Submit"
        btnCreateSubmit.UseVisualStyleBackColor = False
        ' 
        ' LabelUpdate
        ' 
        LabelUpdate.AutoSize = True
        LabelUpdate.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        LabelUpdate.Location = New Point(11, 233)
        LabelUpdate.Name = "LabelUpdate"
        LabelUpdate.Size = New Size(75, 23)
        LabelUpdate.TabIndex = 6
        LabelUpdate.Text = "UPDATE"
        ' 
        ' txtUpdateID
        ' 
        txtUpdateID.Location = New Point(11, 267)
        txtUpdateID.Margin = New Padding(3, 4, 3, 4)
        txtUpdateID.Name = "txtUpdateID"
        txtUpdateID.PlaceholderText = "ID"
        txtUpdateID.Size = New Size(228, 27)
        txtUpdateID.TabIndex = 7
        ' 
        ' txtUpdateFirstName
        ' 
        txtUpdateFirstName.Location = New Point(11, 307)
        txtUpdateFirstName.Margin = New Padding(3, 4, 3, 4)
        txtUpdateFirstName.Name = "txtUpdateFirstName"
        txtUpdateFirstName.PlaceholderText = "First Name"
        txtUpdateFirstName.Size = New Size(228, 27)
        txtUpdateFirstName.TabIndex = 8
        ' 
        ' txtUpdateLastName
        ' 
        txtUpdateLastName.Location = New Point(11, 347)
        txtUpdateLastName.Margin = New Padding(3, 4, 3, 4)
        txtUpdateLastName.Name = "txtUpdateLastName"
        txtUpdateLastName.PlaceholderText = "Last Name"
        txtUpdateLastName.Size = New Size(228, 27)
        txtUpdateLastName.TabIndex = 9
        ' 
        ' btnUpdate
        ' 
        btnUpdate.BackColor = Color.Teal
        btnUpdate.FlatStyle = FlatStyle.Flat
        btnUpdate.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnUpdate.ForeColor = Color.White
        btnUpdate.Location = New Point(11, 387)
        btnUpdate.Margin = New Padding(3, 4, 3, 4)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(229, 37)
        btnUpdate.TabIndex = 10
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = False
        ' 
        ' LabelDelete
        ' 
        LabelDelete.AutoSize = True
        LabelDelete.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        LabelDelete.Location = New Point(11, 440)
        LabelDelete.Name = "LabelDelete"
        LabelDelete.Size = New Size(69, 23)
        LabelDelete.TabIndex = 11
        LabelDelete.Text = "DELETE"
        ' 
        ' TextBoxDeleteID
        ' 
        TextBoxDeleteID.Location = New Point(11, 473)
        TextBoxDeleteID.Margin = New Padding(3, 4, 3, 4)
        TextBoxDeleteID.Name = "TextBoxDeleteID"
        TextBoxDeleteID.PlaceholderText = "ID"
        TextBoxDeleteID.Size = New Size(228, 27)
        TextBoxDeleteID.TabIndex = 12
        ' 
        ' TextBoxDeleteFirstName
        ' 
        TextBoxDeleteFirstName.Location = New Point(11, 513)
        TextBoxDeleteFirstName.Margin = New Padding(3, 4, 3, 4)
        TextBoxDeleteFirstName.Name = "TextBoxDeleteFirstName"
        TextBoxDeleteFirstName.PlaceholderText = "First Name"
        TextBoxDeleteFirstName.Size = New Size(228, 27)
        TextBoxDeleteFirstName.TabIndex = 13
        ' 
        ' TextBoxDeleteLastName
        ' 
        TextBoxDeleteLastName.Location = New Point(11, 553)
        TextBoxDeleteLastName.Margin = New Padding(3, 4, 3, 4)
        TextBoxDeleteLastName.Name = "TextBoxDeleteLastName"
        TextBoxDeleteLastName.PlaceholderText = "Last Name"
        TextBoxDeleteLastName.Size = New Size(228, 27)
        TextBoxDeleteLastName.TabIndex = 14
        ' 
        ' ButtonDelete
        ' 
        ButtonDelete.BackColor = Color.Teal
        ButtonDelete.FlatStyle = FlatStyle.Flat
        ButtonDelete.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        ButtonDelete.ForeColor = Color.White
        ButtonDelete.Location = New Point(11, 586)
        ButtonDelete.Margin = New Padding(3, 4, 3, 4)
        ButtonDelete.Name = "ButtonDelete"
        ButtonDelete.Size = New Size(229, 37)
        ButtonDelete.TabIndex = 15
        ButtonDelete.Text = "Delete"
        ButtonDelete.UseVisualStyleBackColor = False
        ' 
        ' PanelMain
        ' 
        PanelMain.BackColor = Color.White
        PanelMain.Controls.Add(LabelRetrieve)
        PanelMain.Controls.Add(PanelRetrieve)
        PanelMain.Location = New Point(274, 93)
        PanelMain.Margin = New Padding(3, 4, 3, 4)
        PanelMain.Name = "PanelMain"
        PanelMain.Size = New Size(686, 547)
        PanelMain.TabIndex = 1
        ' 
        ' LabelRetrieve
        ' 
        LabelRetrieve.AutoSize = True
        LabelRetrieve.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        LabelRetrieve.Location = New Point(11, 13)
        LabelRetrieve.Name = "LabelRetrieve"
        LabelRetrieve.Size = New Size(85, 23)
        LabelRetrieve.TabIndex = 0
        LabelRetrieve.Text = "RETRIEVE"
        ' 
        ' PanelRetrieve
        ' 
        PanelRetrieve.BackColor = Color.LightSteelBlue
        PanelRetrieve.Location = New Point(11, 47)
        PanelRetrieve.Margin = New Padding(3, 4, 3, 4)
        PanelRetrieve.Name = "PanelRetrieve"
        PanelRetrieve.Size = New Size(663, 480)
        PanelRetrieve.TabIndex = 1
        ' 
        ' LabelDatabaseForm
        ' 
        LabelDatabaseForm.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        LabelDatabaseForm.Location = New Point(457, 27)
        LabelDatabaseForm.Name = "LabelDatabaseForm"
        LabelDatabaseForm.Size = New Size(286, 53)
        LabelDatabaseForm.TabIndex = 2
        LabelDatabaseForm.Text = "DATABASE FORM"
        LabelDatabaseForm.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' TextBoxSearch
        ' 
        TextBoxSearch.Location = New Point(800, 40)
        TextBoxSearch.Margin = New Padding(3, 4, 3, 4)
        TextBoxSearch.Name = "TextBoxSearch"
        TextBoxSearch.Size = New Size(137, 27)
        TextBoxSearch.TabIndex = 3
        ' 
        ' ButtonSearch
        ' 
        ButtonSearch.BackColor = Color.Teal
        ButtonSearch.FlatStyle = FlatStyle.Flat
        ButtonSearch.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        ButtonSearch.ForeColor = Color.White
        ButtonSearch.Location = New Point(949, 40)
        ButtonSearch.Margin = New Padding(3, 4, 3, 4)
        ButtonSearch.Name = "ButtonSearch"
        ButtonSearch.Size = New Size(69, 31)
        ButtonSearch.TabIndex = 4
        ButtonSearch.Text = "Search"
        ButtonSearch.UseVisualStyleBackColor = False
        ' 
        ' ButtonShow
        ' 
        ButtonShow.BackColor = Color.Teal
        ButtonShow.FlatStyle = FlatStyle.Flat
        ButtonShow.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        ButtonShow.ForeColor = Color.White
        ButtonShow.Location = New Point(1029, 40)
        ButtonShow.Margin = New Padding(3, 4, 3, 4)
        ButtonShow.Name = "ButtonShow"
        ButtonShow.Size = New Size(69, 31)
        ButtonShow.TabIndex = 5
        ButtonShow.Text = "Show"
        ButtonShow.UseVisualStyleBackColor = False
        ' 
        ' PanelRight
        ' 
        PanelRight.BackColor = Color.White
        PanelRight.Controls.Add(LabelGender)
        PanelRight.Controls.Add(LabelAge)
        PanelRight.Controls.Add(LabelStudentID)
        PanelRight.Controls.Add(LabelYearLevel)
        PanelRight.Controls.Add(LabelEmail)
        PanelRight.Controls.Add(LabelPassword)
        PanelRight.Controls.Add(LabelOrganization)
        PanelRight.Location = New Point(971, 93)
        PanelRight.Margin = New Padding(3, 4, 3, 4)
        PanelRight.Name = "PanelRight"
        PanelRight.Size = New Size(496, 547)
        PanelRight.TabIndex = 6
        ' 
        ' LabelGender
        ' 
        LabelGender.AutoSize = True
        LabelGender.Location = New Point(11, 27)
        LabelGender.Name = "LabelGender"
        LabelGender.Size = New Size(60, 20)
        LabelGender.TabIndex = 0
        LabelGender.Text = "Gender:"
        ' 
        ' LabelAge
        ' 
        LabelAge.AutoSize = True
        LabelAge.Location = New Point(11, 67)
        LabelAge.Name = "LabelAge"
        LabelAge.Size = New Size(39, 20)
        LabelAge.TabIndex = 1
        LabelAge.Text = "Age:"
        ' 
        ' LabelStudentID
        ' 
        LabelStudentID.AutoSize = True
        LabelStudentID.Location = New Point(11, 107)
        LabelStudentID.Name = "LabelStudentID"
        LabelStudentID.Size = New Size(82, 20)
        LabelStudentID.TabIndex = 2
        LabelStudentID.Text = "Student ID:"
        ' 
        ' LabelYearLevel
        ' 
        LabelYearLevel.AutoSize = True
        LabelYearLevel.Location = New Point(11, 147)
        LabelYearLevel.Name = "LabelYearLevel"
        LabelYearLevel.Size = New Size(78, 20)
        LabelYearLevel.TabIndex = 3
        LabelYearLevel.Text = "Year Level:"
        ' 
        ' LabelEmail
        ' 
        LabelEmail.AutoSize = True
        LabelEmail.Location = New Point(11, 187)
        LabelEmail.Name = "LabelEmail"
        LabelEmail.Size = New Size(49, 20)
        LabelEmail.TabIndex = 4
        LabelEmail.Text = "Email:"
        ' 
        ' LabelPassword
        ' 
        LabelPassword.AutoSize = True
        LabelPassword.Location = New Point(11, 227)
        LabelPassword.Name = "LabelPassword"
        LabelPassword.Size = New Size(73, 20)
        LabelPassword.TabIndex = 5
        LabelPassword.Text = "Password:"
        ' 
        ' LabelOrganization
        ' 
        LabelOrganization.AutoSize = True
        LabelOrganization.Location = New Point(11, 267)
        LabelOrganization.Name = "LabelOrganization"
        LabelOrganization.Size = New Size(98, 20)
        LabelOrganization.TabIndex = 6
        LabelOrganization.Text = "Organization:"
        ' 
        ' DatabaseForm
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Teal
        ClientSize = New Size(1479, 719)
        Controls.Add(PanelLeft)
        Controls.Add(PanelMain)
        Controls.Add(LabelDatabaseForm)
        Controls.Add(TextBoxSearch)
        Controls.Add(ButtonSearch)
        Controls.Add(ButtonShow)
        Controls.Add(PanelRight)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(3, 4, 3, 4)
        MaximizeBox = False
        Name = "DatabaseForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "BASIC CRUD"
        PanelLeft.ResumeLayout(False)
        PanelLeft.PerformLayout()
        PanelMain.ResumeLayout(False)
        PanelMain.PerformLayout()
        PanelRight.ResumeLayout(False)
        PanelRight.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents PanelLeft As Panel
    Friend WithEvents LabelCreate As Label
    Friend WithEvents TextBoxCreateFirstName As TextBox
    Friend WithEvents TextBoxCreateLastName As TextBox
    Friend WithEvents ButtonSubmit As Button
    Friend WithEvents LabelUpdate As Label
    Friend WithEvents TextBoxUpdateID As TextBox
    Friend WithEvents TextBoxUpdateFirstName As TextBox
    Friend WithEvents TextBoxUpdateLastName As TextBox
    Friend WithEvents ButtonUpdate As Button
    Friend WithEvents LabelDelete As Label
    Friend WithEvents TextBoxDeleteID As TextBox
    Friend WithEvents TextBoxDeleteFirstName As TextBox
    Friend WithEvents TextBoxDeleteLastName As TextBox
    Friend WithEvents ButtonDelete As Button
    Friend WithEvents ButtonTest As Button
    Friend WithEvents LabelStatus As Label
    Friend WithEvents PanelMain As Panel
    Friend WithEvents LabelRetrieve As Label
    Friend WithEvents PanelRetrieve As Panel
    Friend WithEvents LabelDatabaseForm As Label
    Friend WithEvents TextBoxSearch As TextBox
    Friend WithEvents ButtonSearch As Button
    Friend WithEvents ButtonShow As Button
    Friend WithEvents PanelRight As Panel
    Friend WithEvents LabelGender As Label
    Friend WithEvents LabelAge As Label
    Friend WithEvents LabelStudentID As Label
    Friend WithEvents LabelYearLevel As Label
    Friend WithEvents LabelEmail As Label
    Friend WithEvents LabelPassword As Label
    Friend WithEvents LabelOrganization As Label
    Friend WithEvents txtCreateFirstName As TextBox
    Friend WithEvents btnCreateSubmit As Button
    Friend WithEvents txtUpdateID As TextBox
    Friend WithEvents txtUpdateFirstName As TextBox
    Friend WithEvents txtUpdateLastName As TextBox
    Friend WithEvents btnUpdate As Button
End Class