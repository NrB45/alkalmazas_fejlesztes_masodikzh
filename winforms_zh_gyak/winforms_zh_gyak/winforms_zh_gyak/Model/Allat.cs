using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace winforms_zh_gyak.Model
{
    public class Allat
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string Faj { get; set; }

        [Required]
        public int Eletkor { get; set; }

        [Required]
        public double Tomeg { get; set; }

        [Required]
        public string Nem { get; set; }

        [Required]
        public string Nev { get; set; }

    }
}
