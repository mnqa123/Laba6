using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WindowsFormsApp1;

namespace ProductionCalculatorTests
{
    [TestClass]
    public class ProductionCalculatorTests
    {
        // ПОЗИТИВНЫЕ ТЕСТЫ
        [TestMethod]
        public void CalculateRequiredMaterialManual_NormalValues_ReturnsCorrectResult()
        {
            // Arrange
            int productQuantity = 100;
            double productParamA = 2.0;
            double productParamB = 1.5;
            double productTypeCoefficient = 1.0;
            double materialWastePercent = 10.0;

            // Act
            int result = ProductionCalculator.CalculateRequiredMaterialManual(
                productQuantity, productParamA, productParamB,
                productTypeCoefficient, materialWastePercent);

            // Assert
            Assert.AreEqual(330, result);
        }

        [TestMethod]
        public void CalculateRequiredMaterialManual_WithRounding_ReturnsCeiledValue()
        {
            // Arrange
            int productQuantity = 50;
            double productParamA = 3.0;
            double productParamB = 2.0;
            double productTypeCoefficient = 1.5;
            double materialWastePercent = 5.0;

            // Act
            int result = ProductionCalculator.CalculateRequiredMaterialManual(
                productQuantity, productParamA, productParamB,
                productTypeCoefficient, materialWastePercent);

            // Assert
            Assert.AreEqual(473, result); // 472.5 должно округлиться до 473
        }

        [TestMethod]
        public void CalculateRequiredMaterialManual_MinimalValues_ReturnsOne()
        {
            // Arrange
            int productQuantity = 1;
            double productParamA = 1.0;
            double productParamB = 1.0;
            double productTypeCoefficient = 1.0;
            double materialWastePercent = 0.0;

            // Act
            int result = ProductionCalculator.CalculateRequiredMaterialManual(
                productQuantity, productParamA, productParamB,
                productTypeCoefficient, materialWastePercent);

            // Assert
            Assert.AreEqual(1, result);
        }

        // НЕГАТИВНЫЕ ТЕСТЫ (должны проходить - корректная обработка ошибок)
        [TestMethod]
        public void CalculateRequiredMaterialManual_NegativeQuantity_ReturnsError()
        {
            // Arrange
            int productQuantity = -10;
            double productParamA = 2.0;
            double productParamB = 1.5;
            double productTypeCoefficient = 1.0;
            double materialWastePercent = 10.0;

            // Act
            int result = ProductionCalculator.CalculateRequiredMaterialManual(
                productQuantity, productParamA, productParamB,
                productTypeCoefficient, materialWastePercent);

            // Assert
            Assert.AreEqual(-1, result); // Корректная обработка ошибки
        }

        [TestMethod]
        public void CalculateRequiredMaterialManual_ZeroParameterA_ReturnsError()
        {
            // Arrange
            int productQuantity = 100;
            double productParamA = 0.0;
            double productParamB = 1.5;
            double productTypeCoefficient = 1.0;
            double materialWastePercent = 10.0;

            // Act
            int result = ProductionCalculator.CalculateRequiredMaterialManual(
                productQuantity, productParamA, productParamB,
                productTypeCoefficient, materialWastePercent);

            // Assert
            Assert.AreEqual(-1, result); // Корректная обработка ошибки
        }

        [TestMethod]
        public void CalculateRequiredMaterialManual_NegativeCoefficient_ReturnsError()
        {
            // Arrange
            int productQuantity = 100;
            double productParamA = 2.0;
            double productParamB = 1.5;
            double productTypeCoefficient = -1.0;
            double materialWastePercent = 10.0;

            // Act
            int result = ProductionCalculator.CalculateRequiredMaterialManual(
                productQuantity, productParamA, productParamB,
                productTypeCoefficient, materialWastePercent);

            // Assert
            Assert.AreEqual(-1, result); // Корректная обработка ошибки
        }

        
    }
}