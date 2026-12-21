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
using Reader.ViewModels;


namespace Reader.Models
{
	class Fb2Book(string path) : Book(path)
	{
		//сохранение файла в json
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

	/*	public string File
		{
			get => _file.ToXmlString() ?? "";
			set => _file.Load(value);
		}*/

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

		public override IEnumerable<Chapter> GetChapters()
		{
			//работает, но переделать, чтобы красиво можно было оформить заголовки и т.д.
			//убрал \n из параграфов (из-за label теперь не нужно), и теперь если в заголовке 2 параграфа, то они слипаются. надо что-то делать

			List<Chapter> content = new();
			var sections = _file.Bodies[0].GetDescendants<BodySection>();
			foreach (var s in sections)
			{
				Chapter currCh = new();
				foreach (var e in s.Content)
				{
					if (e is Fb2.Document.Models.Title)
					{
						currCh.TitleSpans = ConvertNode(e);
					}
					else if (e is Epigraph)
					{
						currCh.AddText(ConvertNode(e), "EndAlign");
					}
					else if (e is SubTitle)
					{
						currCh.AddText(ConvertNode(e), "CenterAlign");
					}
					else
					{
						currCh.AddText(ConvertNode(e), "JustifyAlign");
					}
				}
				content.Add(currCh);
			}

			return content;
		}
		
		private List<Span> ConvertNode(Fb2Node node)
		{
			List<Span> sp = new();
			switch (node)
			{
				case Fb2.Document.Models.Title:
					foreach (var el in (node as Title).Content)
					{
						if (el is Paragraph && sp.Count != 0)
						{
							sp.Add(new Span { Text = "\n" });
						}
						sp.AddRange(ConvertNode(el));
					}
					break;
				case Epigraph:
					foreach (var el in (node as Epigraph).Content)
					{
						sp.AddRange(ConvertNode(el));
					}
					break;
				case TextAuthor:
					sp.Add(new Span { Text = "\n" });
					sp.Add(new Span { Text = (node as TextAuthor).ToString() });
					break;
				case Paragraph:
					foreach (var el in (node as Paragraph).Content)
					{
						sp.AddRange(ConvertNode(el));
					}
					//sp.Add(new Span { Text = "\n" });
					break;
				case TextItem:
					sp.Add(new Span { Text = (node as TextItem).Content });
					//sp.First().GestureRecognizers.Add(new LongPressGestureRecognizer())
					break;
				case Strong:
					sp.Add(new Span { Text = (node as Strong).ToString(), FontAttributes = FontAttributes.Bold });
					break;
				case Emphasis:
					sp.Add(new Span { Text = (node as Emphasis).ToString(), FontAttributes = FontAttributes.Italic });
					break;
				case SubTitle:
					sp.Add(new Span { Text = "\n" });
					foreach (var el in (node as SubTitle).Content)
					{
						sp.AddRange(ConvertNode(el));						
					}
					break;
			}
			
			return sp;
		}
	}
}
