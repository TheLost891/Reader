using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Threading.Tasks;

namespace Reader.Models
{
    class JsonSaveManager<T>
    {
		private string _path;

		public JsonSaveManager(string fileName)
		{
			_path = Path.Combine(FileSystem.AppDataDirectory, fileName);
		}

		public async Task SaveAsync(T data)
		{
			await using FileStream stream = File.Create(_path);
			var options = new JsonSerializerOptions { WriteIndented = true, IncludeFields = true, Encoder = JavaScriptEncoder.Create(new TextEncoderSettings(UnicodeRanges.All)) };
			await JsonSerializer.SerializeAsync(stream, data, options);
		}

		public async Task<T?> LoadAsync()
		{
			if (!File.Exists(_path))
			{
				return default;
			}

			await using FileStream stream = File.OpenRead(_path);
			return await JsonSerializer.DeserializeAsync<T>(stream);
		}
    }
}
