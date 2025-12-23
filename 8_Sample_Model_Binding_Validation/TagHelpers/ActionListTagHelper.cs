using _8_Sample_Model_Binding_Validation.ViewModels.TagHelpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers; 

namespace _8_Sample_Model_Binding_Validation.TagHelpers
{
	[HtmlTargetElement("action-list")]
	public class ActionListTagHelper : TagHelper
	{
		private readonly IUrlHelperFactory _urlHelperFactory;

		public ActionListTagHelper(IUrlHelperFactory urlHelper)
		{
			_urlHelperFactory = urlHelper;
		}

		[ViewContext]
		public ViewContext ViewContext { get; set; }

		[HtmlAttributeName("list")]
		public IReadOnlyList<LinkViewModel>? LinksList { get; set; } = [];

		public override void Process(TagHelperContext context, TagHelperOutput output)
		{
			if (LinksList is null) return;

			var urlHelper = _urlHelperFactory.GetUrlHelper(ViewContext);

			output.TagName = "section";
			output.Attributes.SetAttribute("class", "card mt-3");

			TagBuilder div = new TagBuilder("div");
			div.Attributes.Add("class", "card-body text-start");

			foreach (LinkViewModel link in LinksList)
			{
				if (link.Role is ActionRole.link)
				{
					TagBuilder a = new TagBuilder("a");
					var href = urlHelper.Action(link.Action);
					a.Attributes.Add("href", href);
					a.Attributes.Add("class", $"btn btn-{link.Color} m-1");
					a.InnerHtml.Append(link.Caption);
					
					div.InnerHtml.AppendHtml(a);
				}
				else if(link.Role is ActionRole.button)
				{
					TagBuilder button = new TagBuilder("button");
					button.Attributes.Add("class", $"btn btn-{link.Color}");
					button.Attributes.Add("type", "submit");
					button.InnerHtml.Append(link.Caption);
					
					div.InnerHtml.AppendHtml(button);
				}
			}

			output.Content.AppendHtml(div);
		}
	}
}
