var request = "";
var extendBookLicenseInfoUrl = "";
var extendedLicenseVm = {
    selectedBook: ko.observable(),
    extendLicense: ko.observable(0),
    reference: ko.observable(0),
    orderMessage: ko.observable(""),
    hasAccess: ko.observable(false),
    isReplayMode: ko.observable(false),
    bindTitle: function (title, source) {
        var bind = "";
        if (title !== null && source !== null) {
            if (title !== source) {
                bind = source + " - " + title;
            } else {
                bind = source;
            }
        } else if (title === null && source !== null) {
            bind = source;
        } else if (title !== null) {
            bind = title;
        }
        return bind;
    },
    licenseTextKeyPress: function () {
        var regex = /\d+/;
        var isValid = regex.test(extendedLicenseVm.extendLicense());
        if (isValid && parseInt(extendedLicenseVm.extendLicense()) > 0) {
            hideValidationSummary();
            clearActionMessages();
        }
        return true;
    },
    closeAllLightBox: function () {
        $(".popup").remove();
        $("#fade").hide();
    },
    extendBookLicense: function () {
        var isValid = false;
        var isRefEmpty = false;
        var license = 0;
        var regex = /\d+/;
        var isSubSiteSelected = false;
        var book = extendedLicenseVm.selectedBook();
        if (book.SubSites.length === 1) {
            book.SubSites[0].HasAccess = true;
        }
        if (extendedLicenseVm.extendLicense() === "") {
            extendedLicenseVm.extendLicense(0);
        }
        isRefEmpty = isEmpty(extendedLicenseVm.reference());
        isValid = regex.test(extendedLicenseVm.extendLicense());
        if (book.SubSites.length > 1)
            isSubSiteSelected = false;
        ko.utils.arrayForEach(book.SubSites,
            function (item) {
                if (item.HasAccess) {
                    isSubSiteSelected = true;
                }
            });
        if (!isValid) {
            showErrorMessage(window.licenseValueMessage);
            return true;
        }
        if (!isSubSiteSelected) {
            showErrorMessage(window.subSiteSelectionMessage);
            return true;
        }
        license = parseInt(extendedLicenseVm.extendLicense());
        if (parseInt(book.BookId) > 0) {
            if (license > 0 && isRefEmpty) {
                showErrorMessage(window.referenceValueMessage);
                return true;
            }
            if (!isRefEmpty && license <= 0) {
                showErrorMessage(window.licenseValueMessage);
                return true;
            }
            } else {
            if (isRefEmpty) {
                showErrorMessage(window.referenceValueMessage);
                return true;
            }
            if (license <= 0) {
                showErrorMessage(window.licenseValueMessage);
                return true;
            }
        }
        var saveAccessRightRequestViewModel = {
            CompanyAccessCodes: [],
            BookLicenses: [],
            BookAccess: []
        };
        var totalOrder = license + book.License;
        saveAccessRightRequestViewModel.BookLicenses.push({ License: license, Source: book.Source, ExtendLicense: (license > 0 && !isRefEmpty), SourceId: book.SourceId });
        saveAccessRightRequestViewModel.BookAccess.push({ AccessCodeId: book.AccessCodeId, Source: book.Source, License: book.License, Price: book.Price, Title: book.Title, Publisher: book.Publisher, Reference: extendedLicenseVm.reference(), AddedFrom: window.orderAddedFrom, SourceId: book.SourceId });
        ko.utils.arrayForEach(book.SubSites,
            function (item) {
                if (item.HasAccess) {
                    saveAccessRightRequestViewModel.CompanyAccessCodes.push({
                        Id: book.AccessCodeId,
                        SubSiteId: item.SubSiteId,
                        PublicationTitleName: book.Title,
                        PublisherName: book.Publisher,
                        License: totalOrder
                    });
                }
            });
        displayLoader();
        $.ajax({
            type: "POST",
            url: window.extendLicenseUrl,
            cache: false,
            data: addRequestVerificationToken({ saveRequestViewModel: saveAccessRightRequestViewModel }),
            dataType: "json",
            success: function (result) {
                if (result != null && result.Status.toLowerCase() === responseStatus.success.toLowerCase()) {
                    if (result.FrontEndActionMessageViewModel !== null) {
                        showSuccessMessage(result.FrontEndActionMessageViewModel.Message);
                        $("#purchase-license").hide();
                        $("#close-load").show();
                    }
                } else if (result != null && result.Status.toLowerCase() === responseStatus.invalidLicense.toLowerCase()) {
                    showErrorMessage(window.licenseValueMessage);
                }
                else if (result != null && result.Status.toLowerCase() === responseStatus.invalidReference.toLowerCase()) {
                    showErrorMessage(window.referenceValueMessage);
                }
            },
            complete: function () {
                hideLoader();
            },
            error: function (xhr, errorThrown) {
                showAjaxRequestFailMessage(xhr, errorThrown);
            }
        });
    },
    refresh: function () {
        $(".popup").remove();
        $("#fade").hide();
        if (extendedLicenseVm.hasAccess()) {
            digibiebBookOrderVM.reload(false);
        }
    },
    getbookInfo: function () {
        displayLoader();
        $.ajax({
            type: "POST",
            url: window.extendBookLicenseInfoUrl,
            cache: false,
            data: {
                isbn: window.request.Isbn
            },
            headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
            success: function (result) {
                if (result.FrontEndActionMessageViewModel !== null) {
                    showErrorMessage(result.FrontEndActionMessageViewModel.Message);
                } else {
                    extendedLicenseVm.hasAccess(true);
                    extendedLicenseVm.extendLicense(result.Book.SubSites.length > 1 && result.Book.BookId > 0 ? 0 : 1);
                    extendedLicenseVm.reference("");
                    result.Book.License = parseInt(result.Book.License);
                    extendedLicenseVm.selectedBook(result.Book);
                    hideValidationSummary();
                    clearActionMessages();
                    var message = window.orderMessage;
                    extendedLicenseVm.orderMessage(message.replace("@PublisherName@",
                        "<span class='book-titles c-primary-imp'>" + result.Book.Publisher + "</span>"));
                    if (result.Book.SubSites.length > 1 && result.Book.BookId > 0) {
                        showErrorMessage(window.extendMessage);
                    }
                }
            },
            error: function (xhr) {
                displayValidationSummary(getApplicationErrorMessage(xhr));
            },
            complete: function () {
                hideLoader();
            }
        });
    }
}