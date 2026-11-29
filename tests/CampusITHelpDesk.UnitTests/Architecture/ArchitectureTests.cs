using System.Reflection;

namespace CampusITHelpDesk.UnitTests.Architecture;

public class ArchitectureTests
{
    [Fact]
    public void DomainAssembly_ShouldNotDependOnOtherApplicationLayers()
    {
        // Arrange
        var assembly = Assembly.Load("CampusITHelpDesk.Domain");

        // Act
        var references = assembly.GetReferencedAssemblies();

        // Assert
        Assert.DoesNotContain(references, reference =>
            reference.Name == "CampusITHelpDesk.Application" ||
            reference.Name == "CampusITHelpDesk.Infrastructure" ||
            reference.Name == "CampusITHelpDesk.Web");
    }

    [Fact]
    public void ApplicationAssembly_ShouldNotDependOnInfrastructureOrWeb()
    {
        // Arrange
        var assembly = Assembly.Load("CampusITHelpDesk.Application");

        // Act
        var references = assembly.GetReferencedAssemblies();

        // Assert
        Assert.DoesNotContain(references, reference =>
            reference.Name == "CampusITHelpDesk.Infrastructure" ||
            reference.Name == "CampusITHelpDesk.Web");
    }
}
