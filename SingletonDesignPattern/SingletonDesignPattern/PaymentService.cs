using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingletonDesignPattern
{
    public class PaymentService
    {
        public void ProcessPayment()
        {
            Logger.Instance.Log("Payment started...");
 
            Console.WriteLine("Processing payment...");

            Logger.Instance.Log("Payment completed.");
        }
    }
}
