using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _8192025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // program starts here
            Counting(3, 10);
            StrangerDanger();
        }

        static void Counting(int n1, int n2)
        {
            int answer = n1 + n2;
            Console.WriteLine($"{n1}+{n2}={answer}");
            // console.readline(); is used to keep the console windown open
            // IMPORTANT....always put a semicolon at the end of every statement twin
        }

        static void StrangerDanger()
        {
            Console.WriteLine("uh oh its a strange man coming towards you n asking you if you want some candy. what do you do twin?");
            Console.WriteLine("1; run away and tell a trusted adult.... 2; take the candy.... 3; take the candy and run");
            string input = Console.ReadLine();
            if (input == "1")
            {
                Console.WriteLine("yessir you did the right thing");
            }
            else if (input == "2")
            {
                Console.WriteLine("why would you ever do that?? you couldve been kidnapped or worse twin");
            }
            else if (input == "3")
            {
                Console.WriteLine("you are brave twin, but you should still tell a trusted adult. the candy could have like.... razor blades in it or something too");
            }
            else
            {
                Console.WriteLine("you did not choose a valid option gangalang try again");
            }

        }
    }
}
