using System.Runtime.InteropServices;

namespace session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part01
            #region var  vs dymanic
            //var
            //detect type in compilation time
            // based on the initial value & cannot change variable datatype after initialzation
            // var name = "norhan";
            //var x;// invalid //cannot create variable without initialzation value 
            // name = 5;//xxxx invalid
            //name = null; // valid => can swich from initialzation value to null
            //var c = null;// xx invalid 

            //========================================
            // dymanic
            //detect type in Runtime
            //// based on the last value && can change variable datatype after initialzation
            //dynamic name = "nor";
            //name = 5;
            //name = null;
            //dynamic x;//can create variable without initialzation value 
            //dynamic y = null; //can create variable refere ti null
            //dynamic b = true;
            #endregion
            #endregion

            #region anonymous type 
            // create anonymous object
            //var e01 = new {Id  = 1 ,Name ="nour", Salary =20000};
            //var e02 = new { Id = 2, Name = "Esraa", Salary = 10000 };
            //// var e01 = new { Id = 1, Name = "nour", Salary = 20000 }; Not equal  var e01 = new { id = 1, Name = "nour", Salary = 20000 };// will create new category
            //// to change value 
            ////e01.Salary = 1000;//invalid
            //var e03 = new { Id = e01.Id, Name = e01.Name, Salary = 25_000 };
            ////or
            //var e04 = e01 with { Salary = 25_000 };
            //Console.WriteLine(e01.GetType());
            #endregion


            #region Fluent syntax
            //List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            //====> static method
            //var oddNumbers = Enumerable.Where(numbers, x => x % 2 != 0);
            //foreach(var i in oddNumbers)
            //{
            //    Console.WriteLine(i);
            //}
            //=====> extension Method
            //var oddNumbers = numbers.Where(x => x % 2 != 0);
            //foreach (var i in oddNumbers)
            //{
            //    Console.WriteLine(i);
            //}
            // ====> query syntax
            //var oddNumbers = from n in numbers
            //                 where n%2 != 0
            //                 select n;
            //foreach (var i in oddNumbers)
            //{
            //    Console.WriteLine(i);
            //}

            #endregion

            #region Execution Ways
            // 2- Deferred Execution
            //List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            ////var oddNumbers = numbers.Where(x => x % 2 != 0);// deferred execution
            ////numbers.AddRange(new int[] { 10, 11, 12, 13, 14, 15 });// add new numbers to the list
            ////foreach (var i in oddNumbers)
            ////{
            ////    Console.WriteLine(i);
            ////}
            //// 3- Immediate Execution
            //List<int> oddNumbers = numbers.Where(x => x % 2 != 0).ToList();// immediate execution // force execution and return a new list
            //numbers.AddRange(new int[] { 10, 11, 12, 13, 14, 15 });
            //foreach (var i in oddNumbers)
            //{
            //    Console.WriteLine(i);
            //}// return only odd numbers before adding new numbers to the list
            #endregion

            #region DataSetup
            Console.WriteLine(ListGenerator.ProductsList[0].ProductName);
            #endregion

            #region 08
            // 1- Fluent syntax
            //var products = ListGenerator.ProductsList.Where(x => x.UnitsInStock == 0);
            //foreach (var product in products)
            //{
            //    Console.WriteLine($"{product.ProductName} is out of stock");
            //}
            //// query syntax
            //var products = from p in ListGenerator.ProductsList
            //                where p.UnitsInStock == 0
            //                select p;
            //foreach (var product in products)
            //{
            //    Console.WriteLine($"{product.ProductName} is out of stock");
            //}

            //=========================================
            //var products = ListGenerator.ProductsList.Where(p => p.UnitsInStock > 0 && p.Category == "Meat/Poultry");
            //foreach (var product in products)
            //{
            //    Console.WriteLine($"{product.ProductName} is available in stock");
            //}
            // query syntax
            //var products =from p in ListGenerator.ProductsList
            //              where p.UnitsInStock > 0&& p.Category== "Meat/Poultry"
            //              select p;
            //foreach (var product in products)
            //{
            //    Console.WriteLine($"{product.ProductName} is available in stock");
            //}
            ///====================
            //indexed where
            var result = ListGenerator.ProductsList.Where((p, i) => i < 10 && p.UnitsInStock == 0);
            foreach (var product in result)
            {
                Console.WriteLine($"{product.ProductName} is available in stock");
            }
            #endregion
        }
    }
}
