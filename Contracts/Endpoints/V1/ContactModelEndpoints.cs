namespace Gay.TCazier.Resume.Contracts.Endpoints.V1;

public static class ContactModelEndpoints
{
    const string APIVersion = "v1";
    const string BaseRoute = "contacts";

    public const string Tag = "contacts";

    public const string EndpointPrefix = $"{APIVersion}/{BaseRoute}";

    public const string Post = EndpointPrefix;

    public const string GetById = $"{EndpointPrefix}/{{id}}";
    public const string GetAll = EndpointPrefix;

    public const string Put = $"{EndpointPrefix}/{{id}}";

    public const string Delete = $"{EndpointPrefix}/{{id}}";
}
