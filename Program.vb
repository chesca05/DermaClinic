' ============================================================
' FILE: Program.vb  — Application Entry Point
' ============================================================
Imports System.Windows.Forms
Imports DermaClinic.Forms

Friend NotInheritable Class Program
    <STAThread>
    Public Shared Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        If Not Classes.DatabaseHelper.TestConnection() Then
            MessageBox.Show(
                "Cannot connect to SQL Server." & vbCrLf & vbCrLf &
                "Please ensure:" & vbCrLf &
                "  1. SQL Server LocalDB is running" & vbCrLf &
                "  2. DermaClinicDB database exists (run 01_CreateDatabase.sql)" & vbCrLf &
                "  3. Connection string in App.config is correct" & vbCrLf & vbCrLf &
                "Default:  Server=(localdb)\MSSQLLocalDB;Database=DermaClinicDB;Integrated Security=True",
                "Database Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
            Return
        End If

        Classes.SchemaMigrator.Apply()

        Application.Run(New LoginForm())
    End Sub
End Class
