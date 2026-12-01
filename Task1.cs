using System;

namespace MyApplication
{

    class StatisticalData
    {
        public int num1;
        public int num2;
        public int num3;


        public StatisticalData()
        {
            Console.WriteLine("Enter first num: ");
            num1 = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("Enter sec num: ");
            num2 = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("Enter third num: ");
            num3 = Convert.ToInt32(Console.ReadLine());

        }

        public int largest(int x, int y, int z)
        {
            return Math.Max(x, Math.Max(y, z));
        }

        static void Main(string[] args)
        {
            StatisticalData obj1 = new StatisticalData();
            Console.WriteLine("largest number: " + obj1.largest(obj1.num1, obj1.num2, obj1.num3));

            StatisticalData obj2 = new StatisticalData();
            Console.WriteLine("largest number: " + obj2.largest(obj2.num1, obj2.num2, obj2.num3));

            StatisticalData obj3 = new StatisticalData();
            Console.WriteLine("largest number: " + obj3.largest(obj3.num1, obj3.num2, obj3.num3));

            StatisticalData obj4 = new StatisticalData();
            Console.WriteLine("largest number: " + obj4.largest(obj4.num1, obj4.num2, obj4.num3));

            StatisticalData obj5 = new StatisticalData();
            Console.WriteLine("largest number: " + obj5.largest(obj5.num1, obj5.num2, obj5.num3));

            Console.WriteLine("Program ended");
        }
    }
}