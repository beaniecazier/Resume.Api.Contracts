using BeaniesUtilities.APIUtilities.Models.Responses;
using Swashbuckle.AspNetCore.Annotations;

namespace Gay.TCazier.Resume.Contracts.Responses.V1;

public class ResumeModelResponse : BaseModelResponse
{
	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string HeroStatement { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required List<EducationDegreeModelResponse> Degrees { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required List<CertificateModelResponse> Certificates { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required List<WorkExperienceModelResponse> WorkExperience { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required List<ProjectModelResponse> Projects { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string PreferedName { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required List<string> Pronouns { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required List<AddressModelResponse> Addresses { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string Website { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required List<string> Emails { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required List<string> Socials { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required List<PhoneNumberModelResponse> PhoneNumbers { get; init; }


	public override string ToString() => this.Name;
}