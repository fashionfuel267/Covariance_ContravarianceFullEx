using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CovarianceEx
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal animal = new Dog();
           // List<Animal> animals = new List<Dog>();
           IEnumerable<Animal> animals = new List<Dog>();
            Wrapper<string> wrapper = new Wrapper<string>();
            IWrapper<string> iWrapper = wrapper;
            Wrapper<object> objwrapper = new Wrapper<object>();
            IWrapper<object> iobjWrapper = wrapper;
            IsetWrapper<string> isetWrapper= objwrapper;
            wrapper.SetData("Hello"); 
            Console.WriteLine(wrapper.GetData());
         

        }
    }
    public class Animal
    {
        public virtual void Speak()
        {
            Console.WriteLine("Animal speaks");
        }
    }
    public class Dog : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("Dog barks");
        }
    }
    public class Wrapper<T>:IWrapper<T>,IsetWrapper<T>
    {
        public T data { get; set; }

        public T GetData()
        {
            return data;
        }

        public void SetData(T value)
        {
            this.data = value;
        }
    }
    public interface IWrapper<out T> //covariance
    {
        T GetData();
    
    }
    //contravariance
    public interface IsetWrapper< in T> //covariance
    {
       void SetData(T value);


    }


}
