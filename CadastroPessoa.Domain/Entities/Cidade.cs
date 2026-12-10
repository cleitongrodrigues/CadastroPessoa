using System;
using System.Collections.Generic;
using System.Text;

namespace CadastroPessoa.Domain.Entities
{
    public class Cidade
    {
        public int id { get; set; }
        public string nome { get; set; } = string.Empty;
        public string? uf { get; set; } 
    }
}
