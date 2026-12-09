using StudentCrud.Data;
using StudentCrud.Forms;

namespace StudentCrud;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        const string defaultConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=Week4Students;Integrated Security=True;Encrypt=False;";
        const string connectionStringVariable = "STUDENTCRUD_CONNECTION_STRING";
        string connectionString = Environment.GetEnvironmentVariable(connectionStringVariable) ?? defaultConnectionString;

        Application.Run(new StudentForm(new StudentRepository(connectionString)));
    }
}
