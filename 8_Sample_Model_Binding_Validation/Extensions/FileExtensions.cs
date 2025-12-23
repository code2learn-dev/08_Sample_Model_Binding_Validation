using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace _8_Sample_Model_Binding_Validation.Extensions
{
	public static class FileExtensions
	{
		const int BufferSize = 10 * (1024 * 1024);

		public static async Task<string?> SaveFile(
			this IFormFile file,
			string? fileTitle,
			string? dirName,
			IWebHostEnvironment webHost)
		{
			if (file is null ||
				string.IsNullOrWhiteSpace(fileTitle) ||
				string.IsNullOrWhiteSpace(dirName))
				return string.Empty;

			string cleanedFileTitle = EscapCharactedFromFileTitle(fileTitle);
			string fileName = $"{cleanedFileTitle}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

			string imageDir = Path.Combine(webHost.WebRootPath, "images", dirName);
			if (!Directory.Exists(imageDir))
				Directory.CreateDirectory(imageDir);

			string filePathToUplaod = Path.Combine(imageDir, fileName);
			await using Stream target = new FileStream(filePathToUplaod, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: BufferSize, useAsync: true);
			await file.CopyToAsync(target);

			return fileName;
		}

		public static async Task<string?> EditImage(
			this IFormFile file,
			string? oldFileName,
			string? fileTitle,
			string? dirName,
			IWebHostEnvironment webHost)
		{
			if (file is null ||
				string.IsNullOrWhiteSpace(fileTitle) ||
				string.IsNullOrWhiteSpace(dirName)) return string.Empty;

			string dirPath = Path.Combine(webHost.WebRootPath, "images", dirName);
			if (!string.IsNullOrEmpty(oldFileName))
			{
				string oldFilePath = Path.Combine(dirPath, oldFileName);
				if (File.Exists(oldFilePath))
					File.Delete(oldFilePath); 
			}

			string cleanedFileName = EscapCharactedFromFileTitle(fileTitle);
			string fileName = $"{cleanedFileName}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
			string newFilePath = Path.Combine(dirPath, fileName);

			await using Stream target = new FileStream(newFilePath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: BufferSize, useAsync: true);
			await file.CopyToAsync(target);

			return fileName;
		}

		public static void DeleteFile(
			this string? fileName,
			string? dirName,
			IWebHostEnvironment webHost)
		{
			if (string.IsNullOrWhiteSpace(fileName) ||
				string.IsNullOrWhiteSpace(dirName))
				return;

			string filePath = Path.Combine(webHost.WebRootPath, "images", dirName, fileName);

			if (File.Exists(filePath))
				File.Delete(filePath);
		}

		public static string EscapCharactedFromFileTitle(string fileTitle)
		{
			if (string.IsNullOrWhiteSpace(fileTitle)) return string.Empty;

			// method 1: using built-in charactes
			char[] invalidChars = Path.GetInvalidFileNameChars();
			foreach (var ch in invalidChars)
			{
				fileTitle = fileTitle.Replace(ch.ToString(), "");
			}

			// method 2: using pattern matching
			string pattern = @"[^\u0600-\u06FFa-zA-Z0-9\s_-]";
			fileTitle = Regex.Replace(fileTitle, pattern, "");

			return fileTitle;
		}
	}
}
