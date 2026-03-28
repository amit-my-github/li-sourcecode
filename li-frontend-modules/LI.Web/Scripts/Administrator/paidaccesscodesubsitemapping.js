var autoCompleteListServiceUrl = "";
var urlPath = window.location.pathname;
var publisherFilterOption = "";
var titleFilterOption = "";
var accessCodeFilterOption = "";
var singleSelection = "";
var allSelection = "";
var allSubSiteSelection = "";
var accessRightTextMaxLength = 0;
var paidAccessCodeSubSiteMappingPartialAccess = "";
var paidAccessCodeSubSiteMappingFullAccess = "";
var paidAccessCodeSubSiteMappingNoAccess = "";
var paidAccessCodeSubSiteMappingNotAssigned = "";
var saveUrl = "";
var filterOption = "";
var filterText = "";
var successMessage = "";
var successResponse = "";
var noUpdateFoundResponse = "";
var noUpdateFoundMessage = "";
var noAccessCodeAssignMessage = "";

function filterOptionChange() {
  clearActionMessages();
  hideValidationSummary();
  var objtxtPublisherAutoComplete = $("#txtPublisherAutoComplete");
  filterOption = $("#defaultFilterOption").val();
  objtxtPublisherAutoComplete.val("");
  if (objtxtPublisherAutoComplete.length > 0) {
    autoCompletePubliserList($("#defaultFilterOption").val());
  }
}

function autoCompletePubliserList(selectedFilter) {
  var options;
  var isAllowEmptySearch = false;
  if (selectedFilter === window.publisherFilterOption) {
    isAllowEmptySearch = true;
    $("#auto-complete-label").show();
  } else {
    $("#auto-complete-label").hide();
  }

  jQuery(function () {
    options = {
      serviceUrl: window.autoCompleteListServiceUrl,
      deferRequestBy: 5, minChars: 2,
      triggerSelectOnValidInput: false,
      isAllowEmptySearch: isAllowEmptySearch,
      autoSelectFirst: true,
      params: { filterOption: selectedFilter },
      onSelect: function () {
      }
    };
    $("#txtPublisherAutoComplete").autocomplete(options);
  });
}

function Publisher(publisherId, publisherName, accessCodeDetails) {
  this.PublisherId = publisherId;
  this.PublisherName = publisherName === null ? window.paidAccessCodeSubSiteMappingNotAssigned : publisherName;
  var arr = [];
  for (var i = 0, len = accessCodeDetails.length; i < len; i++) {
    arr.push(new AccessCodeDetails(accessCodeDetails[i].Id, accessCodeDetails[i].Code, accessCodeDetails[i].Title, accessCodeDetails[i].SubSites));
  }
  this.accessCodeDetails = ko.observableArray(arr);
  var count = 0;
  for (var j = 0, lenaccessCodeDetails = this.accessCodeDetails().length; j < lenaccessCodeDetails; j++) {
    if (this.accessCodeDetails()[j].AllSubSiteMapped()) {
      count++;
    }
  }
  this.AllMapped = ko.observable(this.accessCodeDetails().length === count);
  this.Status = ko.observable("");
  if (count === this.accessCodeDetails().length) {
    this.Status(window.paidAccessCodeSubSiteMappingFullAccess);
  }
  else if (count > 0) {
    this.Status(window.paidAccessCodeSubSiteMappingPartialAccess);
  } else {
    var countSubSiteMapper = 0;
    for (var iaccesscode = 0, lenaccesscode = this.accessCodeDetails().length; iaccesscode < lenaccesscode; iaccesscode++) {
      if (this.accessCodeDetails()[iaccesscode].subSiteMapper().length > 0) {
        for (var jsubsitemapper = 0, lensubsitemapper = this.accessCodeDetails()[iaccesscode].subSiteMapper().length; jsubsitemapper < lensubsitemapper; jsubsitemapper++) {
          if (this.accessCodeDetails()[iaccesscode].subSiteMapper()[jsubsitemapper].IsMapped()) {
            countSubSiteMapper++;
          }
        }
      }
    }
    if (countSubSiteMapper > 0) {
      this.Status(window.paidAccessCodeSubSiteMappingPartialAccess);
    } else {
      this.Status(window.paidAccessCodeSubSiteMappingNoAccess);
    }
  }
}

function AccessCodeDetails(id, code, title, subSites) {
  this.Id = id;
  this.Code = code;
  this.Title = title;
  var arr = [];
  var count = 0;
  for (var i = 0, len = subSites.length; i < len; i++) {
    arr.push(new SubSiteMapper(subSites[i].SubSiteCode, subSites[i].IsMapped, subSites[i].SubSiteId));
    if (subSites[i].IsMapped) {
      count++;
    }
  }
  this.subSiteMapper = ko.observableArray(arr);
  this.AllSubSiteMapped = ko.observable(subSites.length === count);
}

function SubSiteMapper(subSiteCode, isMapped, subSiteId) {
  this.SubSiteCode = subSiteCode;
  this.IsMapped = ko.observable(isMapped);
  this.SubSiteId = subSiteId;
  this.IsChanged = ko.observable(false);
}

var paidAccessCodeSubSiteMappingListVM = {
  paidAccessCodeSubSiteMapping: ko.observableArray([]),
  getPaidAccessCodeSubSiteMappingList: function () {
    clearActionMessages();
    var vm = paidAccessCodeSubSiteMappingListVM;
    hideValidationSummary();

    function onSuccess(result) {
      if (result != null) {
        if (result.response.length > 0) {
          var tempPaidAccessCodeSubSiteMappingListVm = result.response;
          if (tempPaidAccessCodeSubSiteMappingListVm) {
            var arr = [];
            for (var i = 0, len = tempPaidAccessCodeSubSiteMappingListVm.length; i < len; i++) {
              arr.push(new Publisher(tempPaidAccessCodeSubSiteMappingListVm[i].PublisherId, tempPaidAccessCodeSubSiteMappingListVm[i].PublisherName, tempPaidAccessCodeSubSiteMappingListVm[i].AccessCodeDetailViewModels));
            }
            vm.paidAccessCodeSubSiteMapping(arr);
          }
          $(".accordion-block .accordion-title a").click(function(e) {
            e.preventDefault();
            $(this).parent(".accordion-title").toggleClass("active");
            $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
          });
        }
        else {
          showErrorMessage(window.noAccessCodeAssignMessage);
          vm.paidAccessCodeSubSiteMapping([]);
        }
      } 
      hideLoader();
    }

    function onFailed(xhr) {
      $("#top-content").show();
      $("#page-content").show();
      hideValidationSummary();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }

    displayLoader();
    filterOption = $("#defaultFilterOption").val();
    filterText = $("#txtPublisherAutoComplete").val();
    ajaxRequest("get", urlPath + "/GetPaidAccessCodeSubSiteMappingData" + "?filterOption=" + filterOption + "&filterText=" + filterText)
      .done(onSuccess)
      .fail(onFailed);
  },
  save: function () {
    var accessCodeSubSiteMappingRequestDetailViewModels = [];
    var vm = paidAccessCodeSubSiteMappingListVM;
    var paidAccessCodeSubSiteMapping = vm.paidAccessCodeSubSiteMapping();
    if (paidAccessCodeSubSiteMapping.length > 0) {
      for (var i = 0, ilen = paidAccessCodeSubSiteMapping.length; i < ilen; i++) {
        if (paidAccessCodeSubSiteMapping[i].accessCodeDetails().length > 0) {
          for (var j = 0, jlen = paidAccessCodeSubSiteMapping[i].accessCodeDetails().length; j < jlen; j++) {
            if (paidAccessCodeSubSiteMapping[i].accessCodeDetails()[j].subSiteMapper().length > 0) {
              for (var k = 0, klen = paidAccessCodeSubSiteMapping[i].accessCodeDetails()[j].subSiteMapper().length; k < klen; k++) {
                if (paidAccessCodeSubSiteMapping[i].accessCodeDetails()[j].subSiteMapper()[k].IsChanged()) {
                  var accessCodeSubSiteMappingRequestDetailViewModel =
                  {
                    SubSiteId: paidAccessCodeSubSiteMapping[i].accessCodeDetails()[j].subSiteMapper()[k].SubSiteId,
                    AccessCodeId: paidAccessCodeSubSiteMapping[i].accessCodeDetails()[j].Id,
                    IsMapped: paidAccessCodeSubSiteMapping[i].accessCodeDetails()[j].subSiteMapper()[k].IsMapped()
                  };
                  accessCodeSubSiteMappingRequestDetailViewModels.push(accessCodeSubSiteMappingRequestDetailViewModel);
                }
              }
            }
          }
        }
      }
      var accessCodeSubSiteMappingRequestViewModel = {
        AccessCodeSubSiteMappingRequestDetailViewModels: accessCodeSubSiteMappingRequestDetailViewModels,
        filterOption: filterOption,
        filterText: filterText
      };
      displayLoader();
      $.ajax({
        type: "POST",
        url: window.saveUrl,
        cache: false,
        data: addRequestVerificationToken({ accessCodeSubSiteMappingRequestViewModel: accessCodeSubSiteMappingRequestViewModel }),
        dataType: "json",
        success: function (result) {
          hideLoader();
          $("html, body").animate({ scrollTop: 0 }, 1000);
          if (result === window.successResponse) {
            showSuccessMessage(window.successMessage);
          }
          else if (result === window.noUpdateFoundResponse) {
            showErrorMessage(window.noUpdateFoundMessage);
          }
           else {
            showErrorMessage(result);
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
};

ko.applyBindings(paidAccessCodeSubSiteMappingListVM);

function update(accessCodeDetailsItem, action, index, parentIndex, subSiteMapperItem, event) {
  var vm = paidAccessCodeSubSiteMappingListVM;
  var paidAccessCodeSubSiteMapping = vm.paidAccessCodeSubSiteMapping();
  var tog = $(event.target).prop("checked");
  if (action.toLowerCase() === "all") {
    if (subSiteMapperItem.PublisherId > 0) {
      if (subSiteMapperItem.accessCodeDetails().length > 0) {
        ko.utils.arrayForEach(subSiteMapperItem.accessCodeDetails(), function (item) {
          item.AllSubSiteMapped(tog);
          if (item.subSiteMapper().length > 0) {
            ko.utils.arrayForEach(item.subSiteMapper(), function (itemsubsitemapper) {
              itemsubsitemapper.IsMapped(tog);
              itemsubsitemapper.IsChanged(true);
            });
          }
        });
      }
    }
    if (tog) {
      accessCodeDetailsItem.paidAccessCodeSubSiteMapping()[index].Status(window.paidAccessCodeSubSiteMappingFullAccess);
    } else {
      accessCodeDetailsItem.paidAccessCodeSubSiteMapping()[index].Status(window.paidAccessCodeSubSiteMappingNoAccess);
    }
  } else if (action.toLowerCase() === "allsubsite") {
    if (subSiteMapperItem.subSiteMapper().length > 0) {
      ko.utils.arrayForEach(subSiteMapperItem.subSiteMapper(), function (item) {
        if (item.IsMapped() !== tog) {
          item.IsChanged(true);
        }
        item.IsMapped(tog);
      });
    }
    if (tog) {
      var allsubsiteAllMapped = true;
      for (var iallsubsite = 0, lenallsubsite = accessCodeDetailsItem.accessCodeDetails().length; iallsubsite < lenallsubsite; iallsubsite++) {
        if (!accessCodeDetailsItem.accessCodeDetails()[iallsubsite].AllSubSiteMapped()) {
          allsubsiteAllMapped = false;
          break;
        }
      }
      accessCodeDetailsItem.AllMapped(allsubsiteAllMapped);
    } else {
      accessCodeDetailsItem.AllMapped(false);
    }
    var allSubSiteSelectionCount = 0;
    for (var iallSubSiteSelection = 0, lenallSubSiteSelection = accessCodeDetailsItem.accessCodeDetails().length; iallSubSiteSelection < lenallSubSiteSelection; iallSubSiteSelection++) {
      if (accessCodeDetailsItem.accessCodeDetails()[iallSubSiteSelection].AllSubSiteMapped()) {
        allSubSiteSelectionCount++;
      }
    }
    if (allSubSiteSelectionCount === accessCodeDetailsItem.accessCodeDetails().length) {
      accessCodeDetailsItem.Status(window.paidAccessCodeSubSiteMappingFullAccess);
    }
    else if (allSubSiteSelectionCount > 0) {
      accessCodeDetailsItem.Status(window.paidAccessCodeSubSiteMappingPartialAccess);
    } else {
      accessCodeDetailsItem.Status(window.paidAccessCodeSubSiteMappingNoAccess);
    }
  }
  else {
    var len = accessCodeDetailsItem.subSiteMapper().length;
    var totCheck = getCount(accessCodeDetailsItem);
    accessCodeDetailsItem.AllSubSiteMapped(totCheck === len);
    subSiteMapperItem.IsChanged(true);
    if (tog) {
      var outerBreak = false;
      var singleSelectionAllMapped = true;
      if (paidAccessCodeSubSiteMapping.length > 0) {
        if (paidAccessCodeSubSiteMapping[parentIndex].accessCodeDetails().length > 0) {
          for (var isingleselection = 0, lensingleselection = paidAccessCodeSubSiteMapping[parentIndex].accessCodeDetails().length; isingleselection < lensingleselection; isingleselection++) {
            if (paidAccessCodeSubSiteMapping[parentIndex].accessCodeDetails()[isingleselection].subSiteMapper().length > 0) {
              for (var jsingleselection = 0, lenSubSiteMapper = paidAccessCodeSubSiteMapping[parentIndex].accessCodeDetails()[isingleselection].subSiteMapper().length; jsingleselection < lenSubSiteMapper; jsingleselection++) {
                if (paidAccessCodeSubSiteMapping[parentIndex].accessCodeDetails()[isingleselection].subSiteMapper()[jsingleselection].IsMapped() === false) {
                  outerBreak = true;
                  singleSelectionAllMapped = false;
                  break;
                }
              }
              if (outerBreak) break;
            }
          }
          paidAccessCodeSubSiteMapping[parentIndex].AllMapped(singleSelectionAllMapped);
        }
      }
    }
    else {
      paidAccessCodeSubSiteMapping[parentIndex].AllMapped(false);
    }
    var totalCount = 0;
    var count = 0;
    if (paidAccessCodeSubSiteMapping.length > 0) {
      if (paidAccessCodeSubSiteMapping[parentIndex].accessCodeDetails().length > 0) {
        for (var isingleselectionStatus = 0, lensingleselectionStatus = paidAccessCodeSubSiteMapping[parentIndex].accessCodeDetails().length; isingleselectionStatus < lensingleselectionStatus; isingleselectionStatus++) {
          if (paidAccessCodeSubSiteMapping[parentIndex].accessCodeDetails()[isingleselectionStatus].subSiteMapper().length > 0) {
            for (var jsingleselectionstatus = 0, lenSubSiteMapperstatus = paidAccessCodeSubSiteMapping[parentIndex].accessCodeDetails()[isingleselectionStatus].subSiteMapper().length; jsingleselectionstatus < lenSubSiteMapperstatus; jsingleselectionstatus++) {
              if (paidAccessCodeSubSiteMapping[parentIndex].accessCodeDetails()[isingleselectionStatus].subSiteMapper()[jsingleselectionstatus].IsMapped()) {
                count++;
              }
              totalCount++;
            }
          }
        }
      }
    }
    if (tog) {
      if (totalCount === count) {
        paidAccessCodeSubSiteMapping[parentIndex].Status(window.paidAccessCodeSubSiteMappingFullAccess);
      }
      else if (count > 0) {
        paidAccessCodeSubSiteMapping[parentIndex].Status(window.paidAccessCodeSubSiteMappingPartialAccess);
      } else {
        paidAccessCodeSubSiteMapping[parentIndex].Status(window.paidAccessCodeSubSiteMappingNoAccess);
      }
    } else {
      if (count > 0) {
        paidAccessCodeSubSiteMapping[parentIndex].Status(window.paidAccessCodeSubSiteMappingPartialAccess);
      } else {
        paidAccessCodeSubSiteMapping[parentIndex].Status(window.paidAccessCodeSubSiteMappingNoAccess);
      }
    }
  }
  return true;
}

function getCount(accessCodeDetailsItem) {
  var count = 0;
  for (var i = 0, len = accessCodeDetailsItem.subSiteMapper().length; i < len; i++) {
    var obj = accessCodeDetailsItem.subSiteMapper()[i];
    if (obj.IsMapped()) {
      count++;
    }
  }
  return count;
}

function trimText(value) {
  var textMaxLength = window.accessRightTextMaxLength;
  if (typeof textMaxLength !== "number") {
    textMaxLength = 100;
  }
  //ReSharper disable once QualifiedExpressionMaybeNull
  if (value !== null && value.length > textMaxLength) {
    return value.substring(0, textMaxLength - 1) + " [...] ";
  }
  return value;
}

function searchTextPaidAccessCodeSubSiteMappingKeyPress(e) {
  if (e.keyCode === 13) {
    paidAccessCodeSubSiteMappingListVM.getPaidAccessCodeSubSiteMappingList();
  }
}