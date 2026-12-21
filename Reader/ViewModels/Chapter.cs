using CommunityToolkit.Mvvm.ComponentModel;
using Fb2.Document.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Reader.ViewModels
{
	public class Chapter : List<FormattedString>
	{
		private FormattedString _title;
		//private FormattedString _epigraph;
		//private List<FormattedString> _text;

		public Chapter()
		{
			_title = new();
			//_text = new();
			//_epigraph = new();
		}

		public Chapter(FormattedString title, IEnumerable<FormattedString> text/*, FormattedString epigraph*/) : base(text)
		{
			_title = title;
			//_epigraph = epigraph;
			//_text = text.ToList();
		}

		//public Chapter(IEnumerable<Span> title, IEnumerable<Span> text, IEnumerable<Span> epigraph) : this()
		//{
		//	foreach (var el in title)
		//	{
		//		_title.Spans.Add(el);
		//	}
		//	foreach (var el in text)
		//	{
		//		_text.Spans.Add(el);
		//	}
		//	foreach (var el in epigraph)
		//	{
		//		_epigraph.Spans.Add(el);
		//	}
		//}

		public IEnumerable<Span> TitleSpans
		{
			set
			{
				_title.Spans.Clear();
				foreach (var e in value)
				{
					_title.Spans.Add(e);
				}
			}
		}

		public FormattedString Title
		{
			get => _title;
		}

		//public IEnumerable<Span> TextSpans
		//{
		//	set
		//	{
		//		_text.Spans.Clear();
		//		foreach (var e in value)
		//		{
		//			_text.Spans.Add(e);
		//		}
		//	}
		//}

		//public IEnumerable<FormattedString> Text => _text;

		public void AddText(IEnumerable<Span> spans, string classId)
		{
			var paragraph = new FormattedString();
			foreach (var e in spans)
			{
				paragraph.Spans.Add(e);
			}
			paragraph.ClassId = classId;
			this.Add(paragraph);
		}
		
		//public IEnumerable<Span> EpigraphSpans
		//{
		//	set
		//	{
		//		_epigraph.Spans.Clear();
		//		foreach (var e in value)
		//		{
		//			_epigraph.Spans.Add(e);
		//		}
		//	}
		//}

		//public FormattedString Epigraph => _epigraph;
	}
}
