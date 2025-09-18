Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class RegisterForm
    ' Connection string for MySQL (XAMPP)
    Dim connStr As String = "server=localhost;userid=root;password=;database=database_form"

    ' Function to hash passwords (SHA256)
    Private Function HashPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(password))
            Dim builder As New StringBuilder()
            For Each b As Byte In bytes
                builder.Append(b.ToString("x2"))
            Next
            Return builder.ToString()
        End Using
    End Function

    Private Sub ButtonRegister_Click(sender As Object, e As EventArgs) Handles ButtonRegister.Click
        ' Basic validation
        If String.IsNullOrWhiteSpace(TextBoxFirstName.Text) OrElse
           String.IsNullOrWhiteSpace(TextBoxLastName.Text) OrElse
           String.IsNullOrWhiteSpace(TextBoxAge.Text) OrElse
           String.IsNullOrWhiteSpace(TextBoxStudentID.Text) OrElse
           String.IsNullOrWhiteSpace(TextBoxYearLevel.Text) OrElse
           String.IsNullOrWhiteSpace(TextBoxEmail.Text) OrElse
           String.IsNullOrWhiteSpace(TextBoxPassword.Text) Then

            MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Gender validation
        Dim gender As String = ""
        If CheckBoxMale.Checked Then
            gender = "Male"
        ElseIf CheckBoxFemale.Checked Then
            gender = "Female"
        Else
            MessageBox.Show("Please select a gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Organization
        Dim orgs As String = ""
        If CheckBoxPSITS.Checked Then orgs &= "PSITS "
        If CheckBoxPGITS.Checked Then orgs &= "PGITS "
        If CheckBoxGMITS.Checked Then orgs &= "GMITS "

        ' Validate Age as number
        Dim age As Integer
        If Not Integer.TryParse(TextBoxAge.Text, age) Then
            MessageBox.Show("Please enter a valid number for Age.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Password length check
        If TextBoxPassword.Text.Length < 6 Then
            MessageBox.Show("Password must be at least 6 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Hash the password
        Dim hashedPassword As String = HashPassword(TextBoxPassword.Text)

        ' Save to MySQL database
        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()

                ' Prevent duplicate email or student ID
                Dim checkSql As String = "SELECT COUNT(*) FROM users WHERE Email=@Email OR StudentID=@StudentID"
                Using checkCmd As New MySqlCommand(checkSql, conn)
                    checkCmd.Parameters.AddWithValue("@Email", TextBoxEmail.Text)
                    checkCmd.Parameters.AddWithValue("@StudentID", TextBoxStudentID.Text)
                    Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                    If count > 0 Then
                        MessageBox.Show("Email or Student ID is already registered.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Return
                    End If
                End Using

                ' Insert new user
                Dim sql As String = "INSERT INTO users (FirstName, LastName, Gender, Age, StudentID, YearLevel, Email, Password, Organization) " &
                                    "VALUES (@FirstName, @LastName, @Gender, @Age, @StudentID, @YearLevel, @Email, @Password, @Organization)"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@FirstName", TextBoxFirstName.Text)
                    cmd.Parameters.AddWithValue("@LastName", TextBoxLastName.Text)
                    cmd.Parameters.AddWithValue("@Gender", gender)
                    cmd.Parameters.AddWithValue("@Age", age)
                    cmd.Parameters.AddWithValue("@StudentID", TextBoxStudentID.Text)
                    cmd.Parameters.AddWithValue("@YearLevel", TextBoxYearLevel.Text)
                    cmd.Parameters.AddWithValue("@Email", TextBoxEmail.Text)
                    cmd.Parameters.AddWithValue("@Password", hashedPassword) ' store hashed password
                    cmd.Parameters.AddWithValue("@Organization", orgs.Trim())
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' Success
            Dim result As DialogResult = MessageBox.Show("Registration successful! Go to login now?", "Success", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
            If result = DialogResult.Yes Then
                Dim loginForm As New Form1()
                loginForm.Show()
                Me.Close()
            End If

        Catch ex As Exception
            MessageBox.Show("Error saving to database: " & ex.Message)
        End Try
    End Sub
End Class
