using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject
{
    public class Customer
    {
        public int Id { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }

        public string LicenseNo { get; set; } 
        public string Address { get; set; }

        // 1 Customer -> * Contracts
        public List<Contract> Contracts { get; set; } = new List<Contract>();
    }
}
