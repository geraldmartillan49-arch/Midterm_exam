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
        Me.PanelLogin = New System.Windows.Forms.Panel()
        Me.LabelLogin = New System.Windows.Forms.Label()
        Me.LabelEmail = New System.Windows.Forms.Label()
        Me.TextBoxEmail = New System.Windows.Forms.TextBox()
        Me.LabelPassword = New System.Windows.Forms.Label()
        Me.TextBoxPassword = New System.Windows.Forms.TextBox()
        Me.CheckBoxShowPassword = New System.Windows.Forms.CheckBox()
        Me.ButtonSignIn = New System.Windows.Forms.Button()
        Me.LinkForgot = New System.Windows.Forms.LinkLabel()
        Me.LabelNoAccount = New System.Windows.Forms.Label()
        Me.LinkSignUp = New System.Windows.Forms.LinkLabel()
        Me.PanelLogin.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelLogin
        '
        Me.PanelLogin.BackColor = System.Drawing.Color.White
        Me.PanelLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelLogin.Controls.Add(Me.LabelLogin)
        Me.PanelLogin.Controls.Add(Me.LabelEmail)
        Me.PanelLogin.Controls.Add(Me.TextBoxEmail)
        Me.PanelLogin.Controls.Add(Me.LabelPassword)
        Me.PanelLogin.Controls.Add(Me.TextBoxPassword)
        Me.PanelLogin.Controls.Add(Me.CheckBoxShowPassword)
        Me.PanelLogin.Controls.Add(Me.ButtonSignIn)
        Me.PanelLogin.Controls.Add(Me.LinkForgot)
        Me.PanelLogin.Controls.Add(Me.LabelNoAccount)
        Me.PanelLogin.Controls.Add(Me.LinkSignUp)
        Me.PanelLogin.Location = New System.Drawing.Point(60, 30)
        Me.PanelLogin.Name = "PanelLogin"
        Me.PanelLogin.Size = New System.Drawing.Size(340, 400)
        Me.PanelLogin.TabIndex = 0
        '
        'LabelLogin
        '
        Me.LabelLogin.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.LabelLogin.ForeColor = System.Drawing.Color.Gray
        Me.LabelLogin.Location = New System.Drawing.Point(0, 20)
        Me.LabelLogin.Name = "LabelLogin"
        Me.LabelLogin.Size = New System.Drawing.Size(340, 40)
        Me.LabelLogin.TabIndex = 0
        Me.LabelLogin.Text = "Login"
        Me.LabelLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LabelEmail
        '
        Me.LabelEmail.AutoSize = True
        Me.LabelEmail.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LabelEmail.Location = New System.Drawing.Point(30, 80)
        Me.LabelEmail.Name = "LabelEmail"
        Me.LabelEmail.Size = New System.Drawing.Size(44, 19)
        Me.LabelEmail.TabIndex = 1
        Me.LabelEmail.Text = "Email:"
        '
        'TextBoxEmail
        '
        Me.TextBoxEmail.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TextBoxEmail.ForeColor = System.Drawing.Color.Gray
        Me.TextBoxEmail.Location = New System.Drawing.Point(30, 105)
        Me.TextBoxEmail.Name = "TextBoxEmail"
        Me.TextBoxEmail.PlaceholderText = "Enter email"
        Me.TextBoxEmail.Size = New System.Drawing.Size(280, 25)
        Me.TextBoxEmail.TabIndex = 2
        '
        'LabelPassword
        '
        Me.LabelPassword.AutoSize = True
        Me.LabelPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LabelPassword.Location = New System.Drawing.Point(30, 145)
        Me.LabelPassword.Name = "LabelPassword"
        Me.LabelPassword.Size = New System.Drawing.Size(67, 19)
        Me.LabelPassword.TabIndex = 3
        Me.LabelPassword.Text = "Password:"
        '
        'TextBoxPassword
        '
        Me.TextBoxPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TextBoxPassword.ForeColor = System.Drawing.Color.Gray
        Me.TextBoxPassword.Location = New System.Drawing.Point(30, 170)
        Me.TextBoxPassword.Name = "TextBoxPassword"
        Me.TextBoxPassword.PlaceholderText = "Enter password"
        Me.TextBoxPassword.Size = New System.Drawing.Size(280, 25)
        Me.TextBoxPassword.TabIndex = 4
        Me.TextBoxPassword.UseSystemPasswordChar = True
        '
        'CheckBoxShowPassword
        '
        Me.CheckBoxShowPassword.AutoSize = True
        Me.CheckBoxShowPassword.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.CheckBoxShowPassword.Location = New System.Drawing.Point(30, 205)
        Me.CheckBoxShowPassword.Name = "CheckBoxShowPassword"
        Me.CheckBoxShowPassword.Size = New System.Drawing.Size(108, 19)
        Me.CheckBoxShowPassword.TabIndex = 5
        Me.CheckBoxShowPassword.Text = "Show Password"
        Me.CheckBoxShowPassword.UseVisualStyleBackColor = True
        '
        'ButtonSignIn
        '
        Me.ButtonSignIn.BackColor = System.Drawing.Color.Teal
        Me.ButtonSignIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ButtonSignIn.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonSignIn.ForeColor = System.Drawing.Color.White
        Me.ButtonSignIn.Location = New System.Drawing.Point(30, 240)
        Me.ButtonSignIn.Name = "ButtonSignIn"
        Me.ButtonSignIn.Size = New System.Drawing.Size(280, 40)
        Me.ButtonSignIn.TabIndex = 6
        Me.ButtonSignIn.Text = "SIGN IN"
        Me.ButtonSignIn.UseVisualStyleBackColor = False
        '
        'LinkForgot
        '
        Me.LinkForgot.AutoSize = True
        Me.LinkForgot.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.LinkForgot.Location = New System.Drawing.Point(30, 300)
        Me.LinkForgot.Name = "LinkForgot"
        Me.LinkForgot.Size = New System.Drawing.Size(153, 15)
        Me.LinkForgot.TabIndex = 7
        Me.LinkForgot.TabStop = True
        Me.LinkForgot.Text = "Forgot Username / Password?"
        '
        'LabelNoAccount
        '
        Me.LabelNoAccount.AutoSize = True
        Me.LabelNoAccount.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.LabelNoAccount.Location = New System.Drawing.Point(30, 325)
        Me.LabelNoAccount.Name = "LabelNoAccount"
        Me.LabelNoAccount.Size = New System.Drawing.Size(140, 15)
        Me.LabelNoAccount.TabIndex = 8
        Me.LabelNoAccount.Text = "Don't have an account?"
        '
        'LinkSignUp
        '
        Me.LinkSignUp.AutoSize = True
        Me.LinkSignUp.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.LinkSignUp.Location = New System.Drawing.Point(170, 325)
        Me.LinkSignUp.Name = "LinkSignUp"
        Me.LinkSignUp.Size = New System.Drawing.Size(49, 15)
        Me.LinkSignUp.TabIndex = 9
        Me.LinkSignUp.TabStop = True
        Me.LinkSignUp.Text = "Sign up"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Teal
        Me.ClientSize = New System.Drawing.Size(460, 460)
        Me.Controls.Add(Me.PanelLogin)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Login"
        Me.PanelLogin.ResumeLayout(False)
        Me.PanelLogin.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelLogin As Panel
    Friend WithEvents LabelLogin As Label
    Friend WithEvents LabelEmail As Label
    Friend WithEvents TextBoxEmail As TextBox
    Friend WithEvents LabelPassword As Label
    Friend WithEvents TextBoxPassword As TextBox
    Friend WithEvents CheckBoxShowPassword As CheckBox
    Friend WithEvents ButtonSignIn As Button
    Friend WithEvents LinkForgot As LinkLabel
    Friend WithEvents LabelNoAccount As Label
    Friend WithEvents LinkSignUp As LinkLabel
End Class
