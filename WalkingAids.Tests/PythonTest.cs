using System;

using Python;

namespace WalkingAids
{
	/// <summary>
	/// Description of PythonTest.
	/// </summary>
	public class PythonTest : Test
	{
		public PythonTest() : base()
		{
		}
		
		public PythonTest(string startDir, bool topDown, bool followLinks)
			: base(startDir, topDown, followLinks)
		{
		}
		
		private static void OnError(Exception exc)
		{
			//Console.Error.WriteLine("[ERR] {0}: {1}", exc.GetType().Name, exc.Message);
			Console.Error.WriteLine(exc.StackTrace);
		}
		
		internal void OSWalkTest()
		{
			foreach(WalkTuple t in OS.Walk(StartDir, TopDown, OnError, FollowLinks))
			{
				Console.WriteLine("Directory of {0}", t.DirPath);
				
				foreach(string dir in t.DirNames)
				{
					Console.WriteLine("  [+] {0}", dir);
				}
				
				foreach(string file in t.FileNames)
				{
					Console.WriteLine("      {0}", file);
				}
			}
		}
	}
}
