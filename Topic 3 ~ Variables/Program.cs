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
            Console.WriteLine(" ");
            Console.WriteLine("He's " + height + " inches (or " + (74 * 2.54) + " cm) " + "tall.");
            Console.WriteLine(" ");
            Console.WriteLine("He's " + weight + " pound (or " + (180 / 2.2) + " kg) " + "heavy.");
            Console.WriteLine(" ");
            Console.WriteLine("Actually, that's not too heavy.");
            Console.WriteLine(" ");
            Console.WriteLine("His eyes are " + eyeColor + " and hair is " + hairColor);
            Console.WriteLine(" ");
            Console.WriteLine("If I add " + age + ", " + height + ", and " + weight + " I get " + (age + height + weight) + ".");
            Console.WriteLine(" ");

            // First word = lowercase, words after = uppercase

            /*
            We always declare variables on the top of the code.
            Ex: 
                 string firstName; (For text)
                 int age; (For whole numbers)
                 double price; (For numbers with decimals)
                 bool done; (For true or false)
            */

            // Must assign a value accordingly to the database
            string name = "Jonathan";
            Console.WriteLine(name);

            // Can alter the value of the variable as long as it is the same datatype
            name = "Jon";
            Console.WriteLine(name);

            Console.WriteLine(" ");

            // changes the number from 15 to 20 and prints it out
            int myNumber = 15;
            myNumber = 20;
            Console.WriteLine(myNumber);

            Console.WriteLine(" ");

            double heightF = 1.62;
            Console.WriteLine(heightF);
            Console.WriteLine(" ");

            /* Questions 
            
            1. What is the difference between an ‘int’ and a ‘double’ datatype? Give an example of
            something that you would store in each.

            Int is used for whole numbers, while double is sued for decimal numbers. 
            Ex. 
               int students = 30;
               double price = 1.99;

            2. Can the computer solve a mathematical expression that uses both doubles and integers?

            Yes, the computer can solve a mathematical expression that uses both doubles and integers.

            3. What happens if you perform a mathematical operation on all integers, that has a decimal
            answer?

            It rounds to the nearest whole number. 

            4. What happens to the previous value that was stored in a variable after you assign it a new
            value?

            It is replaced by the new value. 

            */

            // A constant variable cannot be changed after it is assigned a value.
            // It is used for values that should not be modified throughout the program.

            const double tax = 1.13;
            double item1Tax, item1Price = 5.99;

            item1Tax = item1Price * tax;
            Console.WriteLine("The tax on your item is " + item1Tax.ToString("C") + ".");
        }
    }
}
