namespace EnterpriseHub.Application.Abstractions.Data
{
    public static class QueryFilterNames
    {
        public const string Tenant = "Tenant";
        public const string SoftDelete = "SoftDelete";
    }
}
/*
 que el aislamiento entre organizaciones y el borrado lógico dejen de depender de que cada handler se acuerde de filtrar. 
 Son dos filtros independientes sobre Shipment, cada uno con su nombre, definidos una sola vez.
 */