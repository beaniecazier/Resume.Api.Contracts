using System.Text.Json.Serialization;
using BeaniesUtilities.APIUtilities.Models.Requests;
using Swashbuckle.AspNetCore.Annotations;
using BeaniesUtilities.Models.Enum;
using Gay.TCazier.DatabaseParser.Services.JSON;

namespace Gay.TCazier.Resume.Contracts.Requests.V1.Update;

public class UpdatePersonModelRequest : UpdateContactModelRequest
{
	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? PreferedName { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	[JsonConverter(typeof(FlexibleEnumListConverter<ePronoun>))]
	public required List<ePronoun> Pronouns { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required int[] Addresses { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? Website { get; init; }
}
