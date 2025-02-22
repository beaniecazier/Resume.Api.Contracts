using BeaniesUtilities.APIUtilities.Models.Responses;
using Swashbuckle.AspNetCore.Annotations;
using BeaniesUtilities.Models.Enum;

namespace Gay.TCazier.Resume.Contracts.Responses.V1;

public class ContactModelResponse : BaseModelResponse
{
	[SwaggerSchema(Description = "hi", Format = "7")]
	public required List<string> Emails { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required List<string> Socials { get; init; }

	[SwaggerSchema(Description = "hi", Format = "7")]
	public required List<PhoneNumberModelResponse> PhoneNumbers { get; init; }


	public override string ToString() => this.Name;
}