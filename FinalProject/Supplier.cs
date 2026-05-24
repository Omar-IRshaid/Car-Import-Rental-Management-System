using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; } 
        public string Email { get; set; }

        // 1 Supplier -> * Cars
        public List<Car> Cars { get; set; } = new List<Car>();
    }
}
