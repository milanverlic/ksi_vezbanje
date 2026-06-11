using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using System.IO;
using TaxiApp.Models;
using NUnit.Framework;

namespace TaxiApp.Test
{
    public class Parser
    {
        
        public static IEnumerable Parsiraj(string fileName)
        {
            string path = $@"{AppDomain.CurrentDomain.BaseDirectory}\{fileName}";
            string[] lines = File.ReadAllLines(path);
            List<TestCaseData> testCases = new List<TestCaseData>();
            foreach (string line in lines)
            {
                string[] values = line.Split('\t');
                Zone zona = (Zone)Enum.Parse(typeof(Zone), values[0]);
                int sati = int.Parse(values[1]);
                int interakcije = int.Parse(values[2]);
                WeatherConditions vreme = (WeatherConditions)Enum.Parse(typeof(WeatherConditions), values[3]);
                bool cros = bool.Parse(values[4]);
                int rez = int.Parse(values[5]);
                testCases.Add(new TestCaseData( zona,sati,interakcije, vreme,cros, rez ));
                //Zone zona, int sati, int interakcije, WeatherConditions vreme, bool cros, int exp

            }
            return testCases;
        }
    }
}
