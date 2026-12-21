using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reader.Models
{
    public class Bookmark
    {
		//position: {elIndex, groupIndex}
		private int[] _position = { 0, 0};
		private string _comment = "";

		public Bookmark()
		{

		}

		public Bookmark(int[] pos, string comment)
		{
			_position = pos;
			_comment = comment;
		}

		public string Comment
		{
			get => _comment;
			set => _comment = value;
		}

		public int[] Position
		{
			get => _position;
			set => _position = value;
		}
    }
}
