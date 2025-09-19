using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2
{
    internal class Customer : Person
    {
        private int customerNumber;
        private bool mailingList;

        public Customer(string lastName, string firstName, string address, string phone, int customerNumber, bool mailingList) :
         base(firstName, lastName, address, phone)
        {
            CustomerNumber = customerNumber;
            MailingList = mailingList;
        }

        public int CustomerNumber
        {
            get
            {
                return customerNumber;
            }
            set
            {
                if (value > 0)
                {
                    customerNumber = value;
                }
                else
                {
                    customerNumber = 99999;
                    Console.WriteLine("Customer number should be a positive integer value.");
                }
            }
        }

        public bool MailingList
        {  
            get { return mailingList; }
            set { this.mailingList = value; } 
        }

        public override void DisplayRecord()
        {
            drawLine();
            Console.WriteLine($"| {"CUSTOMER",38}  {"|",29}");
            drawLine();
            Console.WriteLine($"| {"Customer number",-15} | {CustomerNumber,49} |");
            drawLine();
            Console.WriteLine($"| {"Last Name",-15} | {LastName,-49} |");
            drawLine();
            Console.WriteLine($"| {"First Name",-15} | {FirstName,-49} |");
            drawLine();
            Console.WriteLine($"| {"Address",-15} | {Address,-49} |");
            drawLine();
            Console.WriteLine($"| {"Phone Number",-15} | {Phone,49} |");
            drawLine();
            Console.WriteLine($"| {"Mailing list",-15} | {(MailingList ? "Yes" : "No"),-49} |");
            drawLine();
        }

        public override void drawLine()
        {
            Console.Write("|");
            for (int i = 0; i < 69; i++)
            {
                Console.Write("-");
            }
            Console.WriteLine("|");
        }
    }
}
