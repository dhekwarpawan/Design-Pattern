using Factory_Design_Pattern.Factories;
using Factory_Design_Pattern.Interface;

Console.WriteLine("Inter your Type");

string input = Console.ReadLine();

IVehical vehical = VehicalFactory.GetVehical(input);

Console.WriteLine("Your Vehical Type is :- " + vehical.VehicalType());
Console.WriteLine("Total Wheel is :- " + vehical.NumberOfWheels());

Console.ReadLine();