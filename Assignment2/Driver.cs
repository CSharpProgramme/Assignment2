using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2
{
    internal class Driver
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter your customer id: ");
            int cID = int.Parse(Console.ReadLine());

            Console.WriteLine("Please enter your last name: ");
            string lName = Console.ReadLine();

            Console.WriteLine("Please enter your first name: ");
            string fName = Console.ReadLine();

            Console.WriteLine("Please enter your address: ");
            string address = Console.ReadLine();

            Console.WriteLine("Please enter your phone number: ");
            string phone = Console.ReadLine();

            Console.WriteLine("Do you want to join the mailing list: (Y/N)");
            bool answer = Console.ReadLine().ToUpper() == "Y";

            Console.WriteLine("Please enter your purchased amount: ");
            decimal purchasedAmount = decimal.Parse(Console.ReadLine());

            Person person = new Person(lName, fName, address, phone);
            person.DisplayRecord();
            Console.WriteLine("\n");
            Customer customer = new Customer(lName, fName, address, phone, cID, answer);
            customer.DisplayRecord();
            Console.WriteLine("\n");
            PreferredCustomer pCustomer = new PreferredCustomer(lName, fName, address, phone, cID, answer, purchasedAmount);
            pCustomer.DisplayRecord();
        }
    }
}
