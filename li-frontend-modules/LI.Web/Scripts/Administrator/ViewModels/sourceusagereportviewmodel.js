var getPublishersUrl = "";
var getPublicationTitlesUrl = "";
var multipleSelectOfCompanyElement = "";
var multipleSelectOfCustomerSegmentElement = "";
var multipleSelectOfPublisherElement = "";
var multipleSelectOfPublicationTitles = "";
var multipleUniqueUsersSelectOfCustomerSubsegmentElement = "";
var getReportDataUrl = "";
var reportType = { CurrentPeriod: "", PreviousYear: ""}
var reportTitle = { CurrentPeriod: "", PreviousYear: "", SourceSearch: "", UniqueUser: "" };
var emptyDateMessage = "";
var noDataFoundForReport = "";
var invalidDateMessage = "";
var invalidStartAndEndDatePeriod = "";
var maximumDateMessage = "";
var totalSourceUsageChartTitle = "";
var multipleUniqueUsersSelectOfPublisherElement = "";
var multipleUniqueUsersSelectOfPublicationTitles = "";
var uniqueUserChartTitle = "";
var multipleSelectOfCustomerSubsegmentElement = "";
var isLiAdmin = false;
var isFromSalesReportPage;
var salesReportPublisherName = [];
var getTotalUsagesPerSegmentReportUrl = "";
var totalUsageSegmentChartText = "";
var multipleSelectOfAccountManagerElement = "";
var customerSegment = "";
var uniqueUsersSubSite = "#SubSiteId";
var uniqueUsersApplication = "#ApplicationId";
var multipleUniqueUsersSelectOfCompanyElement = "";
var multipleUniqueUsersSelectOfCustomerSegmentElement = "";
var uniqueUsersStartDate = "#startingDate";
var uniqueUsersEndDate = "#endingDate";
var startDate = "#startingDate, #unique-users-startingDate";
var endDate = "#endingDate, #unique-users-endingDate";
var multipleSelectOfEmailDomainsElement = "";
var multipleUniqueUsersSelectOfEmailDomainsElement = "";
var isAllowEmailDomain = false;
var sendReportDataUrl = "";
var sendEmailMessage = "";
var totalUsageReportChart;
var uniqueUserFilterReportChart;
var totalUsagePerSegmentReportChart;
var sourceUsageReportSegmentSectionHeader = "";
var multipleSelectOfSourceTypeElement = "";
var multipleUniqueUsersSelectOfSourceTypeElement = "";

$(function () {
  ko.applyBindings(sourceUsageReportViewModel);
});

var sourceUsageReportViewModel = {
  availablePublications: ko.observableArray([]),
  availablePublicationsUniqueUsers: ko.observableArray([]),
  availablePublishers: ko.observableArray([]),
  availablePublishersForUniqueUsers: ko.observableArray([]),
  showReport: ko.observable(false),
  isDisplayTotalSourceMessage: ko.observable(false),
  isDisplayTotalUsagesPerSegmentMessage: ko.observable(false),
  isDisplayUniqueUsersMessage: ko.observable(false),
  isShowUniqueUsersReport: ko.observable(false),
  actionMessage: ko.observable(""),
  actionMessageForUniqueUsers: ko.observable(""),
  isShowTotalUsagesPerSegmentReport: ko.observable(false),
  actionMessageForTotalUsagesPerSegmentReport: ko.observable("")
};

function onCompanyChange() {
  $("#select-multiple-customer-segment-ids, #select-multiple-customer-sub-segment-ids").prop("disabled", !($(multipleSelectOfCompanyElement).val() === "" || $(multipleSelectOfCompanyElement).val() === null));
  if (!isFromSalesReportPage) {
    getPublishers();
    getPublishersForUniqueUsers();
  } else {
    getPublications();
    getPublicationsForUniqueUsers();
    $("#select-multiple-account-managers").prop("disabled", !($(multipleSelectOfCompanyElement).val() === "" || $(multipleSelectOfCompanyElement).val() === null));
  }
}

function onCustomerSegmentChange() {
  $("#select-multiple-company-ids, #select-multiple-customer-sub-segment-ids").prop("disabled", !($(multipleSelectOfCustomerSegmentElement).val() === "" || $(multipleSelectOfCustomerSegmentElement).val() === null));
  if (isFromSalesReportPage) {
    $("#select-multiple-account-managers").prop("disabled", !($(multipleSelectOfCustomerSegmentElement).val() === "" || $(multipleSelectOfCustomerSegmentElement).val() === null));
  }
}


function onCustomerSubSegmentChange() {
  $("#select-multiple-customer-segment-ids, #select-multiple-company-ids").prop("disabled", !($(multipleSelectOfCustomerSubsegmentElement).val() === "" || $(multipleSelectOfCustomerSubsegmentElement).val() === null));
  if (isFromSalesReportPage) {
    $("#select-multiple-account-managers").prop("disabled", !($(multipleSelectOfCustomerSubsegmentElement).val() === "" || $(multipleSelectOfCustomerSubsegmentElement).val() === null));
  }
}

function onCompanyChangeForUniqueUsers() {
  $("#unique-users-select-multiple-customer-segment-ids, #unique-users-select-multiple-customer-sub-segment-ids").prop("disabled", !($(multipleUniqueUsersSelectOfCompanyElement).val() === "" || $(multipleUniqueUsersSelectOfCompanyElement).val() === null));
  getPublishersForUniqueUsers();
}

function onCustomerSegmentChangeForUniqueUsers() {
  $("#unique-users-select-multiple-company-ids, #unique-users-select-multiple-customer-sub-segment-ids").prop("disabled", !($(multipleUniqueUsersSelectOfCustomerSegmentElement).val() === "" || $(multipleUniqueUsersSelectOfCustomerSegmentElement).val() === null));
}

function onCustomerSubSegmentChangeForUniqueUsers() {
  $("#unique-users-select-multiple-customer-segment-ids, #unique-users-select-multiple-company-ids").prop("disabled", !($(multipleUniqueUsersSelectOfCustomerSubsegmentElement).val() === "" || $(multipleUniqueUsersSelectOfCustomerSubsegmentElement).val() === null));
}

function onAccountManagerChange() {
  if (isFromSalesReportPage) {
    $("#select-multiple-customer-segment-ids, #select-multiple-company-ids, #select-multiple-customer-sub-segment-ids").prop("disabled",$("#select-multiple-account-managers").val() !== null);
  }
}

function onOtherChange() {
  $("#select-multiple-publications").prop("disabled", $("#select-multiple-others").val() !== null);
  if ($("#select-multiple-others").val() === null) {
    $("#select-multiple-publications").prop("disabled", $("#select-multiple-publishers").val() === null);
  }
}

function onOtherForUniqueUsers() {
  $("#unique-users-select-multiple-publications").prop("disabled", $("#unique-users-select-multiple-others").val() !== null);
  if ($("#unique-users-select-multiple-others").val() === null) {
    $("#unique-users-select-multiple-publications").prop("disabled", $("#unique-users-select-multiple-publishers").val() === null);
  }
}

function onPublicationChange() {
  $("#select-multiple-others").prop("disabled", $("#select-multiple-publications").val() !== null);
}

function onPublicationChangeForUniqueUsers() {
  $("#unique-users-select-multiple-others").prop("disabled", $("#unique-users-select-multiple-publications").val() !== null);
}

function onPublisherChange() {
  getPublications();
}

function onPublisherChangeForUniqueUsers() {
  getPublicationsForUniqueUsers();
}

function getPublishers() {
  var dataHoldingElement = $("#publisher-data");
  showDataLoading(dataHoldingElement);
  ajaxRequest("post", getPublishersUrl, JSON.stringify($(multipleSelectOfCompanyElement).val()))
    .done(function (publishers) {
      if (typeof publishers === "object" && publishers !== null && publishers.length > 0) {
        sourceUsageReportViewModel.availablePublishers(publishers);
        hideDataLoading(dataHoldingElement);
      } else {
        resetPublisherMultipleSelectOption();
      }
    })
    .fail(function (xhr) {
      showAjaxRequestFailMessage(xhr);
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      $(multipleSelectOfPublisherElement).select2({ placeholder: window.allPlaceholderText });
      getPublications();
    });
}

function getPublishersForUniqueUsers() {
  var dataHoldingElement = $("#unique-users-publisher-data");
  showDataLoading(dataHoldingElement);
  ajaxRequest("post", getPublishersUrl, JSON.stringify($(multipleUniqueUsersSelectOfCompanyElement).val()))
    .done(function (publishers) {
      if (typeof publishers === "object" && publishers !== null && publishers.length > 0) {
        sourceUsageReportViewModel.availablePublishersForUniqueUsers(publishers);
        hideDataLoading(dataHoldingElement);
      } else {
        resetPublisherMultipleSelectOptionForUniqueUsers();
      }
    })
    .fail(function (xhr) {
      showAjaxRequestFailMessage(xhr);
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      $(multipleUniqueUsersSelectOfPublisherElement).select2({ placeholder: window.allPlaceholderText });
      getPublicationsForUniqueUsers();
    });
}

function resetPublisherMultipleSelectOption() {
  hideDataLoading($(multipleSelectOfPublisherElement).parent());
  sourceUsageReportViewModel.availablePublishers([]);
  $(multipleSelectOfPublisherElement).prop("disabled", true);
}

function resetPublisherMultipleSelectOptionForUniqueUsers() {
  hideDataLoading($(multipleUniqueUsersSelectOfPublisherElement).parent());
  sourceUsageReportViewModel.availablePublishersForUniqueUsers([]);
  $(multipleUniqueUsersSelectOfPublisherElement).prop("disabled", true);
}

function getPublications() {
  var publishers;
  if (isFromSalesReportPage) {
    publishers = salesReportPublisherName;
  } else {
    publishers = $(multipleSelectOfPublisherElement).val();
  }
  var request = {
    companyIds: $(multipleSelectOfCompanyElement).val(),
    publishers: publishers,
    isFromSalesReportPage : isFromSalesReportPage
  }
  if (request.publishers !== null && request.publishers.length > 0) {
    var dataHoldingElement = $("#publication-data");
    var otherFilters = $("#select-multiple-others").val();
    showDataLoading(dataHoldingElement);
    ajaxRequest("post", getPublicationTitlesUrl, JSON.stringify(request))
      .done(function (publicationTitles) {
        if (typeof publicationTitles === "object" && publicationTitles !== null && publicationTitles.length > 0 && otherFilters == null) {
          sourceUsageReportViewModel.availablePublications(publicationTitles);
          hideDataLoading(dataHoldingElement);
        } else {
          if (!isFromSalesReportPage) {
            resetPublicationTitleMultipleSelectOption();
          } else {
            hideDataLoading($(multipleSelectOfPublicationTitles).parent());
          }
        }
      })
      .fail(function (xhr) {
        showAjaxRequestFailMessage(xhr);
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        $(multipleSelectOfPublicationTitles).select2({ placeholder: window.allPlaceholderText });
      });
  } else {
    resetPublicationTitleMultipleSelectOption();
  }
}

function getPublicationsForUniqueUsers() {
  var publishers;
  var uniqueUserOtherFilters = $("#unique-users-select-multiple-others").val();
  if (isFromSalesReportPage) {
    publishers = salesReportPublisherName;
  } else {
    publishers = $(multipleUniqueUsersSelectOfPublisherElement).val();
  }
  var request = {
    companyIds: $(multipleSelectOfCompanyElement).val(),
    publishers: publishers,
    isFromSalesReportPage: isFromSalesReportPage
  }
  if (request.publishers !== null && request.publishers.length > 0) {
    var dataHoldingElement = $("#unique-users-publication-data");
    showDataLoading(dataHoldingElement);
    ajaxRequest("post", getPublicationTitlesUrl, JSON.stringify(request))
      .done(function (publicationTitles) {
        if (typeof publicationTitles === "object" && publicationTitles !== null && publicationTitles.length > 0 && uniqueUserOtherFilters == null) {
          sourceUsageReportViewModel.availablePublicationsUniqueUsers(publicationTitles);
          hideDataLoading(dataHoldingElement);
        } else {
          if (!isFromSalesReportPage) {
            resetPublicationTitleMultipleSelectOptionForUniqueUsers();
          } else {
            hideDataLoading($(multipleUniqueUsersSelectOfPublicationTitles).parent());
          }
        }
      })
      .fail(function (xhr) {
        showAjaxRequestFailMessage(xhr);
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        $(multipleUniqueUsersSelectOfPublicationTitles).select2({ placeholder: window.allPlaceholderText });
      });
  } else {
    resetPublicationTitleMultipleSelectOptionForUniqueUsers();
  }
}

function resetPublicationTitleMultipleSelectOption() {
  hideDataLoading($(multipleSelectOfPublicationTitles).parent());
  sourceUsageReportViewModel.availablePublications([]);
  $(multipleSelectOfPublicationTitles).prop("disabled", true);
}

function resetPublicationTitleMultipleSelectOptionForUniqueUsers() {
  hideDataLoading($(multipleUniqueUsersSelectOfPublicationTitles).parent());
  sourceUsageReportViewModel.availablePublicationsUniqueUsers([]);
  $(multipleUniqueUsersSelectOfPublicationTitles).prop("disabled", true);
}

function getSelectedReportType() {
  var selectedReportType = $("input[name='report-option']:checked").val();
  if (selectedReportType !== reportType.CurrentPeriod && selectedReportType !== reportType.PreviousYear) {
    $("#current-period").prop("checked", true);
    selectedReportType = reportType.CurrentPeriod;
  }
  return selectedReportType;
}

function getSelectedReportTypeForUniqueUsers() {
  var selectedReportType = $("input[name='unique-users-report-option']:checked").val();
  if (selectedReportType !== reportType.CurrentPeriod && selectedReportType !== reportType.PreviousYear) {
    $("#current-period").prop("checked", true);
    selectedReportType = reportType.CurrentPeriod;
  }
  return selectedReportType;
}

function sendReport() {
  sourceUsageReportViewModel.isDisplayTotalSourceMessage(false);
  sourceUsageReportViewModel.actionMessage("");
  if (validateData($("#startingDate").val(), $("#endingDate").val())) {
    var sourceUsageReportRequest = getReportRequest();
    displayLoader();
    ajaxRequest("POST", sendReportDataUrl, JSON.stringify({ request: sourceUsageReportRequest }))
      .done(function(response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success) {
            showSuccessMessage(window.sendEmailMessage);
            window.scrollTo(0, 0);
            hideLoader();
          } else if (!response.Success && response.Message == null) {
            sourceUsageReportViewModel.isDisplayTotalSourceMessage(true);
            sourceUsageReportViewModel.actionMessage(noDataFoundForReport);
          } else {
            sourceUsageReportViewModel.isDisplayTotalSourceMessage(true);
            sourceUsageReportViewModel.actionMessage(response.Message);
          }
        }
      })
      .fail(function (xhr) {
        sourceUsageReportViewModel.isDisplayTotalSourceMessage(true);
        sourceUsageReportViewModel.actionMessage(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function() {
        hideLoader();
      });
  }
}

function showReport() {
  sourceUsageReportViewModel.showReport(false);
  sourceUsageReportViewModel.isDisplayTotalSourceMessage(false);
  sourceUsageReportViewModel.actionMessage("");
  if (validateData($("#startingDate").val(),$("#endingDate").val())) {
    var vm = sourceUsageReportViewModel;
    var sourceUsageReportRequest = getReportRequest();
    displayLoader();
    ajaxRequest("POST", getReportDataUrl, JSON.stringify({ request: sourceUsageReportRequest }))
      .done(function(response) {
        if (typeof response === "object" && response !== null) {
          if(response.Success && response.Data != null && response.Data.Years != null && response.Data.Years.length > 0)
          {
            vm.showReport(true);
            $("#source-usage-chart-containers").html("");
            var mainChartData = getBaseChartObject(response.Data.Charts, totalSourceUsageChartTitle);
            if (sourceUsageReportRequest.ReportOption === reportType.CurrentPeriod) {
              totalUsageReportChart=loadChartData(response.Data, mainChartData, reportTitle.SourceSearch, "source-usage-chart-containers");
            } else if (sourceUsageReportRequest.ReportOption === reportType.PreviousYear) {
              totalUsageReportChart=loadPreviousYearChartData(response.Data, mainChartData, reportTitle.CurrentPeriod, reportTitle.PreviousYear, "source-usage-chart-containers");
            }
            $("#print-total-usage-filter").removeAttr("disabled").removeClass("reports-button-disabled");
            $("#email-total-usage-filter").removeAttr("disabled").removeClass("reports-button-disabled");
          }
          else if (!response.Success && response.Data == null && response.Message == null) {
            $("#print-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            $("#email-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            vm.isDisplayTotalSourceMessage(true);
            vm.actionMessage(noDataFoundForReport);
          }
          else if (!response.Success && response.Message !== null && response.Message !== "") {
            $("#print-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            $("#email-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            vm.isDisplayTotalSourceMessage(true);
            vm.actionMessage(response.Message);
          }
        }
      })
      .fail(function (xhr) {
        $("#print-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        $("#email-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        vm.showReport(false);
        vm.isDisplayTotalSourceMessage(true);
        vm.actionMessage(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function() {
        hideLoader();
      });
  }
  else {
    $("#print-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
    $("#email-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
  }
}

function showUniqueUsersReport() {
  sourceUsageReportViewModel.isShowUniqueUsersReport(false);
  sourceUsageReportViewModel.isDisplayUniqueUsersMessage(false);
  sourceUsageReportViewModel.actionMessageForUniqueUsers("");
  if (validateDataForUniqueUsersChart($(uniqueUsersStartDate).val(), $(uniqueUsersEndDate).val())) {
      var vm = sourceUsageReportViewModel;
      var sourceUsageReportRequest = getReportRequestForUniqueUsers();
      displayLoader();
      ajaxRequest("POST", getReportDataUrl, JSON.stringify({ request: sourceUsageReportRequest }))
        .done(function (response) {
          if (typeof response === "object" && response !== null) {
            if (response.Success && response.Data != null && response.Data.Years != null && response.Data.Years.length > 0) {
              vm.isShowUniqueUsersReport(true);
              $("#unique-users-chart-containers").html("");
              var mainChartData = getBaseChartObject(response.Data.UniqueUsers, uniqueUserChartTitle);
              if (sourceUsageReportRequest.ReportOption === reportType.CurrentPeriod) {
                uniqueUserFilterReportChart=loadChartData(response.Data, mainChartData, reportTitle.UniqueUser, "unique-users-chart-containers");
              } else if (sourceUsageReportRequest.ReportOption === reportType.PreviousYear) {
                uniqueUserFilterReportChart=loadPreviousYearChartData(response.Data, mainChartData, reportTitle.CurrentPeriod, reportTitle.PreviousYear, "unique-users-chart-containers");
              }
              $("#print-unique-users-filter").removeAttr("disabled").removeClass("reports-button-disabled");
              $("#email-unique-users-filter").removeAttr("disabled").removeClass("reports-button-disabled");
            }
            else if (!response.Success && response.Data == null && response.Message == null) {
              $("#print-unique-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
              $("#email-unique-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
              vm.isDisplayUniqueUsersMessage(true);
              vm.actionMessageForUniqueUsers(noDataFoundForReport);
            }
            else if (!response.Success && response.Message !== null && response.Message !== "") {
              $("#print-unique-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
              $("#email-unique-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
              vm.isDisplayUniqueUsersMessage(true);
              vm.actionMessageForUniqueUsers(response.Message);
            }
          }
        })
        .fail(function (xhr) {
          $("#print-unique-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          $("#email-unique-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          vm.isShowUniqueUsersReport(false);
          vm.isDisplayUniqueUsersMessage(true);
          vm.actionMessageForUniqueUsers(getApplicationErrorMessage(xhr));
          sessionTimeOutErrorHandler(xhr);
        })
        .complete(function () {
          hideLoader();
        });
  }
  else {
    $("#print-unique-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
    $("#email-unique-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
  }
  }

function sendUniqueUsersReport() {
  sourceUsageReportViewModel.isDisplayUniqueUsersMessage(false);
  sourceUsageReportViewModel.actionMessageForUniqueUsers("");
  if (validateDataForUniqueUsersChart($(uniqueUsersStartDate).val(), $(uniqueUsersEndDate).val())) {
    var sourceUsageReportRequest = getReportRequestForUniqueUsers();
    displayLoader();
    ajaxRequest("POST", sendReportDataUrl, JSON.stringify({ request: sourceUsageReportRequest }))
      .done(function(response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success) {
            showSuccessMessage(window.sendEmailMessage);
            window.scrollTo(0, 0);
            hideLoader();
          } else if (!response.Success && response.Message == null) {
            sourceUsageReportViewModel.isDisplayUniqueUsersMessage(true);
            sourceUsageReportViewModel.actionMessageForUniqueUsers(noDataFoundForReport);
          } else {
            sourceUsageReportViewModel.isDisplayUniqueUsersMessage(true);
            sourceUsageReportViewModel.actionMessageForUniqueUsers(response.Message);
          }
        }
      })
      .fail(function (xhr) {
        sourceUsageReportViewModel.isDisplayUniqueUsersMessage(true);
        sourceUsageReportViewModel.actionMessageForUniqueUsers(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function() {
        hideLoader();
      });
  }
}

function showTotalUsagePerSegmentReportData() {
  sourceUsageReportViewModel.isShowTotalUsagesPerSegmentReport(false);
  sourceUsageReportViewModel.isDisplayTotalUsagesPerSegmentMessage(false);
  sourceUsageReportViewModel.actionMessageForTotalUsagesPerSegmentReport("");
  if (validateDataForTotalUsagePerSegmentChart($("#startingDate").val(), $("#endingDate").val())) {
    var vm = sourceUsageReportViewModel;
    var sourceUsageReportRequest = getReportRequestForTotalUsagesPerSegment();
    displayLoader();
    ajaxRequest("POST", getTotalUsagesPerSegmentReportUrl, JSON.stringify({ request: sourceUsageReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success && response.Data != null && response.Data.length > 0) {
            $("#total-usage-segment-filter-container").html("");
            vm.isShowTotalUsagesPerSegmentReport(true);
            var mainChartData = { getChartData: [], MinRange: 0, EnableScrollBar: false, EnableZoom: false, Min: 0, XAxisRangeStart: "", XAxisRange: null, LabelY: 20, TitleX: sourceUsageReportSegmentSectionHeader };
            var width = getSize();
            for (var k = 0; k < response.Data.length; k++) {
              if (response.Data[k].Count === "0.0" || response.Data[k].Key === "0.0") {
                mainChartData.getChartData.push({ id: response.Data[k].Key.toLowerCase(), parent: response.Data[k].ParentKey.toLowerCase(), name: customerSegment });
              } else {
                mainChartData.getChartData.push({ id: response.Data[k].Key.toLowerCase(), value: response.Data[k].Count, parent: response.Data[k].ParentKey.toLowerCase(), name: response.Data[k].Name });
              }
            }
            loadTotalUsagesPerSegmentChartData(mainChartData, width);
            $("#print-total-usage-segment-filters").removeAttr("disabled").removeClass("reports-button-disabled");
            $("#total-usage-segment-filter").addClass("reports-chart");
          }
          else if (!response.Success && response.Data == null && response.Message == null) {
            $("#print-total-usage-segment-filters").attr("disabled", "disabled").addClass("reports-button-disabled");
            vm.isDisplayTotalUsagesPerSegmentMessage(true);
            vm.actionMessageForTotalUsagesPerSegmentReport(noDataFoundForReport);
          }
          else if (!response.Success && response.Message !== null && response.Message !== "") {
            $("#print-total-usage-segment-filters").attr("disabled", "disabled").addClass("reports-button-disabled");
            vm.isDisplayTotalUsagesPerSegmentMessage(true);
            vm.actionMessageForTotalUsagesPerSegmentReport(response.Message);
          }
        }
      })
      .fail(function (xhr) {
        vm.isShowTotalUsagesPerSegmentReport(false);
        vm.isDisplayTotalUsagesPerSegmentMessage(true);
        vm.actionMessageForTotalUsagesPerSegmentReport(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  }
}

function doTotalUsageReportPrint() {
  if (totalUsageReportChart != null) {
    totalUsageReportChart.print();
  }
  return false;
}

function doUniqueUsersReportPrint() {
  if (uniqueUserFilterReportChart != null) {
    uniqueUserFilterReportChart.print();
  }
  return false;
}

function doTotalUsagePerSegmentReportPrint() {
  if (totalUsagePerSegmentReportChart != null) {
    totalUsagePerSegmentReportChart.print();
  }
  return false;
}

function getReportRequest() {
  return {
    SubSiteId: parseInt($("#SubSiteId").val()),
    ApplicationId: $("#ApplicationId").val(),
    CompanyIds: $("#select-multiple-company-ids").val(),
    CustomerSegmentUnitIds: $("#select-multiple-customer-segment-ids").val(),
    CustomerSegmentIds: $("#select-multiple-customer-sub-segment-ids").val(),
    AccountManagers: isFromSalesReportPage == true ? $("#select-multiple-account-managers").val() : [],
    OtherFilters: $("#select-multiple-others").val(),
    StartDate: toDate($("#startingDate").val()),
    EndDate: toDate($("#endingDate").val()),
    ReportPeriod: $("#report-period").val(),
    Publishers: $("#select-multiple-publishers").val(),
    PublicationTitles: $("#select-multiple-publications").val(),
    ReportOption: getSelectedReportType(),
    IsFromSalesReportPage: isFromSalesReportPage,
    EmailDomains: isAllowEmailDomain == true ? getEmailDomains(multipleSelectOfEmailDomainsElement) : [],
    SourceTypes: $(multipleSelectOfSourceTypeElement).val() === null ? [] : $(multipleSelectOfSourceTypeElement).val(),
    SalesReportPageHashCode: $('#SalesReportPageHashCode').val()
  };
}

function getReportRequestForUniqueUsers() {
  var sourceTypes = $(multipleUniqueUsersSelectOfSourceTypeElement).val() === null ? [] : $(multipleUniqueUsersSelectOfSourceTypeElement).val();
  if (isFromSalesReportPage) {
    sourceTypes = $(multipleSelectOfSourceTypeElement).val() === null ? [] : $(multipleSelectOfSourceTypeElement).val()
  }
  return {
    SubSiteId: parseInt($(uniqueUsersSubSite).val()),
    ApplicationId: $(uniqueUsersApplication).val(),
    CompanyIds: $(multipleUniqueUsersSelectOfCompanyElement).val(),
    CustomerSegmentUnitIds: $(multipleUniqueUsersSelectOfCustomerSegmentElement).val(),
    CustomerSegmentIds: $(multipleUniqueUsersSelectOfCustomerSubsegmentElement).val(),
    AccountManagers: isFromSalesReportPage == true ? $("#select-multiple-account-managers").val() : [],
    OtherFilters: $("#unique-users-select-multiple-others").val(),
    StartDate: toDate($(uniqueUsersStartDate).val()),
    EndDate: toDate($(uniqueUsersEndDate).val()),
    ReportPeriod: $("#unique-users-report-period").val(),
    Publishers: $("#unique-users-select-multiple-publishers").val(),
    PublicationTitles: $("#unique-users-select-multiple-publications").val(),
    ReportOption: getSelectedReportTypeForUniqueUsers(),
    IsApplyUniqueUser: true,
    IsFromSalesReportPage: isFromSalesReportPage,
    EmailDomains: isAllowEmailDomain == true ? getEmailDomains(multipleUniqueUsersSelectOfEmailDomainsElement) : [],
    SourceTypes: sourceTypes,
    SalesReportPageHashCode: $('#SalesReportPageHashCode').val()
  };
}

function getReportRequestForTotalUsagesPerSegment() {
  var sourceTypes = [];
  if (isFromSalesReportPage) {
    sourceTypes = $(multipleSelectOfSourceTypeElement).val() === null ? [] : $(multipleSelectOfSourceTypeElement).val()
  }
  return {
    SubSiteId: parseInt($("#SubSiteId").val()),
    ApplicationId: $("#ApplicationId").val(),
    CompanyIds: $("#select-multiple-company-ids").val(),
    Publisher: $("#Publisher").val(),
    StartDate: toDate($("#startingDate").val()),
    EndDate: toDate($("#endingDate").val()),
    IsFromSalesReportPage: isFromSalesReportPage,
    AccountManagers: isFromSalesReportPage == true ? $("#select-multiple-account-managers").val() : [],
    SourceTypes: sourceTypes
  };
}

function datePickerBinding() {
  $(startDate).attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: "dd-mm-yy",
    maxDate: new Date(),
    onClose: function () {
      $(this).blur();
    }
  });

  $(endDate).attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: "dd-mm-yy",
    maxDate: new Date(),
    onClose: function () {
      $(this).blur();
    }
  });
}

function validateData(startDate, endDate) {
  var isValidDateInputs = true;
  var validateMessage = validateInputDate(startDate, endDate, isLiAdmin);
  if (!isEmpty(validateMessage)) {
    sourceUsageReportViewModel.actionMessage(validateMessage);
    sourceUsageReportViewModel.isDisplayTotalSourceMessage(true);
    isValidDateInputs = false;
  }
  return isValidDateInputs;
}

function validateDataForUniqueUsersChart(startDate, endDate) {
  var isValidDateInputs = true;
  var validateMessage = validateInputDate(startDate, endDate, isLiAdmin);
  if (!isEmpty(validateMessage)) {
    sourceUsageReportViewModel.actionMessageForUniqueUsers(validateMessage);
    sourceUsageReportViewModel.isDisplayUniqueUsersMessage(true);
    isValidDateInputs = false;
  }
  return isValidDateInputs;
}

function validateDataForTotalUsagePerSegmentChart(startDate, endDate) {
  var isValidDateInputs = true;
  var validateMessage = validateInputDate(startDate, endDate, isLiAdmin);
  if (!isEmpty(validateMessage)) {
    sourceUsageReportViewModel.isDisplayTotalUsagesPerSegmentMessage(true);
    sourceUsageReportViewModel.actionMessageForTotalUsagesPerSegmentReport(validateMessage);
    isValidDateInputs = false;
  }
  return isValidDateInputs;
}

function loadTotalUsagesPerSegmentChartData(chartData, width) {

  totalUsagePerSegmentReportChart = new Highcharts.Chart({
    chart: {
      renderTo: "total-usage-segment-filter-container",
      scrollablePlotArea: {
        minWidth: 700
      },
      events: {
        beforePrint: function () {
          this.chartWidth = 700;
        }
      },
      width: width,
      height: '40%'
    },
    title: {
      text: chartData.TitleX,
      style: {
        color: 'black',
        fontSize: '16px',
        fontWeight: 'bold'
      }
    },
    subtitle: {
      text: '',
      style: {
        color: 'black'
      }
    },
    labels: {
      style: {
        color: '#6e6e70'
      }
    },
    legend: {
      backgroundColor: '#E0E0E8',
      itemStyle: {
        fontWeight: 'bold',
        fontSize: '13px'
      }
    },
    xAxis: {
      labels: {
        style: {
          color: '#6e6e70'
        }
      }
    },
    yAxis: {
      labels: {
        style: {
          color: '#6e6e70'
        }
      }
    },
    plotOptions: {
      series: {
        shadow: false
      },
      candlestick: {
        lineColor: '#404048'
      },
      map: {
        shadow: false
      }
    },
    navigator: {
      xAxis: {
        gridLineColor: '#D0D0D8'
      }
    },
    rangeSelector: {
      buttonTheme: {
        fill: 'white',
        stroke: '#C0C0C8',
        'stroke-width': 1,
        states: {
          select: {
            fill: '#D0D0D8'
          }
        }
      }
    },
    scrollbar: {
      trackBorderColor: '#C0C0C8'
    },
    series: [
      {
        type: "sunburst",
        data: chartData.getChartData,
        allowDrillToNode: true,
        cursor: 'pointer',
        dataLabels: {
          format: '{point.name}',
          filter: {
            property: 'innerArcLength',
            operator: '>',
            value: 16
          },
          rotationMode: 'circular'
        },
        levels: [
          {
            level: 1,
            levelIsConstant: false,
            dataLabels: {
              rotationMode: 'parallel',
              filter: {
                property: 'outerArcLength',
                operator: '>',
                value: 64
              }
            }
          }, {
            level: 2,
            colorByPoint: true
          }
          , {
            level: 3,
            colorByPoint: true,
            colorVariation: {
              key: 'brightness',
              to: -0.5
            }
          }, {
            level: 4,
            colorByPoint: true,
            colorVariation: {
              key: 'brightness',
              to: -0.5
            }
          }
        ]
      }
    ],
    tooltip: {
      headerFormat: "",
      formatter: function () {
        return totalUsageSegmentChartText.replace("{point.name}", this.key).replace("{point.value}", formatNumber(this.point.value));
      }
    },
    exporting: {
      buttons: {
        contextButton:
        {
          enabled: false
        }
      }
    }
  });
}