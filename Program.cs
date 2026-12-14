#region Q1
// Generic class is a class with type parameters where the actual data type is determined when the code is used 
// we use generics for better performance, type safety and code reusability
#endregion
#region Q2
using CSAdvanced_01;

Container<string> container = new Container<string>();
container.Add("Hello World");
Console.WriteLine(container.Get());
#endregion
#region Q3
// Generic member can have more than one type parameter
void Pair<TKey, TValue>(TKey key, TValue value)
{
    Console.WriteLine($"Key: {key}, Value: {value}");
}
#endregion
#region Q4
//Generic method is a method that can be generic even if it's in a non generic class
void Swap<T>( ref T n1, ref T n2)
{
    T n3 = n1;
    n1 = n2;
    n2 = n3;
}
int a = 5, b = 10;
Swap<int>(ref a, ref b);
Console.WriteLine(b);
#endregion
#region Q5
 T FindMax<T>(T n1, T n2) where T : IComparable<T>
{
    return n1.CompareTo(n2) > 0 ? n1 : n2;
}
#endregion
#region Q6
// In IRepository.cs
#endregion
#region Q7
// Struct Constraint is to make the generic member only specifies struct types (value types)
// public class StructClass<T> where T : struct
#endregion
#region Q8
// Class Constraint is to make the generic member only specifies class types (reference types)
// public class Class<T> where T : class 
#endregion
#region Q9
// new() constraint is to make the generic members only specifies types that a new instance can be created from (have default constructor)
// public class NewClass<T> where T : new()
#endregion
#region Q10
// Interface constraint is to make the generic member only specifies types that implement from the passed interface
// public class InterfaceClass<T> where T : IInterface
#endregion
#region Q11
//BaseClass constraint is to make the generic members only specifies types that is a Base class (this class or the child ones)
// public class ConstraintClass<T> where T : BaseClass
#endregion
#region Q12
// public class MultipleConstraint<T> where T : BaseClass, IInterface
#endregion
#region Q13
// default keyword is used to return the default value of data type
#endregion
#region Q14
void SafeList<T>(T[] list)
{
    if (list.Length == 0)
    {
        Console.WriteLine(default(T)); 
    }
    else
    {
        Console.WriteLine(list.Length);
    }
}

string[] numbers = { };
SafeList<string>(numbers);
#endregion
#region Q15
// Covariance is when using out keyword in generics where it makes the type parameter only used as a return value or result value not a passed value in method
#endregion
#region Q16
// Contravariance is when using in keyword in generics where it makes the type parameter only used as a parameter value that is passed not a return value or result value in method
#endregion
#region Q17
//Covariance : out keyword - used as return value (output) - not used as input (passed value)
// Contravariance : in keyword - used as input (passed value) - not used as output (return value)
#endregion
#region Q18
// Each static generic type will have it's own field (value)
#endregion
#region Q19
//DerivedClass inherits from the BaseClass with the same type parameter
#endregion
#region Q20
Cache<string> cache = new Cache<string>();
cache.Add("Cache Item");
cache.Contains("Cache Item");
cache.ExpirationSupport(new TimeOnly(23, 30, 0));
#endregion