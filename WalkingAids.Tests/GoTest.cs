using System;

using Go;
using fs = Go.IO.FS;
using filepath = Go.Path.FilePath;

namespace WalkingAids
{
	/// <summary>
	/// Description of GoTest.
	/// </summary>
	public class GoTest : Test
	{
		public GoTest() : base()
		{
		}
		
		public GoTest(string startDir, bool topDown, bool followLinks)
			: base(startDir, topDown, followLinks)
		{
		}
		
		private static Error WalkFunc(string path, fs.FileInfo info, Error err)
		{
			Console.WriteLine(path);
			
			if(err != null)
			{
				Console.Error.WriteLine(err.Error());
			}
			
			return null;
		}
		
		private static Error WalkDirFunc(string path, fs.DirEntry d, Error err)
		{
			Console.WriteLine(path);
			
			if(err != null)
			{
				Console.Error.WriteLine(err.Error());
			}
			
			return null;
		}
		
		internal void FilePathWalkDirTest()
		{
			Error err;
			
			err = filepath.Walk(StartDir, WalkFunc);
			err = filepath.WalkDir(StartDir, WalkDirFunc);
		}
	}
}
