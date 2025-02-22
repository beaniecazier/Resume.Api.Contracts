using System.Text.Json.Serialization;
using BeaniesUtilities.APIUtilities.Models.Requests;
using Swashbuckle.AspNetCore.Annotations;
using BeaniesUtilities.Models.Enum;

namespace Gay.TCazier.Resume.Contracts.Requests.V1.Update;

public class UpdatePhoneNumberModelRequest : UpdateBaseModelRequest
{
	[SwaggerSchema(Description = "hi", Format = "7")]
	public required int? CountryCode { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string AreaCode { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string TelephonePrefix { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string LineNumber { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public required ePhoneType? PhoneType { get; init; }

}
