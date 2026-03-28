var noAccessCode = "";
var allAccessCode = "";
var partialAccessCode = "";
var noAccessCodeText = "";
var allAccessCodeText = "";
var partialAccessCodeText = "";
var noAccessCodeAssignmentText = "";
var getAccessCodesByPublisherUrl = "";
var accessRightTextMaxLength = 0;
var accessRightMaxAllowedTitles = 0;
var saveAccessCodesUrl = "";
var accessCodePublishers = "";
var singleSelection = "";
var excludeSelection = '';
var accessSelection = "";
var siteSelection = "";
var allSelection = "";
var emptyFile = "";
var invalidIsbn = "";
var addedFrom = "";
var getPublisherByIsbnUrl = "";
var emptyISBNSearchText = "";

$(document).keyup(function (event) {
  if (event.keyCode == 13) {
    var obj = event.target.id.replace("searchText_", "searchSubmit_");
    $("#" + obj).click();
  }
});

var accessRightVM = {
  selectedPublishers: ko.observableArray([]),
  publisherId: ko.observable(0),
  publishers: ko.observableArray([]),
    getAccessCodesByPublisher: function (publisherItem, index) {
        applyBookContract(publisherItem.BookContract,index);
    var vm = accessRightVM;
    vm.datePickerBinding(publisherItem.id);
    var publisherName = "";
    if (publisherItem.Name !== "") {
      publisherName = publisherItem.Name;
    }
    vm.selectedPublishers.push(publisherItem.Name);
      if (vm.publishers()[index].AccessCodes().length === 0) {
        var getAccessCodes = true;
        if (parseInt(publisherItem.AccessCount) > parseInt(window.accessRightMaxAllowedTitles) ) {
          getAccessCodes = false;
        }
        if (getAccessCodes) {
        displayLoader();
        $.ajax({
          type: "GET",
          url: window.getAccessCodesByPublisherUrl,
          cache: false,
          data: { publisher: publisherName, searchText: "" },
          success: function (result) {
            if (result) {
              bindAccessCode(result, vm, index);
            }
          },
          complete: function () {
            hideLoader();
          },
          error: function (xhr, textStatus, errorThrown) {
            showAjaxRequestFailMessage(xhr, errorThrown);
          }
        });
      }
    }
  },
  searchByIsbn: function (publisherName, index, searchText) {
    var vm = accessRightVM;
    vm.selectedPublishers.push(publisherName);
      var getAccessCodes = true;
      if (getAccessCodes) {
        displayLoader();
        $.ajax({
          type: "GET",
          url: window.getAccessCodesByPublisherUrl,
          cache: false,
          data: { publisher: publisherName, searchText: searchText },
          success: function (result) {
            if (result) {
              bindAccessCode(result, vm, index);
              $(".isbnsearch").children().removeClass("active");
              $("#p_" + index).addClass("active");
              $("#pd_" + index).addClass("active");
              $(window).scrollTop($('.isbnsearch').offset().top);
              $(".validation-summary-errors").hide();
            }
          },
          complete: function () {
            hideLoader();
          },
          error: function (xhr, textStatus, errorThrown) {
            showAjaxRequestFailMessage(xhr, errorThrown);
          }
        });
      }
  },
    datePickerBinding: function (id) {
      var selector = '#' + 'tab_' + id + ' .date-calendar-box';
      $(selector).each(function () {
        $(this).attr("autocomplete", "off").datepicker({
              changeMonth: true,
              changeYear: true,
              showButtonPanel: true,
              showOtherMonths: true,
              selectOtherMonths: true,
              dateFormat: 'dd-mm-yy'
          });
      });
  },
  getAccessCodesBySearchText: function (publisherItem, index) {
    var vm = accessRightVM;
    var publisherName = "";
    if (publisherItem.Name !== "") {
      publisherName = publisherItem.Name;
    }
    displayLoader();
    $.ajax({
      type: "GET",
      url: window.getAccessCodesByPublisherUrl,
      cache: false,
      data: { publisher: publisherName, searchText: removeUnsafeCharacter(publisherItem.SearchText()) },
      success: function (result) {
        if (result) {
          bindAccessCode(result, vm, index);
        }
      },
      complete: function () {
        hideLoader();
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  saveAccessCodes: function () {
    var regex = /^[0-9\s]*$/;
    var isValid = true;
    var saveAccessRightRequestViewModel = {
      CompanyAccessCodes: [],
      AccessCodeIds: [],
      BookLicenses: [],
      BookAccess: [],
      InvalidAccessCodes: [],
      BookContracts: []
    };
    var vm = accessRightVM;
    vm.closePopupWindow();
    if (vm.publishers() !== null && vm.publishers().length > 0) {
      ko.utils.arrayForEach(vm.publishers(), function (item) {
          var publisherObj = item;
          saveAccessRightRequestViewModel.BookContracts.push({
              Publisher: publisherObj.Name,
              StartDate: publisherObj.BookContract.StartDate !== null ? publisherObj.BookContract.StartDate : null,
              EndDate: publisherObj.BookContract.EndDate !== null ? publisherObj.BookContract.EndDate : null,
              License: publisherObj.BookContract.License !== null ? publisherObj.BookContract.License : 1, IsApply: publisherObj.BookContract.IsApply
          });          
          if (publisherObj.AccessCodes() !== null && publisherObj.AccessCodes().length > 0) {
          ko.utils.arrayForEach(publisherObj.AccessCodes(), function (accessCodesObj) {
            var accessCodeItem = accessCodesObj;
            var subSiteIds = [];
            if (accessCodeItem.HasAccess() || accessCodeItem.IsExcluded()) {
              if (accessCodeItem.SubSites !== null && publisherObj.SubSiteCount == 1) {
                ko.utils.arrayForEach(accessCodeItem.SubSites, function (subSiteItem) {
                  subSiteIds.push(subSiteItem.Id);
                });
              } else {
                ko.utils.arrayForEach(accessCodeItem.SubSites, function (subSiteItem) {
                  if (subSiteItem.IsChecked()) {
                    subSiteIds.push(subSiteItem.Id);
                  }
                });
              }
              ko.utils.arrayForEach(accessCodeItem.Sources, function(sourceItem) {
                if (sourceItem.License() >= 0) {
                  if (subSiteIds.length > 0) {
                    saveAccessRightRequestViewModel.BookLicenses.push({ License: accessCodeItem.IsExcluded() ? 0 : sourceItem.License(), Source: sourceItem.DisplayCode, ExtendLicense: sourceItem.IsExtendLicense(), SourceId: sourceItem.SourceId, IsExcluded: accessCodeItem.IsExcluded() });
                  }
                }
              });
            }
              saveAccessRightRequestViewModel.BookAccess.push({ AccessCodeId: accessCodeItem.Id, Source: accessCodeItem.Sources[0].DisplayCode, License: accessCodeItem.Sources[0].License(), Price: bookPrice(accessCodeItem.Sources[0].Price), Title: accessCodeItem.Sources[0].SourceTitle, Publisher: publisherObj.Name, AddedFrom: window.addedFrom, SourceId: accessCodeItem.Sources[0].SourceId });
            if (subSiteIds.length > 0) {
              ko.utils.arrayForEach(subSiteIds, function (subSiteid) {
                saveAccessRightRequestViewModel.CompanyAccessCodes.push({ Id: accessCodeItem.Id, SubSiteId: subSiteid, HasAccessToAll: accessCodeItem.HasAccess(), IsExcluded: accessCodeItem.IsExcluded(), PublicationTitleName: accessCodeItem.Title, PublisherName: publisherObj.Name, License: accessCodeItem.Sources !== null ? getLicenseValue(accessCodeItem.Sources[0]) : 0 });
              });
            } else {
              if ((accessCodeItem.Sources[0].License() > 0 && accessCodeItem.HasAccess()) || accessCodeItem.IsExcluded())  {
                saveAccessRightRequestViewModel.InvalidAccessCodes.push(accessCodeItem.Code);
              }
            }
          });
        }
      });
    }
    if (vm.publishers() !== null && vm.publishers().length > 0) {
      for (var k = 0; k < vm.publishers().length; k++) {
        if (vm.publishers()[k].AccessCodes() !== null && vm.publishers()[k].AccessCodes().length > 0) {
          for (var r = 0; r < vm.publishers()[k].AccessCodes().length; r++) {
            if (vm.publishers()[k].AccessCodes()[r].HasAccess() && vm.publishers()[k].AccessCodes()[r].Sources !== null) {
              if (vm.publishers()[k].AccessCodes()[r].Sources[0].PreviousLicense > 0) {
                if (!(regex.test(vm.publishers()[k].AccessCodes()[r].Sources[0].License()) && parseInt(vm.publishers()[k].AccessCodes()[r].Sources[0].License()) >= 0)) {
                  isValid = false;
                  break;
                }
              } else {
                if (!(regex.test(vm.publishers()[k].AccessCodes()[r].Sources[0].License()) && parseInt(vm.publishers()[k].AccessCodes()[r].Sources[0].License()) > 0)) {
                  isValid = false;
                  break;
                }
              }
            }
          }
        }
      }
      if (!isValid) {
        showErrorMessage(window.licenseValueMessage);
        $("html, body").animate({ scrollTop: 0 }, 1000);
        return;
      }
    }
    var form = $("#frmLightBox");
    $("#errorActionMessageBar").hide();
    $("#successActionMessageBar").hide();
    if (!form.valid()) {
      $(".validation-summary-errors").show();
      return;
    }
    displayLoader();
    $.ajax({
      type: "POST",
      url: window.saveAccessCodesUrl,
      cache: false,
      data: addRequestVerificationToken({ saveRequestViewModel: saveAccessRightRequestViewModel }),
      dataType: "json",
        success: function (result) {
            if (result.Status.toLowerCase() === "success") {
                if (result.FrontEndActionMessageViewModel !== null) {
                    $(".accordion-title,.accordion-container").removeClass("active");
                    ko.utils.arrayForEach(accessRightVM.publishers(),
                        function(item) {
                            item.AccessCodes([]);
                        });
                    showSuccessMessage(result.FrontEndActionMessageViewModel.Message);
                    if (result.FrontEndErrorActionMessageViewModel !== null) {
                        $("#errorActionMessageBar").show();
                        $("#errorActionMessageBar").find("span")
                            .html(result.FrontEndErrorActionMessageViewModel.Message);
                    }
                    $("html, body").animate({ scrollTop: 0 }, 1000);
                    $(".isbn-textbox").val("");
                }
            } else {
                if (result.FrontEndActionMessageViewModel !== null) {
                    $("#errorActionMessageBar").show();
                    $("#errorActionMessageBar").find("span").html(result.FrontEndActionMessageViewModel.Message);
                }
                $("html, body").animate({ scrollTop: 0 }, 1000);
            }
      },
      complete: function () {
        hideLoader();
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  isExtendLicense: function (data) {
    if (typeof data !== "undefined" && data !== null) {
      var extendLicense = data.ExtendLicense && parseInt(data.License()) > 0 && parseInt(data.PreviousLicense) > 0;
      data.IsExtendLicense(extendLicense);
      return extendLicense;
    }
    return false;
  },
  closePopupWindow: function () {
    $(".popup").hide();
    $("#fade").hide();
  },
  licenseKeyPressValidation: function (data, e) {
      return (e.keyCode >= 48 && e.keyCode <= 57) || (e.keyCode >= 96 && e.keyCode <= 105);
  }
};

$("#frmdigibiebAccessImport").submit(function (e) {
  e.preventDefault();

  if ($("#digibieb-file").val() === "") {
    showErrorMessage(emptyFile);
  } else {
    $(".accordion-title,.accordion-container").removeClass("active");
    ko.utils.arrayForEach(accessRightVM.publishers(), function (item) {
      item.AccessCodes([]);
    });
    var formData = new FormData($(this)[0]);
    $.ajax({
      url: this.action,
      type: this.method,
      data: formData,
      headers: {
        'RequestVerificationToken': $("#antiForgeryToken").val()
      },
      cache: false,
      contentType: false,
      processData: false,
      beforeSend: function () {
        displayLoader();
      },
      success: function (data) {
        if (data.Success) {
          if (data.FrontEndActionMessageViewModel !== null) {
            showSuccessMessage(data.FrontEndActionMessageViewModel.Message);
          }
        } else {
          if (data.FrontEndActionMessageViewModel !== null) {
            showErrorMessage(data.FrontEndActionMessageViewModel.Message);
          }
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      },
      complete: function () {
        hideLoader();
      }
    });
  }
});

ko.applyBindings(accessRightVM);

var resourceFilePlaceholder = {
  isbnNumbers: "@isbn_No@"
};

function getStatus(status) {
  var temp = ko.isObservable(status) ? status() : status;
  var companyStatus = "";
  if (temp == window.noAccessCode) {
    companyStatus = window.noAccessCodeText;
  } else if (temp == window.allAccessCode) {
    companyStatus = window.allAccessCodeText;
  } else if (temp == window.partialAccessCode) {
    companyStatus = window.partialAccessCodeText;
  }
  return companyStatus;
}

function Publisher(name, accessCount, subSiteCount, accessStatus, bookContract) {
  this.Name = name;
  this.AccessStatus = ko.observable(accessStatus);
  this.SearchText = ko.observable("");
  this.AllAccess = ko.observable(false);
  this.AllExcluded = ko.observable(false);
  this.AccessCount = accessCount;
  this.SubSiteCount = subSiteCount;
  this.AccessCodes = ko.observableArray([]);
  this.SearchText = ko.observable("");
  this.BookContract = new BookContract(bookContract);
  }

function BookContract(bookContract) {
    if (bookContract != null) {
        this.StartDate = bookContract.StartDate !== null ? getDate(bookContract.StartDate) : '';
        this.EndDate = bookContract.EndDate !== null ? getDate(bookContract.EndDate) : '';
        this.License = bookContract.License;
        this.IsApply = true;
    } else {this.License = '1';}
}

function AccessCode(id, code, hasAccess, isExcluded, subSites, sources, title, addedFrom, isCollectionCode) {
  this.Id = id;
  this.Code = code;
  this.HasAccess = ko.observable(hasAccess);
  this.IsExcluded = ko.observable(isExcluded);
  this.SubSites = subSites;
  this.Sources = sources;
  this.Title = title;
  this.AddedFrom = addedFrom;
  this.IsCollectionCode = isCollectionCode;
}

function SubSite(id, hasAccess, isExclude, subSiteCode, isChecked) {
  this.Id = id;
  this.HasAccess = hasAccess;
  this.IsExclude = isExclude;
  this.SubSiteCode = subSiteCode;
  this.IsChecked = ko.observable(isChecked);
}

function Source(name, displayCode, isActive, license, isbn, title, price, bookprice, extendLicense, sourceId, isExcluded) {
  this.Name = name;
  this.DisplayCode = displayCode;
  this.IsActive = ko.observable(isActive);
  this.License = ko.observable(0);
  this.Isbn = isbn;
  this.SourceTitle = title;
  this.Price = price;
  this.BookPrice = bookprice;
  this.ExtendLicense = extendLicense;
  this.IsExtendLicense = ko.observable(false);
  this.PreviousLicense = license;
  this.SourceId = sourceId;
  this.IsExcluded = ko.observable(isExcluded);

}

function loadPublishers() {
    
  if (window.accessCodePublishers !== "") {
    var vm = accessRightVM;
    var tempPublishers = JSON.parse(window.accessCodePublishers);
    if (tempPublishers) {
        var arr = [];
        for (var i = 0, len = tempPublishers.length; i < len; i++) {
            arr.push(new Publisher(tempPublishers[i].Name, tempPublishers[i].AccessCount, tempPublishers[i].SubSiteCount, tempPublishers[i].AccessStatus, tempPublishers[i].BookContract));
        }
      vm.publishers(arr);
    }
  }
}

function siteAccessChecked(accessCodeItem, subSiteItem) {
  var isAccess = false;
  if ((accessCodeItem.HasAccess && subSiteItem.HasAccess) || (accessCodeItem.IsExcluded && subSiteItem.IsExclude)) {
    isAccess = true;
  }
  return isAccess;
}

function bookPrice(price) {
  if (!isNaN(parseFloat(price)) && parseFloat(price) > 0) {
    return parseFloat(price);
  }
  return 0.0;
}

function applyBookContract(bookContract, index) {
    checkApplyBookContract(bookContract, $("#apply-checkbox_" + index).prop("checked"), index);
}

function onClicked(index, publisher, event) {
    checkApplyBookContract(publisher.BookContract, $(event.target).prop("checked"), index);
    return true;
}

function checkApplyBookContract(bookContract, checked, index) {
    if (!bookContract.IsApply) {
        bookContract.StartDate = '';
        bookContract.EndDate = '';
        bookContract.License = '1';
    }
    if (!checked) {
        $("#library-credit_" + index).show();
        $("#start-date_" + index).attr("disabled", "disabled");
        $("#end-date_" + index).attr("disabled", "disabled");
        $("#license-text_" + index).attr("disabled", "disabled");
        $("#start-date_" + index).val('');
        $("#end-date_" + index).val('');
        $("#license-text_" + index).val('1');
        $("#start-date_" + index).attr("style", "background:#EBEBE4");
        $("#end-date_" + index).attr("style", "background:#EBEBE4");
        $("#license-text_" + index).attr("style", "background:#EBEBE4");
    } else {
        $("#library-credit_" + index).hide();
        $("#start-date_" + index).attr("disabled", false);
        $("#end-date_" + index).attr("disabled", false);
        $("#license-text_" + index).attr("disabled", false);
        $("#start-date_" + index).attr("style", "background:#e7e7e7");
        $("#end-date_" + index).attr("style", "background:#e7e7e7");
        $("#license-text_" + index).attr("style", "background:#e7e7e7");
    }
}

function update(publisherItem, action, mode, accessCodeItem, event) {
  var tog = $(event.target).prop("checked");
  if (action.toLowerCase() === "all") {
    var pub = accessCodeItem;
    if (mode.toLowerCase() === "access") {
      if (pub.AccessCodes().length > 0) {
        ko.utils.arrayForEach(pub.AccessCodes(), function (item) {
          ko.utils.arrayForEach(item.Sources, function(sourceItem) {
            tog ? sourceItem.License(1) : sourceItem.License(0);
          });
          item.HasAccess(tog);
          if (item.IsExcluded()) {
            item.IsExcluded(false);
          }
        });
      }
      pub.AllAccess(tog);
      tog ? pub.AccessStatus(window.allAccessCode) : pub.AccessStatus(window.noAccessCode);
    }
    if (mode.toLowerCase() === 'exclude') {
      if (pub.AccessCodes().length > 0) {
        ko.utils.arrayForEach(pub.AccessCodes(), function (item) {
          if (!item.HasAccess()) {
            item.IsExcluded(tog);
          }
        });
      }
    }
  } else {
    var len = publisherItem.AccessCodes().length;
    var totCheck = getCount(publisherItem, mode);
    if (mode.toLowerCase() === "access") {
      publisherItem.AllAccess((totCheck === len));
      if (accessCodeItem.IsExcluded()) {
        accessCodeItem.IsExcluded(false);
        for (var j = 0, sLen = accessCodeItem.SubSites.length; j < sLen; j++) {
          accessCodeItem.SubSites[j].IsChecked(false);
        }
      }
      if (totCheck === len) {
        publisherItem.AccessStatus(window.allAccessCode);
      } else if (totCheck > 0) {
        publisherItem.AccessStatus(window.partialAccessCode);
      } else {
        publisherItem.AccessStatus(window.noAccessCode);
      }
    }
    if (mode.toLowerCase() === 'exclude') {
      for (var k = 0, subsiteLen = accessCodeItem.SubSites.length; k < subsiteLen; k++) {
        accessCodeItem.SubSites[k].IsChecked(true);
      }
      publisherItem.AllExcluded((totCheck === len));
      accessCodeItem.IsExcluded(tog);
    }
    if (action.toLowerCase() === "single") {
      if (accessCodeItem.Sources !== null) {
        tog ? accessCodeItem.Sources[0].License(1) : accessCodeItem.Sources[0].License(0);
        accessCodeItem.Sources[0].IsExtendLicense(accessCodeItem.Sources[0].ExtendLicense && parseInt(accessCodeItem.Sources[0].License()) > 0 && parseInt(accessCodeItem.Sources[0].PreviousLicense) > 0);
      }
    }
  }
  return true;
}

function bindTitle(source) {
  var title = "";
  if (source !== null && source !== undefined) {
    if (source.length == 1) {
      title = getTitle(source[0].Name, source[0].DisplayCode);
    } else {
      for (var i = 0, len = source.length; i < len; i++) {
        var t = getTitle(source[i].Name, source[i].DisplayCode);

        if (t !== "") {
          if (title === "") {
            title = t;
          } else {
            title = title + "," + t;
          }
        }
      }
    }
  }
  return title;
}

function trimText(value) {
  var temp = ko.isObservable(value) ? value() : value;
  var textMaxLength = window.accessRightTextMaxLength;
  if (typeof textMaxLength !== "number") {
    textMaxLength = 100;
  }
  if (temp !== "undefined" && temp.length > textMaxLength) {
    return temp.substring(0, (textMaxLength - 1)) + " [...] ";
  }
  return temp;
}

function getTitle(name, displayCode) {
  var title = "";
    if (name !== null && displayCode !== null ) {
      if (name.toLowerCase() !== displayCode.toLowerCase()) {
      title = displayCode + " - " + name;
    } else {
      title = displayCode;
    }
  } else if (name === null && displayCode !== null) {
    title = displayCode;
  } else if (name !== null && displayCode === null) {
    title = name;
  }
  return title;
}

function getCount(publisherItem, mode) {
  var count = 0;
  for (var i = 0, len = publisherItem.AccessCodes().length; i < len; i++) {
    var obj = publisherItem.AccessCodes()[i];
    if (mode.toLowerCase() === "access") {
      if (obj.HasAccess()) {
        count++;
      }
    }
    if (mode.toLowerCase() === 'exclude') {
      if (obj.IsExcluded()) {
        count++;
      }
    }
  }
  return count;
}

function bindAccessCode(result, vm, index) {
  var arr = [];
  var vmObj = vm.publishers()[index];
  var hasAccessCount = 0;
  var isExcludedCount = 0;
  for (var i = 0, len = result.length; i < len; i++) {
    if (result[i].Sources !== null) {
      var subSite = [];
      var sources = [];
      var t = bindTitle(result[i].Sources);
      for (var j = 0, sLen = result[i].SubSites.length; j < sLen; j++) {
        var obj = result[i].SubSites[j];
        subSite.push(new SubSite(obj.SubSiteId, obj.HasAccess, obj.IsExclude, obj.SubSiteCode, siteAccessChecked(result[i], obj)));
      }
      if (subSite.length > 0) {
        subSite.sort(sort_by("SubSiteCode", false, function (a) { return ko.isObservable(a) ? a().toUpperCase() : a.toUpperCase(); }));
      }
      if (result[i].HasAccess) {
        hasAccessCount = hasAccessCount + 1;
      }
      if (result[i].IsExcluded) {
        isExcludedCount = isExcludedCount + 1;
      }
      for (var src = 0, srcLen = result[i].Sources.length; src < srcLen; src++) {
        var srcItem = result[i].Sources[src];
          sources.push(new Source(srcItem.Name, srcItem.DisplayCode, srcItem.IsActive, srcItem.License, srcItem.Isbn, t, srcItem.Price, srcItem.BookPrice, srcItem.ExtendLicense, srcItem.SourceId));
      }
      arr.push(new AccessCode(result[i].Id, result[i].Code, result[i].HasAccess, result[i].IsExcluded, subSite, sources, t, result[i].AddedFrom, result[i].IsCollectionCode));
    }

  }
  if (arr.length > 0) {
    vmObj.AllAccess(hasAccessCount === arr.length);
    vmObj.AllExcluded(isExcludedCount === arr.length);
    vmObj.AccessCodes(arr);
  } else {
    $("#divSearchMessage").show();
    vmObj.AccessCodes(arr);
  }
}

var sort_by = function (field, reverse, primer) {
  var key = primer ? function (x) { return primer(x[field]); } : function (x) { return x[field]; };
  reverse = !reverse ? 1 : -1;
  return function (a, b) {
    a = key(a);
    b = key(b);
    return reverse * ((a > b) - (b > a));
  };
};

function Search(result, item) {
  var find = null;
  for (var i = 0; i < result.length; i++) {
    if (result[i].Isbn === item) {
      find = result[i];
      break;
    }
  }
  return find;
}

function getDate(date) {
    var contractDate = new Date(date);
    var mm = contractDate.getMonth() + 1;
    var dd = contractDate.getDate();
    var customDate = (dd <= 9 ? 0 + '' + dd : dd) + '-' + (mm <= 9 ? 0 + '' + mm : mm) + '-' + contractDate.getFullYear();
    return customDate.substring(0, 10);
}

function isNumberKey(evt) {
    var charCode = (evt.which) ? evt.which : evt.keyCode;
    return !(charCode > 31 && (charCode < 48 || charCode > 57));
}

function openLibraryCreditLightBox(publisher) {
    openLightBox("divLibraryCredit", 1000, window.loadLibraryCreditUrl, "", addRequestVerificationToken(JSON.stringify({ publisher: publisher.Name })));
}

function openLibraryBookAccessCollectionLightBox(publisher) {
  openLightBox("divLibraryBookCollectionAccess", 0, window.loadLibraryBookAccessCollectionUrl, "", addRequestVerificationToken(JSON.stringify({ publisher: publisher.Name })));
}

function importOptionChange() {
    if ($("#importOption").val() == "") {
        $("#import").hide();
    } else {
        $("#import").show();
    }
}

function searchOnISBNKeyPress(e) {
  if (e.keyCode == 13) {
    performSearchOnISBN();
    e.preventDefault();
  }
}

function performSearchOnISBN() {
  var isbn = $(".isbn-textbox").val();
  var vm = accessRightVM;
  if (isbn !== "") {
    displayLoader();
  $.ajax({
    type: "GET",
    url: window.getPublisherByIsbnUrl,
    cache: false,
    data: { isbnNumber: isbn },
    success: function (result) {
      if (result.Data !== null && result.Data !== "" && result.Message == null) {
        var i;
        $.each(vm.publishers(),
          function (index, data) {
            if (data.Name === result.Data) {
              i = index;
            }
          })
        vm.searchByIsbn(result.Data, i, isbn);
      } else if (result.Message !== null) {
        displayValidationSummary(result.Message);
        $(".isbnsearch").children().removeClass("active");
        $(".validation-summary-errors").show();
        ko.utils.arrayForEach(accessRightVM.publishers(), function (item) {
          item.AccessCodes([]);
        });
        hideLoader();
      }
    },
    error: function (xhr, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
      hideLoader();
    }
  });
  } else {
    $(".isbnsearch").children().removeClass("active");
    ko.utils.arrayForEach(accessRightVM.publishers(), function (item) {
      item.AccessCodes([]);
    });
  }
}

function getLicenseValue(source) {
  return source.License() > 0 ? source.License() : source.PreviousLicense;
}