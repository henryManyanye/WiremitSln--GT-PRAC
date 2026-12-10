using System.Data;
using System.IO;
using System.Transactions;
using Microsoft.Data.Sqlite;
using Wiremit.Models;

namespace Wiremit.Services;

public class TransferService()
{
    IConfigurationRoot config;
    string dbpath;

    public void initialiaseDatabase()
    {
        config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", false, true)
            .AddEnvironmentVariables()
            .Build();

        dbpath = Path.Combine(Directory.GetCurrentDirectory(), "wiremit.db");

        Console.WriteLine($"Database Path: {dbpath}");
        if (!File.Exists(dbpath))
        {
            using (File.Create(dbpath, 4096, FileOptions.Asynchronous))
                ;

            string schemaScript = config.GetValue<string>("Files:schema_script");
            string queriesScript = config.GetValue<string>("Files:queries_script");

            using StreamReader sr = new StreamReader(schemaScript);
            string script = sr.ReadToEnd();

            try
            {
                using var connection = new SqliteConnection($"Filename={dbpath}");
                connection.Open();

                using var command = connection.CreateCommand();
                command.CommandText = script;

                command.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
    }

    public async Task Transfer(Wiremit.Models.Transaction transaction)
    {
        try
        {
            using (var connection = new SqliteConnection($"Filename={dbpath}"))
            {
                connection.Open();

                using var command = connection.CreateCommand();
                command.CommandText = $"""
                        INSERT INTO transfers
                        VALUES($id, $customer_id, $recipient_id, $amount, $fee, $total, $status, $created_at);
                    """;

                command.Parameters.AddWithValue("$id", transaction.id);
                command.Parameters.AddWithValue("$customer_id", transaction.customerId);
                command.Parameters.AddWithValue("$recipient_id", transaction.recipientId);
                command.Parameters.AddWithValue("$amount", transaction.amount);
                command.Parameters.AddWithValue("$fee", transaction.fee);
                command.Parameters.AddWithValue("$total", transaction.total);
                command.Parameters.AddWithValue("$status", transaction.status);
                command.Parameters.AddWithValue("$created_at", transaction.createdAt);

                int rows = command.ExecuteNonQuery();
                Console.WriteLine($"Affected rows: {rows}");
            }
        }
        catch (SqliteException e)
        {
            Console.WriteLine(e);
        }
    }

    public async Task<bool> GetCustomer(long id)
    {
        try
        {
            using var connection = new SqliteConnection($"Filename={dbpath}");
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = $"""
                    SELECT * FROM customers
                    WHERE id = {id};
                """;

            using var reader = command.ExecuteReader();

            return reader.HasRows;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }
    }

    public async Task<bool> GetCustomerAndRecipient(Transfer transfer)
    {
        try
        {
            using var connection = new SqliteConnection($"Filename={dbpath}");
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText =
                @$"
                SELECT customer_id FROM recipients
                WHERE id = {transfer.recipientId} AND customer_id = {transfer.customerId};
            ";

            using var reader = command.ExecuteReader();

            return reader.HasRows;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }
    }

    public async Task<List<Wiremit.Models.Transaction>> GetTransfer(string id)
    {
        try
        {
            using var connection = new SqliteConnection($"Filename={dbpath}");
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText =
                @$"
                SELECT * FROM transfers
                WHERE id = $id;
            ";

            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();

            if (reader.HasRows)
            {
                Console.WriteLine($"Reader has rows {reader.HasRows}");
                System.Data.DataTable table = new System.Data.DataTable();
                table.Load(reader);

                List<Wiremit.Models.Transaction> transfers = new List<Wiremit.Models.Transaction>();
                transfers = (
                    from DataRow dr in table.Rows
                    select new Wiremit.Models.Transaction()
                    {
                        id = dr["id"].ToString(),
                        customerId = Convert.ToInt64(dr["customer_id"]),
                        recipientId = Convert.ToInt64(dr["recipient_id"]),
                        amount = Convert.ToDecimal(dr["amount"]),
                        fee = Convert.ToDecimal(dr["fee"]),
                        total = Convert.ToDecimal(dr["total"]),
                        status = dr["status"].ToString(),
                        createdAt = dr["created_at"].ToString(),
                    }
                ).ToList();

                return transfers;
            }
            else
            {
                Console.WriteLine($"Reader has rows {reader.HasRows}");
                List<Wiremit.Models.Transaction> transfers = new List<Wiremit.Models.Transaction>();
                return transfers;
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new List<Wiremit.Models.Transaction>();
            ;
        }
    }

    public async Task<List<Wiremit.Models.Transaction>> GetCustomerTransfers(long id, string status)
    {
        try
        {
            using var connection = new SqliteConnection($"Filename={dbpath}");
            connection.Open();

            using var command = connection.CreateCommand();
            if (status is not null)
            {
                command.CommandText =
                    @$"
                SELECT * FROM transfers
                WHERE customer_id = $id AND status = $status
                ORDER BY created_at DESC;
            ";
                command.Parameters.AddWithValue("$status", status);
            }
            else
            {
                command.CommandText =
                    @$"
                SELECT * FROM transfers
                WHERE customer_id = $id
                ORDER BY created_at DESC;
            ";
            }

            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();

            if (reader.HasRows)
            {
                Console.WriteLine($"Reader has rows {reader.HasRows}");
                System.Data.DataTable table = new System.Data.DataTable();
                table.Load(reader);

                List<Wiremit.Models.Transaction> transfers = new List<Wiremit.Models.Transaction>();
                transfers = (
                    from DataRow dr in table.Rows
                    select new Wiremit.Models.Transaction()
                    {
                        id = dr["id"].ToString(),
                        customerId = Convert.ToInt64(dr["customer_id"]),
                        recipientId = Convert.ToInt64(dr["recipient_id"]),
                        amount = Convert.ToDecimal(dr["amount"]),
                        fee = Convert.ToDecimal(dr["fee"]),
                        total = Convert.ToDecimal(dr["total"]),
                        status = dr["status"].ToString(),
                        createdAt = dr["created_at"].ToString(),
                    }
                ).ToList();

                return transfers;
            }
            else
            {
                Console.WriteLine($"Reader has rows {reader.HasRows}");
                List<Wiremit.Models.Transaction> transfers = new List<Wiremit.Models.Transaction>();
                return transfers;
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new List<Wiremit.Models.Transaction>();
            ;
        }
    }

    public async Task<int> CancelPendingTransfer(string id)
    {
        try
        {
            using (var connection = new SqliteConnection($"Filename={dbpath}"))
            {
                connection.Open();

                using var command = connection.CreateCommand();
                command.CommandText = $"""
                        UPDATE transfers
                        SET status = 'CANCELLED'
                        WHERE id = $id;
                    """;

                command.Parameters.AddWithValue("$id", id);

                int rows = command.ExecuteNonQuery();
                Console.WriteLine($"Affected rows: {rows}");
                return rows;
            }
        }
        catch (SqliteException e)
        {
            Console.WriteLine(e);
            return 0;
        }
    }

    public async Task<bool> isDatabaseReachable()
    {
        if (!File.Exists(dbpath))
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    public decimal calculateFee(decimal amount)
    {
        decimal fee = Math.Round(amount * 0.03m, 2);
        if (fee < 2)
        {
            fee = 2;
        }

        return fee;
    }
}
