using BeaniesUtilities.APIUtilities.Models.Requests;
using Swashbuckle.AspNetCore.Annotations;

namespace Gay.TCazier.Resume.Contracts.Requests.V1.Update;

public class UpdateResumeModelRequest : UpdatePersonModelRequest
{
	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? HeroStatement { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required int[] Degrees { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required int[] Certificates { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required int[] WorkExperience { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required int[] Projects { get; init; }
}
