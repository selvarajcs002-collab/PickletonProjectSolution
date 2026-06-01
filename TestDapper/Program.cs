using System;
using System.Data;
using System.Linq;
using Dapper;
using Microsoft.Data.SqlClient;

string connStr = "Server=.\\SQLEXPRESS;Database=PickleOn;Trusted_Connection=True;TrustServerCertificate=True;";
using var conn = new SqlConnection(connStr);
var p = new DynamicParameters();
p.Add("@Mode", "GET_CONNECTIONS");
p.Add("@ReceiverId", 11);
p.Add("@RequesterId", 11);
p.Add("@OutMessage", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

try {
    var result = conn.Query<dynamic>("sp_manage_user_connections", p, commandType: CommandType.StoredProcedure).ToList();
    Console.WriteLine("Row count: " + result.Count);
    foreach (var r in result) {
        var dto = new {
            UserId = r.UserId,
            FullName = r.FullName ?? "User",
            Avatar = r.Avatar,
            Location = r.Location,
            PlayingLevel = r.PlayingLevel,
            FollowerCount = r.FollowerCount ?? 0,
            ConnectionCount = r.ConnectionCount ?? 0,
            IsFollowedByMe = r.IsFollowedByMe ?? false,
            IsConnectedByMe = r.IsConnectedByMe ?? false,
            IsConnectionAccepted = r.IsConnectionAccepted ?? false
        };
        Console.WriteLine("Mapped user: " + dto.UserId);
    }
} catch (Exception ex) {
    Console.WriteLine("EXCEPTION: " + ex.ToString());
}
