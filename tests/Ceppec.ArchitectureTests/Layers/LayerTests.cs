using NetArchTest.Rules;
using Shouldly;

namespace Ceppec.ArchitectureTests.Layers;

public class LayerTests : BaseTest
{
    [Fact]
    public void Domain_ShouldNotReference_Application()
    {
        TestResult result = Types.InAssembly(DomainAssembly)
            .Should().NotHaveDependencyOn("Ceppec.Application")
            .GetResult();
        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void Domain_ShouldNotReference_Infrastructure()
    {
        TestResult result = Types.InAssembly(DomainAssembly)
            .Should().NotHaveDependencyOn(InfrastructureAssembly.GetName().Name!)
            .GetResult();
        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void Domain_ShouldNotReference_Presentation()
    {
        TestResult result = Types.InAssembly(DomainAssembly)
            .Should().NotHaveDependencyOn(PresentationAssembly.GetName().Name!)
            .GetResult();
        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void Application_ShouldNotReference_Infrastructure()
    {
        TestResult result = Types.InAssembly(ApplicationAssembly)
            .Should().NotHaveDependencyOn(InfrastructureAssembly.GetName().Name!)
            .GetResult();
        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void Application_ShouldNotReference_Presentation()
    {
        TestResult result = Types.InAssembly(ApplicationAssembly)
            .Should().NotHaveDependencyOn(PresentationAssembly.GetName().Name!)
            .GetResult();
        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void Infrastructure_ShouldNotReference_Presentation()
    {
        TestResult result = Types.InAssembly(InfrastructureAssembly)
            .Should().NotHaveDependencyOn(PresentationAssembly.GetName().Name!)
            .GetResult();
        result.IsSuccessful.ShouldBeTrue();
    }
}
