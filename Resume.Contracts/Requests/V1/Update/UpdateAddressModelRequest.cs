using System.Text.Json.Serialization;
using BeaniesUtilities.APIUtilities.Models.Requests;
using Swashbuckle.AspNetCore.Annotations;
using BeaniesUtilities.Models.Enum;

namespace Gay.TCazier.Resume.Contracts.Requests.V1.Update;

public class UpdateAddressModelRequest : UpdateBaseModelRequest
{
	[SwaggerSchema(Description = "hi", Format = "7")]
	public required int? HouseNumber { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? StreetName { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public required eStreetType? StreetType { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? City { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? Region { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? State { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? Country { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required int? PostalCode { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required int? Zip4 { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? CrossStreetName { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? PrefixDirection { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public required eStreetType? PrefixType { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? SuffixDirection { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public required eStreetType? SuffixType { get; init; }

}
