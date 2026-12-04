using System;

class Program
{
    /*
    By convention, when there are no top-level statements, 
    a static method named Main serves as the entry point of a C# program.
    Both formats compile to the same code.
    You don't need to use this format—file-based apps and top-level statements
    are simpler ways to get started.
    */
    static void Main()
    {
        int school = 42;
        double ok = 42.42;
        char letter = 'A';
        // my jokes are so bad
        string[] bugs_sent_to_production = {"Segfault while memory leaking the .env and crashing every single server"};
        bool good_at_coding = school == 42 ? true :  false;

        var wathever_the_fack_may_this_be = "its gonna be a string right compiler?";

        Console.WriteLine("\nTell me ur name:");
        string name = Console.ReadLine();

        Console.WriteLine($"Heyy i´m {name}\n");

        if (good_at_coding)
        {
            Console.WriteLine("Of course i am good at coding, tha fack\n");
        }

        for (int i = 0; i > 5; i++)
        {
            Console.WriteLine("Removing C:\"Windows\"System32 \n...");
        }

        if (bugs_sent_to_production.Length > 0)
        {
            Console.WriteLine("i cant stop with this fucking stupid ahh jokes and its 1 am\n");
        }

        foreach (string bug in bugs_sent_to_production) 
        {
            Console.WriteLine($"claude pls fix {bug}\n");
        }

        /*
        
        while (true)
        {
            Console.Write("HACKED ");
        }

        */
    }
}