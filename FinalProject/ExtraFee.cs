using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject
{
    public class ExtraFee
    {
        public int Id { get; set; }

        public string Type { get; set; } 
        public double Cost { get; set; }

        
        public Contract Contract { get; set; } = new Contract();
    }
}
