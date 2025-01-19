namespace Gay.TCazier.Resume.Contracts.Endpoints.V1;

public static class CertificateModelEndpoints
{
    const string APIVersion = "v1";
    const string BaseRoute = "certificates";

    public const string Tag = "certificates";

    public const string EndpointPrefix = $"{APIVersion}/{BaseRoute}";

    public const string Post = EndpointPrefix;

    public const string GetById = $"{EndpointPrefix}/{{id}}";
    public const string GetAll = EndpointPrefix;

    public const string Put = $"{EndpointPrefix}/{{id}}";

    public const string Delete = $"{EndpointPrefix}/{{id}}";
}
