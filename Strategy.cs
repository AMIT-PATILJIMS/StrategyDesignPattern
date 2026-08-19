using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyDesignPattern
{
    public interface IStretegy {
        public int DoOperation(int num1, int num2);
    }

    public class OparationAdd : IStretegy
    {
        public int DoOperation(int num1, int num2) {
            return num1 + num2;
        }
    }

    public class OparationSubstraction : IStretegy
    {
        public int DoOperation(int num1, int num2)
        {
            return num1 - num2;
        }
    }

    public class OparationMul : IStretegy
    {
        public int DoOperation(int num1, int num2)
        {
            return num1 * num2;
        }
    }

    public class OparationDivide : IStretegy
    {
        public int DoOperation(int num1, int num2)
        {
            if (num2 == 0) 
            {
                throw new DivideByZeroException("Divide by zero Exception");
            }

            return num1 / num2;
        }
    }
}
