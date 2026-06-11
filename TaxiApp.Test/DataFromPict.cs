using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.CompilerServices;
using TaxiApp.Models;
using NUnit.Framework;

namespace TaxiApp.Test
{
    public class DataFromPict
    {

        static public IEnumerable PictData(string filename)
        {
            string path = $@"{AppDomain.CurrentDomain.BaseDirectory}\{filename}";
            string[] lines = File.ReadAllLines(path);
            List<TestCaseData> list = new List<TestCaseData>();
            foreach(string line in lines)
            {
                string[] values = line.Split(null);
                WeatherConditions weather = GetWeather(values[0]);
                Zone zone = GetZone(values[1]);
                bool railway = values[2] == "yes";
                int noi = Convert.ToInt32(values[3]);
                int hour = Convert.ToInt32(values[4]);
                int expected = Convert.ToInt32(values[5]);
                list.Add(new TestCaseData(weather,zone,railway,noi,hour,expected));
            }
            return list;
        }

        static public WeatherConditions GetWeather(string weather)
        {
            if (weather == "sunny")
                return WeatherConditions.Sunny;
            else if (weather == "rainy")
                return WeatherConditions.Rainy;
            else
                return WeatherConditions.Stormy;
        }

        static public Zone GetZone(string zone)
        {
            if (zone == "white")
                return Zone.White;
            else if (zone == "green")
                return Zone.Green;
            else
                return Zone.Yellow;
        }
    }
}
