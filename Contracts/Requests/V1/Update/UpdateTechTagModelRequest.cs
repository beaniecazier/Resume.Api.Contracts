using System.Text.Json.Serialization;
using BeaniesUtilities.APIUtilities.Models.Requests;
using Swashbuckle.AspNetCore.Annotations;
using BeaniesUtilities.Models.Enum;
using Gay.TCazier.DatabaseParser.Services.JSON;

namespace Gay.TCazier.Resume.Contracts.Requests.V1.Update;

public class UpdateTechTagModelRequest : UpdateBaseModelRequest
{
	[SwaggerSchema(Description = "hi", Format = "7")]
	[JsonConverter(typeof(FlexibleEnumListConverter<eSkillCategory>))]
	public required List<eSkillCategory> Category { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? URL { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required string? Description { get; init; }

}
