using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiApp.Models;
using TaxiApp.Services;

namespace TaxiApp.MojFakes
{
    public  class FakeDriverService : IDriverService
    {
        public Drive Drive { get; set; }
        public void AssignDriveToDriver(Drive drive)
        {
            Drive = drive;
        }
    }
}
