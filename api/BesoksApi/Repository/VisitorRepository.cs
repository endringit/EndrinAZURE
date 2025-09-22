using System.Data;
using Microsoft.Data.SqlClient;
using BesoksApi.Models;

namespace BesoksApi.Repository
{
    public class VisitorRepository
    {
        private readonly string _connString;
        public VisitorRepository()
        {
            _connString = Environment.GetEnvironmentVariable("SqlConnection") 
                          ?? throw new InvalidOperationException("SqlConnection setting missing");
        }

        public async Task<int> RegisterVisitAsync(string name, string email, string company, string hostEmail, string purpose)
        {
            using var conn = new SqlConnection(_connString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand(@"
MERGE Visitors AS target
USING (SELECT @Email AS Email) AS src
ON target.Email = src.Email
WHEN MATCHED THEN
    UPDATE SET Name = @Name, Company = @Company
WHEN NOT MATCHED THEN
    INSERT (Name, Email, Company) VALUES (@Name, @Email, @Company)
OUTPUT inserted.Id;", conn);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Company", (object?)company ?? DBNull.Value);

            var visitorIdObj = await cmd.ExecuteScalarAsync();
            var visitorId = Convert.ToInt32(visitorIdObj);

            using var cmd2 = new SqlCommand(@"
INSERT INTO Visits (VisitorId, HostEmail, Purpose, CheckInUtc)
VALUES (@VisitorId, @HostEmail, @Purpose, SYSUTCDATETIME());
SELECT SCOPE_IDENTITY();", conn);
            cmd2.Parameters.AddWithValue("@VisitorId", visitorId);
            cmd2.Parameters.AddWithValue("@HostEmail", hostEmail);
            cmd2.Parameters.AddWithValue("@Purpose", purpose);

            var visitIdObj = await cmd2.ExecuteScalarAsync();
            return Convert.ToInt32(visitIdObj);
        }

        public async Task<bool> CheckoutAsync(int visitId)
        {
            using var conn = new SqlConnection(_connString);
            await conn.OpenAsync();
            using var cmd = new SqlCommand(@"
UPDATE Visits SET CheckOutUtc = SYSUTCDATETIME()
WHERE Id = @Id AND CheckOutUtc IS NULL;", conn);
            cmd.Parameters.AddWithValue("@Id", visitId);
            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<List<Visit>> GetActiveVisitsAsync()
        {
            using var conn = new SqlConnection(_connString);
            await conn.OpenAsync();
            using var cmd = new SqlCommand(@"
SELECT v.Id, v.VisitorId, v.HostEmail, v.Purpose, v.CheckInUtc, v.CheckOutUtc
FROM Visits v WHERE v.CheckOutUtc IS NULL ORDER BY v.CheckInUtc DESC;", conn);

            var list = new List<Visit>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Visit(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetDateTime(4),
                    reader.IsDBNull(5) ? null : reader.GetDateTime(5)
                ));
            }
            return list;
        }
    }
}
