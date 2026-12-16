namespace EnterpriseHub.IntegrationTests.Common
{
    // Deben coincidir con HasData de la migración. Se repiten a propósito: si cambian en producción, las pruebas avisan.
    internal static class TestOrganizations
    {
        public static readonly Guid NorthwindRetailId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        public static readonly Guid ContosoHomeId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    }

    internal static class TestUsers
    {
        // No es un secreto: solo existe en un contenedor efímero que se destruye al terminar.
        public const string Password = "Test-Password-123!";

        public const string NorthwindAdmin = "admin@northwind.test";
        public const string NorthwindOperator = "operator@northwind.test";
        public const string ContosoAdmin = "admin@contoso.test";
        public const string ContosoOperator = "operator@contoso.test";
    }
}
