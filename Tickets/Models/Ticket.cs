using System;
using System.Collections.Generic;
using System.Text;

namespace Tickets.Models
{
    public class Ticket
    {
        public string Owner { get; set; } = "";

        public virtual decimal GetPrice()
        {
            return 25m;
        }
        public override string ToString()
        {
            return $"{Owner}: {GetPrice():F2} zł";
        }
    }
}
