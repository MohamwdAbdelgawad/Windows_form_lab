using System.Collections;
using System.Diagnostics.Metrics;
using System.Runtime.Intrinsics.X86;
using System.Xml.Linq;
using Day11;
using static Day11.ListGenerators;
namespace Day11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ///LINQ - Restriction Operators
            ///1. Find all products that are out of stock.
            //var result = ProductList.Where(p => p.UnitsInStock == 0);
            //foreach (var p in result)
            //{
            //    Console.WriteLine($"{p.ProductName} - Stock: {p.UnitsInStock}");
            //}

            ///2. Find all products that are in stock and cost more than 3.00 per unit.
            //var result = ProductList.Where(p => p.UnitsInStock >= 1 && p.UnitPrice > 3);
            //foreach (var p in result)
            //{
            //    Console.WriteLine($"{p.ProductName} - Stock: {p.UnitsInStock} - unit price: { p.UnitPrice}");
            //}


            ///3. Returns digits whose name is shorter than their value.
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var result = Arr.Where((a, i) => a.Length < i);
            //foreach (var p in result)
            //{
            //    Console.WriteLine($"{p}");
            //}


            ///LINQ - Element Operators
            ///1. Get first Product out of Stock 
            //var result = ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            //Console.WriteLine(result);


            ///2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            //var result = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(result);


            ///3. Retrieve the second number greater than 5 
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Where(a => a > 5).OrderBy(a => a).ElementAt(1);
            //Console.WriteLine(result);





            ///LINQ - Ordering Operators
            //1.Sort a list of products by name
            //var result = ProductList.OrderBy(p => p.ProductName);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.ProductName);
            //}


            //2. Uses a custom comparer to do a case-insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr.OrderBy(a => a , new CaseInsensitiveComparer());
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //3. Sort a list of products by units in stock from highest to lowest.
            //var result = ProductList.OrderByDescending(p => p.UnitsInStock);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.UnitsInStock);
            //}

            //4.Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var result = Arr.OrderBy(a => a.Length).ThenBy(a => a);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //5.Sort first by word length and then by a case -insensitive sort of the words in an array.
            //string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = words.OrderBy(a => a.Length).ThenBy(a => a, new CaseInsensitiveComparer());
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}


            //6.Sort a list of products, first by category, and then by unit price, from highest to lowest.
            //var result = ProductList.OrderByDescending(p => p.Category , new CaseInsensitiveComparer()).ThenByDescending(p => p.UnitPrice);
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Category}   -     {item.UnitPrice}");
            //}

            //7.Sort first by word length and then by a case -insensitive descending sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };


            // 8.Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var result = Arr.Where(a => a[1] == 'i').Reverse();
            //foreach (var a in result)
            //{
            //    Console.WriteLine(a);
            //}



            /// LINQ - Projection Operators

            // 1. Return a sequence of just the names of a list of products.
            //var productNames = ProductList.Select(p => p.ProductName);
            //foreach (var name in productNames)
            //{
            //    Console.WriteLine(name);
            //}

            // 2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var wordCases = words.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
            //foreach (var item in wordCases)
            //{
            //    Console.WriteLine($"Original: {item.Upper}, Lowercase: {item.Lower}");
            //}

            // 3. Produce a sequence containing some properties of Products, including UnitPrice renamed to Price.
            //var productInfo = ProductList.Select(p => new { p.ProductID, p.ProductName, Price = p.UnitPrice });
            //foreach (var item in productInfo)
            //{
            //    Console.WriteLine($"ID: {item.ProductID}, Name: {item.ProductName}, Price: {item.Price}");
            //}

            // 4. Determine if the value of ints in an array match their position in the array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var matchPosition = Arr.Select((num, index) => new { Number = num, InPlace = num == index });
            //foreach (var item in matchPosition)
            //{
            //    Console.WriteLine($"{item.Number}: {item.InPlace}");
            //}

            // 5. Returns all pairs of numbers from both arrays such that number from numbersA is less than number from numbersB.
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //var pairs = from a in numbersA
            //            from b in numbersB
            //            where a < b
            //            select new { A = a, B = b };
            //Console.WriteLine("Pairs where a < b:");
            //foreach (var pair in pairs)
            //{
            //    Console.WriteLine($"{pair.A} is less than {pair.B}");
            //}

            // 6. Select all orders where the order total is less than 500.00.
            //var smallOrders = CustomerList.SelectMany(c => c.Orders)
            //                              .Where(o => o.Total < 500);
            //foreach (var order in smallOrders)
            //{
            //    Console.WriteLine(order);
            //}

            // 7. Select all orders where the order was made in 1998 or later.
            //var recentOrders = CustomerList.SelectMany(c => c.Orders)
            //                               .Where(o => o.OrderDate.Year >= 1998);
            //foreach (var order in recentOrders)
            //{
            //    Console.WriteLine(order);
            //}




            //==================== Lab 12 =======================



            /// LINQ - Set Operators

            ///1. Unique category names
            var result1 = ProductList.Select(p => p.Category).Distinct();
            foreach (var item in result1)
                Console.WriteLine(item);


            ///2. Unique first letter from product and customer names
            var result2 = ProductList.Select(p => p.ProductName[0])
                .Union(CustomerList.Select(c => c.CompanyName[0]));

            foreach (var item in result2)
                Console.WriteLine(item);


            ///3. Common first letter
            //var result3 = ProductList.Select(p => p.ProductName[0])
            //    .Intersect(CustomerList.Select(c => c.CompanyName[0]));

            //foreach (var item in result3)
            //    Console.WriteLine(item);


            ///4. Product letters not in customer letters
            //var result4 = ProductList.Select(p => p.ProductName[0])
            //    .Except(CustomerList.Select(c => c.CompanyName[0]));

            //foreach (var item in result4)
            //    Console.WriteLine(item);


            ///5. Last 3 characters of names
            //var result5 = ProductList
            //    .Select(p => p.ProductName.Substring(p.ProductName.Length - 3))
            //    .Concat(CustomerList.Select(c => c.CompanyName.Substring(c.CompanyName.Length - 3)));

            //foreach (var item in result5)
            //    Console.WriteLine(item);



            /// LINQ - Aggregate Operators

            ///1. Count odd numbers
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result6 = Arr.Count(x => x % 2 == 1);
            //Console.WriteLine(result6);



            ///2. Customers and number of orders
            //var result7 = CustomerList.Select(c => new
            //{
            //    c.CompanyName,
            //    OrdersCount = c.Orders.Length
            //});

            //foreach (var item in result7)
            //    Console.WriteLine($"{item.CompanyName} - {item.OrdersCount}");



            ///3. Categories and number of products
            //var result8 = ProductList.GroupBy(p => p.Category).Select(g => new
            //{
            //    Category = g.Key,
            //    Count = g.Count()
            //});

            //foreach (var item in result8)
            //    Console.WriteLine($"{item.Category} - {item.Count}");



            ///4. Sum of array
            //var result9 = Arr.Sum();
            //Console.WriteLine(result9);



            ///5. Total characters in dictionary
            string[] words = File.ReadAllLines("dictionary_english.txt");

            //var result10 = words.Sum(w => w.Length);
            //Console.WriteLine(result10);



            ///6. Total units in stock per category
            //var result11 = ProductList
            //    .GroupBy(p => p.Category)
            //    .Select(g => new
            //    {
            //        Category = g.Key,
            //        Units = g.Sum(p => p.UnitsInStock)
            //    });

            //foreach (var item in result11)
            //    Console.WriteLine($"{item.Category} - {item.Units}");



            ///7. Shortest word length
            //var result12 = words.Min(w => w.Length);
            //Console.WriteLine(result12);



            ///8. Cheapest price in each category
            //var result13 = ProductList
            //    .GroupBy(p => p.Category)
            //    .Select(g => new
            //    {
            //        Category = g.Key,
            //        MinPrice = g.Min(p => p.UnitPrice)
            //    });

            //foreach (var item in result13)
            //    Console.WriteLine($"{item.Category} - {item.MinPrice}");



            ///9. Products with cheapest price (let)
            //var result14 =
            //    from p in ProductList
            //    group p by p.Category into g
            //    let minPrice = g.Min(p => p.UnitPrice)
            //    from p in g
            //    where p.UnitPrice == minPrice
            //    select new
            //    {
            //        g.Key,
            //        p.ProductName,
            //        p.UnitPrice
            //    };

            //foreach (var item in result14)
            //    Console.WriteLine($"{item.Key} - {item.ProductName} - {item.UnitPrice}");



            ///10. Longest word
            //var result15 = words.Max(w => w.Length);
            //Console.WriteLine(result15);



            ///11. Most expensive price per category
            //var result16 = ProductList
            //    .GroupBy(p => p.Category)
            //    .Select(g => new
            //    {
            //        Category = g.Key,
            //        MaxPrice = g.Max(p => p.UnitPrice)
            //    });

            //foreach (var item in result16)
            //    Console.WriteLine($"{item.Category} - {item.MaxPrice}");



            ///12. Products with highest price
            //var result17 =
            //    from p in ProductList
            //    group p by p.Category into g
            //    let maxPrice = g.Max(p => p.UnitPrice)
            //    from p in g
            //    where p.UnitPrice == maxPrice
            //    select new
            //    {
            //        g.Key,
            //        p.ProductName,
            //        p.UnitPrice
            //    };

            //foreach (var item in result17)
            //    Console.WriteLine($"{item.Key} - {item.ProductName} - {item.UnitPrice}");



            ///13. Average word length
            //var result18 = words.Average(w => w.Length);
            //Console.WriteLine(result18);



            ///14. Average price per category
            //var result19 = ProductList
            //    .GroupBy(p => p.Category)
            //    .Select(g => new
            //    {
            //        Category = g.Key,
            //        AvgPrice = g.Average(p => p.UnitPrice)
            //    });

            //foreach (var item in result19)
            //    Console.WriteLine($"{item.Category} - {item.AvgPrice}");


            ///LINQ – Partitioning Operators


            ///20. Get the first 3 orders from customers in WA
            //var result20 = CustomerList
            //    .Where(c => c.Region == "WA")
            //    .SelectMany(c => c.Orders)
            //    .Take(3);

            //foreach (var item in result20)
            //{
            //    Console.WriteLine(item);
            //}



            ///21. Get all but the first 2 orders from customers in WA
            //var result21 = CustomerList
            //    .Where(c => c.Region == "WA")
            //    .SelectMany(c => c.Orders)
            //    .Skip(2);

            //foreach (var item in result21)
            //{
            //    Console.WriteLine(item);
            //}



            ///22. Return elements until number < its position
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result22 = numbers.TakeWhile((n, index) => n >= index);

            //foreach (var item in result22)
            //{
            //    Console.WriteLine(item);
            //}



            ///23. Elements starting from first number divisible by 3
            //var result23 = numbers.SkipWhile(n => n % 3 != 0);

            //foreach (var item in result23)
            //{
            //    Console.WriteLine(item);
            //}



            ///24. Elements starting from first number < itsposition
            //var result24 = numbers.SkipWhile((n, index) => n >= index);

            //foreach (var item in result24)
            //{
            //    Console.WriteLine(item);
            //}

            ///25. Determine if any word contains "ei"

            string[] words2 = File.ReadAllLines("dictionary_english.txt");

            //var result25 = words2.Any(w => w.Contains("ei"));

            //Console.WriteLine(result25);



            ///26. Categories that have at least one product out of stock

            //var result26 = ProductList
            //    .GroupBy(p => p.Category)
            //    .Where(g => g.Any(p => p.UnitsInStock == 0));

            //foreach (var group in result26)
            //{
            //    Console.WriteLine(group.Key);

            //    foreach (var product in group)
            //    {
            //        Console.WriteLine(product);
            //    }
            //}



            ///27. Categories where all products are in stock

            //var result27 = ProductList
            //    .GroupBy(p => p.Category)
            //    .Where(g => g.All(p => p.UnitsInStock > 0));

            //foreach (var group in result27)
            //{
            //    Console.WriteLine(group.Key);

            //    foreach (var product in group)
            //    {
            //        Console.WriteLine(product);
            //    }
            //}


            ///28. Partition numbers by remainder when divided by 5

            int[] numbers2 = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14 };

            //var result28 = numbers2.GroupBy(n => n % 5);

            //foreach (var group in result28)
            //{
            //    Console.WriteLine($"Numbers with remainder {group.Key} when divided by 5:");

            //    foreach (var num in group)
            //    {
            //        Console.WriteLine(num);
            //    }
            //}

            ///29. Group words by first letter

            string[] words22 = File.ReadAllLines("dictionary_english.txt");

            //var result29 = words22.GroupBy(w => w[0]);

            //foreach (var group in result29)
            //{
            //    Console.WriteLine(group.Key);

            //    foreach (var word in group)
            //    {
            //        Console.WriteLine(word);
            //    }
            //}

            ///30. Group words with same characters

            string[] Arr2 = { "from   ", " salt", " earn ", "  last   ", " near ", " form  " };

            //var result30 = Arr2.GroupBy(w => w.Trim(), new AnagramComparer());

            //foreach (var group in result30)
            //{
            //    Console.WriteLine("...");

            //    foreach (var word in group)
            //    {
            //        Console.WriteLine(word);
            //    }
            //}

        }
    }
}

