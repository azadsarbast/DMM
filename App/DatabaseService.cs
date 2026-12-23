using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DMM.App;

public sealed class DatabaseService
{
    private const string DefaultConnectionString =
        "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DBDMM;Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

    public string ConnectionString { get; }

    public DatabaseService()
    {
        ConnectionString = ResolveConnectionString();
    }

    private static string ResolveConnectionString()
    {
        var efConn = ConfigurationManager.ConnectionStrings["DBDMMEntities1"]?.ConnectionString;
        if (!string.IsNullOrWhiteSpace(efConn))
        {
            const string marker = "provider connection string=\"";
            var idx = efConn.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (idx >= 0)
            {
                var start = idx + marker.Length;
                var end = efConn.IndexOf('"', start);
                if (end > start)
                {
                    var inner = efConn.Substring(start, end - start);
                    if (!inner.Contains("TrustServerCertificate", StringComparison.OrdinalIgnoreCase))
                    {
                        inner += ";TrustServerCertificate=True";
                    }
                    return inner;
                }
            }
            if (!efConn.Contains("metadata=", StringComparison.OrdinalIgnoreCase))
            {
                return efConn;
            }
        }

        return DefaultConnectionString;
    }

    public void EnsureDatabase()
    {
        var builder = new SqlConnectionStringBuilder(ConnectionString);
        var dbName = string.IsNullOrWhiteSpace(builder.InitialCatalog) ? "DBDMM" : builder.InitialCatalog;
        builder.InitialCatalog = "master";

        using (var masterConn = new SqlConnection(builder.ConnectionString))
        {
            masterConn.Open();
            using var cmd = masterConn.CreateCommand();
            cmd.CommandText = $"""
                IF DB_ID(N'{dbName.Replace("'", "''")}') IS NULL
                BEGIN
                    CREATE DATABASE [{dbName.Replace("]", "]]")}];
                END
                """;
            cmd.ExecuteNonQuery();
        }

        using var conn = OpenConnection();
        var batches = new[]
        {
            """
            IF OBJECT_ID(N'dbo.TB_Customers', N'U') IS NULL
            CREATE TABLE [dbo].[TB_Customers] (
                [ID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                [FullName] NVARCHAR(MAX) NULL,
                [PhoneNumber] NVARCHAR(50) NULL,
                [Address] NVARCHAR(MAX) NULL,
                [Debit] FLOAT NULL,
                [DateAndTime] DATETIME NULL
            );
            """,
            """
            IF OBJECT_ID(N'dbo.TB_Suppliers', N'U') IS NULL
            CREATE TABLE [dbo].[TB_Suppliers] (
                [ID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                [FullName] NVARCHAR(MAX) NULL,
                [PhoneNumber] NVARCHAR(50) NULL,
                [Address] NVARCHAR(MAX) NULL,
                [Debit] FLOAT NULL,
                [DateAndTime] DATETIME NULL
            );
            """,
            """
            IF OBJECT_ID(N'dbo.TB_Debit_Customer', N'U') IS NULL
            CREATE TABLE [dbo].[TB_Debit_Customer] (
                [ID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                [ID_Supplier] INT NULL FOREIGN KEY REFERENCES [dbo].[TB_Customers]([ID]) ON DELETE CASCADE,
                [SupplierName] NVARCHAR(MAX) NULL,
                [FullName] NVARCHAR(MAX) NULL,
                [Debit] FLOAT NULL,
                [DateAndTime] DATETIME NULL
            );
            """,
            """
            IF OBJECT_ID(N'dbo.TB_Debit_Supplier', N'U') IS NULL
            CREATE TABLE [dbo].[TB_Debit_Supplier] (
                [ID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                [ID_Supplier] INT NULL FOREIGN KEY REFERENCES [dbo].[TB_Suppliers]([ID]) ON DELETE CASCADE,
                [SupplierName] NVARCHAR(MAX) NULL,
                [FullName] NVARCHAR(MAX) NULL,
                [Debit] FLOAT NULL,
                [DateAndTime] DATETIME NULL
            );
            """,
            """
            IF OBJECT_ID(N'dbo.TB_PaymentCustomers', N'U') IS NULL
            CREATE TABLE [dbo].[TB_PaymentCustomers] (
                [ID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                [ID_Supplier] INT NULL FOREIGN KEY REFERENCES [dbo].[TB_Customers]([ID]),
                [SupplierName] NVARCHAR(MAX) NULL,
                [Payment] FLOAT NULL,
                [DateAndTime] DATETIME NULL
            );
            """,
            """
            IF OBJECT_ID(N'dbo.TB_PaymentSupplier', N'U') IS NULL
            CREATE TABLE [dbo].[TB_PaymentSupplier] (
                [ID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                [ID_Supplier] INT NULL FOREIGN KEY REFERENCES [dbo].[TB_Suppliers]([ID]) ON DELETE CASCADE,
                [SupplierName] NVARCHAR(MAX) NULL,
                [Payment] FLOAT NULL,
                [DateAndTime] DATETIME NULL
            );
            """,
            """
            IF OBJECT_ID(N'dbo.TB_User', N'U') IS NULL
            CREATE TABLE [dbo].[TB_User] (
                [ID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                [FullName] NVARCHAR(50) NULL,
                [UserName] NVARCHAR(50) NULL,
                [Password] NVARCHAR(50) NULL,
                [Role] NVARCHAR(50) NULL,
                [DateAndTime] DATETIME NULL
            );
            """,
            """
            IF NOT EXISTS (SELECT 1 FROM [dbo].[TB_User] WHERE [UserName] = N'admin')
            INSERT INTO [dbo].[TB_User] ([FullName], [UserName], [Password], [Role], [DateAndTime])
            VALUES (N'Administrator', N'admin', N'admin', N'مدير', GETDATE());
            """
        };

        foreach (var sql in batches)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }
    }

    public SqlConnection OpenConnection()
    {
        var conn = new SqlConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    public DataTable Query(string sql, params SqlParameter[] parameters)
    {
        using var conn = OpenConnection();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters.Length > 0)
        {
            cmd.Parameters.AddRange(parameters);
        }
        using var adapter = new SqlDataAdapter(cmd);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    public int Execute(string sql, params SqlParameter[] parameters)
    {
        using var conn = OpenConnection();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters.Length > 0)
        {
            cmd.Parameters.AddRange(parameters);
        }
        return cmd.ExecuteNonQuery();
    }

    public bool ValidateUser(string userName, string password, out string fullName, out string role)
    {
        fullName = string.Empty;
        role = string.Empty;

        var table = Query(
            "SELECT TOP 1 FullName, Role FROM dbo.TB_User WHERE UserName = @u AND Password = @p",
            new SqlParameter("@u", userName),
            new SqlParameter("@p", password));

        if (table.Rows.Count == 0)
        {
            return false;
        }

        fullName = table.Rows[0]["FullName"]?.ToString() ?? userName;
        role = table.Rows[0]["Role"]?.ToString() ?? "";
        return true;
    }
}
