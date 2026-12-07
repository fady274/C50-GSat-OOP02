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

            #region Q =>1,2,3,4,5,6,7,8
            string CenterName = InputHandler.GetString("Center Name");
            DeliveryCenter DC01 = new DeliveryCenter(CenterName);


            StandardShipment SS01 = InputHandler.GetStanderedShipmentFromUser();
            if (DC01.AddShipment(SS01))
                Console.WriteLine("Added Successfully");
            else
                Console.WriteLine("Didn't added!");
            Console.WriteLine("=====================================================================");

            ExpressShipment EX = InputHandler.GetExpressShipment();
            if (DC01.AddShipment(EX))
                Console.WriteLine("Added Successfully");
            else
                Console.WriteLine("Didn't added!");
            Console.WriteLine("=====================================================================");


            InternationalShipment IS = InputHandler.GetInternationalShipment();
            if (DC01.AddShipment(IS))
                Console.WriteLine("Added Successfully");
            else
                Console.WriteLine("Didn't added!");
            Console.WriteLine("=====================================================================");


            DC01.PrintAllShipments();
            Console.WriteLine("=====================================================================");
            #endregion

            #region Q09

            string Trackingcode = InputHandler.GetString("Enter tracking code to Search");
            Shipment? s = DC01[Trackingcode];
            if (s is not null)
                s.PrintShipment();
            else
                Console.WriteLine("not Found");

            #endregion

            string trackingcode = InputHandler.GetString("Enter tracking code to remove");

            if (DC01.RemoveShipment(trackingcode))
                Console.WriteLine("Shipment Removed Successfully");
            else
                Console.WriteLine("Not Found");
            Console.WriteLine("=====================================================================");

            Console.WriteLine("Remaining Shipments : ");
            DC01.PrintAllShipments();




        }
    }
}
