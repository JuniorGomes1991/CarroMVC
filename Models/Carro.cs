using System.ComponentModel.DataAnnotations;

namespace Carro_MVC.Models;

public class Carro
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório.")]
    public string Nome { get; set; } = string.Empty; // Inicializado com valor vazio padrão

    [Required(ErrorMessage = "O modelo é obrigatório.")]
    public string Modelo { get; set; } = string.Empty; // Inicializado com valor vazio padrão

    public int Ano { get; set; }

    public string? Comentario { get; set; } // O '?' diz ao compilador que este campo PODE ser nulo
}








