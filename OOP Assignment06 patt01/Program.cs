namespace OOP_Assignment06_patt01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01
            /*Q1 : What is abstraction in OOP? 
             * How is it different from encapsulation?
             * Give a real-world example (not from the session) that shows the difference between the two.*/

            // Abstarction :  is the process of exposing only what the user needs and hiding how it is implemented 
            //Focus on what an object does, not how it does it
            /*
                Abstraction : focus on what an object can do , hides implementation complexity , at desugn level
                Encapsulation : focus on how to protect ond control data , hides internal states or data , at implementation level  
             */
            /*
             Example : In Order management system => Abstarction shows that any user can pay for the order and its behaviour may change according to the payment method 
                        Encapsulation => prevent and control the direct access to a private or sensitive data like balance .
             */
            #endregion

            #region Question02
            /*What is the difference between an abstract class and an interface?
             * Give at least four differences. When would you choose one over the other?*/

            /* Abstract Class : What you are => Defines identity & shared behavior
               Interfaces : What you can do => Defines Rols and capabilities 
             */

            /*
             1- if I need to multiple inheritance => Interfaces
             2- Shared implementation Required => Abstract Class 
             3- Loose Coupling => Interfaces
             4- Has Fields and constructor => Abstract Class
             */
            #endregion

            #region Question03
            /*public abstract class Appliance
{
                public string Brand { get; set; }

                protected Appliance(string brand) { Brand = brand; }

                public abstract double PowerConsumption();

                public virtual string Status() => "Standby";

                public string Label() => $"{Brand} - {PowerConsumption()}W";
            }

            public class WashingMachine : Appliance
            {
                public WashingMachine(string brand) : base(brand) { }
                public override double PowerConsumption() => 500;
                public override string Status() => "Washing";
            }

            public class Toaster : Appliance
            {
                public Toaster(string brand) : base(brand) { }
                public override double PowerConsumption() => 800;
}*/
            // a) Can you write: Appliance a = new Appliance("LG"); ? Why or why not?
            // No, Because we can not create an object from an abstract class 


            // b) What is the difference between the three methods: PowerConsumption(), Status(), and Label()?
            // Why did the designer make each one abstract, virtual, or concrete?
            // PowerConsumption(): its an abstract method that enforces any child class that inherit from the Appliance class to override it 
            //Status() : vitrual method that enable any child class to override this method if needed without this keyword the child class can not override it
            //Label():its a fully implemented method (Shared Implementation Method across child classes).

            //c) If you call Status() on a Toaster object, what will it return? Why?
            // "Standby" => Because in Toaster class we did not override the behaviour so the default logic is shared 
            #endregion

            #region Question04
            /*// File: Calculator.cs
                    public partial class Calculator
                    {
                        public double LastResult { get; private set; }
                        partial void OnCalculated(double result);

                        public double Add(double a, double b)
                        {
                            LastResult = a + b;
                            OnCalculated(LastResult);
                            return LastResult;
                        }
                    }

                    // File: Calculator.Logging.cs
                    public partial class Calculator
                    {
                        partial void OnCalculated(double result)
                        {
                            Console.WriteLine($"Log: result = {result}");
                        }
                    }

                    // File: DoubleExtensions.cs
                    public static class DoubleExtensions
                    {
                        public static string ToCurrency(this double value)
                            => $"${value:F2}";
                }*/
            //a) What is a partial class? Why would a developer split Calculator into two files?
            //A partial class allows you to split a single class definition across multiple files — the compiler merges them into one class.
            //Organize large classes , Enable code generation , Team collaboration

            //b) What is a partial method?
            //What happens if the OnCalculated() implementation in Calculator.Logging.cs is deleted — will the code still compile? Why?
            //A partial method is declared in one part of a partial class and optionally implemented in another part.
            //Yes the code will still compile because when the implementation of a partial method deleted the compiler ignore its call and continue the program


            //c) What is an extension method? What are the three rules for writing one?
            //An extension method lets you add new methods to an existing type without modifying its source code, without inheritance, and without recompiling.
            //Static class , static method  , this on first parameter 


            //d)Log: result = 20
            //        $20.00
            #endregion

        }
    }
}
