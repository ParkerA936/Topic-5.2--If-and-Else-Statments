namespace Topic_5._2__If_and_Else_Statments
{
    internal class Program
    {
        static void Main (string[] args)
       
        {

            Part3();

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
    }
}
