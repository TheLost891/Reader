using Fb2.Document;
using Fb2.Document.Models;
using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Text.Json.Serialization;
using Fb2.Document.Models.Base;


namespace Reader.Models
{
	class Fb2Book(string path) : Book(path)
	{
		private Fb2Document _file = new();

		async public override Task InitAsync()
		{			
			try
			{
				using (FileStream stream = new FileStream(_path, new FileStreamOptions { Mode = FileMode.Open, Options = FileOptions.Asynchronous }))
				{
					await _file.LoadAsync(stream);
				}
			}
			catch (Fb2.Document.Exceptions.Fb2DocumentLoadingException)
			{
				using (ZipArchive archive = ZipFile.OpenRead(_path))
				{
					foreach (ZipArchiveEntry entry in archive.Entries)
					{						
						if (entry.Name.EndsWith(".fb2", StringComparison.OrdinalIgnoreCase))
						{
							await _file.LoadAsync(entry.Open());
							return;
						}
					}
				}
				throw new Exception("No fb2 file in archive");
			}
		}

		public override string? Title
		{
			get => _file.Title?.GetFirstDescendant<BookTitle>()?.Content;
		}

		public override IEnumerable<string> Authors
		{
			get
			{
				var authors = _file.Title?.GetDescendants<Author>()
					.Select(a => $"{a.GetFirstChild<FirstName>()} {a.GetFirstChild<LastName>()}".Trim())
					.Where(name => !string.IsNullOrEmpty(name));

				return authors is not null ? authors : [];
			}
		}

		public override byte[]? GetCoverInBytes()
		{
			var cover = _file.Title?.GetFirstDescendant<Coverpage>();
			if (cover is not null)
			{
				var coverImg = cover.GetFirstChild<Fb2.Document.Models.Image>();
				string? href = coverImg?.Attributes?.FirstOrDefault(attr => attr.Key.EndsWith("href"))?.Value;

				if (!string.IsNullOrEmpty(href))
				{
					string binaryId = href.TrimStart('#');
					BinaryImage? binaryNode = _file.BinaryImages.FirstOrDefault(b => b.Attributes.Any(attr => attr.Key == "id" && attr.Value == binaryId));

					if (binaryNode is not null)
					{
						string base64 = binaryNode.Content.Replace("\n", "").Replace("\r", "").Replace(" ", "");

						byte[] imgBytes = Convert.FromBase64String(base64);
						return imgBytes;
					}
				}
			}

			return null;
		}

		public override string? Annotation
		{
			get
			{
				Annotation? annotationNode = _file.Title?.GetFirstChild<Annotation>();
				if (annotationNode is not null)
				{
					var paragraphs = annotationNode.GetDescendants<Paragraph>();
					StringBuilder annotation = new();
					foreach (var p in paragraphs)
					{
						annotation.AppendLine("\t" + string.Join(" ", p.Content.Select(e => (e as Fb2Element)?.Content)));
					}
					return annotation.ToString();
				}	
				return null;
			}
		}

		public override string GetChapters()
		{
			BookBody body = _file.Bodies[0];
			return body.ToString();
		}
	}
}
