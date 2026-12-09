using System;

namespace WalkingAids
{
	/// <summary>
	/// Description of Test.
	/// </summary>
	public abstract class Test
	{
		/// <summary>
		/// Starting directory path for walking. Default starting path used by
		/// tests unless otherwise specified in constructor call.
		/// </summary>
		//private const string START_DIR = @"C:\Windows";		
		public static string START_DIR = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
		//private static string START_DIR = @"C:\Windows\Web";
		
		/// <summary>
		/// True - Topdown; False = Bottom-up
		/// </summary>
		public static bool TOPDOWN = true;
				
		/// <summary>
		/// Even if turned on, attempts to follow links (junction points) would
		/// fail with UnauthorizedAccessException in Windows when running as a 
		/// normal user.
		/// 
		/// This setting is retained only for compatbility with Python os.walk().
		/// </summary>
		public static bool FOLLOW_LINKS = false;
		
		protected string startDir;
		protected bool topDown;
		protected bool followLinks;
		
		public string StartDir
		{ 
			get { return this.startDir; }
			set { this.startDir = value; }
		}
		
		public bool TopDown
		{
			get { return this.topDown; }
			set { this.topDown = value; }
		}
		
		public bool FollowLinks
		{
			get { return this.followLinks; }
			set { this.followLinks = value; }
		}
		
		public Test()
		{
			StartDir = START_DIR;
			FollowLinks = FOLLOW_LINKS;
			TopDown = TOPDOWN;
		}
		
		public Test(string startDir, bool topDown, bool followLinks)
		{
			StartDir = startDir;
			TopDown = topDown;
			FollowLinks = followLinks;
		}
	}
}
