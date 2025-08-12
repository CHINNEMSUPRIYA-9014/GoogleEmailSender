using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autofac;

namespace DIExample
{
    public class App
    {
        GreetingService s;

        public App(IGreetingService n)
        {
            s = (GreetingService?)n;
        }

        public void Run()
        {
            s.Greet();
        }
    }
}
