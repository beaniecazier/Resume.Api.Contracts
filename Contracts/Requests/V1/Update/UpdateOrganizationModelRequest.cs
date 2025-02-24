using System.Text.Json.Serialization;
using BeaniesUtilities.APIUtilities.Models.Requests;
using Swashbuckle.AspNetCore.Annotations;
using BeaniesUtilities.Models.Enum;

namespace Gay.TCazier.Resume.Contracts.Requests.V1.Update;

public class UpdateOrganizationModelRequest : UpdateBaseModelRequest
{
	[SwaggerSchema(Description = "hi", Format = "7")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public required eIndustry? Industry { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public required eOrganizationStatus? Status { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required int[] Addresses { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? Website { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required List<string> Departments { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required List<string> Emails { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required List<string> Socials { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required int[] PhoneNumbers { get; init; }

}
