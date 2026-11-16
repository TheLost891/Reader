using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reader.Models
{
    class Settings
    {
		private static readonly string[] _extensions = ["fb2"];
		private static string _folderPath = "";

		public static string[] Extensions
		{
			get => _extensions;
		}

		public static string FolderPath
		{
			get => _folderPath;
			set
			{
				if (Path.Exists(value))
					_folderPath = value;
				else
					throw new DirectoryNotFoundException(value);
			}
		}
    }
}
