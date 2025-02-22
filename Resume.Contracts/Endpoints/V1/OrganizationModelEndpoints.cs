namespace Gay.TCazier.Resume.Contracts.Endpoints.V1;

public static class OrganizationModelEndpoints
{
    const string APIVersion = "v1";
    const string BaseRoute = "organizations";

    public const string Tag = "organizations";

    public const string EndpointPrefix = $"{APIVersion}/{BaseRoute}";

    public const string Post = EndpointPrefix;

    public const string GetById = $"{EndpointPrefix}/{{id}}";
    public const string GetAll = EndpointPrefix;

    public const string Put = $"{EndpointPrefix}/{{id}}";

    public const string Delete = $"{EndpointPrefix}/{{id}}";
}
