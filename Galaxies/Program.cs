using System;
using System.Collections.Generic;

namespace ConsoleApp_FirstApp
{
    /// <summary>
    /// Содержит точку входа и выводит сведения о галактиках.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Запускает программу.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        public static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Galaxy News!");
            IterateThroughList();
            Console.ReadKey();
        }

        /// <summary>
        /// Создает список галактик и выводит их характеристики в консоль.
        /// </summary>
        private static void IterateThroughList()
        {
            List<Galaxy> theGalaxies = new List<Galaxy>
            {
                new Galaxy() { Name = "Tadpole", MegaLightYears = 400, GalaxyType = new GType('S') },
                new Galaxy() { Name = "Pinwheel", MegaLightYears = 25, GalaxyType = new GType('S') },
                new Galaxy() { Name = "Cartwheel", MegaLightYears = 500, GalaxyType = new GType('L') },
                new Galaxy() { Name = "Small Magellanic Cloud", MegaLightYears = .2, GalaxyType = new GType('I') },
                new Galaxy() { Name = "Andromeda", MegaLightYears = 3, GalaxyType = new GType('S') },
                new Galaxy() { Name = "Maffei 1", MegaLightYears = 11, GalaxyType = new GType('E') }
            };

            foreach (Galaxy theGalaxy in theGalaxies)
            {
                Console.WriteLine(theGalaxy.Name + "  " + theGalaxy.MegaLightYears + ",  " + theGalaxy.GalaxyType.MyGType);
            }
        }
    }

    /// <summary>
    /// Описывает галактику.
    /// </summary>
    public class Galaxy
    {
        /// <summary>
        /// Получает или задает название галактики.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Получает или задает расстояние до галактики в миллионах световых лет.
        /// </summary>
        public double MegaLightYears { get; set; }

        /// <summary>
        /// Получает или задает тип галактики.
        /// </summary>
        public GType GalaxyType { get; set; }
    }

    /// <summary>
    /// Представляет тип галактики.
    /// </summary>
    public class GType
    {
        /// <summary>
        /// Инициализирует тип галактики по символьному коду.
        /// </summary>
        /// <param name="type">Символьный код типа галактики.</param>
        public GType(char type)
        {
            switch (type)
            {
                case 'S':
                    MyGType = Type.Spiral;
                    break;
                case 'E':
                    MyGType = Type.Elliptical;
                    break;
                case 'I':
                    MyGType = Type.Irregular;
                    break;
                case 'L':
                    MyGType = Type.Lenticular;
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Получает или задает строковое представление типа галактики.
        /// </summary>
        public object MyGType { get; set; }

        private enum Type
        {
            Spiral,
            Elliptical,
            Irregular,
            Lenticular
        }
    }
}
