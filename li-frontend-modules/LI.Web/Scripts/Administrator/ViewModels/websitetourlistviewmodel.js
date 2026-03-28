var previousButtonText = "Previous";
var nextButtonText = "Next";
var pageSize = 20;
var emptyTitleMessage = "";
var emptyStartDateMessage = "";

$(function () {
  ko.applyBindings(websitetourListVM);
  openWebsiteTourListPanel();
});

var websitetourListVM = {
  websiteTourRequest: new WebsiteTourRequestParameter(0),
  websiteTourList: ko.observableArray([]),
  totalResult: ko.observable(0),
  currentPageIndex: ko.observable(1),
  loadWebsiteTour: function () {
    displayLoader();
    var vm = websitetourListVM;
    hideValidationSummary();
    function onSuccess(result) {
      if (result != null && result.WebsiteTours != null && result.TotalResult > 0) {
        vm.websiteTourList(result.WebsiteTours);
        vm.totalResult(result.TotalResult);
        if (vm.currentPageIndex() == 1) {
          initPaging();
          $("#paging-area").show();
        }
      } else {
        displayValidationSummary(window.noWebsiteFound);
        vm.websiteTourList([]);
        $("#paging-area").hide();
      }
      hideLoader();
    }
    function onFailed(xhr) {
      $("#top-content,#page-content").show();
      hideValidationSummary();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }

    vm.websiteTourRequest.StartOffset = (vm.currentPageIndex() - 1) * pageSize;
    return ajaxRequest("post", window.getWebsiteTourListUrl, addRequestVerificationToken(ko.toJSON({ startOffset: vm.websiteTourRequest.StartOffset })))
        .done(onSuccess)
        .fail(onFailed);
  },
  editWebsiteTour: function (websiteTour) {
    var websiteToursSettingViewModel = {
      Id: websiteTour.Id,
      Code: websiteTour.Code,
      Category: websiteTour.Category,
      Title: websiteTour.Title,
      Description: websiteTour.Description,
      IsNewFeature: websiteTour.IsNewFeature,
      AutoTrigger: websiteTour.AutoTrigger,
      IsEnabled: websiteTour.IsEnabled,
      StartDate: websiteTour.StartDate,
      SortingPriority: websiteTour.SortingPriority
    };
    displayLoader();
    openLightBox("light-box-websiteTour", 0, window.loadEditWebsiteToursUrl, null, JSON.stringify({ websiteToursSettingViewModel: websiteToursSettingViewModel }));
  },
  getStatus: function (isEnabled) {
    return isEnabled === true ? window.websiteTourEnabledYes : window.websiteTourEnabledNo;
  }
};

function saveWebsiteTour() {
  var form = $("#frmLightBoxWebsiteTour");
  var editWebsiteTourUrl = form[0].action;
  $("#startingdate").removeClass("input-validation-error");
  $("#errorActionMessageBar").hide();
  $(".validation-summary-errors").show();
  if ($("#startingdate").val() === "") {
    $("#startingdate").addClass("input-validation-error");
    $("#errorActionMessageBar").show();
    $("#errorActionMessageBar").find("span").text(window.emptyStartDateMessage);
    $(".validation-summary-errors").hide();
  }
  else {
    var websiteToursSettingViewModel = {};
    var inputs = form.serializeArray();
    $.each(inputs, function (i, input) {
      if (input.name.toLowerCase() === "startingdate") {
        websiteToursSettingViewModel["StartDate"] = toDate(input.value);
      } else {
        websiteToursSettingViewModel[input.name] = input.value;
      }
    });
    if (form.valid()) {
      displayLoader();
      $.ajax({
        type: "POST",
        url: editWebsiteTourUrl,
        cache: false,
        data: addRequestVerificationToken({ websiteToursSettingViewModel: websiteToursSettingViewModel }),
        headers: { "RequestVerificationToken": $("#antiForgeryToken").val() },
        dataType: "json",
        success: function (result) {
          hideLoader();
          if (result.success) {
            closeAllLightBox();
            websitetourListVM.loadWebsiteTour();
          } else {
            showErrorMessage(result.response.FrontEndActionMessageViewModel.Message);
          }
        },
        error: function (xhr, textStatus, errorThrown) {
          hideLoader();
          showAjaxRequestFailMessage(xhr, errorThrown);
        }
      });
    } else {
      $(".validation-summary-errors").show();
    }
  }
  return false;
}

function openWebsiteTourListPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}

function WebsiteTourRequestParameter(startOffset) {
  this.StartOffset = startOffset;
}

function initPaging() {
  $("#paging-area").pagination({
    items: websitetourListVM.totalResult(),
    itemsOnPage: pageSize,
    cssStyle: "paging-light-theme",
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    currentPage: websitetourListVM.currentPageIndex(),
    onPageClick: function (pageNumber) {
      websitetourListVM.currentPageIndex(pageNumber);
      websitetourListVM.loadWebsiteTour();
    }
  });
}

function toDate(date) {
  var d = new Date(date.split("-").reverse().join("/"));
  if (d.getFullYear() < 1995) {
    d = new Date($("#sDate").val().split("-").reverse().join("/"));
  }
  var dd = d.getDate();
  dd = dd < 10 ? "0" + dd : dd;
  var mm = d.getMonth() + 1;
  mm = mm < 10 ? "0" + mm : mm;
  var yy = d.getFullYear();
  var convertDate = yy + "-" + mm + "-" + dd + " " + toTime();
  return (convertDate);
}

function toTime() {
  var aDate = new Date();
  var h = aDate.getHours();
  var m = aDate.getMinutes();
  var s = aDate.getSeconds();
  if (h < 10) h = "0" + h;
  if (m < 10) m = "0" + m;
  if (s < 10) s = "0" + s;
  return h + ":" + m + ":" + s;
}