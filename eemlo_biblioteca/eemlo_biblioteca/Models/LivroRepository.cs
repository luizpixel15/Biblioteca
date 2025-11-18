using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System;

public class LivroRepository
{
    private readonly DBManager _dbManager = new DBManager();

    // -----------------------------------------------------
    // C - CREATE (MODIFICADO: Recebe a quantidade de cópias)
    // -----------------------------------------------------
    public void Cadastrar(Livro livro, int quantidade)
    {
        using (var conn = _dbManager.GetConnection())
        {
            if (conn == null) return;

            // SQL permanece o mesmo, inserindo uma cópia por vez
            string sql = "INSERT INTO livros (titulo, autor, disponivel) VALUES (@titulo, @autor, @disponivel)";
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@titulo", livro.Titulo);
                cmd.Parameters.AddWithValue("@autor", livro.Autor);
                cmd.Parameters.AddWithValue("@disponivel", true); // Sempre disponível ao cadastrar

                // Repete o comando de INSERT para o número de cópias
                for (int i = 0; i < quantidade; i++)
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

    // -----------------------------------------------------
    // R - READ (Listar Todos)
    // -----------------------------------------------------
    public List<Livro> ListarTodos()
    {
        var livros = new List<Livro>();
        using (var conn = _dbManager.GetConnection())
        {
            if (conn == null) return livros;

            string sql = "SELECT id, titulo, autor, disponivel FROM livros";
            using (var cmd = new MySqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    livros.Add(new Livro
                    {
                        Id = reader.GetInt32("id"),
                        Titulo = reader.GetString("titulo"),
                        Autor = reader.GetString("autor"),
                        Disponivel = reader.GetBoolean("disponivel")
                    });
                }
            }
        }
        return livros;
    }

    // -----------------------------------------------------
    // U - UPDATE (Atualizar Disponibilidade)
    // -----------------------------------------------------
    public void AtualizarDisponibilidade(int livroId, bool disponivel)
    {
        using (var conn = _dbManager.GetConnection())
        {
            if (conn == null) return;

            string sql = "UPDATE livros SET disponivel = @disponivel WHERE id = @id";
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@disponivel", disponivel);
                cmd.Parameters.AddWithValue("@id", livroId);
                cmd.ExecuteNonQuery();
            }
        }
    }

    // -----------------------------------------------------
    // NOVO: Conta quantas cópias de um título estão disponíveis
    // -----------------------------------------------------
    public int ContarCopiasDisponiveis(string titulo)
    {
        using (var conn = _dbManager.GetConnection())
        {
            if (conn == null) return 0;

            string sql = "SELECT COUNT(*) FROM livros WHERE titulo = @titulo AND disponivel = TRUE";
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@titulo", titulo);
                // ExecuteScalar retorna o primeiro valor da primeira linha (neste caso, a contagem)
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }

    // -----------------------------------------------------
    // MODIFICADO: Busca A PRIMEIRA cópia disponível do título (para empréstimo)
    // -----------------------------------------------------
    public Livro BuscarPrimeiraCopiaDisponivelPorTitulo(string titulo)
    {
        using (var conn = _dbManager.GetConnection())
        {
            if (conn == null) return null;

            // Busca a primeira cópia que tenha o título e esteja disponível
            string sql = "SELECT id, titulo, autor, disponivel FROM livros WHERE titulo = @titulo AND disponivel = TRUE LIMIT 1";
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@titulo", titulo);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Livro
                        {
                            Id = reader.GetInt32("id"),
                            Titulo = reader.GetString("titulo"),
                            Autor = reader.GetString("autor"),
                            Disponivel = reader.GetBoolean("disponivel")
                        };
                    }
                }
            }
        }
        return null;
    }
}