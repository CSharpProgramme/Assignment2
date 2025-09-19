using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2
{
    internal class Person
    {
        private string lastName;
        private string firstName;
        private string address;
        private string phone;

        public Person(string lastName, string firstName, string address, string phone)
        {
            this.lastName = lastName;
            this.firstName = firstName;
            this.address = address;
            this.phone = phone;
        }

        public string LastName
        { 
            get { return lastName; } 
            set {this.lastName = value; }
        }

        public string FirstName
        {
            get { return firstName; }
            set {this.firstName = value; }
        }

        public string Address
        {
            get { return address; }
            set {this.address = value; }
        }

        public string Phone
        {
            get { return phone; }
            set {this.phone = value; }
        }

        public virtual void DisplayRecord()
        {
            drawLine();
            Console.WriteLine($"| {"PERSON",38}  {"|",29}");
            drawLine();
            Console.WriteLine($"| {"Last Name",-15} | {LastName,-49} |");
            drawLine();
            Console.WriteLine($"| {"First Name",-15} | {FirstName,-49} |");
            drawLine();
            Console.WriteLine($"| {"Address",-15} | {Address,-49} |");
            drawLine();
            Console.WriteLine($"| {"Phone Number",-15} | {Phone,49} |");
            drawLine();
        }

        public virtual void drawLine()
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
