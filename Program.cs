using System;
using System.Runtime.InteropServices;
namespace Demo
{
    class Program
    {
        static void Main(string[] args)
        {
           Stack<Command> undo = new Stack<Command>();

           Stack<Command> redo = new Stack<Command>();

            string Line;

            while (true)
            {
                Console.Write("Url (exist) to quit :");

                Line=  Console.ReadLine().ToLower();

                if (Line == "(exist)")
                {
                    break;
                }
                else if(Line=="back")
                {
                    if (undo.Count > 0)
                    {

                        var item = undo.Pop();
                        redo.Push(item);
                    }
                    else
                    {
                        continue;
                    }
                }
                else if(Line=="Forword")
                {
                    if (undo.Count > 0)
                    {

                        var item = redo.Pop();
                        undo.Push(item);
                    }
                    else
                    {
                        continue;
                    }
                }
                else
                {
                    undo.Push(new Command(Line));
                }
                Console.Clear();
                Print("back", undo);
                Print("Forword",redo);  

            }

        }
        static void Print (string name ,Stack<Command> commands)
        {
            Console.WriteLine(name);
            Console.BackgroundColor=name.ToLower()=="back"?ConsoleColor.DarkGreen:ConsoleColor.DarkBlue;
            foreach (var item in commands)
            {
                Console.WriteLine($"\t {item}");

            }
            Console.BackgroundColor= ConsoleColor.Black;
        }
    }
    class Command
    {
        private readonly DateTime _CreatedAt;
        private readonly string _Url;

        public Command( string url)
        {
            _CreatedAt = DateTime.Now;
            _Url = url;
        }
        public override string ToString()
        {
            return $"[{this._CreatedAt.ToString("yyyy.MM.DD")}]{ this._Url}";
        }
    }
}
     