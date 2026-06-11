using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiApp.Services;
using TaxiApp.Models;
using TaxiApp.Exceptions;

namespace TaxiApp.MojFakes
{
    public class FakeDriveService : IDriveService
    {
        public List<Drive> Drives { get; set; }
      
        public FakeDriveService(List <Drive>lista) 
        {
            Drives = lista;
        }

        public List<Drive> GetAvalilableDrives(Guid addressFrom, Guid addressTo, DateTime time)
        {
          
            return Drives;
        }
    }
}
