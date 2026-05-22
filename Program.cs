var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddGraphQLServer().AddQueryType<Query>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapGraphQL();
app.UseHttpsRedirection();
app.Run();

public record Livro(int Id, string Titulo, string Autor);

public class Query
{
    private readonly List<Livro> _livros = new()
    {
        new Livro(1, "O senhor dos Anéis", "Test"),
        new Livro(2, "O Hobbi", "test")
    };

    public IEnumerable<Livro> GetLivros() => _livros;
    public Livro? GetLivroPorId(int id) => _livros.FirstOrDefault(l => l.Id == id);

}