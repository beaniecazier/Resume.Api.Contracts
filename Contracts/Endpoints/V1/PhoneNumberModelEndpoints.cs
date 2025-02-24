namespace Gay.TCazier.Resume.Contracts.Endpoints.V1;

public static class PhoneNumberModelEndpoints
{
    const string APIVersion = "v1";
    const string BaseRoute = "phoneNumbers";

    public const string Tag = "phoneNumbers";

    public const string EndpointPrefix = $"{APIVersion}/{BaseRoute}";

    public const string Post = EndpointPrefix;

    public const string GetById = $"{EndpointPrefix}/{{id}}";
    public const string GetAll = EndpointPrefix;

    public const string Put = $"{EndpointPrefix}/{{id}}";

    public const string Delete = $"{EndpointPrefix}/{{id}}";
}
