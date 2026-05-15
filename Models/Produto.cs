using System.ComponentModel.DataAnnotations;

namespace Carro_MVC.Models;

public class Produto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O modelo é obrigatório.")]
    public string Modelo { get; set; } = string.Empty;

    public int Ano { get; set; }

    [Required(ErrorMessage = "O preço é obrigatório.")]
    public decimal Preco { get; set; }

    public string? Comentario { get; set; }

    public DateTime DataCadastro { get; set; } = DateTime.Now;
}