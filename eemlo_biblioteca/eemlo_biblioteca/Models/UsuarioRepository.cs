using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System;

public class UsuarioRepository
{
    private readonly DBManager _dbManager = new DBManager();

    // C - CREATE
    public void Cadastrar(Usuario usuario)
    {
        using (var conn = _dbManager.GetConnection())
        {
            if (conn == null) return;

            string sql = "INSERT INTO usuarios (nome, email) VALUES (@nome, @email)";
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@nome", usuario.Nome);
                cmd.Parameters.AddWithValue("@email", usuario.Email);

                try
                {
                    cmd.ExecuteNonQuery();
                    Console.WriteLine("\n✅ Usuário cadastrado com sucesso no Banco de Dados!");
                }
                catch (MySqlException ex) when (ex.Number == 1062)
                {
                    Console.WriteLine($"\n❌ Erro: O e-mail '{usuario.Email}' já está cadastrado.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n❌ Erro ao cadastrar usuário: {ex.Message}");
                }
            }
        }
    }

    // R - READ
    public List<Usuario> ListarTodos()
    {
        var usuarios = new List<Usuario>();
        using (var conn = _dbManager.GetConnection())
        {
            if (conn == null) return usuarios;

            string sql = "SELECT id, nome, email, livro_emprestado_id FROM usuarios";
            using (var cmd = new MySqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    usuarios.Add(new Usuario
                    {
                        Id = reader.GetInt32("id"),
                        Nome = reader.GetString("nome"),
                        Email = reader.GetString("email"),
                        // Lida com valores NULL do banco de dados
                        LivroEmprestadoId = reader.IsDBNull(3) ? (int?)null : reader.GetInt32("livro_emprestado_id")
                    });
                }
            }
        }
        return usuarios;
    }

    // U - UPDATE (Status de Empréstimo)
    public void AtualizarEmprestimo(int usuarioId, int? livroId)
    {
        using (var conn = _dbManager.GetConnection())
        {
            if (conn == null) return;

            string sql = "UPDATE usuarios SET livro_emprestado_id = @livroId WHERE id = @usuarioId";
            using (var cmd = new MySqlCommand(sql, conn))
            {
                // Converte null para DBNull.Value
                cmd.Parameters.AddWithValue("@livroId", livroId.HasValue ? (object)livroId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@usuarioId", usuarioId);

                cmd.ExecuteNonQuery();
            }
        }
    }

    // Método auxiliar para buscar por Email
    public Usuario BuscarPorEmail(string email)
    {
        using (var conn = _dbManager.GetConnection())
        {
            if (conn == null) return null;

            string sql = "SELECT id, nome, email, livro_emprestado_id FROM usuarios WHERE email = @email LIMIT 1";
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@email", email);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Usuario
                        {
                            Id = reader.GetInt32("id"),
                            Nome = reader.GetString("nome"),
                            Email = reader.GetString("email"),
                            LivroEmprestadoId = reader.IsDBNull(3) ? (int?)null : reader.GetInt32("livro_emprestado_id")
                        };
                    }
                }
            }
        }
        return null;
    }
}