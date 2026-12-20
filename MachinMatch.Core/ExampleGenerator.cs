using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace MachinMatch.Core
{
    public class ExampleGenerator
    {
        private int number1;
        private int number2;
        private int operationNumber;

        public ExampleGenerator()
        {
            number1 = Random.Shared.Next(1, 1000);
            number2 = Random.Shared.Next(1, 1000);
            operationNumber = Random.Shared.Next(1, 4);
        }

        public bool Equal(int answer)
        {
            switch (operationNumber)
            {
                case 1:
                    return number1 + number2 == answer;
                case 2:
                    return number1 - number2 == answer;
                case 3:
                    return number1 * number2 == answer;
            }

            return false;
        }

        public string ExempleText()
        {
            switch (operationNumber)
            {
                case 1:
                    return $"{number1} + {number2}";
                case 2:
                    return $"{number1} - {number2}";
                case 3:
                    return $"{number1} * {number2}";
            }

            return "Пример не сгенерировался";
        }
    }
}
