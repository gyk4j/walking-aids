
using System;
using System.IO;

using fs = Go.IO.FS;

namespace Go
{
	/// <summary>
	/// Package builtin contains Go's predeclared identifiers.
	/// </summary>
	public struct _
	{
		public const int Iota = 0; // Untyped int.
	}
	
	public interface Error
	{
		string Error();
	}
	
	public struct Errors
	{
		public sealed class ErrorString : Error
		{
			private Exception error;
			
			internal ErrorString(Exception error)
			{
				this.error = error;
			}
			
			public string Error()
			{
				return string.Format("{0}: {1}", error.GetType().Name, error.Message);
			}
		}
	}
	
	public struct Path
	{
		/// <summary>
		/// Description of FilePath.
		/// </summary>
		public struct FilePath
		{
			public delegate Error WalkFunc(string path, fs.FileInfo info, Error err);
			
			public static Error Walk(string root, WalkFunc fn)
			{
				Console.WriteLine("path.filepath.Walk");
				return null;
			}
			
			public static Error WalkDir(string root, fs.WalkDirFunc fn)
			{
				Console.WriteLine("path.filepath.WalkDir");
				return null;
			}
		}
	}
	
	public struct IO
	{
		public struct FS
		{
			public delegate Error WalkDirFunc(string path, fs.DirEntry d, Error err);
			
			public interface FileInfo
			{
				/// <summary>
				/// base name of the file
				/// </summary>
				/// <returns></returns>
				string Name();
				
				/// <summary>
				/// length in bytes for regular files; system-dependent for others
				/// </summary>
				/// <returns></returns>
				long Size();
				
				/// <summary>
				/// file mode bits
				/// </summary>
				/// <returns></returns>
				FileMode Mode();
				
				/// <summary>
				/// modification time
				/// </summary>
				/// <returns></returns>
				DateTime ModTime();
				
				/// <summary>
				/// abbreviation for Mode().IsDir()
				/// </summary>
				/// <returns></returns>
				bool IsDir();
				
				/// <summary>
				/// underlying data source (can return nil)
				/// </summary>
				/// <returns></returns>
				object Sys();			
			}
			
			/// <summary>
			/// The single letters are the abbreviations
			/// used by the String method's formatting.
			/// </summary>
			public enum FileModes : uint
			{
				ModeDir			= (uint) 1 << 32 - 1 - _.Iota, // d: is a directory
				ModeAppend		= ModeDir >> 1,                // a: append-only
				ModeExclusive	= ModeDir >> 2,                // l: exclusive use
				ModeTemporary	= ModeDir >> 3,                // T: temporary file; Plan 9 only
				ModeSymlink		= ModeDir >> 4,                // L: symbolic link
				ModeDevice		= ModeDir >> 5,                // D: device file
				ModeNamedPipe	= ModeDir >> 6,                // p: named pipe (FIFO)
				ModeSocket		= ModeDir >> 7,                // S: Unix domain socket
				ModeSetuid 		= ModeDir >> 8,                // u: setuid
				ModeSetgid 		= ModeDir >> 9,                // g: setgid
				ModeCharDevice	= ModeDir >> 10,               // c: Unix character device, when ModeDevice is set
				ModeSticky 		= ModeDir >> 11,               // t: sticky
				ModeIrregular 	= ModeDir >> 12,               // ?: non-regular file; nothing else is known about this file
				
				/// <summary>
				/// Mask for the type bits. For regular files, none will be set.
				/// </summary>
				ModeType 		= ModeDir | ModeSymlink | ModeNamedPipe | ModeSocket | ModeDevice | ModeCharDevice | ModeIrregular,
			
				/// <summary>
				/// Unix permission bits
				/// </summary>
				/// <param name="perm"></param>
				ModePerm 		= 0777,
			}
			
			/// <summary>
			/// A FileMode represents a file's mode and permission bits. The bits have 
			/// the same definition on all systems, so that information about files 
			/// can be moved from one system to another portably. Not all bits apply 
			/// to all systems. The only required bit is ModeDir for directories.
			/// </summary>
			public sealed class FileMode
			{			
				private FileModes m;
				
				public FileMode()
				{
					m = 0;
				}
				
				public FileMode(FileModes perm)
				{
					m = perm;
				}
				
				/// <summary>
				/// IsDir reports whether m describes a directory. That is, it tests for the ModeDir bit being set in m.
				/// </summary>
				public bool IsDir()
				{
					return (m & FileModes.ModeDir) == FileModes.ModeDir;
				}
				
				/// <summary>
				/// IsRegular reports whether m describes a regular file. That is, it tests that no mode type bits are set.
				/// </summary>
				public bool IsRegular()
				{
					return m == 0;
				}
				
				/// <summary>
				/// Perm returns the Unix permission bits in m (m & ModePerm).
				/// </summary>
				public FileMode Perm()
				{
					return new FileMode(m & FileModes.ModePerm);
				}
				
				/// <summary>
				/// 
				/// </summary>
				public string String()
				{
					return m.ToString();
				}
				
				/// <summary>
				/// Type returns type bits in m (m & ModeType).
				/// </summary>
				public FileMode Type()
				{
					return new FileMode(m & FileModes.ModeType);
				}
			}
			
			public interface DirEntry
			{
				/// <summary>
				/// Name returns the name of the file (or subdirectory) described by the entry.
				/// This name is only the final element of the path (the base name), not the entire path.
				/// For example, Name would return "hello.go" not "home/gopher/hello.go".
				/// </summary>
				/// <returns>name of the file (or subdirectory) described by the entry.</returns>
				string Name();
				
				/// <summary>
				/// IsDir reports whether the entry describes a directory.
				/// </summary>
				/// <returns>whether the entry describes a directory.</returns>
				bool IsDir();
				
				/// <summary>
				/// Type returns the type bits for the entry.
				/// The type bits are a subset of the usual FileMode bits, those returned by the FileMode.Type method.
				/// </summary>
				/// <returns>type bits for the entry.</returns>
				FileMode Type();
				
				/// <summary>
				/// Info returns the FileInfo for the file or subdirectory described by the entry.
				/// The returned FileInfo may be from the time of the original directory read
				/// or from the time of the call to Info. If the file has been removed or renamed
				/// since the directory read, Info may return an error satisfying errors.Is(err, ErrNotExist).
				/// If the entry denotes a symbolic link, Info reports the information about the link itself,
				/// not the link's target.
				/// </summary>
				/// <returns>FileInfo for the file or subdirectory described by the entry.</returns>
				FileInfo Info();
			}
		}
	}
	
	public struct OS
	{
		public sealed class FileInfo : fs.FileInfo
		{
			/// <summary>
			/// base name of the file
			/// </summary>
			/// <returns>base name of the file</returns>
			public string Name()
			{
				return string.Empty;
			}
			
			/// <summary>
			/// length in bytes for regular files; system-dependent for others
			/// </summary>
			/// <returns>length in bytes for regular files; system-dependent for others</returns>
			public long Size()
			{
				return 0L;
			}
			
			/// <summary>
			/// file mode bits
			/// </summary>
			/// <returns>file mode bits</returns>
			public fs.FileMode Mode()
			{
				return new fs.FileMode();
			}
			
			/// <summary>
			/// modification time
			/// </summary>
			/// <returns>modification time</returns>
			public DateTime ModTime()
			{
				return DateTime.MinValue;
			}
			
			/// <summary>
			/// abbreviation for Mode().IsDir()
			/// </summary>
			/// <returns>whether the entry describes a directory.</returns>
			public bool IsDir()
			{
				return false;
			}
			
			/// <summary>
			/// underlying data source (can return nil)
			/// </summary>
			/// <returns>underlying data source</returns>
			public object Sys()
			{
				return null;
			}
		}
		
		public sealed class DirEntry : fs.DirEntry
		{
			public string Name()
			{
				return string.Empty;
			}
			
			public bool IsDir()
			{
				return false;
			}
			
			public fs.FileMode Type()
			{
				return null;
			}
			
			public fs.FileInfo Info()
			{
				return null;
			}
		}
	}
}



