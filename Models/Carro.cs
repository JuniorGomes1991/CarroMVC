using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Carro_MVC.Models
{
    public class Carro
    {
        
        public int Id {get; set;}

        [Required]
        public string Nome { get; set; }

        public string Modelo { get; set; }

        [Required]
        public int Ano { get; set; }

        [Required]
        [Range(0, 10)]
        public decimal Nota { get; set; }

        public string Comentario { get; set; }

    }
}









