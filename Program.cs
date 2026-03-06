namespace Assignment8ex2
{
    public class MathSolutions
    {
        /*public double GetSum(double x, double y)
        {
            return x + y;
        }
        */
        static Func<double, double, double> Add = (x, y) => { return x + y; };

        public delegate double ProdFunc(double a, double b);
        public double GetProduct(double a, double b)
        {
            return a * b;
        }


        /*public void GetSmaller(double a, double b)
        {
            if (a < b)
                Console.WriteLine($" {a} is smaller than {b}");
            else if (b < a)
                Console.WriteLine($" {b} is smaller than {a}");
            else
                Console.WriteLine($" {b} is equal to {a}");
        }
        */
        static Action<double, double> GetSmaller = (a, b) =>
        {
            if (a < b)
                Console.WriteLine($" {a} is smaller than {b}");
            else if (b < a)
                Console.WriteLine($" {b} is smaller than {a}");
            else
                Console.WriteLine($" {b} is equal to {a}");
        };
        static void Main(string[] args)
        {

            // create a class object
            MathSolutions answer = new MathSolutions();
            Random r = new Random();
            double num1 = Math.Round(r.NextDouble() * 100);
            double num2 = Math.Round(r.NextDouble() * 100);
            Console.WriteLine($" {num1} + {num2} = {Add(num1, num2)}");
            ProdFunc P = answer.GetProduct;
            Console.WriteLine($" {num1} * {num2} = {P(num1, num2)}");
            //answer.GetSmaller(num1, num2);
            GetSmaller(num1, num2);
        }
    }
}