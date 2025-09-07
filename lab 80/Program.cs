using System;
using System.Collections.Generic;

namespace lab80
{
    internal class Program
    {
        static void AddContact(ref List<string> names,ref List<string> phoneNumbers)
        {
            Console.WriteLine("Enter the new contact name: ");
            names.Add(Console.ReadLine());

            Console.WriteLine("Enter the new contact phone number: ");
            phoneNumbers.Add(Console.ReadLine());
        }

        static void DisplayContacts(List<string> names, List<string> phoneNumbers)
        {
            for (int i = 0; i < names.Count; i++)
            {
                Console.WriteLine($"{names[i]} -> {phoneNumbers[i]}");
            }
        }

        static void Main(string[] args)
        {
            List<string> names = new List<string>();
            List<string> phoneNumbers = new List<string>();
            int menu = -1;

            while (menu != 0)
            {
                Console.WriteLine("1 - Add Contact");
                Console.WriteLine("2 - Display Contacts");
                Console.WriteLine("0 - Exit");
                Console.Write("Enter your choice: ");

                
                menu = int.Parse(Console.ReadLine());

                if (menu == 1)
                {
                    AddContact(ref names,ref phoneNumbers);
                }
                else if (menu == 2)
                {
                    DisplayContacts(names, phoneNumbers);
                }
                else if (menu == 0)
                {
                    Console.WriteLine("Exiting");
                }
                else
                {
                    Console.WriteLine("error");
                }
            }
        }
    }
}