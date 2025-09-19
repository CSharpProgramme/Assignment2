using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2
{
    internal class PreferredCustomer : Customer
    {
        private decimal purchasesAmount;
        private int discountLevel;

        public PreferredCustomer(string lastName, string firstName, string address, string phone, 
            int customerNumber, bool mailingList, decimal purchasesAmount)
            : base(lastName, firstName, address, phone, customerNumber, mailingList)
        {
            PurchasesAmount = purchasesAmount;
            discountLevel = DiscountLevel;
        }

        public decimal PurchasesAmount
        {
            get 
            {return purchasesAmount;}
            set 
            {
                if (value >= 0)
                {
                    purchasesAmount = value;
                }
                else
                {
                    purchasesAmount = 0;
                    Console.WriteLine("Customer purchases amount should be a positive value");
                }
            }
        }

        public int DiscountLevel
        {
            get 
            {
                if (purchasesAmount >= 2000)
                {
                    return 10;
                }
                else if (purchasesAmount >= 1500)
                {
                    return 7;
                }
                else if (purchasesAmount >= 1000)
                {
                    return 6;
                }
                else if(purchasesAmount >= 500)
                {
                    return 5;
                }
                return 0;
            }
        }

        public override void DisplayRecord()
        {
            drawLine();
            Console.WriteLine($"| {"PREFERRRED CUSTOMER",38}  {"|",29}");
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
            Console.WriteLine($"| {"Purchase Amount",-15} | {("$" + PurchasesAmount),49} |");
            drawLine();
            Console.WriteLine($"| {"Discount Level",-15} | {(DiscountLevel + "%"),49} |");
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
