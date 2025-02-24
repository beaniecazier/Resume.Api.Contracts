namespace Gay.TCazier.Resume.Contracts.Endpoints.V1;

public static class AddressModelEndpoints
{
    const string APIVersion = "v1";
    const string BaseRoute = "addresses";

    public const string Tag = "addresses";

    public const string EndpointPrefix = $"{APIVersion}/{BaseRoute}";

    public const string Post = EndpointPrefix;

    public const string GetById = $"{EndpointPrefix}/{{id}}";
    public const string GetAll = EndpointPrefix;

    public const string Put = $"{EndpointPrefix}/{{id}}";

    public const string Delete = $"{EndpointPrefix}/{{id}}";
}
