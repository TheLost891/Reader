using FB2Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Reader.Models
{
	class Fb2Book(string path) : Book(path)
	{
		private FB2File? _file;

		public async Task InitAsync()
		{
			var readerSettings = new XmlReaderSettings
			{
				DtdProcessing = DtdProcessing.Ignore
			};
			var loadSettings = new XmlLoadSettings(readerSettings);

			try
			{
				using (Stream stream = new FileStream(_path, FileMode.Open, FileAccess.Read))
				{
					_file = await new FB2Reader().ReadAsync(stream, loadSettings);
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(string.Format("Error loading file : {0}", ex.Message));
			}
		}

		public override string? Title
		{
			get => _file?.TitleInfo.BookTitle.ToString();
		}

		public override string? Authors
		{
			get => _file?.TitleInfo.BookAuthors.ToString();
		}

		public override byte[]? GetCoverInBytes()
		{
			var cover = _file?.Images.FirstOrDefault(i => i.Key.Contains("cover"));
			return cover?.Value.BinaryData;
		}

		public override string? Annotation
		{
			get => _file?.TitleInfo.Annotation.ToString();
		}

		public override string GetChapters()
		{
			throw new NotImplementedException();
		}
	}
}
