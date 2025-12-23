using Microsoft.AspNetCore.Razor.TagHelpers;

namespace _8_Sample_Model_Binding_Validation.TagHelpers
{
	[HtmlTargetElement("table")]
	public class TableTagHelper : TagHelper
	{
		[HtmlAttributeName("color")]
		public string BgColor { get; set; } = string.Empty;

		public override void Process(TagHelperContext context, TagHelperOutput output)
		{ 
			output.Attributes.Add("class", $"table table-responsive table-striped table-{BgColor}");
		}
	}
}
