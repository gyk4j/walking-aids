using System;
using System.IO;

using Java.Nio.File;

namespace WalkingAids
{
	/// <summary>
	/// Description of JavaTest.
	/// </summary>
	public class JavaTest : Test
	{
		public JavaTest() : base()
		{
		}
		
		public JavaTest(string startDir, bool topDown, bool followLinks)
			: base(startDir, topDown, followLinks)
		{
		}
		
		private class ConsoleFileVisitor : SimpleFileVisitor
		{
			public override FileVisitResult PreVisitDirectory(DirectoryInfo dir)
			{
				Console.WriteLine("PreVisitDirectory: {0}", dir.FullName);
				return base.PreVisitDirectory(dir);
			}
			
			public override FileVisitResult VisitFile(System.IO.FileInfo file)
			{
				Console.WriteLine("VisitFile: {0}", file.FullName);
				return base.VisitFile(file);
			}
			
			public override FileVisitResult VisitFileFailed(FileSystemInfo file, IOException exc)
			{
				Console.Error.WriteLine("VisitFileFailed: {0}, Exception: {1}", file.FullName, exc.Message);
				return base.VisitFileFailed(file, exc);
			}
			
			public override FileVisitResult PostVisitDirectory(DirectoryInfo dir, IOException exc)
			{
				if (exc != null)
				{
					Console.WriteLine("PostVisitDirectory: {0}, Exception: {1}", dir.FullName, exc.Message);
				}
				else
				{
					Console.WriteLine("PostVisitDirectory: {0}", dir.FullName);
				}
				return base.PostVisitDirectory(dir, exc);
			}
		}
		
		internal void FilesWalkFileTreeTest()
		{
			DirectoryInfo dir = new DirectoryInfo(this.StartDir);
			FileVisitor visitor = new ConsoleFileVisitor();
			Files.WalkFileTree(dir, visitor);
		}
	}
}
