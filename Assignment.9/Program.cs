namespace Assignment._9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            #region Question01
            /*
             a)Abstraction:the process of hiding internal implementation details and showing only the essential features of an object. 
               It focuses on what an object does rather than how it does it.
             b)-It makes the code easier to maintenance because the changes in a part of 
               the code does not affect the rest of the code.
               -Reusability
               -It helps manage large programs by letting you focus on what an object does 
                instead of how it does it
            */
            #endregion
            #region Question02
            /*a)
                -A class can only do a sigle inheritance but can implement multiple interfaces.
                -In an interface we can only write a signiture of method or property and a default implemented method.
                -Defaut access modifiers in an abstract class is private but in the interface is public.
              b)
                Use an interface when we want to do a contract that can be applied to unrelated class
                or when we need to support multipule implementation of interfaces.
              c)
                No--yes.*/
            #endregion
            #endregion
            #region Part02
            DeliveryCenter center = new DeliveryCenter();
            //a)
            Console.Write("Enter Tracking Code:");
            string standardTrackingCode = Console.ReadLine();
            Console.Write("Enter Description:");
            string standardDescription = Console.ReadLine();
            Console.Write("Enter Wight:");
            decimal StandardWeight = decimal.Parse(Console.ReadLine());
            Console.Write("Enter Delivery Fee:");
            decimal StandardDeliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("Enter City:");
            string standardcity = Console.ReadLine();
            Console.Write("Enter Street:");
            string standardStreet = Console.ReadLine();
            Console.Write("Enter Building Number:");
            int standardBuildingNumber = int.Parse(Console.ReadLine());
            StandardShipment standard = new StandardShipment(standardTrackingCode, standardDescription, StandardWeight, StandardDeliveryFee, new DeliveryAddress(standardcity, standardStreet, standardBuildingNumber));
            //b)
            Console.Write("Enter Tracking Code:");
            string ExpressTrackingCode = Console.ReadLine();
            Console.Write("Enter Description:");
            string ExpressDescription = Console.ReadLine();
            Console.Write("Enter Wight:");
            decimal ExpressWeight = decimal.Parse(Console.ReadLine());
            Console.Write("Enter Delivery Fee:");
            decimal ExpressDeliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("Enter City:");
            string Expresscity = Console.ReadLine();
            Console.Write("Enter Street:");
            string ExpressStreet = Console.ReadLine();
            Console.Write("Enter Buildng Number:");
            int ExpressBuildingNumber = int.Parse(Console.ReadLine());
            Console.Write("Enter Extra Fee:");
            decimal ExpressExtraFee = decimal.Parse(Console.ReadLine());
            ExpressShipment express = new ExpressShipment(ExpressTrackingCode, ExpressDescription, ExpressWeight, ExpressDeliveryFee, new DeliveryAddress(Expresscity, ExpressStreet, ExpressBuildingNumber), ExpressExtraFee);
            //c)
            Console.Write("Enter Tracking Code:");
            string internationalTrackingCode = Console.ReadLine();
            Console.Write("Enter Description:");
            string internationalDescription = Console.ReadLine();
            Console.Write("Enter Wight:");
            decimal internationalWeight = decimal.Parse(Console.ReadLine());
            Console.Write("Enter Delivery Fee:");
            decimal internationalDeliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("Enter City:");
            string internationalcity = Console.ReadLine();
            Console.Write("Enter Street:");
            string internationalStreet = Console.ReadLine();
            Console.Write("Enter Buildng Number:");
            int internationalBuildingNumber = int.Parse(Console.ReadLine());
            Console.Write("Enter Destination Country:");
            string destination = Console.ReadLine();
            Console.Write("Enter Customs Fee:");
            decimal customsFee = decimal.Parse(Console.ReadLine());
            InternationalShipment international = new InternationalShipment(internationalTrackingCode, internationalDescription, internationalWeight, internationalDeliveryFee, new(internationalcity, internationalStreet, internationalBuildingNumber), destination, customsFee);
            //d)
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);
            //e)
            center.PrintAllShipments();
            //f)
            center.PrintTrackingStatuses();
            //g) 
            center.PrintInsurance();
            //h)
            ITrackable[] itrackable = {standard, express,international};
            foreach (ITrackable trackable in itrackable)
            {
                center.PrintShipment(trackable);
            }
            //i)
            IInsurable []iinsurable = {standard, express,international};
            foreach (IInsurable insurable in iinsurable)
            { 
                center.PrintInsurance(insurable);
            }
            #endregion
        }
    }
}
