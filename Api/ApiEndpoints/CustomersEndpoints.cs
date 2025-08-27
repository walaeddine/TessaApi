namespace Api.ApiEndpoints;

public static class CustomersEndpoints
{
    private const string ApiBase = "api";
    public static class Customers
    {
        private const string Base = $"{ApiBase}/customers";
        public const string GetAll = Base;
        public const string GetById = $"{Base}/{{id}}";
        public const string Create = Base;
        public const string Update = $"{Base}/{{id}}";
        public const string Delete = $"{Base}/{{id}}";
    }
}