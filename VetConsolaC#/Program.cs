using System;
using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;

class Program
{
    static void Main()
    {
        // Tu IP local y los puertos mapeados en Docker
        string sqlConnString = "Server=192.168.1.16,1433;Database=VetDB;User Id=sa;Password=TuPasswordSeguro123!;Encrypt=False;";
        string mariaConnString = "Server=192.168.1.16;Port=3307;Database=VetDB;Uid=root;Pwd=TuPasswordSeguro123!;";

        Console.WriteLine("==============================================");
        Console.WriteLine("   VET SYSTEM - DOCKER CONTAINER ACCESS");
        Console.WriteLine("==============================================\n");

        // --- CONSULTA A SQL SERVER ---
        Console.WriteLine(">>>> SOURCE: SQL SERVER CONTAINER <<<<");
        ReadSpeciesSQL(sqlConnString);

        Console.WriteLine("\n----------------------------------------------\n");

        // --- CONSULTA A MARIADB ---
        Console.WriteLine(">>>> SOURCE: MARIADB CONTAINER <<<<");
        ReadSpeciesMaria(mariaConnString);

        Console.WriteLine("\n==============================================");
        Console.WriteLine("   PROCESS FINISHED SUCCESSFULLY");
        Console.WriteLine("==============================================");

        // En Docker (Container Mode), no usamos ReadKey para evitar errores de consola
        System.Threading.Thread.Sleep(2000);
    }

    static void ReadSpeciesSQL(string connectionString)
    {
        try
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();
            var command = new SqlCommand("SELECT idSpecies, speciesName FROM Species", connection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"[SQL] ID: {reader[0]} | Name: {reader[1]}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"!!! SQL SERVER ERROR: {ex.Message}");
        }
    }

    static void ReadSpeciesMaria(string connectionString)
    {
        try
        {
            using var connection = new MySqlConnection(connectionString);
            connection.Open();
            var command = new MySqlCommand("SELECT idSpecies, speciesName FROM Species", connection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"[MARIA] ID: {reader[0]} | Name: {reader[1]}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"!!! MARIADB ERROR: {ex.Message}");
        }
    }
}