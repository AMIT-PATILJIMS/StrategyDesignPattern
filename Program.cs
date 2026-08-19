using StrategyDesignPattern;

namespace StrategyDesignPatter {

    public class Program
    {
        public static void Main(string[] args)
        {
            /*
             * Code without using Strategy design pattern
             
            Context context = new Context(OperationType.Add);
            Console.WriteLine("Addition:"+ context.Execute(10,2));

            context = new Context(OperationType.Substract);
            Console.WriteLine("Substract:"+ context.Execute(10, 2));

            context = new Context(OperationType.Multiply);
            Console.WriteLine("Multiply:"+ context.Execute(10, 2));

            context = new Context(OperationType.divide);
            Console.WriteLine("divide:"+ context.Execute(10, 2));
            */

            Context context = new Context(new OparationAdd());
            Console.WriteLine("Addition of number" + context.Execute(10,5));

            context = new Context(new OparationSubstraction());
            Console.WriteLine("Substraction of number" + context.Execute(10, 5));

            context = new Context(new OparationMul());
            Console.WriteLine("Multiply of number" + context.Execute(10, 5));

            context = new Context(new OparationDivide());
            Console.WriteLine("Divide of number" + context.Execute(10, 5));
        }
    }
}