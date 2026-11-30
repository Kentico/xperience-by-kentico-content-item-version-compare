using Microsoft.Extensions.DependencyInjection;

namespace Kentico.Xperience.Labs.ContentItemVersionCompare.Tests;

public class ContentItemVersionCompareServiceCollectionExtensionsTests
{
    [Test]
    public void AddContentItemVersionCompare_Returns_Same_ServiceCollection()
    {
        var services = new ServiceCollection();

        var result = services.AddContentItemVersionCompare();

        Assert.That(result, Is.SameAs(services));
    }
}
