using BeaniesUtilities.APIUtilities.Models.Responses;
using Swashbuckle.AspNetCore.Annotations;

namespace Gay.TCazier.Resume.Contracts.Responses.V1;

public class PhoneNumberModelResponse : BaseModelResponse
{
	[SwaggerSchema(Description = "hi", Format = "7")]
	public required CountryCodeModelResponse CountryCode { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string AreaCode { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string TelephonePrefix { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string LineNumber { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string PhoneType { get; init; }


	public override string ToString() => this.Name;
}