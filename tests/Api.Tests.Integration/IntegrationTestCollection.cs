using Tests.Common;

namespace Api.Tests.Integration;

[CollectionDefinition(Name)]
public class IntegrationTestCollection : ICollectionFixture<IntegrationTestWebFactory>
{
    public const string Name = "Integration tests";
}
