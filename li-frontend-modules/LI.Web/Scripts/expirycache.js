

$(function () {
  $(".rbComp").change(function () {
    if ($('#rbAllComp').is(":checked")) {
      $("#txtcomp").attr("readonly", "readonly");
      $('#txtcomp').val(null);
    }
    else {
      $("#txtcomp").removeAttr("readonly");
    }
  });

  $(".rbCompAf").change(function () {
    if ($('#rbAllCompAf').is(":checked")) {
      $("#txtcompAf").attr("readonly", "readonly");
      $('#txtcompAf').val(null);
    }
    else {
      $("#txtcompAf").removeAttr("readonly");
    }
  });

  $(".companyRadioButton").change(function() {
      if ($('#allCompanyRadioButton').is(":checked")) {
          $("#txtcompany").attr("readonly", "readonly");
          $('#txtcompany').val(null);
      } else {
          $("#txtcompany").removeAttr("readonly");
      }
  });

  $("#btnCustomCache").click(function () {
    hideActionMessage();
    var form = $('#ClearCustomCache');
    var selectedCustomCache = [];
    var selectedItems = $("input[data-custom-cache='chkCC']:checked");
    if (selectedItems.length > 0) {
      selectedItems.each(function (key, value) {
        if (value != null) {
          selectedCustomCache.push({ key: value.value, value: true });
        }
      });
      $.ajax({
        type: 'POST',
        cache: false,
        url: form[0].action,
        data: addRequestVerificationToken({ CustomCache: selectedCustomCache }),
        dataType: 'json',
        success: function (result) {
          if (result.success) {
            displayActionMessage(result.response);
          }
        },
        error: function (xhr, textStatus, errorThrown) {
          showAjaxRequestFailMessage(xhr, errorThrown);
        }
      });
      $('#ClearCustomCache')[0].reset();
    }
  });
  
  $("#btnKnowHowConfig").click(function () {
    handleKnowHowConfigButtonClick();
    return false;
  });
  
  $("#btnAccessCodeFilter").click(function () {
    handleAccessCodeFilterButtonClick();
    return false;
  });

  $("#btnExcludedPublicSourceFilter").click(function () {
    handleExcludedPublicSourceFilterButtonClick();
    return false;
  });
});

function addRequestVerificationToken(data) {
  data.__RequestVerificationToken = $('input[name=__RequestVerificationToken]').val();
  return data;
}

function  hideActionMessage() {
  $("#action-message-bar").hide();
  $("#errormsg").hide();
}

function displayActionMessage(message) {
  $("#action-message-bar").show();
  $("#actionMessage").text(message);
}

function displayValidationSummaryErroeMessage() {
  $("#errormsg").show();
  $('#errormsg').prepend($(".validation-summary-errors"));
}

function handleKnowHowConfigButtonClick() {
  var isAllCompany = true;
  var companyId = null;
  hideActionMessage();
  $(".validation-summary-errors").remove();
  $('#txtcomp').removeClass("input-validation-error");
  if ($('#rbSingleComp').is(":checked")) {
    isAllCompany = false;
    if ($('#txtcomp').val() == "") {
      $('#txtcomp').addClass("input-validation-error");
      displayActionMessage(window.expiryCacheCompanyIdRequiredMessage);
      return;
    }
    else {
      companyId = $('#txtcomp').val();
    }
  }
  var form = $('#ClearAccessCodeConfig');
  if (!form.valid()) {
    displayValidationSummaryErroeMessage();
    return;
  }
  $.ajax({
    type: 'POST',
    cache: false,
    url: form[0].action,
    data: addRequestVerificationToken({ isAllCompany: isAllCompany, companyId: companyId }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        displayActionMessage(result.response);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function handleAccessCodeFilterButtonClick() {
  var isAllCompany = true;
  var companyId = null;
  hideActionMessage();
  $('#txtcompAf').removeClass("input-validation-error");
  $(".validation-summary-errors").remove();
  if ($('#rbSingleCompAf').is(":checked")) {
    isAllCompany = false;
    if ($('#txtcompAf').val() == "") {
      $('#txtcompAf').addClass("input-validation-error");
      displayActionMessage(window.expiryCacheCompanyIdRequiredMessage);
      return;
    } else {
      companyId = $('#txtcompAf').val();
    }
  }
  var form = $('#ClearAccessCodeFilter');
  if (!form.valid()) {
    displayValidationSummaryErroeMessage();
    return;
  }
  $.ajax({
    type: 'POST',
    cache: false,
    url: form[0].action,
    data: addRequestVerificationToken({ isAllCompany: isAllCompany, companyId: companyId }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        displayActionMessage(result.response);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}
function handleExcludedPublicSourceFilterButtonClick() {
  var isAllCompany = true;
  var companyId = null;
  hideActionMessage();
  $('#txtcompany').removeClass("input-validation-error");
  $(".validation-summary-errors").remove();
  if ($('#singleCompanyRadioButton').is(":checked")) {
    isAllCompany = false;
    if ($('#txtcompany').val() == "") {
      $('#txtcompany').addClass("input-validation-error");
      displayActionMessage(window.expiryCacheCompanyIdRequiredMessage);
      return;
    } else {
      companyId = $('#txtcompany').val();
    }
  }
  var form = $('#ClearExcludedPublicSourceAccessFilter');
  if (!form.valid()) {
    displayValidationSummaryErroeMessage();
    return;
  }
  $.ajax({
    type: 'POST',
    cache: false,
    url: form[0].action,
    data: addRequestVerificationToken({ isAllCompany: isAllCompany, companyId: companyId }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        displayActionMessage(result.response);
      }
    },
    error: function (xhr, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

