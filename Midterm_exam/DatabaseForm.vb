Imports MySql.Data.MySqlClient

Public Class DatabaseForm

    ' Update this connection string if needed
    Private connStr As String = "server=localhost;userid=root;password=;database=database_form"

    ' We'll create a DataGridView dynamically and add it to PanelRetrieve
    Private dgvUsers As DataGridView

    Public Sub New()
        InitializeComponent()
        ' Initialize DataGridView
        InitializeDataGridView()
    End Sub

    Private Sub InitializeDataGridView()
        dgvUsers = New DataGridView()
        dgvUsers.Dock = DockStyle.Fill
        dgvUsers.ReadOnly = True
        dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvUsers.MultiSelect = False
        dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        AddHandler dgvUsers.CellClick, AddressOf DgvUsers_CellClick

        ' Add to PanelRetrieve. If PanelRetrieve already has controls, clear or adjust as needed
        PanelRetrieve.Controls.Clear()
        PanelRetrieve.Controls.Add(dgvUsers)
    End Sub

    Private Sub DatabaseForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Load all users on form load
        LoadUsers()
    End Sub

    ' -----------------------
    ' Helper: Load all users
    ' -----------------------
    Private Sub LoadUsers()
        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Dim sql As String = "SELECT id, FirstName, LastName, Gender, Age, StudentID, YearLevel, Email, Password, Organization FROM users ORDER BY id DESC"
                Using cmd As New MySqlCommand(sql, conn)
                    Using da As New MySqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        da.Fill(dt)
                        dgvUsers.DataSource = dt
                    End Using
                End Using
            End Using
            LabelStatus.Text = "Loaded users."
        Catch ex As Exception
            MessageBox.Show("Error loading users: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -----------------------
    ' Create - Submit button
    ' Uses: TextBoxCreateFirstName, TextBoxCreateLastName
    ' -----------------------
    Private Sub ButtonSubmit_Click(sender As Object, e As EventArgs) Handles ButtonSubmit.Click
        Dim firstName As String = If(TextBoxCreateFirstName.Text.Trim(), "")
        Dim lastName As String = If(TextBoxCreateLastName.Text.Trim(), "")

        If firstName = "" OrElse lastName = "" Then
            MessageBox.Show("Please enter First Name and Last Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                ' Minimal insert: you may update this to include more fields if you add textboxes
                Dim sql As String = "INSERT INTO users (FirstName, LastName) VALUES (@FirstName, @LastName)"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@FirstName", firstName)
                    cmd.Parameters.AddWithValue("@LastName", lastName)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Record created successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearCreateFields()
            LoadUsers()
        Catch ex As Exception
            MessageBox.Show("Error creating record: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ClearCreateFields()
        TextBoxCreateFirstName.Text = ""
        TextBoxCreateLastName.Text = ""
    End Sub

    ' -----------------------
    ' Update - btnUpdate_Click
    ' Uses: TextBoxUpdateID, txtUpdateFirstName, txtUpdateLastName
    ' -----------------------
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim idText As String = txtUpdateID.Text.Trim()
        Dim firstName As String = txtUpdateFirstName.Text.Trim()
        Dim lastName As String = txtUpdateLastName.Text.Trim()

        If idText = "" Then
            MessageBox.Show("Please enter the ID to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim id As Integer
        If Not Integer.TryParse(idText, id) Then
            MessageBox.Show("Invalid ID value.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If firstName = "" OrElse lastName = "" Then
            MessageBox.Show("Please enter both First Name and Last Name for update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Dim sql As String = "UPDATE users SET FirstName=@FirstName, LastName=@LastName WHERE id=@Id"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@FirstName", firstName)
                    cmd.Parameters.AddWithValue("@LastName", lastName)
                    cmd.Parameters.AddWithValue("@Id", id)
                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Record updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        LoadUsers()
                    Else
                        MessageBox.Show("No record found with that ID.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error updating record: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -----------------------
    ' Delete - ButtonDelete_Click
    ' Uses: TextBoxDeleteID (and optionally names)
    ' -----------------------
    Private Sub ButtonDelete_Click(sender As Object, e As EventArgs) Handles ButtonDelete.Click
        Dim idText As String = TextBoxDeleteID.Text.Trim()

        If idText = "" Then
            MessageBox.Show("Please enter the ID to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim id As Integer
        If Not Integer.TryParse(idText, id) Then
            MessageBox.Show("Invalid ID value.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to delete ID " & id & "?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm <> DialogResult.Yes Then
            Return
        End If

        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Dim sql As String = "DELETE FROM users WHERE id=@Id"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@Id", id)
                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Record deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        LoadUsers()
                        ClearDeleteFields()
                    Else
                        MessageBox.Show("No record found with that ID.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error deleting record: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ClearDeleteFields()
        TextBoxDeleteID.Text = ""
        TextBoxDeleteFirstName.Text = ""
        TextBoxDeleteLastName.Text = ""
    End Sub

    ' -----------------------
    ' Search - ButtonSearch_Click
    ' Uses: TextBoxSearch
    ' -----------------------
    Private Sub ButtonSearch_Click(sender As Object, e As EventArgs) Handles ButtonSearch.Click
        Dim q As String = TextBoxSearch.Text.Trim()
        If q = "" Then
            MessageBox.Show("Please enter a search term (First Name, Last Name, Student ID or Email).", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Dim sql As String = "SELECT id, FirstName, LastName, Gender, Age, StudentID, YearLevel, Email, Password, Organization " &
                                    "FROM users WHERE FirstName LIKE @q OR LastName LIKE @q OR StudentID LIKE @q OR Email LIKE @q"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@q", "%" & q & "%")
                    Using da As New MySqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        da.Fill(dt)
                        dgvUsers.DataSource = dt
                    End Using
                End Using
            End Using
            LabelStatus.Text = "Search complete."
        Catch ex As Exception
            MessageBox.Show("Error searching users: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -----------------------
    ' Show all - ButtonShow_Click
    ' -----------------------
    Private Sub ButtonShow_Click(sender As Object, e As EventArgs) Handles ButtonShow.Click
        LoadUsers()
    End Sub

    ' -----------------------
    ' DataGridView row click -> populate details on right labels and fill update/delete textboxes
    ' -----------------------
    Private Sub DgvUsers_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgvUsers.Rows(e.RowIndex)
        Try
            ' If your DataTable has these columns, this will work
            Dim id = If(row.Cells("id").Value IsNot Nothing, row.Cells("id").Value.ToString(), "")
            Dim firstName = If(row.Cells("FirstName").Value IsNot Nothing, row.Cells("FirstName").Value.ToString(), "")
            Dim lastName = If(row.Cells("LastName").Value IsNot Nothing, row.Cells("LastName").Value.ToString(), "")
            Dim gender = If(row.Cells("Gender").Value IsNot Nothing, row.Cells("Gender").Value.ToString(), "")
            Dim age = If(row.Cells("Age").Value IsNot Nothing, row.Cells("Age").Value.ToString(), "")
            Dim studentId = If(row.Cells("StudentID").Value IsNot Nothing, row.Cells("StudentID").Value.ToString(), "")
            Dim yearLevel = If(row.Cells("YearLevel").Value IsNot Nothing, row.Cells("YearLevel").Value.ToString(), "")
            Dim email = If(row.Cells("Email").Value IsNot Nothing, row.Cells("Email").Value.ToString(), "")
            Dim password = If(row.Cells("Password").Value IsNot Nothing, row.Cells("Password").Value.ToString(), "")
            Dim org = If(row.Cells("Organization").Value IsNot Nothing, row.Cells("Organization").Value.ToString(), "")

            ' Populate labels on the right
            LabelGender.Text = "Gender: " & gender
            LabelAge.Text = "Age: " & age
            LabelStudentID.Text = "Student ID: " & studentId
            LabelYearLevel.Text = "Year Level: " & yearLevel
            LabelEmail.Text = "Email: " & email
            LabelPassword.Text = "Password: " & password
            LabelOrganization.Text = "Organization: " & org

            ' Fill update / delete fields for quick edit
            txtUpdateID.Text = id

            txtUpdateFirstName.Text = firstName
            txtUpdateLastName.Text = lastName

            TextBoxDeleteID.Text = id
            TextBoxDeleteFirstName.Text = firstName
            TextBoxDeleteLastName.Text = lastName

        Catch ex As Exception
            ' ignore minor mapping errors
        End Try
    End Sub

    ' -----------------------
    ' Small handlers left empty (safe)
    ' -----------------------
    Private Sub PanelRetrieve_Paint(sender As Object, e As PaintEventArgs) Handles PanelRetrieve.Paint
    End Sub

    Private Sub ButtonTest_Click(sender As Object, e As EventArgs) Handles ButtonTest.Click
        ' optional test button - show current count
        MessageBox.Show("Total rows: " & If(dgvUsers.DataSource IsNot Nothing, CType(dgvUsers.DataSource, DataTable).Rows.Count.ToString(), "0"))
    End Sub

    Private Sub LabelStatus_Click(sender As Object, e As EventArgs) Handles LabelStatus.Click
    End Sub

    Private Sub TextBoxCreateFirstName_TextChanged(sender As Object, e As EventArgs) Handles TextBoxCreateFirstName.TextChanged
    End Sub

    Private Sub TextBoxCreateLastName_TextChanged(sender As Object, e As EventArgs) Handles TextBoxCreateLastName.TextChanged
    End Sub

    Private Sub TextBoxUpdateID_TextChanged(sender As Object, e As EventArgs) Handles TextBoxUpdateID.TextChanged
    End Sub

    Private Sub txtUpdateFirstName_TextChanged(sender As Object, e As EventArgs) Handles txtUpdateFirstName.TextChanged
    End Sub

    Private Sub TextBoxDeleteID_TextChanged(sender As Object, e As EventArgs) Handles TextBoxDeleteID.TextChanged
    End Sub

    Private Sub TextBoxDeleteFirstName_TextChanged(sender As Object, e As EventArgs) Handles TextBoxDeleteFirstName.TextChanged
    End Sub

    Private Sub TextBoxDeleteLastName_TextChanged(sender As Object, e As EventArgs) Handles TextBoxDeleteLastName.TextChanged
    End Sub

    Private Sub PanelMain_Paint(sender As Object, e As PaintEventArgs) Handles PanelMain.Paint
    End Sub

    Private Sub TextBoxSearch_TextChanged(sender As Object, e As EventArgs) Handles TextBoxSearch.TextChanged
    End Sub

End Class
