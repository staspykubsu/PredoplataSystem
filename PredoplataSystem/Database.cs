using Npgsql;
using System;

namespace PredoplataSystem
{
    public static class Database
    {
        private static string connectionString =
            "Server=localhost;Port=5432;UserID=postgres;Password=postpass;Database=predoplata_db";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }
    }
}