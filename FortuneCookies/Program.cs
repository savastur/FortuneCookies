//Sturm Savage
//RCET2265
//Spring Semester
//https://github.com/savastur/SimpleCalculator.git
namespace FortuneCookies
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random randomNumber = new Random(); //express randomNumber as a Random varriable.
            string[] fortunes = new string[7];
            //Messages 
            fortunes[0] = "A cookie a day keeps the doctor away.";
            fortunes[1] = "It's Free Real Estate.";
            fortunes[2] = "Daniel'son, it's wax on and wax off.";
            fortunes[3] = "I'm Batman!!";
            fortunes[4] = "Why so serious?";
            fortunes[5] = "Riddle me this: What has root's that nobody see's, and is taller than tree's, up up up it go's and never grows?";
            fortunes[6] = "Thank you for using Fortune Cookie 1.0! We hope you have a fortunate day!";

             //random message selection.
             for (int iteration = 0; iteration < 1; iteration++) //runs once to generate 1 number.
             {
                //randomNumber.Next(min,Max) max is not inclusive
                int randomValue = randomNumber.Next(0, 7);
                Console.WriteLine(fortunes[randomValue]);
                    
             }
            Console.Read();
        }
    }
}
