using MySql.Data.MySqlClient;
using System;

public class DBManager
{
    // *** AJUSTE A STRING ABAIXO SE SUAS CREDENCIAIS FOREM DIFERENTES! ***
    private readonly string connectionString = "Server=localhost;Database=biblioteca_db;Uid=root;Pwd=;";

    public MySqlConnection GetConnection()
    {
        try
        {
            var connection = new MySqlConnection(connectionString);
            connection.Open();
            return connection;
        }
        catch (MySqlException ex)
        {
            Console.WriteLine($"\n❌ ERRO DE CONEXÃO COM O BANCO DE DADOS: {ex.Message}");
            Console.WriteLine("Verifique se o MySQL está rodando e se a string de conexão está correta.");
            return null;
        }
    }
}