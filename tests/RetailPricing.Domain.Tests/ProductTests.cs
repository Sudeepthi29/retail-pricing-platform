namespace RetailPricing.Domain.Tests;
using RetailPricing.Domain.Entities;
public class ProductTests
{
    [Fact]
    public void CreateProduct()
    {
        String sku = "SKU123";
        String name = "Test Product Name";
        Product product = new Product(sku, name);
        Assert.Equal(sku, product.SKU);
        Assert.Equal(name, product.Name);
        Assert.Null(product.Description); 
    }

    [Fact]
    public void Constructor_EmptySku_ThrowsArgumentException()
    {
        string sku = "";
        string name = "Test Product Name";
        var exception = Assert.Throws<ArgumentException>(() => new Product(sku, name));
        Assert.Equal("SKU is required (Parameter 'sku')", exception.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidSku_ThrowsArgumentException(string? sku)
    {
        string name = "Test Product Name";
        var exception = Assert.Throws<ArgumentException>(() => new Product(sku!, name));
        Assert.Equal("SKU is required (Parameter 'sku')", exception.Message);
    }
    
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateDetails_InvalidName_ThrowsArgumentException(string? name)
    {
        string sku = "SKU123";
        Product product = new Product(sku, "Test Product Name");
        var exception = Assert.Throws<ArgumentException>(() => product.UpdateDetails(name!));
        Assert.Equal("name", exception.ParamName);
        Assert.Equal( "Test Product Name", product.Name);
    }

    [Fact]
    public void DeactivateProduct()
    {
        String sku = "SKU123";
        String name = "Test Product Name";
        Product product = new Product(sku, name);
        product.Deactivate();
        Assert.False(product.IsActive);
    }

    [Fact]
    public void ActivateProduct()
    {
        String sku = "SKU123";
        String name = "Test Product Name";
        Product product = new Product(sku, name);
        product.Deactivate();
        product.Activate();
        Assert.True(product.IsActive);
    }

    [Fact]
    public void DeactivateProduct_ThenAgainDeactivate_ShouldBeActive()
    {
        String sku = "SKU123";
        String name = "Test Product Name";
        Product product = new Product(sku, name);
        product.Deactivate();
        Assert.False(product.IsActive);
        product.Deactivate();
        Assert.False(product.IsActive);
    }

}