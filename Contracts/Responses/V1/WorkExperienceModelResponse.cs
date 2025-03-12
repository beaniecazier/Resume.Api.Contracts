using BeaniesUtilities.APIUtilities.Models.Responses;
using Swashbuckle.AspNetCore.Annotations;

namespace Gay.TCazier.Resume.Contracts.Responses.V1;

public class WorkExperienceModelResponse : BaseModelResponse
{
	[SwaggerSchema(Description = "hi", Format = "7")]
	public required DateTime StartDate { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required DateTime EndDate { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required OrganizationModelResponse Company { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string Description { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required List<string> Responsibilities { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required List<TechTagModelResponse> TechUsed { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string EmploymentType { get; init; }


	public override string ToString() => this.Name;
}