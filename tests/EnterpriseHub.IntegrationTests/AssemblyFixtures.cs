// xUnit v3: crea la factoría una vez para todo el ensamblado y la inyecta en el constructor de cada clase de prueba.
using EnterpriseHub.IntegrationTests.Common;

[assembly: AssemblyFixture(typeof(EnterpriseHubApiFactory))]