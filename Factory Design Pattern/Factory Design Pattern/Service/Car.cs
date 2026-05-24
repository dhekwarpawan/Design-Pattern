using Factory_Design_Pattern.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory_Design_Pattern.Service
{
    internal class Car : IVehical
    {
        private readonly int _Wheels ;
        public Car()
        {
            this._Wheels = 4;
        }
        public int NumberOfWheels()
        {
            return this._Wheels;
        }

        public string VehicalType()
        {
            return "car";
        }
    }
}
