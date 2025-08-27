namespace Api.ApiEndpoints;

public static class VehiclesEndpoints
{
    private const string ApiBase = "api";
    public static class Vehicles
    {
        private const string Base = $"{ApiBase}/vehicles";
        public const string GetAll = Base;
        public const string GetById = $"{Base}/{{id}}";
        public const string Create = Base;
        public const string Update = $"{Base}/{{id}}";
        public const string Delete = $"{Base}/{{id}}";
    }
}