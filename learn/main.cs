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
        // fixed size : not pratical
        // string[] bugs_sent_to_production = {"texts"};
        // good : dynamic size; New is necessary for classes and Lists
        List<string> bugs_sent_to_production = new List<string>
        {
            "Segfault while memory leaking the .env and crashing every single server"
        };

        bool good_at_coding = school == 42 ? true :  false;

        Console.WriteLine("\nTell me ur name:");

        // to shut up the compiler
        string name = Console.ReadLine() ?? "";

        Console.WriteLine($"Heyy i´m {name}\n");

        for (int i = 0; i > 5; i++)
        {
            Console.WriteLine("Removing C:\"Windows\"System32 \n...");
        }

        if (bugs_sent_to_production.Count > 0)
        {
            Console.WriteLine("i cant stop with this fucking stupid ahh jokes and its 1 am\n");
        }

        foreach (string bug in bugs_sent_to_production) 
        {
            Console.WriteLine($"claude pls fix {bug}\n");
        }

        // em c# é Add (adicionar in place), append retorna uma lista nova
        bugs_sent_to_production.Add("segfault");
        Console.WriteLine(bugs_sent_to_production.Count());
    }
}