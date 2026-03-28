var toastrTimeout = 7000;
$(function () {
  bindEvents();
});

function bindEvents() {

  $("#IsEmail").change(function () {
    if (this.checked) {
      $("#div-Email").show();
    } else {
      $("#div-Email").hide();
    }
  });

  $("#Frequency").change(function () {
    if ($(this).val() == "W") {
      $("#div-DropDownDays").show();
    } else {
      $("#div-DropDownDays").hide();
    }
  });

  $("#slide-toggle").click(function () {
    $(".uitgebreide").css('display', 'block');
    $("#slide-toggle").css('display', 'none');
    $("#IsAdvanceMode").val(true);
    $('#IsEmail').attr("checked", true);
    $("#div-Email").show();
    $("#Frequency").val('N');
  });
}

function saveAlertRequest(actionId) {
  var form = $("#frmLightBox");
  if (form.valid()) {
    var lightBoxObject = $('#lightboxSaveAlert');
    $(".validation-summary-errors").hide();
    var alertViewModel = {
      Name: '',
      Remarks: '',
      IsEmail: true,
      Frequency: '',
      Day: '',
      SearchInfo: new SearchInfo("", ""),
      IsAdvanceMode: false,
      Filters: [],
      Sort: ''
    };
    alertViewModel.Name = $('#txt-Name', lightBoxObject).val();
    alertViewModel.SearchInfo.SortBy = $('#library-sort-by').val();
    if (typeof window.navigation !== "undefined") {
      alertViewModel.SearchInfo.SearchText = window.navigation.sText;
      alertViewModel.Filters = JSON.parse(window.navigation.filters);
    }
    if (actionId === "btnOverrideNo" || actionId === "btnCancel") {
      $("#frmLightBox").submit(function (e) {
        e.preventDefault();
      });
      $("#div-SaveAlert").css('display', 'block');
      $("#div-ConfirmSaveDateFilterPopUp").css("display", "none");
      return;
    }
    else {
      if (actionId === 'btnEditAlert') {
        alertViewModel.IsEdit = true;
        alertViewModel.Id = $('#hdnAlertId').val();
      }
      if ($('#IsAdvanceMode').val() === 'true') {
        alertViewModel.IsAdvanceMode = true;
        alertViewModel.Remarks = $('#Remarks', lightBoxObject).val();
        if ($("#IsEmail").is(":checked")) {
          alertViewModel.IsEmail = true;
          alertViewModel.Frequency = $("#Frequency", lightBoxObject).find('option:selected').attr('value');
          if (alertViewModel.Frequency === 'W') {
            alertViewModel.Day = $("#Day", lightBoxObject).find('option:selected').attr('value');
          }
        } else {
          alertViewModel.IsEmail = false;
          alertViewModel.Frequency = "N";
        }
      } else {
        alertViewModel.Frequency = "N";
      }
      var isContainDateFilter = false;
      if (actionId !== "btnConfirmSaveDateFilter") {
        var dateFieldsArray = window.dateFields.split(",");
        if (alertViewModel.Filters.length > 0) {
          isContainDateFilter = isNavigationFiltersContainDateFilters(alertViewModel.Filters, dateFieldsArray);
        }
      }
      if (isContainDateFilter) {
        $("#div-SaveAlert").css("display", "none");
        $("#div-ConfirmSaveDateFilterPopUp").css("display", "block");
      } else {
        saveAlert(alertViewModel);
      }
    }
  } else {
    $(".message-bar").css('display', 'none');
    $(".validation-summary-errors").show();
    $('#errormessage').css('display', 'none');
  }
}

function SearchInfo(searchText, sortBy) {
  this.SearchText = searchText;
  this.SortBy = sortBy;
}

function saveAlert(alertViewModel) {
  $.ajax(
    {
      contentType: "application/json; charset=utf-8",
      type: "POST",
      cache: false,
      url: $("#frmLightBox")[0].action,
      data: JSON.stringify(alertViewModel),
      headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          switch (result.response.Response) {
            case "MAX_LIMIT_REACHED":
              if (alertViewModel.IsCallFromHomepage) {
                $(".message-bar").css('display', 'none');
              }
              customToastr.warning(result.response.FrontEndActionMessageViewModel.Message);
              break;
            case "SUCCESS":
              closeAllLightBox();
              customToastr.success(result.response.FrontEndActionMessageViewModel.Message, null,
                {
                  timeOut: toastrTimeout,
                  onclick: function () {
                    window.open(window.websiteBaseUrl + "administrator/libraryalert?sort=" + window.alertSortByDate, '_blank');
                  }
                });
              if (typeof libraryAlertsViewModel !== "undefined") {
                libraryAlertsViewModel.getDigibiebAlerts();
              }
          }
        } else {
          customToastr.error(result.response.FrontEndActionMessageViewModel.Message);
          $('#errormessage').css('display', 'none');
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });

}

function checkDateFilterExistence(filter, dateFieldsArray, isCheckWithColon) {
  var isContainDateFilter = false;
  for (var i = 0; i < dateFieldsArray.length; i++) {
    var dateField = dateFieldsArray[i] + ((isCheckWithColon != null && isCheckWithColon) ? ":" : "");
    if (filter.toLowerCase().indexOf(dateField.toLowerCase()) >= 0) {
      isContainDateFilter = true;
      break;
    }
  }
  return isContainDateFilter;
}

function isNavigationFiltersContainDateFilters(navigationFilters, dateFieldsArray) {
  var isContainDateFilter = false;
  if (dateFieldsArray) {
    $.each(navigationFilters, function (navigationFilterIndex, navigationFilterItem) {
      if (navigationFilterItem != null) {
        isContainDateFilter = checkDateFilterExistence(navigationFilterItem, dateFieldsArray, true);
        if (isContainDateFilter) {
          return false;
        }
      }
    });
  }
  return isContainDateFilter;
}