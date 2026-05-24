using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject
{
    public enum RentalAgentStatus
    {
        Activated,
        Deactivated
    }

    public class RentalAgent : User
    {
        public RentalAgentStatus Status { get; set; } = RentalAgentStatus.Activated;
        public string Address { get; set; }
        public decimal Salary { get; set; }

        // 1 RentalAgent -> * Contracts
        public List<Contract> Contracts { get; set; }
    }
}
