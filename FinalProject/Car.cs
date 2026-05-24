using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject
{
    public enum CarStatus
    {
        Available,
        Rented
    }

    public class Car
    {
        public int Id { get; set; }

        public string Model { get; set; }
        public string Brand { get; set; }
        public string Color { get; set; }

        public double CostPerDay { get; set; }   // "Cost" in your diagram (per day)
        public double ProdYear { get; set; }
        public CarStatus Status { get; set; } = CarStatus.Available;

        // many Cars -> 1 Supplier (nav on both ends)
        public Supplier Supplier { get; set; } = new Supplier();

        // 1 Car -> * Contracts
        public List<Contract> Contracts { get; set; } = new List<Contract>();
    }
}
