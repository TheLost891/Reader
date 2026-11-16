using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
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
			var options = new JsonSerializerOptions { WriteIndented = true };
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
