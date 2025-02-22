using BeaniesUtilities.APIUtilities.Models.Requests;
using Swashbuckle.AspNetCore.Annotations;
using BeaniesUtilities.Models.Enum;

namespace Gay.TCazier.Resume.Contracts.Requests.V1.Update;

public class UpdateCountryCodeModelRequest : UpdateBaseModelRequest
{
	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? Country { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? CallingCode { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? Iso3Letter { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? Iso2Letter { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required uint? IsoNumeric { get; init; }

}
