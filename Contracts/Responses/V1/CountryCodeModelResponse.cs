using BeaniesUtilities.APIUtilities.Models.Responses;
using Swashbuckle.AspNetCore.Annotations;
using BeaniesUtilities.Models.Enum;

namespace Gay.TCazier.Resume.Contracts.Responses.V1;

public class CountryCodeModelResponse : BaseModelResponse
{
	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string Country { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string CallingCode { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string Iso3Letter { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string Iso2Letter { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required uint IsoNumeric { get; init; }


	public override string ToString() => this.Name;
}