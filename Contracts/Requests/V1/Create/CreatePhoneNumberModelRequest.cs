using System.Text.Json.Serialization;
using BeaniesUtilities.APIUtilities.Models.Requests;
using Swashbuckle.AspNetCore.Annotations;
using BeaniesUtilities.Models.Enum;
using Gay.TCazier.DatabaseParser.Services.JSON;

namespace Gay.TCazier.Resume.Contracts.Requests.V1.Create;

public class CreatePhoneNumberModelRequest : CreateBaseModelRequest
{
	[SwaggerSchema(Description = "hi", Format = "7")]
	public required int CountryCode { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string AreaCode { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string TelephonePrefix { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string LineNumber { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	[JsonConverter(typeof(FlexibleEnumConverter<ePhoneType>))]
	public required ePhoneType PhoneType { get; init; }

}