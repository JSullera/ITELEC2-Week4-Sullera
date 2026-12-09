using System.Data;
using Microsoft.Data.SqlClient;

namespace StudentCrud.Data;

public sealed record StudentData(string FullName, string Course, int YearLevel);

public sealed record StudentRecord(int StudentId, string FullName, string Course, int YearLevel);

public sealed class StudentRepository
{
    private readonly string _connectionString;

    public StudentRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public int Add(StudentData student)
    {
        const string sql = "INSERT INTO dbo.Students (FullName, Course, YearLevel) " +
                           "VALUES (@FullName, @Course, @YearLevel); " +
                           "SET @StudentId = CONVERT(int, SCOPE_IDENTITY());";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        AddStudentParameters(command, student);
        SqlParameter idParameter = command.Parameters.Add("@StudentId", SqlDbType.Int);
        idParameter.Direction = ParameterDirection.Output;
        connection.Open();
        int affectedRows = command.ExecuteNonQuery();
        if (affectedRows != 1)
        {
            throw new InvalidOperationException("The student was not added exactly once.");
        }

        return (int)idParameter.Value;
    }

    public IReadOnlyList<StudentRecord> GetAll()
    {
        const string sql = "SELECT StudentId, FullName, Course, YearLevel " +
                           "FROM dbo.Students ORDER BY StudentId;";
        var students = new List<StudentRecord>();

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            students.Add(new StudentRecord(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt32(3)));
        }

        return students;
    }

    public bool Update(int studentId, StudentData student)
    {
        const string sql = "UPDATE dbo.Students SET FullName = @FullName, Course = @Course, " +
                           "YearLevel = @YearLevel WHERE StudentId = @StudentId;";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        AddStudentParameters(command, student);
        command.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
        connection.Open();
        return ExecuteForSingleRow(command);
    }

    public bool Delete(int studentId)
    {
        const string sql = "DELETE FROM dbo.Students WHERE StudentId = @StudentId;";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
        connection.Open();
        return ExecuteForSingleRow(command);
    }

    private static void AddStudentParameters(SqlCommand command, StudentData student)
    {
        command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = student.FullName;
        command.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = student.Course;
        command.Parameters.Add("@YearLevel", SqlDbType.Int).Value = student.YearLevel;
    }

    private static bool ExecuteForSingleRow(SqlCommand command)
    {
        int affectedRows = command.ExecuteNonQuery();
        if (affectedRows > 1)
        {
            throw new InvalidOperationException("The operation affected more than one student.");
        }

        return affectedRows == 1;
    }
}
