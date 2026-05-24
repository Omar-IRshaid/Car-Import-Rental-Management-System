using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject
{
    public class Contract
    {
        public int Id { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime? ActualReturnDate { get; set; }

        public double Cost { get; set; }

        // many Contracts -> 1 Customer
        public Customer Customer { get; set; } = new Customer();

        // many Contracts -> 1 Car
        public Car Car { get; set; } = new Car();

        // many Contracts -> 1 RentalAgent
        public RentalAgent RentalAgent { get; set; } = new RentalAgent();

        // 1 Contract -> * ExtraFees
        public List<ExtraFee> ExtraFees { get; set; } = new List<ExtraFee>();
    }
}
