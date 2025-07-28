using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaTelefonica.Models
{
    public class Contato
    {
        public int Id { get; set; } // Id é uma propriedade 
        public string Nome { get; set; } // { } = pode solicitar o valor (get) e alterar o valor, colocar valor por meio do (set) 
        public string Telefone { get; set; }  // get: int x = Contato.Id | set: contato.Telefone = 10
    }
}
