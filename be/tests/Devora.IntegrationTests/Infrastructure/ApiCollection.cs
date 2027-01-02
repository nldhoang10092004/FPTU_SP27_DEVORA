namespace Devora.IntegrationTests.Infrastructure;

/// <summary>Test classes in this collection share one API and one database, and run one after another.</summary>
[CollectionDefinition(Name)]
public class ApiCollection : ICollectionFixture<DevoraApiFactory>
{
    public const string Name = "api";
}
