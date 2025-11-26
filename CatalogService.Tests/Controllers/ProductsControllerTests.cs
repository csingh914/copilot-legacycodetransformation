using System;
using System.Web.Http.Results;
using CatalogService.Api.Controllers;
using CatalogService.Api.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CatalogService.Tests.Controllers
{
    [TestClass]
    public class ProductsControllerTests
    {
        [TestMethod]
        public void Get_ReturnsAllProducts()
        {
            // Arrange
            // Note: This test is difficult to run because ProductsController 
            // has a hard dependency on SqlConnection and ConfigurationManager.
            // This is part of the legacy problem to solve!
            
            // var controller = new ProductsController();

            // Act
            // var result = controller.Get();

            // Assert
            // Assert.IsNotNull(result);
        }
    }
}