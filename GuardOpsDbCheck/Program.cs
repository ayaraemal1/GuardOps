using Microsoft.Data.Sqlite;

var databasePath = @"D:\GuardOps\src\GuardOps.Web\GuardOps.db";

var connectionString = new SqliteConnectionStringBuilder
{
    DataSource = databasePath,
    Mode = SqliteOpenMode.ReadOnly
}.ToString();

try
{
    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    using var command = connection.CreateCommand();

    command.CommandText = """
        SELECT UserId, COUNT(*) AS MembershipCount
        FROM CompanyMemberships
        GROUP BY UserId
        HAVING COUNT(*) > 1;
        """;

    using var reader = command.ExecuteReader();

    var found = false;

    Console.WriteLine("Checking company memberships...");

    while (reader.Read())
    {
        found = true;

        Console.WriteLine(
            $"User ID: {reader["UserId"]} | Memberships: {reader["MembershipCount"]}"
        );
    }

    if (!found)
    {
        Console.WriteLine("SUCCESS: No duplicate company memberships found.");
    }
    else
    {
        Console.WriteLine("WARNING: Duplicate memberships require review.");
    }
}
catch (Exception ex)
{
    Console.WriteLine("DATABASE CHECK FAILED:");
    Console.WriteLine(ex);
    Environment.ExitCode = 1;
}
