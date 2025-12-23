namespace _8_Sample_Model_Binding_Validation.Extensions
{
	public static class StringExtensions
	{
		public static string ToPascalCase(this string? input)
		{
			if (string.IsNullOrWhiteSpace(input)) return string.Empty;

			return string.Join("",
				input.Split(new[] { ' ', '_', '-' }, StringSplitOptions.RemoveEmptyEntries)
				.Select(word => char.ToUpper(word[0]) + word.Substring(1).ToLower()));
		} 
	}
}
