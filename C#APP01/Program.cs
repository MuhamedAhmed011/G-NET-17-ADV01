using System.Data;
using System.Reflection.Metadata;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C_APP01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Answers
            //Q1:Generic Class
            //A class defined with a placeholder type (T) used later.
            //Allows one implementation for many data types.

            //Q2: Container<T>
            //class Container<T>
            //{
            //    private T data;

            //    public void Add(T value) => data = value;
            //    public T Get() => data;
            //}

            //Q3: Multiple Type Parameters
            //class Pair<TKey, TValue>
            //{
            //    public TKey Key { get; set; }
            //    public TValue Value { get; set; }
            //}

            //Q4: Generic Method :Method that works with any type.
            //static void Swap<T>(ref T a, ref T b)
            //{
            //    (a, b) = (b, a);
            //}

            //Q5: FindMax<T>
            //static T FindMax<T>(T a, T b) where T : IComparable<T>
            //{
            //    return a.CompareTo(b) > 0 ? a : b;
            //}

            //Q6: Generic Interface :Interface that works with any type.
            //interface IRepository<T>
            //{
            //    void Add(T item);
            //T Get(int id);
            //}

            //Q7: struct Constraint : Restricts to value types only.
            // class Data<T> where T : struct { }

            //Q8: class Constraint : Restricts to reference types
            // class Ref<T> where T : class { }

            //Q9: new() Constraint : Requires parameterless constructor.
            //class Factory<T> where T : new()
            //{
            //    public T Create() => new T();
            //}


            //Q10: Interface Constraint : Type must implement an interface.
            // class Service<T> where T : IDisposable { }

            // Q11: Base Class Constraint
            //Type must inherit from a specific class.
            //class Manager<T> where T : Exception { }

            //Q12: Multiple Constraints
            //class Demo<T> where T : class, IDisposable, new()
            //{}

            //Q13: default Keyword
            //Returns default value of type:
            //0, false, or null
            //T x = default;

            //Q14: SafeList<T>
            //class SafeList<T>
            //{
            //    private List<T> list = new();

            //    public T Get(int i) =>
            //        (i >= 0 && i < list.Count) ? list[i] : default;
            //}

            //Q15: Covariance(out)
            //Used for output types(return values).
            //Allows assigning derived → base.
            //interface IRead<out T>
            //{
            //    T Get();
            //}

            //Q16: Contravariance(in)
            //Used for input types(parameters).
            //Allows assigning base → derived.
            //interface IWrite<in T>
            //{
            //    void Set(T value);
            //}

            //Q17: Difference
            //out → output(return) → more specific type
            //in → input(parameter) → more general type

            //Q18: Static in Generics
            //Each type gets its own static data.
            //class Counter<T>
            //  {
            //            public static int Count;
            //  }

            //Q19: Inheriting Generic Class
            //class Base<T> { }
            //class Child : Base<int> { }
            //class Child<T> : Base<T> { }

            //Q20: Generic Cache<TKey, TValue>
            //class Cache<TKey, TValue>
            //{
            //    private Dictionary<TKey, (TValue val, DateTime exp)> data = new();

            //    public void Add(TKey key, TValue value, TimeSpan time)
            //        => data[key] = (value, DateTime.Now.Add(time));

            //    public TValue Get(TKey key)
            //    {
            //        if (data.TryGetValue(key, out var item) && item.exp > DateTime.Now)
            //            return item.val;

            //        return default;
            //    }

            //    public bool Remove(TKey key) => data.Remove(key);

            //    public bool Contains(TKey key)
            //        => data.ContainsKey(key) && data[key].exp > DateTime.Now;
            //} 
            #endregion



        }
    }
}
