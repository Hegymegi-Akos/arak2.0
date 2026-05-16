using Microsoft.VisualStudio.TestTools.UnitTesting;
using ArakCli;

namespace ArakCli.Tests
{
    [TestClass]
    public class ArakTests
    {
        [TestMethod]
        [DataRow("10001\tRövidkaraj, kg\t2620\t2630", 10)]
        [DataRow("10001\tRövidkaraj, kg\t2610\t2610", 0)]
        [DataRow("10001\tRövidkaraj, kg\t2610\t2600", -10)]
        public void ValtozasTest(string input, int elvart)
        {
            Arak a = new Arak(input);
            int aktualis = a.Valtozas();

            Assert.AreEqual(elvart, aktualis);
        }
    }
}
