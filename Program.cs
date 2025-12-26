using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course20_TaskClassWithCallBackEventExample
{

    // custom event args class to hold event data
    public class CustumEventArgs : EventArgs
    {
        public int Parameter1 { get; }
        public string Parameter2 { get; }

        public CustumEventArgs(int param1, string param2)
        {
            Parameter1 = param1;
            Parameter2 = param2;
        }

    }

     class Program
    {
        // declare the delegate for the event
        public delegate void CallBackEventHandler(object sender, CustumEventArgs e);

        // declare the event based on the delegate
        public static event CallBackEventHandler CallBackEvent;

        static async Task Main()
        {
            // subscribe to the event
            CallBackEvent += OnCallBackRecived;

            // start the task that will trigger the event upon completion
            Task task = PerformeATask(CallBackEvent);

            // do other work while waiting for the task to complete
            Console.WriteLine("Doing another thing...");

            // wait for the task to complete
            await task;

            // Done
            Console.WriteLine("Done!.");
            Console.ReadKey();

        }


        public static async Task PerformeATask(CallBackEventHandler CallBack)
        {

            await Task.Delay(2000); // Simulate a task taking some time to complete

            // trigger the callback event upon task completion
            CallBack?.Invoke(null, new CustumEventArgs(24, "Task Completed"));
        }

        public static void OnCallBackRecived(object sender, CustumEventArgs e)
        {
            // handle the event
            Console.WriteLine("Event received with parameters: {0}, {1}", e.Parameter1, e.Parameter2);
        }

    }
}
