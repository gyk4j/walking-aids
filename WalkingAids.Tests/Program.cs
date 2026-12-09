
using System;

namespace WalkingAids
{
	class Program
	{
		public static void Main(string[] args)
		{
			new JavaTest().FilesWalkFileTreeTest();
			new PythonTest().OSWalkTest();
			new GoTest().FilePathWalkDirTest();
			
			Console.WriteLine("Press any key to continue . . . ");
			Console.ReadKey(true);
		}
	}
}