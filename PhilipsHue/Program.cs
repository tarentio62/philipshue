using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace PhilipsHue
{
    class Program
    {
        static void Main(string[] args)
        {



            PhilipsHue ph = new PhilipsHue("nicolas@concierge.eu", "*azerty62");
            int countDevice = ph.CountDevices();

            for (int i = 1; i  <= countDevice; i++)
            {
                ph.LightOff(i);
            }












        }
    }
}
