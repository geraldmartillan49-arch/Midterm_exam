<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class RegisterForm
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
        GroupBox1 = New GroupBox()
        LabelRegister = New Label()
        LabelFirstName = New Label()
        TextBoxFirstName = New TextBox()
        LabelLastName = New Label()
        TextBoxLastName = New TextBox()
        LabelGender = New Label()
        CheckBoxMale = New CheckBox()
        CheckBoxFemale = New CheckBox()
        LabelAge = New Label()
        TextBoxAge = New TextBox()
        LabelStudentID = New Label()
        TextBoxStudentID = New TextBox()
        LabelYearLevel = New Label()
        TextBoxYearLevel = New TextBox()
        LabelEmail = New Label()
        TextBoxEmail = New TextBox()
        LabelPassword = New Label()
        TextBoxPassword = New TextBox()
        LabelOrganization = New Label()
        CheckBoxPSITS = New CheckBox()
        CheckBoxPGITS = New CheckBox()
        CheckBoxGMITS = New CheckBox()
        ButtonRegister = New Button()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.White
        GroupBox1.Controls.Add(LabelRegister)
        GroupBox1.Controls.Add(LabelFirstName)
        GroupBox1.Controls.Add(TextBoxFirstName)
        GroupBox1.Controls.Add(LabelLastName)
        GroupBox1.Controls.Add(TextBoxLastName)
        GroupBox1.Controls.Add(LabelGender)
        GroupBox1.Controls.Add(CheckBoxMale)
        GroupBox1.Controls.Add(CheckBoxFemale)
        GroupBox1.Controls.Add(LabelAge)
        GroupBox1.Controls.Add(TextBoxAge)
        GroupBox1.Controls.Add(LabelStudentID)
        GroupBox1.Controls.Add(TextBoxStudentID)
        GroupBox1.Controls.Add(LabelYearLevel)
        GroupBox1.Controls.Add(TextBoxYearLevel)
        GroupBox1.Controls.Add(LabelEmail)
        GroupBox1.Controls.Add(TextBoxEmail)
        GroupBox1.Controls.Add(LabelPassword)
        GroupBox1.Controls.Add(TextBoxPassword)
        GroupBox1.Controls.Add(LabelOrganization)
        GroupBox1.Controls.Add(CheckBoxPSITS)
        GroupBox1.Controls.Add(CheckBoxPGITS)
        GroupBox1.Controls.Add(CheckBoxGMITS)
        GroupBox1.Controls.Add(ButtonRegister)
        GroupBox1.Location = New Point(34, 27)
        GroupBox1.Margin = New Padding(3, 4, 3, 4)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(3, 4, 3, 4)
        GroupBox1.Size = New Size(503, 800)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        ' 
        ' LabelRegister
        ' 
        LabelRegister.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        LabelRegister.ForeColor = Color.Teal
        LabelRegister.Location = New Point(0, 27)
        LabelRegister.Name = "LabelRegister"
        LabelRegister.Size = New Size(503, 53)
        LabelRegister.TabIndex = 0
        LabelRegister.Text = "Register"
        LabelRegister.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' LabelFirstName
        ' 
        LabelFirstName.AutoSize = True
        LabelFirstName.Font = New Font("Segoe UI", 10.0F)
        LabelFirstName.Location = New Point(34, 93)
        LabelFirstName.Name = "LabelFirstName"
        LabelFirstName.Size = New Size(87, 23)
        LabelFirstName.TabIndex = 1
        LabelFirstName.Text = "FirstName"
        ' 
        ' TextBoxFirstName
        ' 
        TextBoxFirstName.Font = New Font("Segoe UI", 10.0F)
        TextBoxFirstName.Location = New Point(34, 127)
        TextBoxFirstName.Margin = New Padding(3, 4, 3, 4)
        TextBoxFirstName.Name = "TextBoxFirstName"
        TextBoxFirstName.Size = New Size(434, 30)
        TextBoxFirstName.TabIndex = 2
        ' 
        ' LabelLastName
        ' 
        LabelLastName.AutoSize = True
        LabelLastName.Font = New Font("Segoe UI", 10.0F)
        LabelLastName.Location = New Point(34, 173)
        LabelLastName.Name = "LabelLastName"
        LabelLastName.Size = New Size(86, 23)
        LabelLastName.TabIndex = 3
        LabelLastName.Text = "LastName"
        ' 
        ' TextBoxLastName
        ' 
        TextBoxLastName.Font = New Font("Segoe UI", 10.0F)
        TextBoxLastName.Location = New Point(34, 207)
        TextBoxLastName.Margin = New Padding(3, 4, 3, 4)
        TextBoxLastName.Name = "TextBoxLastName"
        TextBoxLastName.Size = New Size(434, 30)
        TextBoxLastName.TabIndex = 4
        ' 
        ' LabelGender
        ' 
        LabelGender.AutoSize = True
        LabelGender.Font = New Font("Segoe UI", 10.0F)
        LabelGender.Location = New Point(34, 253)
        LabelGender.Name = "LabelGender"
        LabelGender.Size = New Size(66, 23)
        LabelGender.TabIndex = 5
        LabelGender.Text = "Gender"
        ' 
        ' CheckBoxMale
        ' 
        CheckBoxMale.AutoSize = True
        CheckBoxMale.Font = New Font("Segoe UI", 9.0F)
        CheckBoxMale.Location = New Point(57, 287)
        CheckBoxMale.Margin = New Padding(3, 4, 3, 4)
        CheckBoxMale.Name = "CheckBoxMale"
        CheckBoxMale.Size = New Size(64, 24)
        CheckBoxMale.TabIndex = 6
        CheckBoxMale.Text = "Male"
        CheckBoxMale.UseVisualStyleBackColor = True
        ' 
        ' CheckBoxFemale
        ' 
        CheckBoxFemale.AutoSize = True
        CheckBoxFemale.Font = New Font("Segoe UI", 9.0F)
        CheckBoxFemale.Location = New Point(137, 287)
        CheckBoxFemale.Margin = New Padding(3, 4, 3, 4)
        CheckBoxFemale.Name = "CheckBoxFemale"
        CheckBoxFemale.Size = New Size(79, 24)
        CheckBoxFemale.TabIndex = 7
        CheckBoxFemale.Text = "Female"
        CheckBoxFemale.UseVisualStyleBackColor = True
        ' 
        ' LabelAge
        ' 
        LabelAge.AutoSize = True
        LabelAge.Font = New Font("Segoe UI", 10.0F)
        LabelAge.Location = New Point(251, 253)
        LabelAge.Name = "LabelAge"
        LabelAge.Size = New Size(40, 23)
        LabelAge.TabIndex = 8
        LabelAge.Text = "Age"
        ' 
        ' TextBoxAge
        ' 
        TextBoxAge.Font = New Font("Segoe UI", 10.0F)
        TextBoxAge.Location = New Point(251, 287)
        TextBoxAge.Margin = New Padding(3, 4, 3, 4)
        TextBoxAge.Name = "TextBoxAge"
        TextBoxAge.Size = New Size(217, 30)
        TextBoxAge.TabIndex = 9
        ' 
        ' LabelStudentID
        ' 
        LabelStudentID.AutoSize = True
        LabelStudentID.Font = New Font("Segoe UI", 10.0F)
        LabelStudentID.Location = New Point(34, 333)
        LabelStudentID.Name = "LabelStudentID"
        LabelStudentID.Size = New Size(95, 23)
        LabelStudentID.TabIndex = 10
        LabelStudentID.Text = "Student ID:"
        ' 
        ' TextBoxStudentID
        ' 
        TextBoxStudentID.Font = New Font("Segoe UI", 10.0F)
        TextBoxStudentID.Location = New Point(34, 367)
        TextBoxStudentID.Margin = New Padding(3, 4, 3, 4)
        TextBoxStudentID.Name = "TextBoxStudentID"
        TextBoxStudentID.Size = New Size(434, 30)
        TextBoxStudentID.TabIndex = 11
        ' 
        ' LabelYearLevel
        ' 
        LabelYearLevel.AutoSize = True
        LabelYearLevel.Font = New Font("Segoe UI", 10.0F)
        LabelYearLevel.Location = New Point(34, 413)
        LabelYearLevel.Name = "LabelYearLevel"
        LabelYearLevel.Size = New Size(89, 23)
        LabelYearLevel.TabIndex = 12
        LabelYearLevel.Text = "Year Level:"
        ' 
        ' TextBoxYearLevel
        ' 
        TextBoxYearLevel.Font = New Font("Segoe UI", 10.0F)
        TextBoxYearLevel.Location = New Point(34, 447)
        TextBoxYearLevel.Margin = New Padding(3, 4, 3, 4)
        TextBoxYearLevel.Name = "TextBoxYearLevel"
        TextBoxYearLevel.Size = New Size(434, 30)
        TextBoxYearLevel.TabIndex = 13
        ' 
        ' LabelEmail
        ' 
        LabelEmail.AutoSize = True
        LabelEmail.Font = New Font("Segoe UI", 10.0F)
        LabelEmail.Location = New Point(34, 493)
        LabelEmail.Name = "LabelEmail"
        LabelEmail.Size = New Size(55, 23)
        LabelEmail.TabIndex = 14
        LabelEmail.Text = "Email:"
        ' 
        ' TextBoxEmail
        ' 
        TextBoxEmail.Font = New Font("Segoe UI", 10.0F)
        TextBoxEmail.Location = New Point(34, 527)
        TextBoxEmail.Margin = New Padding(3, 4, 3, 4)
        TextBoxEmail.Name = "TextBoxEmail"
        TextBoxEmail.Size = New Size(434, 30)
        TextBoxEmail.TabIndex = 15
        ' 
        ' LabelPassword
        ' 
        LabelPassword.AutoSize = True
        LabelPassword.Font = New Font("Segoe UI", 10.0F)
        LabelPassword.Location = New Point(34, 573)
        LabelPassword.Name = "LabelPassword"
        LabelPassword.Size = New Size(80, 23)
        LabelPassword.TabIndex = 16
        LabelPassword.Text = "Password"
        ' 
        ' TextBoxPassword
        ' 
        TextBoxPassword.Font = New Font("Segoe UI", 10.0F)
        TextBoxPassword.Location = New Point(34, 607)
        TextBoxPassword.Margin = New Padding(3, 4, 3, 4)
        TextBoxPassword.Name = "TextBoxPassword"
        TextBoxPassword.Size = New Size(434, 30)
        TextBoxPassword.TabIndex = 17
        TextBoxPassword.UseSystemPasswordChar = True
        ' 
        ' LabelOrganization
        ' 
        LabelOrganization.AutoSize = True
        LabelOrganization.Font = New Font("Segoe UI", 10.0F)
        LabelOrganization.Location = New Point(34, 653)
        LabelOrganization.Name = "LabelOrganization"
        LabelOrganization.Size = New Size(109, 23)
        LabelOrganization.TabIndex = 18
        LabelOrganization.Text = "Organization"
        ' 
        ' CheckBoxPSITS
        ' 
        CheckBoxPSITS.AutoSize = True
        CheckBoxPSITS.Font = New Font("Segoe UI", 9.0F)
        CheckBoxPSITS.Location = New Point(57, 687)
        CheckBoxPSITS.Margin = New Padding(3, 4, 3, 4)
        CheckBoxPSITS.Name = "CheckBoxPSITS"
        CheckBoxPSITS.Size = New Size(67, 24)
        CheckBoxPSITS.TabIndex = 19
        CheckBoxPSITS.Text = "PSITS"
        CheckBoxPSITS.UseVisualStyleBackColor = True
        ' 
        ' CheckBoxPGITS
        ' 
        CheckBoxPGITS.AutoSize = True
        CheckBoxPGITS.Font = New Font("Segoe UI", 9.0F)
        CheckBoxPGITS.Location = New Point(149, 687)
        CheckBoxPGITS.Margin = New Padding(3, 4, 3, 4)
        CheckBoxPGITS.Name = "CheckBoxPGITS"
        CheckBoxPGITS.Size = New Size(69, 24)
        CheckBoxPGITS.TabIndex = 20
        CheckBoxPGITS.Text = "PGITS"
        CheckBoxPGITS.UseVisualStyleBackColor = True
        ' 
        ' CheckBoxGMITS
        ' 
        CheckBoxGMITS.AutoSize = True
        CheckBoxGMITS.Font = New Font("Segoe UI", 9.0F)
        CheckBoxGMITS.Location = New Point(251, 687)
        CheckBoxGMITS.Margin = New Padding(3, 4, 3, 4)
        CheckBoxGMITS.Name = "CheckBoxGMITS"
        CheckBoxGMITS.Size = New Size(74, 24)
        CheckBoxGMITS.TabIndex = 21
        CheckBoxGMITS.Text = "GMITS"
        CheckBoxGMITS.UseVisualStyleBackColor = True
        ' 
        ' ButtonRegister
        ' 
        ButtonRegister.BackColor = Color.Teal
        ButtonRegister.FlatStyle = FlatStyle.Flat
        ButtonRegister.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        ButtonRegister.ForeColor = Color.White
        ButtonRegister.Location = New Point(34, 733)
        ButtonRegister.Margin = New Padding(3, 4, 3, 4)
        ButtonRegister.Name = "ButtonRegister"
        ButtonRegister.Size = New Size(434, 53)
        ButtonRegister.TabIndex = 22
        ButtonRegister.Text = "Register"
        ButtonRegister.UseVisualStyleBackColor = False
        ' 
        ' RegisterForm
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Teal
        ClientSize = New Size(598, 853)
        Controls.Add(GroupBox1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(3, 4, 3, 4)
        MaximizeBox = False
        Name = "RegisterForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Register"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents LabelRegister As Label
    Friend WithEvents LabelFirstName As Label
    Friend WithEvents TextBoxFirstName As TextBox
    Friend WithEvents LabelLastName As Label
    Friend WithEvents TextBoxLastName As TextBox
    Friend WithEvents LabelGender As Label
    Friend WithEvents CheckBoxMale As CheckBox
    Friend WithEvents CheckBoxFemale As CheckBox
    Friend WithEvents LabelAge As Label
    Friend WithEvents TextBoxAge As TextBox
    Friend WithEvents LabelStudentID As Label
    Friend WithEvents TextBoxStudentID As TextBox
    Friend WithEvents LabelYearLevel As Label
    Friend WithEvents TextBoxYearLevel As TextBox
    Friend WithEvents LabelEmail As Label
    Friend WithEvents TextBoxEmail As TextBox
    Friend WithEvents LabelPassword As Label
    Friend WithEvents TextBoxPassword As TextBox
    Friend WithEvents LabelOrganization As Label
    Friend WithEvents CheckBoxPSITS As CheckBox
    Friend WithEvents CheckBoxPGITS As CheckBox
    Friend WithEvents CheckBoxGMITS As CheckBox
    Friend WithEvents ButtonRegister As Button
End Class