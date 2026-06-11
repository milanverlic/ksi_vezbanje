using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiApp.MojFakes;
using TaxiApp.Services;
using TaxiApp.Models;
using TaxiApp.Exceptions;

using NSubstitute;


namespace TaxiApp.Test
{
    [TestFixture]
    public class TestKlasa
    {
        //f1 
        [TestCase(Zone.White, 2001, 6, 10, 7.5)]
        [TestCase(Zone.White, 2001, 4, 10, 5)]
        [TestCase(Zone.Yellow, 3000, 1, 16, 8)]
        [TestCase(Zone.Yellow, 3500, 1, 14, 8)]
        [TestCase(Zone.Yellow, 3000, 1, 14, 6.5)]
        [TestCase(Zone.Green, 15000, 1, 10, 9)]
        [TestCase(Zone.Green, 1000, 1, 10, 4)]
        public void AsignDrive_Succes_StartingPrize(Zone zona, double distanca, int vremeCekanja, int ukupnoVreme, double exp)
        {
            List<Drive> drives = new List<Drive> { new Drive { Distance=distanca, EstimatedWaitTimeInMinutes=vremeCekanja,
            EstimatedTotalTravelTimeInMinutes=ukupnoVreme} };
            FakeDriveService fakeDriveService = new FakeDriveService(drives);
            FakeZoneServis fakeZoneService = new FakeZoneServis(zona);
            FakeDriverService fakeDriverService = new FakeDriverService();
            TaxiService service = new TaxiService(fakeZoneService, fakeDriveService, fakeDriverService);
            service.AssignDrive(new Address(), new Address(), new DateTime());
            Assert.That(fakeDriverService.Drive.StartingPrice, Is.EqualTo(exp));
        }
        //exception 
        [Test]
        public void AsignDrive_Exception()
        {
            FakeDriveService fakeDriveService = new FakeDriveService(new List<Drive>());
            FakeZoneServis fakeZoneService = new FakeZoneServis(new Zone());
            FakeDriverService fakeDriverService = new FakeDriverService();
            TaxiService service = new TaxiService(fakeZoneService, fakeDriveService, fakeDriverService);
            NoAvailableDriveExeption ex = Assert.Throws<NoAvailableDriveExeption>
                (() => service.AssignDrive(new Address(), new Address(), new DateTime()));
            Assert.That(ex.Message, Is.EqualTo("[AssignDrive] No available drivers for the drive."));

        }
        [Test]
        public void AsignDrive_Exception_Substitute()
        {
            FakeDriveService fakeDriverService = new FakeDriveService(new List<Drive>());
            IZoneService zoneService = Substitute.For<IZoneService>();
            IDriverService driverService = Substitute.For<IDriverService>();
            TaxiService service = new TaxiService(zoneService, fakeDriverService, driverService);
            NoAvailableDriveExeption ex = Assert.Throws<NoAvailableDriveExeption>
                (() => service.AssignDrive(new Address(), new Address(), new DateTime()));
            Assert.That(ex.Message, Is.EqualTo("[AssignDrive] No available drivers for the drive."));

        }

        //f2
        //zona	sati	interakcije	vreme	cros	rez
        [TestCaseSource(typeof(Parser), "Parsiraj", new object[] { "PictGenerated.txt" })]
        public void CalculateCrowdFactor_Succes(Zone zona, int sati, int interakcije, WeatherConditions vreme, bool cros, int exp)
        {
            TaxiService service = new TaxiService();
            int rezultat = service.CalculateCrowdFactor(zona, sati, interakcije, vreme, cros);
            Assert.That(rezultat, Is.EqualTo(exp));

        }
    }
       
}
