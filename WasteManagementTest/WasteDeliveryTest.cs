using WasteManagement;

namespace WasteManagementTest
{
    [TestClass]
    public sealed class WasteDeliveryTest
    {
        [TestMethod]
        public void WasteDelivery_Constructor_ValidData_SetsProperties()
        {
            WasteDelivery waste = new WasteDelivery("H-001", WasteType.Paper, 30);
            Assert.AreEqual("H-001", waste.HouseholdId);
            Assert.AreEqual(WasteType.Paper, waste.Type);
            Assert.AreEqual(30, waste.WeightKg);
        }

        //3
        [TestMethod]
        public void IsValid_WeightIsZero_ReturnsFalse()
        {
            WasteDelivery waste = new WasteDelivery("H-001", WasteType.Glass, 0);
            Assert.IsFalse(waste.IsValid());
        }
        [TestMethod]
        public void IsValid_WeightIs200_ReturnsTrue()
        {
            WasteDelivery waste = new WasteDelivery("H-001", WasteType.Glass, 200);
            Assert.IsTrue(waste.IsValid());
        }
        [TestMethod]
        public void IsValid_EmptyHouseholdId_ReturnsFalse()
        {
            WasteDelivery waste = new WasteDelivery("", WasteType.Glass, 30);
            Assert.IsFalse(waste.IsValid());
        }

        //4
        public void PricePerKg_Plastic_Returns30()
        {
            WasteDelivery waste = new WasteDelivery("H-001", WasteType.Plastic, 10);
            Assert.AreEqual(30,waste.PricePerKg());
        }
        public void PricePerKg_Electronic_ReturnsZero()
        {
            WasteDelivery waste = new WasteDelivery("", WasteType.Electronic, 30);
            Assert.IsFalse(waste.IsValid());
        }
    }
}
