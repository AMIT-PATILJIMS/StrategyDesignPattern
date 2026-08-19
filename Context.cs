using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyDesignPattern
{
    /*
     * Code without using strategy design pattern
     */
    public enum OperationType
    {
        Add,
        Substract,
        Multiply,
        divide
    }

    public class Context
    {
        private IStretegy _stretegy;

        public Context(IStretegy stretegy) 
        {
            this._stretegy = stretegy;
        }
        /*
        private OperationType opType;

        public Context(OperationType opType) 
        {
            this.opType = opType;
        }*/

        /*
         * drawback:
         * We have implemented all our code in a single Execute method
         * if we want to change any condition, then it will affect other condition as well
         * It is voilating the single responsibility principle
         */ 
        public int Execute(int num1, int num2) 
        {
            return _stretegy.DoOperation(num1, num2);

            /*
            switch (opType) 
            {
                case OperationType.Add:
                    return num1 + num2;

                case OperationType.Substract:
                    return num1 - num2;

                case OperationType.Multiply:
                    return num1 * num2;

                case OperationType.divide:
                    return num1 / num2;
                default:
                    throw new InvalidOperationException("Invalid operation Type");
            }
            */
        }
    }
}
