namespace _8_Sample_Model_Binding_Validation.ViewModels.TagHelpers
{
	public class LinkViewModel
	{
		public string Caption { get; set; } = string.Empty;
		public string Action { get; set; } = string.Empty;
		public string Color { get; set; } = string.Empty;
		public ActionRole Role { get; set; } = ActionRole.link;
	}

	public enum ActionRole
	{
		button,
		link
	}
}
