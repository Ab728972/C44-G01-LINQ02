using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
namespace C44_G01_LINQ02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Element Operators
            int[] numbers1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var firstOutOfStock = ListGenerators.ProductList.First(p => p.UnitsInStock == 0);
            var expensiveProduct = ListGenerators.ProductList.FirstOrDefault(p => p.UnitPrice > 1000m);
            var secondGreaterThan5 = numbers1.Where(n => n > 5).Skip(1).First();
            #endregion

        }
    }
}
