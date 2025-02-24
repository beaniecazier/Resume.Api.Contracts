namespace Gay.TCazier.Resume.Contracts.Endpoints.V1;

public static class PersonModelEndpoints
{
    const string APIVersion = "v1";
    const string BaseRoute = "People";

    public const string Tag = "People";

    public const string EndpointPrefix = $"{APIVersion}/{BaseRoute}";

    public const string Post = EndpointPrefix;

    public const string GetById = $"{EndpointPrefix}/{{id}}";
    public const string GetAll = EndpointPrefix;

    public const string Put = $"{EndpointPrefix}/{{id}}";

    public const string Delete = $"{EndpointPrefix}/{{id}}";
}
