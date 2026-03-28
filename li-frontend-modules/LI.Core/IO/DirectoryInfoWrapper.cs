using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;

namespace LI.Core.IO
{
    /// <summary>
    /// Directory information wrapper class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class DirectoryInfoWrapper : IDirectoryInfoWrapper
    {
        #region Member variables

        /// <summary>
        /// The directory information
        /// </summary>
        private DirectoryInfo _directoryInfo;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the directory information.
        /// </summary>
        /// <value>
        /// The directory information.
        /// </value>
        public DirectoryInfo DirectoryInfo
        {
            get { return _directoryInfo; }
        }

        /// <summary>
        /// Gets or sets the attributes for the current file or directory.
        /// </summary>
        /// <value>
        /// The attributes.
        /// </value>
        public FileAttributes Attributes
        {
            get { return _directoryInfo.Attributes; }
            set { _directoryInfo.Attributes = value; }
        }

        /// <summary>
        /// Gets or sets the creation time of the current file or directory.
        /// </summary>
        /// <value>
        /// The creation time.
        /// </value>
        public DateTime CreationTime
        {
            get { return _directoryInfo.CreationTime; }
            set { _directoryInfo.CreationTime = value; }
        }

        /// <summary>
        /// Gets or sets the creation time, in coordinated universal time (UTC), of the current file or directory.
        /// </summary>
        /// <value>
        /// The creation time UTC.
        /// </value>
        public DateTime CreationTimeUtc
        {
            get { return _directoryInfo.CreationTimeUtc; }
            set { _directoryInfo.CreationTimeUtc = value; }
        }

        /// <summary>
        /// Gets a value indicating whether the directory exists.
        /// </summary>
        /// <value>
        ///   <c>true</c> if directory  exists; otherwise, <c>false</c>.
        /// </value>
        public bool Exists
        {
            get { return _directoryInfo.Exists; }
        }

        /// <summary>
        /// Gets the string representing the extension part of the file.
        /// </summary>
        /// <value>
        /// A string containing the FileSystemInfo extension.
        /// </value>
        public string Extension
        {
            get { return _directoryInfo.Extension; }
        }

        /// <summary>
        /// Gets the full path of the directory or file.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        public string FullName
        {
            get { return _directoryInfo.FullName; }
        }

        /// <summary>
        /// Gets or sets the time the current file or directory was last accessed.
        /// </summary>
        /// <value>
        /// The time that the current file or directory was last accessed.
        /// </value>
        public DateTime LastAccessTime
        {
            get { return _directoryInfo.LastAccessTime; }
            set { _directoryInfo.LastAccessTime = value; }
        }

        /// <summary>
        /// Gets or sets the time, in coordinated universal time (UTC), that the current file or directory was last accessed.
        /// </summary>
        /// <value>
        /// The UTC time that the current file or directory was last accessed.
        /// </value>
        public DateTime LastAccessTimeUtc
        {
            get { return _directoryInfo.LastAccessTimeUtc; }
            set { _directoryInfo.LastAccessTimeUtc = value; }
        }

        /// <summary>
        /// Gets the name of this DirectoryInfo instance.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name
        {
            get { return _directoryInfo.Name; }
        }

        /// <summary>
        /// Gets the parent directory of a specified subdirectory.
        /// </summary>
        /// <value>
        /// The parent directory, or null if the path is null or if the file path denotes a root (such as "\", "C:", or * "\\server\share").
        /// </value>
        public IDirectoryInfoWrapper Parent
        {
            get
            {
                var info = _directoryInfo.Parent;
                if (info == null) return null;
                return GetDirectoryInfoWrapper(info);
            }
        }

        /// <summary>
        /// Gets the root portion of the directory.
        /// </summary>
        /// <value>
        /// An object that represents the root of the directory.
        /// </value>
        public IDirectoryInfoWrapper Root
        {
            get
            {
                return GetDirectoryInfoWrapper(_directoryInfo.Root);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Sets the directory information.
        /// </summary>
        /// <param name="path">The path.</param>
        public void SetDirectoryInfo(string path)
        {
            _directoryInfo = new DirectoryInfo(path);
        }

        /// <summary>
        /// Sets the directory information.
        /// </summary>
        /// <param name="directoryInfo">The directory information.</param>
        public void SetDirectoryInfo(DirectoryInfo directoryInfo)
        {
            _directoryInfo = directoryInfo;
        }

        /// <summary>
        /// Gets the subdirectories of the current directory.
        /// </summary>
        /// <returns>
        /// Returns directory information.
        /// </returns>
        public IDirectoryInfoWrapper[] GetDirectories()
        {
            return _directoryInfo.GetDirectories().Select(GetDirectoryInfoWrapper).ToArray();
        }

        /// <summary>
        /// Gets the directories.
        /// </summary>
        /// <param name="searchPattern">The search string to match against the names of directories. This parameter can contain a combination of valid literal path and wildcard (* and ?) characters (see Remarks), but doesn't support regular expressions. The default pattern is "*", which returns all files.</param>
        /// <returns>
        /// Returns an array of directory information matching searchPattern.
        /// </returns>
        public IDirectoryInfoWrapper[] GetDirectories(string searchPattern)
        {
            return _directoryInfo.GetDirectories(searchPattern).Select(GetDirectoryInfoWrapper).ToArray();
        }

        /// <summary>
        /// Gets an array of directories in the current DirectoryInfo matching the given search criteria and using a value to determine whether to search subdirectories.
        /// </summary>
        /// <param name="searchPattern">The search string to match against the names of directories. This parameter can contain a combination of valid literal path and wildcard (* and ?) characters (see Remarks), but doesn't support regular expressions. The default pattern is "*", which returns all files.</param>
        /// <param name="searchOption">One of the enumeration values that specifies whether the search operation should include only the current directory or all subdirectories.</param>
        /// <returns>
        /// Returns an array of directory information matching searchPattern.
        /// </returns>
        public IDirectoryInfoWrapper[] GetDirectories(string searchPattern, SearchOption searchOption)
        {
            return _directoryInfo.GetDirectories(searchPattern, searchOption).Select(GetDirectoryInfoWrapper).ToArray();
        }

        /// <summary>
        /// Gets the directory information wrapper.
        /// </summary>
        /// <param name="directoryInfo">The directory information.</param>
        /// <returns>Returns directory information wrapper</returns>
        private IDirectoryInfoWrapper GetDirectoryInfoWrapper(DirectoryInfo directoryInfo)
        {
            var dir = new DirectoryInfoWrapper();
            dir.SetDirectoryInfo(directoryInfo);
            return dir;
        }

        #endregion
    }
}
