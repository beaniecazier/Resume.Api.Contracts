namespace Gay.TCazier.Resume.Contracts.Endpoints.V1;

public static class CertificateModelEndpoints
{
    const string APIVersion = "v1";
    const string BaseRoute = "certificates";

    public const string Tag = "certificates";

    public static string EndpointPrefix => $"{APIVersion}/{BaseRoute}";

    public static string PostEndpoint = EndpointPrefix;

    public static string SingleGetEndpoint = $"{EndpointPrefix}/{{id}}";
    public static string MultipleGetEndpoint = $"{EndpointPrefix}";

    public static string SinglePutEndpoint = $"{EndpointPrefix}/{{id}}";
    public static string MultiplePutEndpoint = $"{EndpointPrefix}";

    public static string SingleDeleteEndpoint = $"{EndpointPrefix}/{{id}}";
    public static string MultipleDeleteEndpoint = $"{EndpointPrefix}";
}
