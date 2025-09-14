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

        public Person (string lastName, string firstName, string address, string phone)
        {
            this.lastName = lastName;
            this.firstName = firstName;
            this.address = address;
            this.phone = phone;
        }


    }
}
