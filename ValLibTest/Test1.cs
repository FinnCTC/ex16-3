namespace ValLibTest
{
    [TestClass]
    public class ValidatorTests
    {
        [TestMethod]
        public void IsWithinRange_ValidValueReturnsEmptyString()
        {
            string expected = "";
            var result = Validator.IsWithinRange("10", "name", 5, 10);
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void IsWithinRange_IsSmallerThanMin()
        {
            string value = "1";
            var result = Validator.IsWithinRange(value, "name", 5, 10);
            Assert.IsTrue(result.Contains(value));
        }

        [TestMethod]
        public void IsWithinRange_IsLargerThanMax()
        {
            string value = "11";
            var result = Validator.IsWithinRange(value, "name", 5, 10);
            Assert.IsTrue(result.Contains(value));
        }
    }
}
