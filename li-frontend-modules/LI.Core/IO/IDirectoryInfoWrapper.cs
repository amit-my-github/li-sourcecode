using System;
using System.IO;

namespace LI.Core.IO
{
    /// <summary>
    /// Interface for the directory information wrapper.
    /// </summary>
    public interface IDirectoryInfoWrapper
    {
        #region Properties

        /// <summary>
        /// Gets the directory information.
        /// </summary>
        /// <value>
        /// The directory information.
        /// </value>
        DirectoryInfo DirectoryInfo { get; }

        /// <summary>
        /// Gets or sets the attributes for the current file or directory.
        /// </summary>
        /// <value>
        /// The attributes.
        /// </value>
        FileAttributes Attributes { get; set; }

        /// <summary>
        /// Gets or sets the creation time of the current file or directory.
        /// </summary>
        /// <value>
        /// The creation time.
        /// </value>
        DateTime CreationTime { get; set; }

        /// <summary>
        /// Gets or sets the creation time, in coordinated universal time (UTC), of the current file or directory.
        /// </summary>
        /// <value>
        /// The creation time UTC.
        /// </value>
        DateTime CreationTimeUtc { get; set; }

        /// <summary>
        /// Gets a value indicating whether the directory exists.
        /// </summary>
        /// <value>
        ///   <c>true</c> if directory  exists; otherwise, <c>false</c>.
        /// </value>
        bool Exists { get; }

        /// <summary>
        /// Gets the string representing the extension part of the file.
        /// </summary>
        /// <value>
        /// A string containing the FileSystemInfo extension.
        /// </value>
        string Extension { get; }

        /// <summary>
        /// Gets the full path of the directory or file.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        string FullName { get; }

        /// <summary>
        /// Gets or sets the time the current file or directory was last accessed.
        /// </summary>
        /// <value>
        /// The time that the current file or directory was last accessed.
        /// </value>
        DateTime LastAccessTime { get; set; }

        /// <summary>
        /// Gets or sets the time, in coordinated universal time (UTC), that the current file or directory was last accessed.
        /// </summary>
        /// <value>
        /// The UTC time that the current file or directory was last accessed.
        /// </value>
        DateTime LastAccessTimeUtc { get; set; }

        /// <summary>
        /// Gets the name of this DirectoryInfo instance.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        string Name { get; }

        /// <summary>
        /// Gets the parent directory of a specified subdirectory.
        /// </summary>
        /// <value>
        /// The parent directory, or null if the path is null or if the file path denotes a root (such as "\", "C:", or * "\\server\share").
        /// </value>
        IDirectoryInfoWrapper Parent { get; }

        /// <summary>
        /// Gets the root portion of the directory.
        /// </summary>
        /// <value>
        /// An object that represents the root of the directory.
        /// </value>
        IDirectoryInfoWrapper Root { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Sets the directory information.
        /// </summary>
        /// <param name="path">The path.</param>
        void SetDirectoryInfo(string path);

        /// <summary>
        /// Sets the directory information.
        /// </summary>
        /// <param name="directoryInfo">The directory information.</param>
        void SetDirectoryInfo(DirectoryInfo directoryInfo);

        /// <summary>
        /// Gets the subdirectories of the current directory.
        /// </summary>
        /// <returns>
        /// Returns directory information.
        /// </returns>
        IDirectoryInfoWrapper[] GetDirectories();

        /// <summary>
        /// Gets the directories.
        /// </summary>
        /// <param name="searchPattern">The search string to match against the names of directories. This parameter can contain a combination of valid literal path and wildcard (* and ?) characters (see Remarks), but doesn't support regular expressions. The default pattern is "*", which returns all files.</param>
        /// <returns>
        /// Returns an array of directory information matching searchPattern.
        /// </returns>
        IDirectoryInfoWrapper[] GetDirectories(string searchPattern);

        /// <summary>
        /// Gets an array of directories in the current DirectoryInfo matching the given search criteria and using a value to determine whether to search subdirectories.
        /// </summary>
        /// <param name="searchPattern">The search string to match against the names of directories. This parameter can contain a combination of valid literal path and wildcard (* and ?) characters (see Remarks), but doesn't support regular expressions. The default pattern is "*", which returns all files.</param>
        /// <param name="searchOption">One of the enumeration values that specifies whether the search operation should include only the current directory or all subdirectories.</param>
        /// <returns>
        /// Returns an array of directory information matching searchPattern.
        /// </returns>
        IDirectoryInfoWrapper[] GetDirectories(string searchPattern, SearchOption searchOption);

        #endregion
    }
}
