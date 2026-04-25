using Npgsql;

const string connectionString = "Server=localhost;Database=exam-2;User Id=postgres;Password=mansur211";
using var connection = new NpgsqlConnection(connectionString);
connection.Open();

var sql = "select * from customers";
var command = new NpgsqlCommand(sql, connection);

var reader = command.ExecuteReader();
System.Console.WriteLine("ID\tName\tCapacity");
while (reader.Read())
{
    System.Console.WriteLine($"{reader[0]}\t{reader[1]}\treader[2]");
}