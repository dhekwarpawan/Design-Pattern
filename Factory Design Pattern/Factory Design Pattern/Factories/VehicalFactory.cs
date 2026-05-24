using Factory_Design_Pattern.Interface;
using Factory_Design_Pattern.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory_Design_Pattern.Factories
{
    internal class VehicalFactory
    {
        public static IVehical GetVehical(string vehicaltype)
        {
            IVehical ObjeType = null;

            if (vehicaltype.ToLower().Equals("car"))
            {
                ObjeType = new Car();
            }
            else if (vehicaltype.ToLower().Equals("bike"))
            {
                ObjeType = new Bike();
            }

            return ObjeType;

        }


    }
}
