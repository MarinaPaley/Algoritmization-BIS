namespace Task_2__1
{
    /// <summary>
    /// Главная программа.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Выбор пользователя.
        /// </summary>
        private enum Action
        {
            /// <summary>
            /// Значение по умолчанию.
            /// </summary>
            None = 0,

            /// <summary>
            /// Периметр.
            /// </summary>
            Perimeter,

            /// <summary>
            /// Радиус.
            /// </summary>
            Radius,
        }

        private enum Error
        {
            Success = 0,
            Action = 1,
            Double = 2,
            Int = 3,

            Side = 4,

            Quantity = 5,

        }

        /// <summary>
        /// Главная функция.
        /// </summary>
        static void Main()
        {
            double side = GetSide("Введите сторону многоугольника = ");
            int quantity = GetQuantity("Введите количество сторон = ");
            Console.WriteLine("Введите действие");
            Action action = GetAction();
            switch (action)
            {
                case Action.Perimeter:
                    double perimeter = GetPerimeter(side, quantity);
                    Console.WriteLine($"Периметр многоугольника равен {perimeter}");
                    break;
                case Action.Radius:
                    double radius = GetRadius(side, quantity);
                    Console.WriteLine($"Радиус многоугольника равен {radius}");
                    break;
                default:
                    Console.WriteLine("Неправильный выбор действия");
                    Exit(Error.Action);
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="side"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        private static double GetRadius(double side, int quantity)
        {
            return side / (2 * Math.Tan(ConvertToRadian(180.0 / quantity)));
        }

        /// <summary>
        /// Преобразует градусы в радианы.
        /// </summaryConvertToRadian
        /// <param name="degree"> Угол в градусах. </param>
        /// <returns> Угол в радианах.</returns>
        private static double ConvertToRadian(double degree)
        {
            return degree * Math.PI / 180;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="side"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        private static double GetPerimeter(double side, int quantity)
        {
            return side * quantity;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        private static int GetQuantity(string message)
        {
            int quantity = GetInt(message);
            if (quantity < 3)
            {
                Console.WriteLine("Количество сторон должно быть не меньше 3");
                Exit(Error.Quantity);
            }

            return quantity;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="error"></param>
        private static void Exit(Error error)
        {
            Environment.Exit((int)error);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        private static double GetSide(string message)
        {
            double side = GetNumber(message);
            if (side <= 0)
            {
                Console.WriteLine("Значение стороны должно быть положительной.");

            }

            return side;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private static Action GetAction()
        {
            Console.WriteLine($"Для выбора периметра - {ToString(Action.Perimeter)}");
            Console.WriteLine($"Для выбора радиуса - {ToString(Action.Radius)}");

            if (!Enum.TryParse(Console.ReadLine(), ignoreCase: true, out Action action))
            {
                Console.WriteLine("Неправильно выбрано действие");
                Environment.Exit(1);
            }

            return Action.Perimeter;
        }

        private static string ToString(Action action)
        {
            return $"{action:D} или {action}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        private static double GetNumber(string message) 
        {
            Console.Write(message);
            if (!double.TryParse(Console.ReadLine(), out var number))
            {
                Console.WriteLine("Неправильный ввод вещественного числа");
                Environment.Exit(2);
            }

            return number;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        private static int GetInt(string message)
        {
            Console.Write(message);
            if (!int.TryParse(Console.ReadLine(),out var number))
            {
                Console.WriteLine("Неправильный ввод целого числа");
                Environment.Exit(3);
            }

            return number;
        }
    }
}
