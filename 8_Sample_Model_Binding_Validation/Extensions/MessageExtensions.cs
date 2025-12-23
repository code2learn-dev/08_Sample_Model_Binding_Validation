using _8_Sample_Model_Binding_Validation.Common;

namespace _8_Sample_Model_Binding_Validation.Extensions
{
	public static class MessageExtensions
	{
		public static void MapToMessagesList(
			this IReadOnlyList<string>? messages,
			MessageType messageType = MessageType.info)
		{
			if (messages is null || !messages.Any()) return;

			Message message = new();
			foreach (string msg in messages)
			{
				string messageText = $"<p class=\"alert bg-{messageType} text-white p-2\">{msg}</p>";
				message.AddMessage(messageText);
			}
		}

		public static void SetMessage(string? message, MessageType messageType = MessageType.info)
		{
			if (string.IsNullOrWhiteSpace(message)) return;
			Message msg = new();
			string messageText = $"<p class=\"alert bg-{messageType} text-white p-2\">{message}</p>";
			msg.AddMessage(messageText);
		} 

	}

	public enum MessageType
	{
		info,
		success,
		warning,
		danger
	}
}
