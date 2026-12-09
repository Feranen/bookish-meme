//using System.Data;
//using System.Diagnostics.CodeAnalysis;

//var things = new List<object>() { 47, "test", 12, 4.555};

//int sum = 0;
//foreach (var item in things)
//{
//    Console.WriteLine(item);
//    if (item is int number)
//    {
//        sum += number;
//    }
//    //if (item is FamilyTicket ticket)
//    //{
//    //    ticket.add();
//    //}

//}
//Console.WriteLine(sum);

using Tickets.Models;
using Tickets.Services;

List<Ticket> tickets = new List<Ticket>()
{
    new Ticket() { Owner="Marek"},
    new StudentTicket(){ Owner = "Dorian"},
    new StudentTicket(){ Owner = "Oliwer"},
    new FamilyTicket(){ Owner = "Tak", People = 3},
};

var calculator = new PriceCalculator();

foreach (var ticket in tickets)
{
    Console.WriteLine($"{ticket.Owner}: {calculator.GetPrice(ticket):F2} zł");
}

Console.WriteLine($"Razem: {calculator.GetTotal(tickets):F2} zł");