using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace NChallenger
{
    class Program
    {

        public static void Main(string[] args)
        {
            var r = new Requester();

            try
            {
                foreach (Todo todo in r.GetAsList("/todos").Result)
                {
                    Console.WriteLine(todo.Title);
                }
            }
            catch (AggregateException ae)
            {
                Console.WriteLine(ae.InnerException.Message);
            }
        }
    }
}
