namespace Topic_3___Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Topic 3 - Variables";

            /*
            Below you are declaring your variables
            Start with string for text. Then use int for whole numbers.
            */
            string nameFirst, nameLast, eyeColor, hairColor;
            int age, height, weight;

            // Below we assign values to the chosen variables
            nameFirst = "John";
            nameLast = "Smith";
            age = 35; // not a lie
            height = 74; // inches
            weight = 180; // lbs
            eyeColor = "Blue";
            hairColor = "Brown";

            // Now we print some statements using the variables
            Console.WriteLine("Let's talk about " + nameFirst + " " + nameLast + ".");
            Console.WriteLine("He's " + height + " inches (or " + (74 * 2.54) + " cm) " + "tall.");
            Console.WriteLine("He's " + weight + " pound (or " + (180 / 2.2) + " kg) " + "heavy.");
            Console.WriteLine("Actually, that's not too heavy.");
            Console.WriteLine("His eyes are " + eyeColor + " and hair is " + hairColor);

            Console.WriteLine("If I add " + age + ", " + height + ", and " + weight + " I get " + (age + height + weight) + ".");

            // First word = lowercase, words after = uppercase

        }
    }
}
