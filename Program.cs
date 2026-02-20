namespace Topic_5._2__If_and_Else_Statments
{
    internal class Program
    {
        static void Main (string[] args)
       
        {

            Part5();

        }
        public static void Part1()
        {
            //Parker
            int grade;
            Console.WriteLine("What was your grade?");
            int.TryParse(Console.ReadLine(), out grade);
            if (grade >= 50)
                Console.WriteLine("You Passed!");
            else
                Console.WriteLine("Better luck next time. :)");

        }
        public static void Part2()
        {
            int age;
            Console.WriteLine("How old are you?");
            age = int.Parse(Console.ReadLine());
            if (age >= 16)
                Console.WriteLine("BE careful on the roads");
            else
                Console.WriteLine("I can drive without fear");
              
                
        }
        public static void Part3()
        {
            int bet;
            Console.WriteLine("How much would you like to bet");
            if (int.TryParse(Console.ReadLine(), out bet))
            {
                Console.WriteLine("You bet " + bet.ToString("C"));
            }
            else
            {
                Console.WriteLine("That is not a valid number.");
                Console.WriteLine("Your bet will be set to the minimum of $1.00.");
                bet = 1;
            }
        }
        public static void Part4()
        {
            int grade;
            Console.WriteLine("What was your grade?");
            int.TryParse(Console.ReadLine(), out grade);
            if (grade < 50)
                Console.WriteLine("That is an F!");
            else if (grade <= 65)
                Console.WriteLine("That is a D!");
            else if (grade <= 75)
                Console.WriteLine("That is a C!");
            else if (grade <= 85)
                Console.WriteLine("That is a B!");
            if (grade > 85)
                Console.WriteLine("That is a A!");
        }
        public static void Part5()
        {
            string answer;
            Console.WriteLine("What is my favorite color? A.) B.) or C.)");
            Console.WriteLine("a.) Evergreen");
            Console.WriteLine("b.) Burgendy");
            Console.WriteLine("c.) Dark orange");
            Console.WriteLine("d.) White");
            answer = (Console.ReadLine());
            if (answer == "a")
            {
                Console.WriteLine("Wrong! What an idiot.");
            }
            if (answer == "A")
            {
                Console.WriteLine("Wrong! What an idiot.");
            }
            if (answer == "b")
            { 
                Console.WriteLine("Incorect, dumbass! I bet even ur mom hates u.");
            }
            if (answer == "B")
            {
                Console.WriteLine("Incorect, dumbass! I bet even ur mom hates u.");
            }
            if (answer == "c")
            {
                Console.WriteLine("Blah! That's brown.");
            }
            if (answer == "C")
            {
                Console.WriteLine("Blah! That's brown.");
            }
            if (answer == "D")
            {
                Console.WriteLine("KILL yourself");
            }
            if (answer == "d")
            {
                Console.WriteLine("KIll Yourself");
            }
            else
                Console.WriteLine("You were an accident.");
        }
    }
}
