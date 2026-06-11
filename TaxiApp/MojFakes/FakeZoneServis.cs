using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiApp.Services;
using TaxiApp.Models;

namespace TaxiApp.MojFakes
{
    public  class FakeZoneServis : IZoneService
    {
        public Zone Zona { get; set; }
        public FakeZoneServis(Zone tipZone) 
        {
            Zona = tipZone;
        }
        public Zone CheckZone(Guid addressFrom, Guid addressTo)
        {
            return Zona;
        }
    }
}
