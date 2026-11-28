
using System;
using System.Collections.Generic;
using System.IO;

using Java.Nio.File;
using Python;
using Go;
using fs = Go.IO.FS;
using filepath = Go.Path.FilePath;

namespace WalkingAids
{
	class Program
	{
		//private const string START_DIR = @"C:\Windows";
		private static string START_DIR = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
		//private static string START_DIR = @"C:\Windows\Web";
		
		private static bool TOPDOWN = true; // True - Topdown; False = Bottom-up
		
		// Even if turned on, attempts to follow links (junction points) would
		// fail with UnauthorizedAccessException in Windows when running as a 
		// normal user.
		private static bool FOLLOW_LINKS = false;
		
		public static void Main(string[] args)
		{
			//FilesWalkFileTreeTest();
			OSWalkTest();
			
			Console.WriteLine("Press any key to continue . . . ");
			Console.ReadKey(true);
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
		
		private static void FilesWalkFileTreeTest()
		{
			DirectoryInfo dir = new DirectoryInfo(START_DIR);
			FileVisitor visitor = new ConsoleFileVisitor();
			Files.WalkFileTree(dir, visitor);
		}
		
		private static void OnError(Exception exc)
		{
			//Console.Error.WriteLine("[ERR] {0}: {1}", exc.GetType().Name, exc.Message);
			Console.Error.WriteLine(exc.StackTrace);
		}
		
		private static void OSWalkTest()
		{
			foreach(WalkTuple t in OS.Walk(START_DIR, TOPDOWN, OnError, FOLLOW_LINKS))
			{
				Console.WriteLine("Directory of {0}", t.DirPath);
				
				foreach(string dir in t.DirNames)
				{
					//Console.WriteLine("  [+] {0}", dir);
				}
				
				foreach(string file in t.FileNames)
				{
					//Console.WriteLine("      {0}", file);
				}
			}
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
		
		private static void FilePathWalkDirTest()
		{
			Error err;
			
			err = filepath.Walk(START_DIR, WalkFunc);
			err = filepath.WalkDir(START_DIR, WalkDirFunc);
		}
	}
}