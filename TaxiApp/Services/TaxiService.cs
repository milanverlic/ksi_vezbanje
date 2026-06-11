using System;
using System.Collections.Generic;
using TaxiApp.Exceptions;
using TaxiApp.Models;

namespace TaxiApp.Services
{
    public class TaxiService
    {
        private readonly IDriveService _driveService;
        private readonly IZoneService _zoneService;
        private readonly IDriverService _driverService;


        public TaxiService(IZoneService zoneService, IDriveService driveService, IDriverService driverService)
        {
            _zoneService = zoneService;
            _driveService = driveService;
            _driverService = driverService;
        }

        public TaxiService()
        {

        }

        public void AssignDrive(Address from, Address to, DateTime time)
        {
            List<Drive> availableDrives = _driveService.GetAvalilableDrives(from.Id, to.Id, time);
            if(availableDrives.Count == 0)
            {
                throw new NoAvailableDriveExeption("[AssignDrive] No available drivers for the drive.");
            }
            availableDrives.Sort();
            Drive shortestWaitDrive = availableDrives[0];
            Zone driveZone = _zoneService.CheckZone(from.Id, to.Id);

            
            if(driveZone.Equals(Zone.White) && shortestWaitDrive.Distance > 2000.0) 
            {
                if(shortestWaitDrive.EstimatedWaitTimeInMinutes > 5) 
                {
                    shortestWaitDrive.StartingPrice = 7.5;
                }
                else
                {
                    shortestWaitDrive.StartingPrice = 5.0;
                }
            }

            else if (driveZone.Equals(Zone.Yellow)) 
            {
                if(shortestWaitDrive.EstimatedTotalTravelTimeInMinutes > 15 || shortestWaitDrive.Distance >= 3500) 
                {
                    shortestWaitDrive.StartingPrice = 8.0;
                }
                else
                {
                    shortestWaitDrive.StartingPrice = 6.5;
                }
            }
            else if (driveZone.Equals(Zone.Green) && shortestWaitDrive.Distance > 10000)
            {
                shortestWaitDrive.StartingPrice = 9.0;
            }
            else
            {
                shortestWaitDrive.StartingPrice = 4.0;
            }

            _driverService.AssignDriveToDriver(shortestWaitDrive);

        }


        public int CalculateCrowdFactor(Zone zone, int hour, int numOfInterections, WeatherConditions weatherConditions, bool railwayCrossing)
        {
            if (weatherConditions.Equals(WeatherConditions.Rainy))
            {
                if(zone.Equals(Zone.Green) && numOfInterections > 10)
                {
                    if(railwayCrossing)
                        return 45;
                    return 40;
                }
                else if (zone.Equals(Zone.White) && hour >= 7 && hour <= 9)
                {
                    return 35;
                }
                return 30;
            }
            else if (weatherConditions.Equals(WeatherConditions.Stormy))
            {
                if(zone.Equals(Zone.Yellow) && numOfInterections >= 3)
                    return 50;
                return 45;
            }
            
            return 0;
        }


        

        
    }
}
