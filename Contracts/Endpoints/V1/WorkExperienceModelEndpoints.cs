namespace Gay.TCazier.Resume.Contracts.Endpoints.V1;

public static class WorkExperienceModelEndpoints
{
    const string APIVersion = "v1";
    const string BaseRoute = "resume";

    public const string Tag = "workexperiences";

    public const string EndpointPrefix = $"{BaseRoute}/{APIVersion}/{Tag}";

    public const string Post = EndpointPrefix;

    public const string GetById = $"{EndpointPrefix}/{{id}}";
    public const string GetAll = EndpointPrefix;

    public const string Put = $"{EndpointPrefix}/{{id}}";

    public const string Delete = $"{EndpointPrefix}/{{id}}";
}
