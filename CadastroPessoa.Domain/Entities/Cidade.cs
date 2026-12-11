using System;
using System.Collections.Generic;
using System.Text;

namespace CadastroPessoa.Domain.Entities
{
    public class Cidade : Entity
    {
        public string Nome { get; set; } = string.Empty;
        public string? Uf { get; set; } 
    }
}
