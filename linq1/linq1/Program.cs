using DemoG01.Data;
using System.Threading;
using static DemoG01.Data.ListGenerator;
namespace linq1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //part 1
            //1
            /*var result = ProductList.Where(P => P.UnitsInStock == 0);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }*/

            //2
            /*var result = ProductList.Where(p => p.UnitPrice > 3.00m && p.UnitsInStock > 0);
            foreach (var item in result)
            {
                Console.WriteLine(item);

            }*/

            //3
            /*string[] arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var result = arr.Where((s, index) => s.Length < index);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }*/

            //part 2
            //1
            /*var result = ProductList.OrderBy(p=>p.ProductName);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            */

            //2
            /*string [] arr = { "cherry", "apple", "Blueberry" };
            var result = arr.OrderBy(s => s, StringComparer.OrdinalIgnoreCase);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            */

            //3
            /*var result = ProductList.OrderByDescending(p => p.UnitsInStock);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            */

            //4
            /*string[] arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var result = arr.OrderBy(s => s.Length).ThenBy(s => s);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            */

            //5
            /*string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var result = Arr.OrderBy(s => s, StringComparer.OrdinalIgnoreCase).ThenBy(s => s.Length);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }*/

            //6
            /*var result = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            foreach (var item in result)
            {
                Console.WriteLine(item);

            }
            */


            //7
            /*string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var result = Arr.OrderBy(s => s.Length).ThenByDescending(s => s, StringComparer.OrdinalIgnoreCase);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            */

            //8
            /*string[] arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var result = arr.Where(s=>s[1] == 'i').Reverse();
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            */

            //part 3
            //1
            /*var result = ProductList.Select(p => new {p.ProductName});
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }*/

            //2
            /*string[] arr = { "apple", "kofta"};
            var result = arr.SelectMany(s => new[] { s.ToUpper(), s.ToLower() });
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            */

            //3
            /*var result = ProductList.Select(p => new { price = p.UnitPrice, name = p.ProductName });
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            */

            //4
            /*int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            for(int i = 0; i < Arr.Length; i++)
            {
                
                    Console.WriteLine($"{Arr[i]} : {(i == Arr[i])}");
                
            }
            */

            //5
            /*int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };
            for(int i = 0; i < numbersA.Length; i++)
            {
                for(int j = 0; j < numbersB.Length; j++)
                {
                    if(numbersA[i] < numbersB[j])
                    {
                        Console.WriteLine($"{numbersA[i]} is less than {numbersB[j]}");
                        
                    }
                }
            }*/

            //6
            /*var result = CustomerList.SelectMany(c => c.Orders, (c, o) => new { CustomerID = c.CustomerID, OrderID = o.OrderID, Total = o.Total })
             * .Where(co => co.Total < 500.00m);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            */

            //7
            /*var result = CustomerList.SelectMany(c => c.Orders, (c, o) => new { CustomerID = c.CustomerID, OrderID = o.OrderID, OrderDate = o.OrderDate })
                .Where(co => co.OrderDate.Year >= 1998);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            */
        }
    }
}
