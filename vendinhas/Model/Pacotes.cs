using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vendinhas.Model
{
    public class Pacotes
    {
        [Key]
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Foto { get; set; }
        public string Quantidade { get; set; }
        public string Estado { get; set; }

        public DateTime DataAbertura { get; set; } = DateTime.Now;
        public DateTime DataFecho { get; set; }

    }
}
