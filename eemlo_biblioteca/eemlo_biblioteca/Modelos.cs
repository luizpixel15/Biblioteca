// Classe Livro - Reflete a tabela 'livros'
public class Livro
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public bool Disponivel { get; set; }

    public override string ToString()
    {
        string status = Disponivel ? "DISPONÍVEL" : "EMPRESTADO";
        return $"[ID: {Id}] [Status: {status}] Título: {Titulo} | Autor: {Autor}";
    }
}

// Classe Usuario - Reflete a tabela 'usuarios'
public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public int? LivroEmprestadoId { get; set; }

    public override string ToString()
    {
        string infoEmprestimo = LivroEmprestadoId.HasValue
            ? $" (Empréstimo ID: {LivroEmprestadoId.Value})"
            : " (Nenhum livro emprestado)";

        return $"[ID: {Id}] Nome: {Nome} | E-mail: {Email}{infoEmprestimo}";
    }
}