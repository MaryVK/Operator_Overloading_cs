using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operator_Overloading
{
    //     1


    class TemperatureArray
    {
        public double[] Temperatures { get; private set; }

        public TemperatureArray()
        {
            Temperatures = new double[7];   // дни недели
        }

        public double this[int ind]
        {
            set
            {
                if (ind < 0 || ind > 6)
                {
                    throw new IndexOutOfRangeException("Индекс должен быть от 0 до 6 !");
                }

                else
                {
                    Temperatures[ind] = value;
                }
            }

            get
            {
                if (ind < 0 || ind > 6)
                {
                    throw new IndexOutOfRangeException("Индекс должен быть от 0 до 6 !");
                }

                else
                {
                    return Temperatures[ind];
                }
            }
        }

        public double AverageTemperature()
        {
            double sum = 0;

            for (int i = 0; i < Temperatures.Length; i++)
            {
                sum += Temperatures[i];
            }

            return sum / Temperatures.Length;
        }
    }


    //     2

    class Product
    {
        public string Name { get; set; }
        private int _quantity;
        private double _price;

        public int Quantity
        {
            set
            {
                if (value < 0)
                {
                    _quantity = 0;
                }

                else
                {
                    Quantity = value;
                }
            }

            get { return _quantity; }
        }

        public double Price
        {
            set
            {
                if (value < 0)
                {
                    _price = 0;
                }

                else
                {
                    Price = value;
                }
            }

            get { return _price; }
        }

        public Product(string name, int quantity, double price)
        {
            Name = name;
            _quantity = quantity;
            _price = price;
        }

        public static Product operator +(Product p, int amount)
        {
            p._quantity += amount;
            return p;
        }

        public static Product operator -(Product p, int amount)
        {
            p._quantity -= amount;
            return p;
        }

        public static bool operator ==(Product a, Product b)
        {
            return a._price == b._price;
        }

        public static bool operator !=(Product a, Product b)
        {
            return a._price != b._price;
        }

        public static bool operator >(Product a, Product b)
        {
            return a._quantity > b._quantity;
        }

        public static bool operator <(Product a, Product b)
        {
            return a._quantity < b._quantity;
        }
    }


    class Program
    {
        static void Main(string[] args)
        {

            //   1

            TemperatureArray week = new TemperatureArray();

            week[0] = 12.5;
            week[1] = 14.0;
            week[2] = 15.5;
            week[3] = 17.8;
            week[5] = 18.9;
            week[6] = 20.5;

            Console.WriteLine("Средняя °t-ра за неделю: " + week.AverageTemperature());


            //   2

            Product product1 = new Product("Арбуз", 12, 120);
            Product product2 = new Product("Дыня", 25, 80);

            product1 = product1 + 10;
            product2 = product2 - 7;

            Console.WriteLine("Кол-во арбузов: " + product1.Quantity);
            Console.WriteLine("Кол-во дынь: " + product2.Quantity);

            Console.WriteLine("Одинаковая ли цена ? " + (product1 == product2));
            Console.WriteLine("Арбузов больше, чем дынь ? " + (product1 > product2));
        }
    }
}
