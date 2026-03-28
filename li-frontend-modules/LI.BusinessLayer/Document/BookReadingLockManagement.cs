using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Library;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Document;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Library;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Book reading lock management class
    /// </summary>
    public class BookReadingLockManagement : BusinessBase, IBookReadingLockManagement
    {
        #region Member variables

        /// <summary>
        /// The book reading lock repository
        /// </summary>
        private readonly IBookReadingLockRepository _bookReadingLockRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The book license repository
        /// </summary>
        private readonly IBookLicenseRepository _bookLicenseRepository;

        /// <summary>
        /// The book title searcher
        /// </summary>
        private readonly ILibraryBookTitleSearcher _bookTitleSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookReadingLockManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="bookReadingLockRepository">The book reading lock repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="bookLicenseRepository">The book license repository.</param>
        /// <param name="libraryBookTitleSearcher">The library book title searcher.</param>
        public BookReadingLockManagement(string subSiteCode, IBookReadingLockRepository bookReadingLockRepository, IAppUserRepository appUserRepository, IBookLicenseRepository bookLicenseRepository, ILibraryBookTitleSearcher libraryBookTitleSearcher)
        {
            _bookReadingLockRepository = bookReadingLockRepository;
            _appUserRepository = appUserRepository;
            _bookLicenseRepository = bookLicenseRepository;
            _bookTitleSearcher = libraryBookTitleSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _bookTitleSearcher.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _bookTitleSearcher.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Updates the specified book reading lock data.
        /// </summary>
        /// <param name="bookReadingLock">The book reading lock.</param>
        /// <returns>
        /// Returns update operation status.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public string Update(Model.BusinessModel.Documents.BookReadingLock bookReadingLock)
        {
            if (bookReadingLock == null)
            {
                return string.Empty;
            }
            var companyId = _appUserRepository.GetBasicInformation(bookReadingLock.UserId).CompID;
            var request = new LibraryBookTitleSearchRequest();
            request.Titles.Add(bookReadingLock.Source);
            var sourceIds = _bookTitleSearcher.GetLibraryBookTitleIds(request);
            if (sourceIds != null && sourceIds.Count > 0)
            {
                bookReadingLock.SourceId = sourceIds.ElementAt(0);
            }
            var companyBookLicenseCount = _bookLicenseRepository.GetBookLicenseBySource(bookReadingLock.SourceId, companyId);
            if (companyBookLicenseCount > 0)
            {
                var lockedBookData = _bookReadingLockRepository.GetLockedBookLockData(bookReadingLock.SourceId, companyId, companyBookLicenseCount).ToList();
                if (lockedBookData.HasItem())
                {
                    try
                    {
                        var unlockTime = lockedBookData.Where(x => x.UserId == bookReadingLock.UserId).Select(x => x.UnlockTime).SingleOrDefault();
                        if (unlockTime.HasValue && (DateTime.Now - unlockTime.Value).TotalMinutes <= ConfigurationParameter.DigibiebTerminatingPeriodInMinutes)
                        {
                            return BookStatus.Terminate;
                        }
                    }
                    catch
                    {
                        var duplicateBookReadingLocks = _bookReadingLockRepository.GetBookReadingLocks(bookReadingLock.SourceId, bookReadingLock.UserId);
                        if (duplicateBookReadingLocks.HasItem())
                        {
                            var bookLockedTimeValues = new System.Text.StringBuilder();
                            foreach (var item in duplicateBookReadingLocks) { bookLockedTimeValues.Append(", [" + item.CreatedDate.ToString(DateFormat.DateTimeWithMilliseconds, CultureInfo.InvariantCulture) + "]"); }
                            ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture,
                                "Library book lock concurrency - Multiple locks for a user ({0}) for a source ({1}) are found, and all duplicate entries are being removed, but last. - Duplicate entries [CreateTime]: {2}",
                                bookReadingLock.UserId, bookReadingLock.SourceId, bookLockedTimeValues.ToString().TrimStart(',', ' ')));
                            _bookReadingLockRepository.RemoveDuplicateData(bookReadingLock.SourceId, bookReadingLock.UserId);
                        }
                    }
                    var userIds = lockedBookData.Select(lok => lok.UserId).ToList();
                    if (userIds.Contains(bookReadingLock.UserId))
                    {
                        _bookReadingLockRepository.Update(bookReadingLock.SourceId, bookReadingLock.UserId);
                        return BookStatus.Success;
                    }
                    _bookReadingLockRepository.Delete(bookReadingLock.SourceId, bookReadingLock.UserId);
                    return BookStatus.Locked;
                }
            }
            _bookReadingLockRepository.Delete(bookReadingLock.SourceId, bookReadingLock.UserId);
            return BookStatus.NoLicense;
        }

        /// <summary>
        /// Gets the book lock status.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the book lock status.
        /// </returns>
        public string GetBookLockStatus(string source, int userId)
        {
            var companyId = _appUserRepository.GetBasicInformation(userId).CompID;
            int? sourceId = null;
            var request = new LibraryBookTitleSearchRequest();
            request.Titles.Add(source);
            var sourceIds = _bookTitleSearcher.GetLibraryBookTitleIds(request);
            if (sourceIds != null && sourceIds.Count > 0)
            {
                sourceId = sourceIds.ElementAt(0);
            }
            var companyBookLicenseCount = _bookLicenseRepository.GetBookLicenseBySource(sourceId, companyId);
            if (companyBookLicenseCount > 0)
            {
                var unlockTime = _bookReadingLockRepository.GetBookUnlockTime(sourceId, userId);
                if (unlockTime.HasValue && (DateTime.Now - unlockTime.Value).TotalMinutes <= ConfigurationParameter.DigibiebTerminatingPeriodInMinutes)
                {
                    return BookStatus.Terminate;
                }
                var lockCount = _bookReadingLockRepository.GetLockedBookCount(sourceId, companyId);
                if (lockCount < companyBookLicenseCount)
                {
                    if (_bookReadingLockRepository.IsBookLockExist(sourceId, userId))
                    {
                        _bookReadingLockRepository.Update(sourceId, userId);
                    }
                    else
                    {
                        Add(sourceId, userId);
                        DeleteUnlockedBookData(sourceId, companyId, companyBookLicenseCount);
                    }
                }
                else
                {
                    if (_bookReadingLockRepository.IsBookLockExist(sourceId, userId))
                    {
                        var lockedBookData = _bookReadingLockRepository.GetLockedBookLockData(sourceId, companyId, companyBookLicenseCount).ToList();
                        if (lockedBookData.HasItem())
                        {
                            var userIds = lockedBookData.Select(loc => loc.UserId).ToList();
                            if (userIds.Contains(userId))
                            {
                                _bookReadingLockRepository.Update(sourceId, userId);
                            }
                            else
                            {
                                _bookReadingLockRepository.Delete(sourceId, userId);
                                return BookStatus.Locked;
                            }
                        }
                    }
                    else
                    {
                        var bookReadingLock = _bookReadingLockRepository.GetBookReadingLock(sourceId, companyId);
                        if (bookReadingLock != null && (DateTime.Now - bookReadingLock.LastVisitedDate).TotalMinutes > ConfigurationParameter.DigibiebLockPeriodInMinutes)
                        {
                            _bookReadingLockRepository.Delete(bookReadingLock.SourceId, bookReadingLock.UserId);
                            Add(sourceId, userId);
                            DeleteUnlockedBookData(sourceId, companyId, companyBookLicenseCount);
                        }
                        else
                        {
                            return BookStatus.Locked;
                        }
                    }
                }
                return BookStatus.Success;
            }
            _bookReadingLockRepository.Delete(sourceId, userId);
            return BookStatus.NoLicense;
        }

        /// <summary>
        /// Gets the users.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the users.
        /// </returns>
        public ICollection<Model.BusinessModel.User.AppUser> GetUsers(string source, int userId)
        {
            var companyId = _appUserRepository.GetBasicInformation(userId).CompID;
            int? sourceId = null;
            var request = new LibraryBookTitleSearchRequest();
            request.Titles.Add(source);
            var sourceIds = _bookTitleSearcher.GetLibraryBookTitleIds(request);
            if (sourceIds != null && sourceIds.Count > 0)
            {
                sourceId = sourceIds.ElementAt(0);
            }
            var users = new List<Model.BusinessModel.User.AppUser>();
            var companyBookLicenseCount = _bookLicenseRepository.GetBookLicenseBySource(sourceId, companyId);
            if (companyBookLicenseCount > 0)
            {
                var appUsers = _bookReadingLockRepository.GetUsers(sourceId, companyId, companyBookLicenseCount);
                if (appUsers.HasItem())
                {
                    users.AddRange(appUsers.Select(user => new Model.BusinessModel.User.AppUser
                    {
                        FullName = user.FullName,
                        Email = user.Email
                    }));
                }
            }
            return users;
        }

        /// <summary>
        /// Deletes the specified book reading lock data.
        /// </summary>
        /// <param name="bookReadingLock">The book reading lock.</param>
        /// <returns>
        /// Returns delete operation status.
        /// </returns>
        public bool Delete(Model.BusinessModel.Documents.BookReadingLock bookReadingLock)
        {

            if (bookReadingLock == null)
            {
                return false;
            }
            var request = new LibraryBookTitleSearchRequest();
            request.Titles.Add(bookReadingLock.Source);
            var sourceIds = _bookTitleSearcher.GetLibraryBookTitleIds(request);
            if (sourceIds != null && sourceIds.Count > 0)
            {
                bookReadingLock.SourceId = sourceIds.ElementAt(0);
            }
            if (_bookReadingLockRepository.IsBookLockExist(bookReadingLock.SourceId, bookReadingLock.UserId))
            {
                _bookReadingLockRepository.Delete(bookReadingLock.SourceId, bookReadingLock.UserId);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Adds the specified book reading lock data.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        private void Add(int? sourceId, int userId)
        {
            var bookReadingLock = new BookReadingLock
            {
                CreatedDate = DateTime.Now,
                UserId = userId,
                LastVisitedDate = DateTime.Now,
                SourceId = sourceId
            };
            _bookReadingLockRepository.Add(bookReadingLock);
        }

        /// <summary>
        /// Deletes the unlocked book data.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="companyBookLicenseCount">The company book license count.</param>
        private void DeleteUnlockedBookData(int? sourceId, int companyId, int companyBookLicenseCount)
        {
            var lockedBookData = _bookReadingLockRepository.GetLockedBookLockData(sourceId, companyId, companyBookLicenseCount).ToList();
            if (lockedBookData.HasItem())
            {
                var lockedBooks = lockedBookData.Where(x => !x.UnlockTime.Equals(null)).ToList();
                if (lockedBooks.HasItem())
                {
                    foreach (var lockedBook in lockedBooks)
                    {
                        _bookReadingLockRepository.Delete(lockedBook.SourceId, lockedBook.UserId);
                    }
                }
            }
        }

        #endregion
    }
}
