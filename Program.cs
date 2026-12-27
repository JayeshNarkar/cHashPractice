using System.Diagnostics;
using System.Text.Json;

namespace myFirstApp
{
    public class Book(string title, string author, bool available = true)
    {
        public string Title { get; } = title;
        public string Author { get; } = author;
        public bool Available { get; private set; } = available;

        public bool Borrow()
        {
            if (!Available) return false;                           
            Available=false;
            return true;                                                        
        } 
        public bool Return()
        {
            if (Available) return false;            
            Available=true;
            return true;                        
        }

    }
    public abstract class Shape
    {
        public abstract double Area();

        protected static double Positive(double value)
        {
            if (value > 0)
            {
                return value;
            }
            throw new ArgumentException("Dimensions must be positive");
        }
    }
    public class Circle(double radius) : Shape
    {
        private readonly double _radius = Positive(radius);

        public override double Area() => Math.PI * _radius * _radius;
    }
    public class Rectangle(double width, double height) : Shape
    {
        private readonly double Width = Positive(width);
        private readonly double Height = Positive(height);

        public override double Area() => Width * Height;
    }
    public class Triangle(double baseLength, double height) : Shape
    {
        private readonly double Base = Positive(baseLength);
        private readonly double Height = Positive(height);
        public override double Area() => 0.5 * Base * Height;
    }


    public interface IPayment
    {
        bool Pay(decimal amount);
    }
    public class CardPayment : IPayment
    {
        private const decimal Limit = 100_000M;
        public bool Pay(decimal amount) => amount > 0 && amount<=Limit;
    }
    
    public class UPIPayment : IPayment
    {
        private const decimal Limit = 50_000M;
        public bool Pay(decimal amount) => amount > 0 && amount<=Limit;
    }    
    public class WalletPayment(decimal openingBalance) : IPayment
    {
        public decimal Balance { get; private set; } = openingBalance;
        public bool Pay(decimal amount)
        {
            if(amount<0 || amount>Balance) return false;
            Balance-=amount;
            return true;
        }
    }

    public class Checkout(IPayment payment)
    {
        public void Process(decimal amount) => Console.WriteLine($"Payment was {(payment.Pay(amount) ? "Succeeded" : "Declined" )}!");        
    }    

    public class Employee(string name, decimal basePay)
    {
        private static int _nextId = 1;
        public int Id {get;} = _nextId++; 
        public string Name {get;} = name;
        public decimal BasePay {get;} = basePay;
        public virtual decimal Salary() => BasePay;
    }

    public class Manager(string name, decimal basePay, decimal bonus) : Employee(name, basePay)
    {
        public override decimal Salary() => base.Salary() + bonus;        
    }

    public sealed class Intern(string name, decimal stipend): Employee(name, stipend)
    {
        public override decimal Salary() => BasePay;
    }

    public static class PayRoll
    {
        public static decimal Total(List<Employee> employees) => employees.Sum(e=>e.Salary());
    }

    public class Repository<T>
    {
        private readonly List<T> _items = new();
        public event Action<T>? ItemAdded;
        public void Add(T item)
        {
            _items.Add(item);
            ItemAdded?.Invoke(item);
        }
        public List<T> Find(Func<T, bool> match)
        {
            var results = new List<T>();
            foreach (var item in _items)
            {
                if(match(item)) results.Add(item);
            }
            return results;
        }
    }
    public record Student(string Name, string Department, int Marks); // for immutable data

    public class InsufficientFundsException(decimal shortfall) : Exception("Insufficient Balance!")
    {
        public decimal Shortfall {get;} = shortfall;
    }
    public class Account(decimal openingBalance)
    {
        public decimal Balance { private set; get; } = openingBalance;
        public void Withdraw(decimal amount)
        {
            if(amount<=0)
                throw new ArgumentException("Amount must be positive");
            if(amount>Balance)
                throw new InsufficientFundsException(amount-Balance);

            Balance-=amount;
        }
    }
    public record Contact(string Name, string? Phone);
    public static class StringExtensions
    {
        public static int WordCount(this string text) => text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
    }    
    class Program
    {
        static async Task<String> MakeAsAsync(string item, int seconds)
        {
            await Task.Delay(seconds*1000);
            return $"{item} is ready";
        }
        static bool IsPrime(int n)
        {
            for (int d = 2; d * d <= n; d++)
                if (n % d == 0) return false;
            return true;
        }
        public record Book(string Title, string Author, int Year);
        public record Parcel(double Weight, bool Express);

        static async Task Main(string[] args)
        {
            Console.WriteLine("Hello, from practice!\n");
                        
            // var book = new Book("Dune", "Frank Herbert");
            // Console.WriteLine(book.Borrow());   // True
            // Console.WriteLine(book.Borrow());   // False
            // Console.WriteLine(book.Return());   // True
            // Console.WriteLine(book.Return());   // False


            // var shapes = new List<Shape> { new Circle(2), new Rectangle(3, 5), new Triangle(4, 6) };

            // Shape largest = shapes[0];
            // foreach (var s in shapes)
            // {
            //     if(s.Area()>largest.Area()) largest = s;
            // }

            // Console.WriteLine($"Largest: {largest.GetType().Name}, area {largest.Area():F2}");


            // new Checkout(new CardPayment()).Process(60_000m);   // succeeded
            // new Checkout(new UPIPayment()).Process(60_000m);    // declined

            // var wallet = new Checkout(new WalletPayment(1_000m));

            // wallet.Process(700m);                               // succeeded
            // wallet.Process(700m);                               // failed, only 300 left


            // var staff = new List<Employee>
            // {
            //   new("Ethan",30000),
            //   new Manager("Dylan",50000,7500),
            //   new Intern("Jayesh",8000)  
            // };
            // foreach (var e in staff)
            //     Console.WriteLine($"ID: {e.Id}, Name: {e.Name}, Role: {e.GetType().Name}, Salary: ₹{e.Salary()}.");

            // Console.WriteLine($"\nTotal Salary: ₹{PayRoll.Total(staff)}");


            // var queue = new Queue<string>(new[] {"Asha", "Ravi", "Asha", "Meena", "Asha"}); // new Queue<string>(["Asha", "Ravi", "Asha", "Meena", "Asha"]);
            // var unique = new HashSet<String>();
            // var counts = new Dictionary<String, int>();

            // while (queue.Count > 0)
            // {
            //     string customer = queue.Dequeue();
            //     Console.WriteLine($"Serving {customer}");

            //     unique.Add(customer);

            //     counts.TryGetValue(customer, out int current);
            //     counts[customer] = current+1;
            // }

            // Console.WriteLine($"Unique customers: {unique.Count}");

            // foreach (var (name, count) in counts)
            // {
            //     Console.WriteLine($"{name}:{count}");
            // }
            

            // var repo = new Repository<int>();
            // repo.ItemAdded += item => Console.WriteLine($"Added: {item}");

            // repo.Add(5);
            // repo.Add(12);
            // repo.Add(20);

            // foreach (var n in repo.Find(x=>x>10))
            // {
            //     Console.WriteLine($"Found: {n}");
            // }


            // var students = new List<Student>
            // {
            //     new("Asha", "CS", 88),
            //     new("Ravi", "IT", 45),
            //     new("Meena", "CS", 72),
            //     new("John", "IT", 91),
            //     new("Sara", "ECE", 67),
            // };

            // var passed = students
            //     .Where(s=>s.Marks>50)
            //     .OrderByDescending(s=>s.Marks)
            //     .Select(s=>s.Name);

            // Console.WriteLine($"{string.Join(", ",passed)} Passed.");
            
            // var averages = students
            //     .GroupBy(s=>s.Department)
            //     .Select(g=> new {Department = g.Key, Average = g.Average(s=>s.Marks)});

            // foreach (var d in averages)
            //     Console.WriteLine($"{d.Department}: {d.Average}");  

            
            // var account = new Account(500m);
            // foreach (var item in new[] {800m, -50m, 200m})
            // {
            //     try
            //     {
            //         account.Withdraw(item);
            //         Console.WriteLine($"Withdrew: {item}");
            //     }
            //     catch (InsufficientFundsException ex)
            //     {
            //         Console.WriteLine($"{ex.Message} (shortfall: {ex.Shortfall})");                                    
            //     }
            //     catch (ArgumentException ex)
            //     {
            //         Console.WriteLine($"{ex.Message}");                                        
            //     }
            //     finally
            //     {
            //         Console.WriteLine($"Balance: {account.Balance}");
            //     }
            // }


            // var contacts = new List<Contact>
            // {
            //     new("   Asha    Rani Patil", "98765 43210"),
            //     new("Ravi Kumar", null)
            // };

            // var cards = contacts.Select( c => new
            // {
            //     Name = c.Name.Trim(),
            //     Phone = c.Phone ?? "N/A",
            //     Words = c.Name.WordCount()
            // });

            // foreach (var card in cards)
            //     Console.WriteLine($"{card.Name} | {card.Phone} | {card.Words} words");

            // var watch = Stopwatch.StartNew();

            // Console.WriteLine(await MakeAsAsync("Coffee",1));
            // Console.WriteLine(await MakeAsAsync("Toast",2));
            // Console.WriteLine(await MakeAsAsync("Eggs",3));

            // Console.WriteLine($"Sequential: {watch.Elapsed.TotalSeconds:F1}s\n"); // 6s

            // watch.Restart();

            // Task<string> coffee = MakeAsAsync("Coffee",1);
            // Task<string> toast = MakeAsAsync("Toast",2);
            // Task<string> eggs = MakeAsAsync("Eggs",3);

            // string[] result = await Task.WhenAll(coffee, toast, eggs); // 3s

            // foreach (var item in result) Console.WriteLine(item);

            // Console.WriteLine($"Concurrent: {watch.Elapsed.Seconds:F1}s");            
            // // Delay is a non-blocking timer. Thread.Sleep would freeze the thread.

            
            // const int limit = 100_000;
            // var timer = Stopwatch.StartNew();

            // int normal = 0; 
            // for (int i = 2; i < limit; i++)
            //     if(IsPrime(i)) normal++;
            // Console.WriteLine($"Normal Time: {timer.Elapsed.Milliseconds}ms");
            // timer.Restart();
            
            // int unsafeCount = 0;
            // Parallel.For(2, limit, i =>
            // {
            //    if(IsPrime(i)) unsafeCount++; 
            // });
            // Console.WriteLine($"Unsafe Time: {timer.Elapsed.Milliseconds}ms");
            // timer.Restart();

            // int safeCount = 0;
            // Parallel.For(2, limit, i =>
            // {
            //    if(IsPrime(i)) Interlocked.Increment(ref safeCount); 
            // });
            // Console.WriteLine($"Safe Time: {timer.Elapsed.Milliseconds}ms");
            // timer.Restart();

            // int fromTask = await Task.Run(() =>
            // {
            //     int count = 0;
            //     for (int i = 2; i < limit; i++)
            //         if(IsPrime(i)) count++;
            //     return count;
            // });
            // Console.WriteLine($"FromTask Time: {timer.Elapsed.Milliseconds}ms");
            // timer.Restart();

            // Console.WriteLine($"Normal: {normal}");
            // Console.WriteLine($"Unsafe: {unsafeCount}");
            // Console.WriteLine($"Safe: {safeCount}");
            // Console.WriteLine($"FromTask: {fromTask}");


            // string[] lines =
            // {
            //     "INFO Server started",
            //     "ERROR Database not reachable",
            //     "INFO Retrying",
            //     "INFO Connected",
            //     "ERROR Request timed out"
            // };
            
            // File.WriteAllLines("app.log",lines); // creates or overwrites

            // try
            // {
            //     using var reader = new StreamReader("app.log");
            //     using var writer = new StreamWriter("errors.logs");

            //     string? line;
            //     while ((line = reader.ReadLine()) != null)
            //     {
            //         if(line.StartsWith("ERROR")) writer.WriteLine(line);
            //     }
            // }
            // catch (IOException ex)
            // {
            //     Console.WriteLine($"File problem: {ex.Message}");
            // }
            // Console.WriteLine(File.ReadAllText("errors.logs"));


            // var books = new List<Book>
            // {
            //     new("Dune", "Frank Herbert", 1965),
            //     new("Emma", "Jane Austen", 1815)
            // };

            // var options = new JsonSerializerOptions { WriteIndented = true };

            // string json = JsonSerializer.Serialize(books, options);
            // File.WriteAllText("books.json", json);
            // Console.WriteLine(json);

            // string text = File.ReadAllText("books.json");
            // List<Book> loaded = JsonSerializer.Deserialize<List<Book>>(text) ?? new();

            // foreach (var b in loaded)
            //     Console.WriteLine($"Title: {b.Title}, Author: {b.Author}, Year: {b.Year}.");
            
            // Console.WriteLine($"Match: {books.SequenceEqual(loaded)}");
            

            var parcels = new[]
            {
              new Parcel(0.5, false),
              new Parcel(3, true),
              new Parcel(8, false)  
            };

            foreach (var p in parcels)
                Console.WriteLine($"{p} -> {Fee(p)}");
            
            var original = parcels[0];
            var urgent = original with { Express = true };

            Console.WriteLine($"{urgent} -> {Fee(urgent)}");
            Console.WriteLine(original == new Parcel(0.5, false)); // True
        }

        static int Fee(Parcel parcel)
        {
            int baseFee = parcel.Weight switch
            {
              <= 0 => throw new ArgumentException("Weight must be positive"),  
              <= 1 => 50,
              <= 5 => 100,
              _ => 200
            };

            return parcel.Express ? baseFee*2 : baseFee;
        }
    }
}