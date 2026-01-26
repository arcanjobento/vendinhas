using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vendinhas.Data
{
    public class Produtos
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Foto { get; set; }
        public DateTime DataRegistro {  get; set; }
    }
}
