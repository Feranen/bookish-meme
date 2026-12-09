using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Tickets.Models;

namespace Tickets.Services
{
    public class PriceCalculator
    {
        //public decimal GetPrice(Ticket ticket)
        //{
        //    if (ticket is StudentTicket)
        //    {
        //        return 15m;
        //    }
        //    if (ticket is SeniorTicket)
        //    {
        //        return 12m;
        //    }

        //    if (ticket is FamilyTicket family)
        //    {
        //        return 18m * family.People;
        //    }
        //    return 25m;

        //}
        public decimal GetTotal(List<Ticket> tickets)
        {
            decimal total = 0m;
            foreach (Ticket ticket in tickets)
            {
                total += ticket.GetPrice(ticket);
            }
            return total;
        }
    }
}
