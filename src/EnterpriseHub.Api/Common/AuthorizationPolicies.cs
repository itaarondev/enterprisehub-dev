namespace EnterpriseHub.Api.Common
{
    // aplicar la matriz de permisos. Los dos roles consultan, crean y avanzan estados; solo Admin elimina envíos.
    public static class AuthorizationPolicies
    {
        public const string AdminOnly = "AdminOnly";
    }
}
