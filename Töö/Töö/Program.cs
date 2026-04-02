using System.Runtime.ConstrainedExecution;

namespace Töö
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Vehicle vehicle = new Vehicle();
            Car Vehicle2 = new Car();
            Bicycle vehicle3 = new Bicycle();
            Vehicle2.Name = "BMW";
            Vehicle2.Speed = 120;
            vehicle3.Name = "Trek";
            vehicle3.Speed = 20;
            vehicle.Describe();
            Vehicle2.Describe();
            vehicle3.Describe();
            // Pärilus on millegi esile kutsumine läbi konsoolirea
            // Et teistest classidest midagi esile kutsuda
        }
    }
    public class Vehicle
    {
        public string Name;
        public int Speed;
        
       
        public virtual void Describe()
        {
            Console.WriteLine("This is a vehicle");
            
        }
    }
    class Car : Vehicle
    {
        public override void Describe()
        {
            Console.WriteLine("This is a car. Name: " + Name + ", Speed: " + Speed);
        }
        
    }
    public class Bicycle : Vehicle
    {
        public override void Describe()
        {
            Console.WriteLine("This is a Bicycle. Name: " + Name + ", Speed: " + Speed);
        }
    }
    
}
