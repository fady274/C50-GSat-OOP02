namespace Delivery_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            // a) What is the difference between a class and a struct?

            /*
             Struct => is a value type which stored in stack ,
            so it suitable for small data , faster than heap .


            // ==========================================================================
            // b) Why are classes more suitable than structs for large applications? 

            /*
             because they are stored in heap , heap is larger than stack .
             */
            #endregion

            #region Q02
            // a) Which class is the parent class?

            // Parent class => Shipment

            // ==============================================================
            // b) Which class is the child class? 

            // Child Class => ExpressShipment

            // ==============================================================

            // c) What members are inherited by ExpressShipment?

            // Tracking code

            // ==============================================================
            // d) Why is inheritance better than duplicating the same code in multiple classes?

            // Easier maintanance , less code , more readable ....

            // ==============================================================
            #endregion
        }
    }
}
