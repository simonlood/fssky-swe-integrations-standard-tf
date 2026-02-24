using AutoMapper;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System.Reflection;

namespace IFS.File.WebApi.Test.UnitTests;

public class MappingConfigurationTests
{
    [Fact]
    public void WhenProfilesAreConfigured_ItShouldNotThrowException()
    {
        // Arrange
        var config = new MapperConfiguration(configuration => { configuration.AddMaps(typeof(Program).GetTypeInfo().Assembly); });

        // Assert
        config.AssertConfigurationIsValid();
    }
}