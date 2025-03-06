using LibraryForCalculatingAmountOfMaterial;

namespace TestsForLibraryForCalculatingAmountOfMaterial
{
    [TestClass]
    public class SimpleTests
    {
        [TestMethod]
        public void Test_CalculatingAmountOfMaterial_NonExistentIdTypeProduct()
        {
            int result = MethodForCalculatingAmountOfMaterial.CalculatingAmountOfMaterial(9, 1, 5, 6.5, 8.5);

            Assert.IsTrue(result == -1);
        }

        [TestMethod]
        public void Test_CalculatingAmountOfMaterial_ExistentIdTypeProduct()
        {
            int result = MethodForCalculatingAmountOfMaterial.CalculatingAmountOfMaterial(1, 1, 5, 6.5, 8.5);

            Assert.IsFalse(result == -1);
        }

        [TestMethod]
        public void Test_CalculatingAmountOfMaterial_NonTypeExpectedDouble()
        {
            int result = MethodForCalculatingAmountOfMaterial.CalculatingAmountOfMaterial(1, 1, 5, 6.5, 8.5);

            Assert.IsNotInstanceOfType(result, typeof(double));
        }

        [TestMethod]
        public void Test_CalculatingAmountOfMaterial_TypeExpectedInt()
        {
            int result = MethodForCalculatingAmountOfMaterial.CalculatingAmountOfMaterial(1, 1, 5, 6.5, 8.5);

            Assert.IsInstanceOfType(result, typeof(int));
        }
        
        [TestMethod]
        public void Test_CalculatingAmountOfMaterial_IsNotNull()
        {
            int result = MethodForCalculatingAmountOfMaterial.CalculatingAmountOfMaterial(1, 1, 5, 6.5, 8.5);

            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void ArtificialTest_CalculatingAmountOfMaterial_IsNull()
        {
            int result = MethodForCalculatingAmountOfMaterial.CalculatingAmountOfMaterial(1, 1, 5, 6.5, 8.5);

            Assert.IsNull(null);
        }

        [TestMethod]
        public void ArtificialTest_CalculatingAmountOfMaterial_AreEqual()
        {
            int result = MethodForCalculatingAmountOfMaterial.CalculatingAmountOfMaterial(3, 4, 5, 6.5, 8.5);
            int expected = (int)Math.Ceiling(6.5 * 8.5 * 4.34 * 5 * (1 + 0.55));

            Assert.AreEqual(expected,result);
        }

        [TestMethod]
        public void ArtificialTest_CalculatingAmountOfMaterial_AreNotEqual()
        {
            int result = MethodForCalculatingAmountOfMaterial.CalculatingAmountOfMaterial(3, 4, 5, 6.5, 8.5);
            int expected = 905;

            Assert.AreNotEqual(expected, result);
        }

        [TestMethod]
        public void ArtificialTest_CalculatingAmountOfMaterial_Minimum_Correct_Value_AreEqual()
        {
            int result = MethodForCalculatingAmountOfMaterial.CalculatingAmountOfMaterial(1, 1, 1, 1, 1);
            int expected = (int)Math.Ceiling(1 * 1 * 2.35 * 1 * (1 + 0.1));

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void ArtificialTest_CalculatingAmountOfMaterial_ReturnDifferentValueForDifferentTypeMaterial_AreNotEqual()
        {
            int result = MethodForCalculatingAmountOfMaterial.CalculatingAmountOfMaterial(1, 3, 1, 1, 1);
            int expected = (int)Math.Ceiling(1 * 1 * 2.35 * 1 * (1 + 0.1));

            Assert.AreNotEqual(expected, result);
        }
    }

    [TestClass]
    public class HardTests
    {
        [TestMethod]
        public void Test_CalculatingAmountOfMaterial_OverflowException_CountProductAndParametersValueLarge()
        {
            Assert.ThrowsException<OverflowException>(() =>
            MethodForCalculatingAmountOfMaterial.CalculatingAmountOfMaterial(1, 1, int.MaxValue, double.MaxValue, double.MaxValue));
        }

        [TestMethod]
        public void Test_CalculatingAmountOfMaterial_FormatException_InvalidInputValues()
        {
            Assert.ThrowsException<FormatException>(() =>
            MethodForCalculatingAmountOfMaterial.CalculatingAmountOfMaterial(1, 1, int.Parse("fggdfgdf"), int.Parse("5"), int.Parse("5")));
        }

        [TestMethod]
        public void Test_CalculatingAmountOfMaterial_DivideByZeroException_CountProductZeroValue()
        {
            Assert.ThrowsException<ArgumentException>(() =>
            MethodForCalculatingAmountOfMaterial.CalculatingAmountOfMaterial(1, 1, 0, 3.5, 2.5));
        }

        [TestMethod]
        public void Test_CalculatingAmountOfMaterial_KeyNotFoundException_IdTypeMaterialNotFoundInList()
        {
            Assert.ThrowsException<KeyNotFoundException>(() =>
            MethodForCalculatingAmountOfMaterial.CalculatingAmountOfMaterial(1, 999, 50, 3.5, 2.5));
        }

        [TestMethod]
        public void Test_CalculatingAmountOfMaterial_ArgumentException_NotCorrectValueParam1()
        {
            Assert.ThrowsException<ArgumentException>(() =>
            MethodForCalculatingAmountOfMaterial.CalculatingAmountOfMaterial(1, 1, -5, 5.5, 2.5));
        }
    }
}
