using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using AdvancedC_Session01G04.Helpers.Constraint.BaseClass;
using AdvancedC_Session01G04.Helpers.Constraint.Classs;
using AdvancedC_Session01G04.Helpers.Constraint.MultipleConstraints;
using AdvancedC_Session01G04.Helpers.Constraint.New__;
using AdvancedC_Session01G04.Helpers.Constraint.Struct;
using AdvancedC_Session01G04.Helpers.Contravariance;
using AdvancedC_Session01G04.Helpers.Covariance;
using AdvancedC_Session01G04.Helpers.DefaultKeyword;
using AdvancedC_Session01G04.Helpers.GenericInheritance;
using AdvancedC_Session01G04.Helpers.GenericInterface;
using AdvancedC_Session01G04.Helpers.GenericMethods;
using AdvancedC_Session01G04.Helpers.MultipleTypeParameters;
using AdvancedC_Session01G04.Helpers.StaticMembers;

namespace AdvancedC_Session01G04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    C# GENERICS - DEMO                             ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════╝\n");

            #region 1. Generic Class Basics
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("1. GENERIC CLASS - BASICS");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            //Console.WriteLine("Generic class works with any data type.\n");
            //Box<int> IntBox = new Box<int>(42);
            //Box<string> StringBox = new Box<string>("Hello");
            //Box<double> doubleBox = new Box<double>(3.14);

            //Console.WriteLine($" Box<int>:{IntBox.Value}");
            //Console.WriteLine($" Box<string>:{StringBox.Value}");
            //Console.WriteLine($" Box<double> doubleBox:{doubleBox.Value}");



            //Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 2. Generic Class - Stack Example
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("2. GENERIC CLASS - STACK EXAMPLE");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            //MyStack<int> stack = new MyStack<int>(5);
            //stack.Push(10);
            //stack.Push(20);
            //stack.Push(30);
            //Console.WriteLine($"Stack Count:{stack.Count}");
            //Console.WriteLine($"Peek:{stack.Peek()}");
            //Console.WriteLine($"Pop:{stack.Pop()}");
            //Console.WriteLine($"Pop:{stack.Pop()}");
            //Console.WriteLine($"Stack Count:{stack.Count}");
            //Console.WriteLine("\nString Stack");
            //MyStack<string> stringStack = new MyStack<string>(3);
            //stringStack.Push("First");
            //stringStack.Push("Second");
            //Console.WriteLine($"Peek:{stringStack.Peek()}");
            //Console.WriteLine($"Stack Count:{stringStack.Count}");
            //Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 3. Multiple Type Parameters
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("3. MULTIPLE TYPE PARAMETERS");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");
            //Pair<int, string> Pair01 = new Pair<int, string>(1, "One");
            //Pair<string, bool> Pair02 = new Pair<string, bool>("IsActive", true);
            //Pair<DateTime, decimal> Pair03 = new Pair<DateTime, decimal>(DateTime.Now, 50.3m);

            //Console.WriteLine($"Pair<int, string>:{Pair01}");
            //Console.WriteLine($" Pair<string, bool>:{Pair02}");
            //Console.WriteLine($"Pair<DateTime, decimal>:{Pair03}");
            //            Console.WriteLine("\nKeyValue Example");
            //            KeyValue<int, string>[] Dic = new KeyValue<int, string>[]
            //            {
            //new KeyValue<int, string>(1,"Sara"),
            //new KeyValue<int, string>(2,"Ahmed"),
            //new KeyValue<int, string>(3,"Omar")
            //            };
            //            foreach( var KV in Dic)
            //            {
            //                Console.WriteLine($"Key:{KV.Key}::Value:{KV.Value}");
            //            }

            //            Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 4. Triple Type Parameters
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("4. TRIPLE TYPE PARAMETERS");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");
            //Triple<int, string, bool> triple = new Triple<int, string, bool>(1, "IsActive", true);
            //Console.WriteLine($"Triple:{triple}");
            //Console.WriteLine($"First:{triple.First}");
            //Console.WriteLine($"Second:{triple.Second}");
            //Console.WriteLine($"Third:{triple.Third}");


            //Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 5. Generic Methods
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("5. GENERIC METHODS");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            //Console.WriteLine("Generic method in non-generic class:\n");
            ////int A = 5, B = 10;
            ////Console.WriteLine($"Before Swap:A={A},B={B}");
            ////Utility.Swap/*<int>*/(ref A, ref B);
            ////Console.WriteLine($"After Swap:A={A},B={B}");
            //Console.WriteLine();
            //string A = "Hello", B = "Route";
            //Console.WriteLine($"Before Swap:A={A},B={B}");
            //Utility.Swap/*<string>*/(ref A, ref B);
            //Console.WriteLine($"After Swap:A={A},B={B}");


            //Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 6. More Generic Methods
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("6. MORE GENERIC METHODS");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            //int[] Numbers = { 5, 4, 7, 8, 1, 2 };
            //string[] Names = { "Sara", "Ali", "Heba" };
            //Console.WriteLine($"Numbers:[{string.Join(",", Numbers)}]");
            //Console.WriteLine($"Max:{Utility.FindMax(Numbers)}");
            //Console.WriteLine($"Min:{Utility.FindMin(Numbers)}");

            //Console.WriteLine($"Names:[{string.Join(",", Names)}]");
            //Console.WriteLine($"Max:{Utility.FindMax(Names)}");
            //Console.WriteLine($"Min:{Utility.FindMin(Names)}");

            //Console.WriteLine($"\n Print Array");
            //Utility.PrintArray(Numbers);
            //Utility.PrintArray(Names);
            //Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 7. Generic Interface
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("7. GENERIC INTERFACE");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");
            //IRepository<Product> ProductRepo = new ProductRepository();
            //ProductRepo.Add(new Product(1, "Laptop", 999));
            //ProductRepo.Add(new Product(2, "Mouse", 29));
            //ProductRepo.Add(new Product(3, "KeyBoard", 79));

            //Console.WriteLine("All Products");
            //foreach (var item in ProductRepo.GetAll())
            //{
            //    Console.WriteLine($"{item}");
            //}
            //Console.WriteLine($"\n Get By Id :2{ProductRepo.GetById(2)}");
            //ProductRepo.Delete(2);
            //Console.WriteLine("\n After Deleting Id:2");
            //foreach (var item in ProductRepo.GetAll())
            //{
            //    Console.WriteLine($"{item}");
            //}

            //Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 8. Generic Constraint - struct (Value Types)
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("8. GENERIC CONSTRAINT - struct (Value Types)");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            //Console.WriteLine("where T : struct  → Only value types allowed\n");
            //ValueContainer<int> IntContainer = new ValueContainer<int>(42);
            //ValueContainer<double> doubleContainer = new ValueContainer<double>(3.14);

            //Console.WriteLine($"int:{IntContainer.Value}");
            //Console.WriteLine($"double:{doubleContainer.Value}");


            //Console.WriteLine("\n// ValueContainer<string> s;  ← Compile Error!");
            ////ValueContainer<string> stringContainer = new ValueContainer<string>();
            //Console.WriteLine("// string is reference type, not struct");

            //Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 9. Generic Constraint - class (Reference Types)
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("9. GENERIC CONSTRAINT - class (Reference Types)");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            //Console.WriteLine("where T : class  → Only reference types allowed\n");
            //ReferenceContainer<string> strRef = new ReferenceContainer<string>("Hello");
            //ReferenceContainer<Product> ProdRef = new ReferenceContainer<Product>(new Product(1, "Test", 90m));
            //Console.WriteLine($"String:{strRef.Value}");
            //Console.WriteLine($"Product:{ProdRef.Value}");


            //Console.WriteLine("\n// ReferenceContainer<int> i;  ← Compile Error!");
            //Console.WriteLine("// int is value type, not class");
            //ReferenceContainer<int> IntRef = new ReferenceContainer<int>();

            //Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 10. Generic Constraint - new() (Constructor)
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("10. GENERIC CONSTRAINT - new() (Constructor)");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            //Console.WriteLine("where T : new()  → T must have parameterless constructor\n");

            //Factory<Person> PersonFactory = new Factory<Person>();
            //Person P1 = PersonFactory.Create();
            //P1.Name = "Sara";
            //P1.Age = 20;
            //Console.WriteLine($"Created:{P1}");
            ////--------------------
            ////Factory<Product> ProductFactory = new Factory<Product>();//Invalid
            //Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 11. Generic Constraint - Interface
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("11. GENERIC CONSTRAINT - INTERFACE");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");


            //Console.WriteLine("where T : IComparable<T>  → T must implement interface\n");

            //int[] Numbers = { 5, 4, 7, 8, 1, 2 };
            //string[] Names = { "Sara", "Ali", "Heba" };
            //Console.WriteLine($"Numbers:[{string.Join(",", Numbers)}]");
            //Console.WriteLine($"Max:{Utility.FindMax(Numbers)}");
            //Console.WriteLine($"Min:{Utility.FindMin(Numbers)}");

            //Console.WriteLine($"Names:[{string.Join(",", Names)}]");
            //Console.WriteLine($"Max:{Utility.FindMax(Names)}");
            //Console.WriteLine($"Min:{Utility.FindMin(Names)}");
            ////-------------


            //Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 12. Generic Constraint - Base Class
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("12. GENERIC CONSTRAINT - BASE CLASS");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            //Console.WriteLine("where T : BaseClass  → T must inherit from BaseClass\n");

            //AnimalShelter<Dog> dogShelter = new AnimalShelter<Dog>();
            //dogShelter.Add(new Dog("Max"));
            //dogShelter.Add(new Dog("Buddy"));
            ////-------------------
            //AnimalShelter<Cat> catShelter = new AnimalShelter<Cat>();
            //catShelter.Add(new Cat("Cat01"));
            //Console.WriteLine("Dog Shelter");
            //dogShelter.MakeAllSpeak();
            //Console.WriteLine("\n Dog Shelter");
            //catShelter.MakeAllSpeak();

            //Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 13. Multiple Constraints
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("13. MULTIPLE CONSTRAINTS");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            //Console.WriteLine("where T : class, IComparable<T>, new()\n");
            //SortedCollection<Employee> employees = new SortedCollection<Employee>();
            //employees.Add(new Employee { Id = 3, Name = "Ahmed" });
            //employees.Add(new Employee { Id = 4, Name = "Sara" });
            //employees.Add(new Employee { Id = 1, Name = "Heba" });
            //Console.WriteLine("Sorted Employees");
            //foreach (var item in employees.GetSorted())
            //{
            //    Console.WriteLine($"{item}");
            //}


            //Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 14. The default Keyword
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("14. THE DEFAULT KEYWORD");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            //Console.WriteLine("default(T) returns the default value for type T.\n");

            //Console.WriteLine("┌─────────────────┬─────────────────────────────────────────────┐");
            //Console.WriteLine("│ Type            │ default(T)                                  │");
            //Console.WriteLine("├─────────────────┼─────────────────────────────────────────────┤");
            //Console.WriteLine("│ int             │ 0                                           │");
            //Console.WriteLine("│ bool            │ false                                       │");
            //Console.WriteLine("│ double          │ 0.0                                         │");
            //Console.WriteLine("│ string          │ null                                        │");
            //Console.WriteLine("│ class           │ null                                        │");
            //Console.WriteLine("│ DateTime        │ 01/01/0001                                  │");
            //Console.WriteLine("└─────────────────┴─────────────────────────────────────────────┘\n");

            //Console.WriteLine($"DeafultValue<int>:{DeafultDemo.GetDeafult<int>()}");
            //Console.WriteLine($"DeafultValue<bool>:{DeafultDemo.GetDeafult<bool>()}");
            //Console.WriteLine($"DeafultValue<string>:{DeafultDemo.GetDeafult<string>()}");
            //Console.WriteLine($"DeafultValue<DateTime>:{DeafultDemo.GetDeafult<DateTime>()}");

            //Console.WriteLine("\n Safe Get Example");
            //SafeList<int> safeList = new SafeList<int>();
            //safeList.Add(10);
            //safeList.Add(20);
            //Console.WriteLine($"Index:0::{safeList.GetAt(0)}");
            //Console.WriteLine($"Index:5::{safeList.GetAt(5)}");

            //Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 15. Covariance (out keyword)
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("15. COVARIANCE (out keyword)");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            //Console.WriteLine("Covariance: Can use more derived type than specified.");
            //Console.WriteLine("interface IProducer<out T>  → T only in OUTPUT positions\n");
            //IProducer<Dog> dogProducer = new DogProducer();
            //IProducer<Animal> animalProducer = dogProducer;
            //Animal animal = animalProducer.Produce();
            //Console.WriteLine($"Produced:{animal.Name}::{animal.Speak()}");


            //Console.WriteLine("\nCovariance allows:");
            //Console.WriteLine("  IProducer<Dog> → IProducer<Animal>  ✓");
            //Console.WriteLine("  Because Dog IS-A Animal");

            //Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 16. Contravariance (in keyword)
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("16. CONTRAVARIANCE (in keyword)");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            //Console.WriteLine("Contravariance: Can use less derived type than specified.");
            //Console.WriteLine("interface IConsumer<in T>  → T only in INPUT positions\n");
            //IConsumer<Animal> animalConsumer = new Animal_Consumer();
            //IConsumer<Dog> dogConsumer = animalConsumer;
            //dogConsumer.Consume(new Dog("Dog01"));


            //Console.WriteLine("\nContravariance allows:");
            //Console.WriteLine("  IConsumer<Animal> → IConsumer<Dog>  ✓");
            //Console.WriteLine("  Because consumer of Animal can handle Dog");

            //Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 17. Static Members in Generic Types
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("18. STATIC MEMBERS IN GENERIC TYPES");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            //Console.WriteLine("Each closed generic type has its OWN static members.\n");
            //Counter01<int>.Increment();
            //Counter01<int>.Increment();
            //Counter01<int>.Increment();
            ////--------------------
            //Counter01<string>.Increment();
            //Counter01<string>.Increment();
            ////------------
            //Counter01<double>.Increment();

            //Console.WriteLine($"Counter01<int>.Count:{Counter01<int>.Count}");
            //Console.WriteLine($"Counter01<string>.Count:{Counter01<string>.Count}");
            //Console.WriteLine($"Counter01<double>.Count:{Counter01<double>.Count}");

            //Console.WriteLine("\nEach type parameter creates a separate static field!");

            //Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 18. Generic Inheritance
            //Console.WriteLine("══════════════════════════════════════════════════════════════════");
            //Console.WriteLine("19. GENERIC INHERITANCE");
            //Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            //Console.WriteLine("Ways to inherit from generic class:\n");

            //Console.WriteLine("1. Specify type: class IntList : MyList<int>");
            //IntList intList = new IntList();
            
            //intList.Add(1);
            //intList.Add(2);
            //Console.WriteLine($"IntListSum:{intList.Sum()}");
            ////--------------
            //SortedList<int> sortedList = new SortedList<int>();
            //sortedList.Add(3);
            //sortedList.Add(1);
            //sortedList.Add(2);
            //Console.WriteLine($"SortedList:{string.Join(",",sortedList.GetSorted)}");


            //Console.WriteLine("\n3. Add constraints: class ValidatedList<T> : MyList<T> where T : IComparable<T>");

            //ValidatiedList<string> validatedList = new ValidatiedList<string>();
            //validatedList.Add("banaa");
            //validatedList.Add("Apple");
            //Console.WriteLine($"Validated List Min:{validatedList.GetMin()}");
            //Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion
        }
    }
}
