using System.Numerics;

namespace Advanced01_ِAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
                // Q1: What is a generic class? Why use generics?
                //the generic class is a class that can work with any data type.
                //It allows you to create a class that can be used with different data types without having to create multiple versions of the same class.
                //Generics provide type safety, code reusability, and performance improvements.

            #endregion

            #region Q2
                
                Container<int> intContainer = new Container<int>();
                intContainer.Add(10);
                intContainer.Add(20);
                intContainer.Add(30);
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine($"Item at index {i}: {intContainer.Get(i)}");
                }
                Console.WriteLine("=".PadRight(50, '='));
            #endregion

            #region Q3
                //Q3:What are multiple type parameters? 
                // Multiple type parameters allow you to define a generic class or method that can work with more than one data type.

                Pair<string, int> pair = new Pair<string, int>("Age", 25);
                Console.WriteLine(pair);
                Console.WriteLine("=".PadRight(50, '='));
            #endregion

            #region Q4
                //Q4: What is a generic method? Write Swap<T> method.
                // A generic method is a method that can work with different data types.
                // It allows you to define a method that can accept parameters of any type, and the type is specified when the method is called.
                int a = 5;
                int b = 10;
                Console.WriteLine($"Before Swap: a = {a}, b = {b}");
                Helper.Swap(ref a, ref b);
                Console.WriteLine($"After Swap: a = {a}, b = {b}");
                Console.WriteLine("=".PadRight(50, '='));

            #endregion

            #region Q5 
                List<int> numbers = new List<int> { 5, 10, 15, 20, 25 };
                int maxNumber = Helper.FindMax(numbers);
                Console.WriteLine($"The maximum number in the list is: {maxNumber}");
                Console.WriteLine("=".PadRight(50, '='));
            #endregion

            #region Q6
                //What is a generic interface? Write IRepository<T>
                // A generic interface is an interface that can work with different data types.
                // It allows you to define an interface that can be implemented by classes that work with different data types.
            #endregion

            #region Q7
                // Q7: What is the 'struct' constraint? Write an example. 
                // The 'struct' constraint is a constraint that specifies that the type parameter must be a value type (struct).
                int x = 5;
                int y = 10;
                Console.WriteLine($"Before Swap: x = {x}, y = {y}");
                Helper.SwapStruct(ref x, ref y);
                Console.WriteLine($"After Swap: x = {x}, y = {y}");
                Console.WriteLine("=".PadRight(50, '='));
            #endregion

            #region Q8
                //Q8: What is the 'class' constraint? Write an example. 
                // The 'class' constraint is a constraint that specifies that the type parameter must be a reference type (class).
                StudentRepository studentRepository = new StudentRepository();
                Student s1;
                Student s2;
                s1 = new Student { Id = 1, Name = "Ahmed" };
                s2 = new Student { Id = 2, Name = "Ali" };
                studentRepository.Add(s1);
                studentRepository.Add(s2);
                studentRepository.DisplayAllItems();
                studentRepository.Remove(s1);
                Console.WriteLine(studentRepository.Contains(s2));
                Console.WriteLine("=".PadRight(50, '='));
            #endregion
            #region Q9
                //Q9: What is the 'new()' constraint? Write an example. 
                // The 'new()' constraint is a constraint that specifies that the type parameter must have a public parameterless constructor.
                MyClass<Student> myClass = new MyClass<Student>();
                Student s = myClass.Create();
                Console.WriteLine($"Created student: {s.Name}");
                Console.WriteLine("=".PadRight(50, '='));
            #endregion
            #region Q10
                //Q10: What is the interface constraint? Write an example. 
                // The interface constraint is a constraint that specifies that the type parameter must implement a specific interface.
                Console.WriteLine(Helper.Sum(5, 10));
                Console.WriteLine(Helper.Sum(5.5, 10.5));
                Console.WriteLine("=".PadRight(50, '='));
            #endregion
            #region Q11 
                //Q11: What is the base class constraint? Write an example. 
                // The base class constraint is a constraint that specifies that the type parameter must be or derive from a specific base class.
                Repository<Student> studentesRepository = new Repository<Student>();
                studentesRepository.Add(new Student { Id = 1, Name = "Ahmed" });
                studentesRepository.DisplayAllItems();
                Console.WriteLine("=".PadRight(50, '='));
            #endregion
            #region Q12
                //Q12: How do you apply multiple constraints? Write an example. 
                // You can apply multiple constraints by separating them with commas.
                // For example, you can specify that a type parameter must be a reference type and implement a specific interface
                Console.WriteLine(Helper.Sum(5.5f, 10.5f));
                Console.WriteLine("=".PadRight(50, '='));
            #endregion
            #region Q13
                //Q13: What does the 'default' keyword do in generics? 
                // The 'default' keyword is used to specify the default value of a type parameter.
            #endregion
            #region Q14 
                //Q14: Write a SafeList < T > that returns default when the index is invalid. 
                SafeList<Student> studentList = new SafeList<Student>();
                studentList.Add(new Student { Id = 1, Name = "Ahmed" });
                studentList.Add(new Student { Id = 2, Name = "Ali" });
                Console.WriteLine(studentList.Get(0)?.Name ?? "Not found");
                Console.WriteLine(studentList.Get(5)?.Name ?? "Not found");
                Console.WriteLine("=".PadRight(50, '='));
            #endregion

            //Q15: What is covariance? Explain the 'out' keyword.
            //Q16: What is contravariance? Explain the 'in' keyword.
            //Q17: What is the difference between covariance and
            //contravariance?
            //Q18: How do static members work in generic types?
            //Q19: How can you inherit from a generic class?
            //Q20: Complete Exercise -Create a generic Cache < TKey,
            //TValue>with Add, Get, Remove, Contains, and expiration support.


        }
}
}
