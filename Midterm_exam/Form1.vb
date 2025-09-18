Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class Form1

    ' Connection string for MySQL (update if needed)
    Dim connStr As String = "server=localhost;userid=root;password=;database=database_form"

    ' Function to hash password (same as RegisterForm)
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

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.LinkForgot = New System.Windows.Forms.LinkLabel()
        Me.PanelLogin.Controls.Add(Me.LinkForgot)
        Me.LinkForgot.AutoSize = True
        Me.LinkForgot.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.LinkForgot.Location = New System.Drawing.Point(30, 300)
        Me.LinkForgot.Name = "LinkForgot"
        Me.LinkForgot.Size = New System.Drawing.Size(153, 15)
        Me.LinkForgot.TabIndex = 7
        Me.LinkForgot.TabStop = True
        Me.LinkForgot.Text = "Forgot Username / Password?"
    End Sub

    ' ✅ Sign In Button with Verification
    Private Sub ButtonSignIn_Click(sender As Object, e As EventArgs) Handles ButtonSignIn.Click
        Dim email As String = TextBoxEmail.Text.Trim()
        Dim password As String = TextBoxPassword.Text.Trim()

        If email = "" OrElse password = "" Then
            MessageBox.Show("Please enter both email and password.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim hashedPassword As String = HashPassword(password)

        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()

                Dim sql As String = "SELECT COUNT(*) FROM users WHERE Email=@Email AND Password=@Password"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@Email", email)
                    cmd.Parameters.AddWithValue("@Password", hashedPassword)

                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                    If count > 0 Then
                        MessageBox.Show("Yes! Login successful.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Dim dbForm As New DatabaseForm()
                        dbForm.ShowDialog()
                    Else
                        MessageBox.Show("No! Invalid email or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error connecting to database: " & ex.Message)
        End Try
    End Sub

    Private Sub LinkSignUp_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkSignUp.LinkClicked
        Dim regForm As New RegisterForm()
        regForm.ShowDialog()
    End Sub

End Class
