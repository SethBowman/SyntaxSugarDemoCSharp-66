namespace SyntaxSugarDemo;

class Program
{
    static void Main(string[] args)
    {
        //explicit typing
        string word = "Hello";
        bool isCoding;
        
        //inferred typing
        var number = 10;
        //cannot just declare inferred typed variables
        var isReading = true;
        
        //ternary operator/inline if statement

        var age = 31;

        Console.WriteLine(age >= 18 ? "18 or older" : "Younger than 18");
        
        //string interpolation vs string concatenation

        var name = "Seth";
        
        //string interpolation
        Console.WriteLine($"Hello, my name is {name} and I am {age} years old.");
        
        //string concatenation
        Console.WriteLine("Hello, my name is" + " " + name + " " + "and I am" + " " + age + " " + "years old.");

    }
}
