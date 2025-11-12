// See https://aka.ms/new-console-template for more information
using ConsoleApp3;

Console.WriteLine("Hello, World!");
#region Task1
//int[] ints = { 4, -2, 7, 0 };
//int max = ints[0];
//int min = ints[0];
//for (int i = 0; i < ints.Length; i++)
//{
//    if (max < ints[i])
//    {
//        max = ints[i];
//    }
//    if (min > ints[i]) 
//    {
//        min = ints[i]; 
//    }
//}
//Console.WriteLine($"Max:{max},Min:{min}");
#endregion
#region Task2
//int[] ints1 = { 1, 2, 3 };
//int[] newarray = new int[ints1.Length];
//int length = ints1.Length-1;
//for (int i = 0;i < ints1.Length;i++)
//{
//    newarray[i] = ints1[length - i];
//}
//foreach (int i in newarray)
//{
//    Console.WriteLine(i);
//}
#endregion
#region Task3
//List<int> intsv = new List<int>();
//intsv.Add(1);
//intsv.Add(2);
//intsv.Add(3);
//intsv.Add(4);
//intsv.Add(5);
//foreach (int i in intsv)
//{
//    if (i % 2 == 0)
//    {
//        Console.WriteLine(i);
//    }
//}
#endregion
#region Task4
//static bool IsWorkingday(Weekday weekday)
//{
//    return weekday != Weekday.Saturday && weekday != Weekday.Sunday;
//}
//Weekday today = Weekday.Saturday;
//Console.WriteLine($"Is {today} a workday? {IsWorkingday(today)}");
#endregion
#region Task5
//Point point = new Point(3, 4);
//double pointlength = point.Length();
//Console.WriteLine(pointlength);

#endregion
#region Task6
//IGreeter greeter = new ConsoleGreeter();
//string greet = greeter.Greet("Davud");
//Console.WriteLine(greet);
#endregion
#region Task7
//string[] strings = { "A", "", "B" };
//bool empty = false;
//foreach (string s in strings)
//{
//    if (string.IsNullOrEmpty(s))
//    {
//        empty = true;
//        break;
//    }
//}
//Console.WriteLine(empty);
#endregion
#region Task8
//List<int> ints = new List<int>();
//ints.Add(1);
//ints.Add(2);
//ints.Add(2);
//ints.Add(3);
//ints.Add(1);
//HashSet<int> set = new HashSet<int>();
//foreach (int i in ints)
//{
//    if (set.Contains(i))
//    {
//        continue;
//    }
//    set.Add(i);
//}
//foreach (int i in set)
//{
//    Console.WriteLine(i);
//}
#endregion
#region Task9
//int[] ints = { 1, 3, 1, 1, 5 };
//int target = 1;
//List<int> list = new List<int>();
//for (int i = 0; i < ints.Length; i++)
//{
//    if (ints[i] == target)
//    {
//        list.Add(i);
//    }
//}
//foreach (int index in list)
//{
//    Console.WriteLine(index);
//}
#endregion
#region Task10
//string sentence = "saLam DUNYa";
//string result = CapitalizeWords(sentence);
//Console.WriteLine(result);  
//static string CapitalizeWords(string sentence)
//{

//    string[] words = sentence.Split(' ');


//    for (int i = 0; i < words.Length; i++)
//    {
//        words[i] = words[i].ToLower();  
//        words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1);  
//    }


//    return string.Join(" ", words);
//}
#endregion
#region Task11
//Console.WriteLine(OrderProcessor.Advance(OrderStatus.Created, OrderAction.Pay));   
//Console.WriteLine(OrderProcessor.Advance(OrderStatus.Created, OrderAction.Ship));  
//Console.WriteLine(OrderProcessor.Advance(OrderStatus.Paid, OrderAction.Ship));    
//Console.WriteLine(OrderProcessor.Advance(OrderStatus.Shipped, OrderAction.Deliver));  
//Console.WriteLine(OrderProcessor.Advance(OrderStatus.Delivered, OrderAction.Pay));
#endregion
#region Task12
//static T Max<T>(T[] data) where T : IComparable<T>
//{
//    // Boş massiv üçün istisna atırıq
//    if (data.Length == 0)
//    {
//        throw new InvalidOperationException("The array is empty.");
//    }

//    // İlk elementi ən böyük olaraq təyin edirik
//    T max = data[0];

//    // Massivdəki bütün digər elementlərlə müqayisə edirik
//    foreach (var item in data)
//    {
//        if (item.CompareTo(max) > 0)  // Əgər item, max-dan böyükdürsə
//        {
//            max = item;
//        }
//    }

//    // Ən böyük elementi qaytarırıq
//    return max;
//}
//var numbers = new[] { 1, 9, 2 };
//Console.WriteLine(Max(numbers));  // Output: 9

//// Boş massiv
//try
//{
//    var empty = new int[] { };
//    Console.WriteLine(Max(empty));  // Exception atacaq
//}
//catch (InvalidOperationException ex)
//{
//    Console.WriteLine(ex.Message);  // Output: The array is empty.
//}
#endregion
#region Task13
// static void Swap<T>(T[] arr, int i, int j)
//{
//    // İndeks yoxlaması
//    if (i < 0 || i >= arr.Length || j < 0 || j >= arr.Length)
//    {
//        throw new ArgumentOutOfRangeException("Indexes are out of range.");
//    }

//    // İki elementi dəyişirik
//    T temp = arr[i];
//    arr[i] = arr[j];
//    arr[j] = temp;
//}
//string[] arr = { "A", "B", "C" };

//// Swap əməliyyatı (0 və 2-ci indeksləri dəyişirik)
//Swap(arr, 0, 2);

//// Nəticəni çap edirik
//foreach (var item in arr)
//{
//    Console.Write(item + " ");  // Output: C B A
//}
#endregion
#region Task14

//Point2D point = new Point2D(1, 1);

//// Move əməliyyatı
//var movedPoint = point.Move(2, 3);

//// Nəticələri çap edirik
//Console.WriteLine($"Original point: {point}");   // Output: (1, 1)
//Console.WriteLine($"Moved point: {movedPoint}"); // Output: (3, 4)
#endregion
#region Task15
//public interface IRepository<T>
//{
//    void Add(T entity);
//    List<T> GetAll();
//    List<T> Find(Predicate<T> predicate);
//    void Remove(Predicate<T> predicate);
//}

//public class InMemoryRepository<T> : IRepository<T>
//{
//    private List<T> _storage = new List<T>();

//    // Yeni obyekt əlavə etmək
//    public void Add(T entity)
//    {
//        _storage.Add(entity);
//    }

//    // Bütün obyektləri qaytarmaq
//    public List<T> GetAll()
//    {
//        return _storage;
//    }

//    // Şərtə uyğun obyektləri tapmaq
//    public List<T> Find(Predicate<T> predicate)
//    {
//        return _storage.FindAll(predicate);
//    }

//    // Şərtə uyğun obyektləri silmək
//    public void Remove(Predicate<T> predicate)
//    {
//        var itemsToRemove = _storage.FindAll(predicate);
//        foreach (var item in itemsToRemove)
//        {
//            _storage.Remove(item);
//        }
//    }
//}

//public class Person
//{
//    public string Name { get; set; }
//    public int Age { get; set; }

//    public Person(string name, int age)
//    {
//        Name = name;
//        Age = age;
//    }

//    public override string ToString()
//    {
//        return $"Name: {Name}, Age: {Age}";
//    }
//}
//IRepository<Person> repository = new InMemoryRepository<Person>();

//// 5 obyekt əlavə etmək
//repository.Add(new Person("Alice", 30));
//repository.Add(new Person("Bob", 25));
//repository.Add(new Person("Charlie", 35));
//repository.Add(new Person("David", 40));
//repository.Add(new Person("Eva", 22));

//// Find ilə 2 obyekt tapmaq (Yaş 30 və 25 olanlar)
//var foundPeople = repository.Find(p => p.Age == 30 || p.Age == 25);
//Console.WriteLine("Found People:");
//foreach (var person in foundPeople)
//{
//    Console.WriteLine(person);
//}

//// Remove ilə 2 obyekt silmək (Yaş 35 və 40 olanlar)
//repository.Remove(p => p.Age == 35 || p.Age == 40);
//Console.WriteLine("\nPeople after removal:");
//var remainingPeople = repository.GetAll();
//foreach (var person in remainingPeople)
//{
//    Console.WriteLine(person);
//}

#endregion
#region Task16
//string[] daysOfWeek = { "Bazar ertəsi", "Çərşənbə axşamı", "Çərşənbə", "Cümə axşamı", "Cümə", "Şənbə", "Bazar" };

//// Həftə ərzindəki temperatur dəyərləri
//List<int> temperatures = new List<int>();

//// İstifadəçidən temperatur dəyərlərini oxumaq
//for (int i = 0; i < daysOfWeek.Length; i++)
//{
//    Console.WriteLine($"{daysOfWeek[i]} günü üçün temperaturu daxil edin (°C):");
//    int temp = int.Parse(Console.ReadLine());
//    temperatures.Add(temp);
//}

//// Orta temperaturu hesablamaq
//double averageTemp = temperatures.Average();
//Console.WriteLine($"\nOrta temperatur: {averageTemp:F2}°C");

//// Ən isti və ən soyuq günü tapmaq
//int maxTemp = temperatures[0];
//int minTemp = temperatures[0];
//int maxTempDayIndex = 0;
//int minTempDayIndex = 0;

//for (int i = 1; i < temperatures.Count; i++)
//{
//    if (temperatures[i] > maxTemp)
//    {
//        maxTemp = temperatures[i];
//        maxTempDayIndex = i;
//    }
//    if (temperatures[i] < minTemp)
//    {
//        minTemp = temperatures[i];
//        minTempDayIndex = i;
//    }
//}

//// Nəticələri ekrana yazmaq
//Console.WriteLine($"\nƏn isti gün: {daysOfWeek[maxTempDayIndex]}, {maxTemp}°C");
//Console.WriteLine($"Ən soyuq gün: {daysOfWeek[minTempDayIndex]}, {minTemp}°C");
#endregion
#region Task17
//List<Student> students = new List<Student>
//        {
//            new Student("Ali", new List<int> { 70, 75, 80, 65 }),
//            new Student("Ayşe", new List<int> { 50, 60, 55, 40 }),
//            new Student("Veli", new List<int> { 90, 85, 95, 80 }),
//            new Student("Fatma", new List<int> { 60, 62, 58, 65 }),
//            new Student("Mehmet", new List<int> { 40, 30, 50, 45 })
//        };

//// Ortalaması 60-dan yüksək olan tələbələri çap etmək
//Console.WriteLine("Ortalaması 60-dan yüksək olan tələbələr:");
//foreach (var student in students)
//{
//    double average = student.CalculateAverage();
//    if (average > 60)
//    {
//        Console.WriteLine($"{student.Name}: {average:F2}");
//    }
//}
#endregion
#region Task18
//List<string> words = new List<string>
//        {
//            "apple", "banana", "avocado", "apricot", "apple", "cat", "dog", "applause", "art", "art"
//        };

//// Nəticə: dublikatları sil, uzunluğu ≥ 4 olanları saxla, A ilə başlayanları seç, OrderBy(x => x), Select(x => x.ToUpper())
//var result = words
//    .Distinct()                  // Dublikatları sil
//    .Where(x => x.Length >= 4)    // Uzunluğu ≥ 4 olanları saxla
//    .Where(x => x.StartsWith("a", StringComparison.OrdinalIgnoreCase)) // "A" ilə başlayanları seç
//    .OrderBy(x => x)              // Sıralama
//    .Select(x => x.ToUpper())     // Böyük hərflərə çevirmə
//    .ToList();                    // Siyahıya çevirmək

//// Nəticəni ekrana çap etmək
//Console.WriteLine("Nəticə:");
//foreach (var word in result)
//{
//    Console.WriteLine(word);
//}
#endregion
#region Task19
#endregion
#region Task20

#endregion
