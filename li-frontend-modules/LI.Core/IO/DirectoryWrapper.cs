using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Security.AccessControl;

namespace LI.Core.IO
{
    /// <summary>
    /// Directory wrapper class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class DirectoryWrapper : IDirectoryWrapper
    {
        #region Methods

        /// <summary>
        /// Creates all directories and subdirectories in the specified path unless they already exist.
        /// </summary>
        /// <param name="path">The directory to create.</param>
        /// <returns>
        /// Returns an object that represents the directory at the specified path. This object is returned regardless of whether a directory at the specified path already exists.
        /// </returns>
        public DirectoryInfo CreateDirectory(string path)
        {
            return Directory.CreateDirectory(path);
        }

        /// <summary>
        /// Creates all the directories in the specified path, unless the already exist, applying the specified Windows security.
        /// </summary>
        /// <param name="path">The directory to create.</param>
        /// <param name="directorySecurity">The directory security.</param>
        /// <returns>
        /// Returns an object that represents the directory at the specified path. This object is returned regardless of whether a directory at the specified path already exists.
        /// </returns>
        public DirectoryInfo CreateDirectory(string path, DirectorySecurity directorySecurity)
        {
            return Directory.CreateDirectory(path, directorySecurity);
        }

        /// <summary>
        /// Deletes an empty directory from a specified path.
        /// </summary>
        /// <param name="path">The name of the empty directory to remove. This directory must be writable and empty.</param>
        public void Delete(string path)
        {
            Directory.Delete(path);
        }

        /// <summary>
        /// Deletes the specified directory and, if indicated, any subdirectories and files in the directory.
        /// </summary>
        /// <param name="path">The name of the directory to remove.</param>
        /// <param name="recursive">if set to true to remove directories, subdirectories, and files in path; otherwise, false.</param>
        public void Delete(string path, bool recursive)
        {
            Directory.Delete(path, recursive);
        }

        /// <summary>
        /// Determines whether the given path refers to an existing directory on disk.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns>
        /// Returns true if path refers to an existing directory; false if the directory does not exist or an error occurs when trying to determine if the specified file exists.
        /// </returns>
        public bool Exists(string path)
        {
            return Directory.Exists(path);
        }

        /// <summary>
        /// Gets the names of subdirectories (including their paths) in the specified directory.
        /// </summary>
        /// <param name="path">The relative or absolute path to the directory to search. This string is not case-sensitive.</param>
        /// <returns>
        /// Returns an array of the full names (including paths) of subdirectories in the specified path, or an empty array if no directories are found.
        /// </returns>
        public string[] GetDirectories(string path)
        {
            return Directory.GetDirectories(path);
        }

        /// <summary>
        /// Gets the names of subdirectories (including their paths) that match the specified search pattern in the specified directory.
        /// </summary>
        /// <param name="path">The relative or absolute path to the directory to search. This string is not case-sensitive.</param>
        /// <param name="searchPattern">The search pattern.</param>
        /// <returns>
        /// Returns an array of the full names (including paths) of the subdirectories that match the search pattern in the specified directory, or an empty array if no directories are found.
        /// </returns>
        public string[] GetDirectories(string path, string searchPattern)
        {
            return Directory.GetDirectories(path, searchPattern);
        }

        /// <summary>
        /// Gets the names of the subdirectories (including their paths) that match the specified search pattern in the specified directory, and optionally searches subdirectories.
        /// </summary>
        /// <param name="path">The relative or absolute path to the directory to search. This string is not case-sensitive.</param>
        /// <param name="searchPattern">The search pattern.</param>
        /// <param name="searchOption">One of the enumeration values that specifies whether the search operation should include all subdirectories or only the current directory.</param>
        /// <returns>
        /// Returns an array of the full names (including paths) of the subdirectories that match the specified criteria, or an empty array if no directories are found.
        /// </returns>
        public string[] GetDirectories(string path, string searchPattern, SearchOption searchOption)
        {
            return Directory.GetDirectories(path, searchPattern, searchOption);
        }

        /// <summary>
        /// Gets the names of files (including their paths) in the specified directory.
        /// </summary>
        /// <param name="path">The relative or absolute path to the directory to search. This string is not case-sensitive.</param>
        /// <returns>
        /// Returns an array of the full names (including paths) for the files in the specified directory, or an empty array if no files are found.
        /// </returns>
        public string[] GetFiles(string path)
        {
            return Directory.GetFiles(path);
        }

        /// <summary>
        /// Gets the names of files (including their paths) that match the specified search pattern in the specified directory.
        /// </summary>
        /// <param name="path">The relative or absolute path to the directory to search. This string is not case-sensitive.</param>
        /// <param name="searchPattern">The search string to match against the names of files in path. This parameter can contain a combination of valid literal path and wildcard (* and ?) characters (see Remarks), but doesn't support regular expressions.</param>
        /// <returns>
        /// Returns an array of the full names (including paths) for the files in the specified directory that match the specified search pattern, or an empty array if no files are found.
        /// </returns>
        public string[] GetFiles(string path, string searchPattern)
        {
            return Directory.GetFiles(path, searchPattern);
        }

        /// <summary>
        /// Gets the names of files (including their paths) that match the specified search pattern in the specified directory, using a value to determine whether to search subdirectories.
        /// </summary>
        /// <param name="path">The relative or absolute path to the directory to search. This string is not case-sensitive.</param>
        /// <param name="searchPattern">The search string to match against the names of files in path. This parameter can contain a combination of valid literal path and wildcard (* and ?) characters (see Remarks), but doesn't support regular expressions.</param>
        /// <param name="searchOption">One of the enumeration values that specifies whether the search operation should include all subdirectories or only the current directory.</param>
        /// <returns>
        /// Returns an array of the full names (including paths) for the files in the specified directory that match the specified search pattern and option, or an empty array if no files are found.
        /// </returns>
        public string[] GetFiles(string path, string searchPattern, SearchOption searchOption)
        {
            return Directory.GetFiles(path, searchPattern, searchOption);
        }
        
        #endregion
    }
}
