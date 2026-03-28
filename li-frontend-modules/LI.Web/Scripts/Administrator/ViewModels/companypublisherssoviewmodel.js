$(function () {
  ko.applyBindings(companyPublisherSsoDetailVM);
});
$('#back-company-publishersso').click(function () {
  window.location = window.redirectUrl;
});
var jwtbju = "";
function enabledisableSessionRequest(id) {
  var a = $(id).attr("id").split("_");
  if ($(id).is(":checked")) {
    $("#t_" + a[1]).prop('disabled', false);
    if ($("#btn_" + a[1]).attr("data-protocol") == window.samlProtocol) {
      $("#btn_" + a[1]).show();
      $("#link_" + a[1]).show();
    }
    else if ($("#btn_" + a[1]).attr("data-protocol") != window.samlProtocol) {
      $("#btn_" + a[1]).hide();
      $("#link_" + a[1]).hide();
    }
  } else {
    $("#t_" + a[1]).prop('disabled', true);
    $("#btn_" + a[1]).hide();
    $("#link_" + a[1]).hide();
    $("#t_" + a[1]).removeClass("input-validation-error");
  }
}
function validateSsoVariable() {
  var message = "";
  $('#company-publishersso-detail input[type=checkbox]:checked').each(function () {
    var chkid = $(this).attr('id').split("_");
    if ($("#t_" + chkid[1]).val().trim() != null && $("#t_" + chkid[1]).val().trim() != "") {
      if (inputValidation($("#t_" + chkid[1]).val())) {
        $("#t_" + chkid[1]).removeClass("input-validation-error");
        return true;
      } else {
        $("#t_" + chkid[1]).addClass("input-validation-error");
        message = window.invalidInputErrorMessage;
        showErrorMessage(message);
        $(window).scrollTop(0);
        return false;
      }
    } else {
      if ($("#c_" + chkid[1]).attr("data-isallowblank") == "True") {
        $("#t_" + chkid[1]).removeClass("input-validation-error");
        return true;
      } else {
        $("#t_" + chkid[1]).addClass("input-validation-error");
        message = window.errorMessage;
        showErrorMessage(message);
        $(window).scrollTop(0);
        return false;
      }
    }
  });
  return message == "";
}
var companyPublisherSsoDetailVM = {
  id: ko.observable(),
  ssoId: ko.observable(),
  isCompanyId: ko.observable(),
  SessionRequestVariable: ko.observable(),
  publisherSsoDetails: ko.observableArray([]),
  deletedSsoSaml: ko.observableArray([]),
  ssoSamlDetail: ko.observableArray([]),
  removePublisherSsoSaml: function (selectedItem) {
    if (IsValidDeleteSsoSamlId(selectedItem.Id)) {
      companyPublisherSsoDetailVM.deletedSsoSaml.push(selectedItem.Id);
    }
    companyPublisherSsoDetailVM.ssoSamlDetail.remove(function (item) {
      return item == selectedItem;
    });
  },
  savePublisherSsoSaml: function () {
    var paramName = $('#param-name');
    var paramValue = $('#param-value');
    var inputValidationError = "input-validation-error";
    paramName.removeClass(inputValidationError);
    paramValue.removeClass(inputValidationError);
    if (isPublisherSsoSamlParamNameAlreadyExist(paramName.val(), null)) {
      paramName.addClass(inputValidationError);
      $(".validation-summary-errors").show();
      displayValidationSummary(window.alreadyExists);
      return false;
    }
    if (paramName.val() == "" || paramName.val().trim() == "") {
      paramName.addClass(inputValidationError);
      paramValue.removeClass(inputValidationError);
      $(".validation-summary-errors").show();
      displayValidationSummary(window.samlParameterNameRequiredMessage);
      return false;
    }
    if (paramValue.val() == "" || paramValue.val().trim() == "") {
      paramValue.addClass(inputValidationError);
      paramName.removeClass(inputValidationError);
      $(".validation-summary-errors").show();
      displayValidationSummary(window.samlParameterValueRequiredMessage);
      return false;
    }
    if (inputValidation(paramName.val()) == false) {
      paramName.addClass(inputValidationError);
      paramValue.removeClass(inputValidationError);
      $(".validation-summary-errors").show();
      displayValidationSummary(window.invalidInputErrorMessage);
      return false;
    }
    if (inputValidation(paramValue.val()) == false) {
      paramName.removeClass(inputValidationError);
      paramValue.addClass(inputValidationError);
      $(".validation-summary-errors").show();
      displayValidationSummary(window.invalidInputErrorMessage);
      return false;
    }
    if (paramValue.val() != "") {
      $.ajax({
        type: 'POST',
        url: window.validateSamlUrl,
        cache: false,
        data: addRequestVerificationToken({ samlParameterValue: $('#param-value').val() }),
        dataType: 'json',
        success: function (response) {
          if (response) {
            addCompanyPublisherSsoSaml();
            paramName.removeClass(inputValidationError);
            paramValue.removeClass(inputValidationError);
            $(".validation-summary-errors").hide();
            paramName.val('');
            paramValue.val('');
            return true;
          }
          else {
            paramValue.addClass(inputValidationError);
            $(".validation-summary-errors").show();
            displayValidationSummary(window.samlParameterInvalidMessage);
            return false;
          }
        },
        error: function (xhr, textStatus, errorThrown) {
          showAjaxRequestFailMessage(xhr, errorThrown);
        }
      });
    }
    return false;
  }
};
function getParameterByName(name) {
  var match = RegExp('[?&]' + name + '=([^&]*)').exec(window.location.search);
  return match ? decodeURIComponent(match[1].replace(/\+/g, ' ')) : null;
}
function saveCompanyPublisherSso() {
  if (validateSsoVariable()) {
    addSsoVariableDetails();
    var ssoIdsToDelete = [];
    $('#company-publishersso-detail input:checkbox:not(:checked)').each(function () {
      var ids = $(this).attr('id').split("_");
      ssoIdsToDelete.push(ids[1]);
    });
    var savePublisherSsoViewModel = {
      SsoIdsToDelete: ssoIdsToDelete,
      PublisherSsoDetails: companyPublisherSsoDetailVM.publisherSsoDetails()
    };
    displayLoader();
    $.ajax({
      type: 'POST',
      url: window.saveCompanyPublisherSsoUrl,
      cache: false,
      data: addRequestVerificationToken({ savePublisherSsoRequest: savePublisherSsoViewModel }),
      dataType: 'json',
      success: function (response) {
        if (response == window.success) {
          var index = location.href.indexOf("?success=1");
          if (index > -1) {
            location.reload();
          } else {
            location.href = window.location + "?success=1";
          }
          $(window).scrollTop(0);
        } else if (response == window.invalid) {
          showErrorMessage(window.errorMessage);
          $(window).scrollTop(0);
        }
        else if (response == window.alreadyExist) {
          showErrorMessage(window.alreadyExistJwtMessage);
          $(window).scrollTop(0);
          }
        hideLoader();
        $(".validation-summary-errors").hide();
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
}

function addSsoVariableDetails() {
  companyPublisherSsoDetailVM.publisherSsoDetails([]);
  $('#company-publishersso-detail input[type=checkbox]:checked').each(function () {
    var a = $(this).attr('id').split("_");
    companyPublisherSsoDetailVM.publisherSsoDetails.push({ SsoId: a[1], SessionRequestVariable: $("#t_" + a[1]).val() });
  });
}
function inputValidation(inputValue) {
  var returnValue = true;
  if (inputValue) {
    var matches = inputValue.match(window.invalidInputPattern);
    var matchesHtml = inputValue.match(window.inputValidationPattern);
    if (matchesHtml) {
      if (matchesHtml.length > 0) {
        returnValue = false;
      }
    }
    else if (matches) {
      if (matches.length > 0) {
        returnValue = false;
      }
    }
  }
  return returnValue;
}
function openSsoSamlLightBox(id) {
  var a = $(id).attr("id").split("_");
  companyPublisherSsoDetailVM.ssoId(a[1]);
  openLightBox("divSsoSaml", 1000, window.getSsoSamlDataUrl, "", addRequestVerificationToken(JSON.stringify({ ssoId: companyPublisherSsoDetailVM.ssoId() })));
}
function addCompanyPublisherSsoSaml() {
  companyPublisherSsoDetailVM.ssoSamlDetail.push({
    Id: 0, ParameterName: $("#param-name").val(), ParameterValue: $("#param-value").val(),
    SsoId: companyPublisherSsoDetailVM.ssoId()
  });
}
function saveCompanyPublisherSsoSamlDetails() {
  displayLoader();
  if (companyPublisherSsoDetailVM.ssoSamlDetail().length > 0) {
    var saveSsoSamlDetails = {
      SsoSamlDetails: companyPublisherSsoDetailVM.ssoSamlDetail(),
      SsoId: companyPublisherSsoDetailVM.ssoId(),
      Ids: companyPublisherSsoDetailVM.deletedSsoSaml()
    };
    $.ajax({
      type: 'POST',
      url: window.saveCompanyPublisherSsoSamlDetailsUrl,
      cache: false,
      data: addRequestVerificationToken({ saveSsoSamlRequest: saveSsoSamlDetails }),
      dataType: 'json',
      success: function (response) {
        if (response == window.success) {
          companyPublisherSsoDetailVM.deletedSsoSaml([]);
          closeLightBox("divSsoSaml");
          hideLoader();
          return true;
        }
        hideLoader();
        return false;
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  } else {
    displayValidationSummary(window.samlParameterRequiredMessage);
  }
}
function cancelPublisherSsoSaml(id) {
  var urlIds = $(id).attr("id").split("_");
  var index = urlIds[1];
  $("#t-name_" + index).hide();
  $("#t-value_" + index).hide();
  $("#l-name_" + index).show();
  $("#l-value_" + index).show();
  $("#u-smal_" + index).hide();
  $("#e-smal_" + index).show();
  $("#c-smal_" + index).hide();
}
function editPublisherSsoSmal(id) {
  var smalIds = $(id).attr("id").split("_");
  var index = smalIds[1];
  $("#l-name_" + index).hide();
  $("#l-value_" + index).hide();
  $("#t-name_" + index).show();
  $("#t-name_" + index).val(companyPublisherSsoDetailVM.ssoSamlDetail()[index].ParameterName);
  $("#t-value_" + index).show();
  $("#t-value_" + index).val(companyPublisherSsoDetailVM.ssoSamlDetail()[index].ParameterValue);
  $("#u-smal_" + index).show();
  $("#e-smal_" + index).hide();
  $("#c-smal_" + index).show();
}
function updatePublisherSsoSmal(id) {
  var ssoIds = $(id).attr("id").split("_");
  var index = ssoIds[1];
  var paramName = $('#param-name');
  var textParamName = $("#t-name_" + index);
  var textParamValue = $("#t-value_" + index);
  var labelParamName = $("#l-name_" + index);
  var labelParamValue = $("#l-value_" + index);
  var updateSaml = $("#u-smal_" + index);
  var editSaml = $("#e-smal_" + index);
  var cancelSaml = $("#c-smal_" + index);
  var inputValidationError = "input-validation-error";
  var object = { Id: companyPublisherSsoDetailVM.ssoSamlDetail()[index].Id, ParameterName: textParamName.val(), ParameterValue: textParamValue.val() };
  if (inputValidation(textParamName.val()) == false) {
    textParamName.addClass(inputValidationError);
    $(".validation-summary-errors").show();
    displayValidationSummary(window.invalidInputErrorMessage);
    return false;
  }
  if (textParamName.val().trim() == "") {
    textParamName.addClass("input-validation-error");
    textParamValue.removeClass("input-validation-error");
    $(".validation-summary-errors").show();
    displayValidationSummary(window.samlParameterNameRequiredMessage);
    return false;
  }
  if (inputValidation(textParamValue.val()) == false) {
    textParamName.removeClass("input-validation-error");
    textParamValue.addClass(inputValidationError);
    $(".validation-summary-errors").show();
    displayValidationSummary(window.invalidInputErrorMessage);
    return false;
  }
  if (textParamValue.val().trim() == "") {
    textParamValue.addClass("input-validation-error");
    textParamName.removeClass("input-validation-error");
    $(".validation-summary-errors").show();
    displayValidationSummary(window.samlParameterValueRequiredMessage);
    return false;
  }
  if (isPublisherSsoSamlParamNameAlreadyExist(textParamName.val(), index)) {
    textParamName.addClass("input-validation-error");
    textParamValue.removeClass("input-validation-error");
    $(".validation-summary-errors").show();
    displayValidationSummary(window.alreadyExists);
    return false;
  } else {
    if (textParamValue.val() != "") {
      $.ajax({
        type: 'POST',
        url: window.validateSamlUrl,
        cache: false,
        data: addRequestVerificationToken({ samlParameterValue: $("#t-value_" + index).val() }),
        dataType: 'json',
        success: function (response) {
          if (response) {
            companyPublisherSsoDetailVM.ssoSamlDetail.splice(index, 1); //delete
            companyPublisherSsoDetailVM.ssoSamlDetail.splice(index, 0, object); //add
            textParamName.hide();
            textParamValue.hide();
            labelParamName.show();
            labelParamValue.show();
            updateSaml.hide();
            editSaml.show();
            cancelSaml.hide();
            paramName.removeClass(inputValidationError);
            $(".validation-summary-errors").hide();
            clearActionMessages();
            return true;
          }
          else {
            textParamValue.addClass(inputValidationError);
            $(".validation-summary-errors").show();
            displayValidationSummary(window.samlParameterInvalidMessage);
            return false;
          }
        },
        error: function (xhr, textStatus, errorThrown) {
          showAjaxRequestFailMessage(xhr, errorThrown);
        }
      });
    }
  }
  return true;
}
function isPublisherSsoSamlParamNameAlreadyExist(paramName, index) {
  var isExist = false;
  if (paramName != '') {
    var listIndex = -1;
    var nameList = $.grep(companyPublisherSsoDetailVM.ssoSamlDetail(), function (name) {
      if (index != null) {
        listIndex++;
        return name.ParameterName == paramName && index != listIndex;
      } else {
        return name.ParameterName == paramName;
      }
    });
    if (nameList != null && nameList.length > 0) {
      isExist = true;
    }
  }
  return isExist;
}
function getDefaultSsoSamlDetails() {
  displayLoader();
  function onSuccess(response) {
    if (response != null) {
      for (var i = 0; i < companyPublisherSsoDetailVM.ssoSamlDetail().length; i++) {
        var deleteSsoDetailId = companyPublisherSsoDetailVM.ssoSamlDetail()[i].Id;
        if (IsValidDeleteSsoSamlId(deleteSsoDetailId)) {
          companyPublisherSsoDetailVM.deletedSsoSaml.push(deleteSsoDetailId);
        } 
      }
      companyPublisherSsoDetailVM.ssoSamlDetail([]);
      for (var saml = 0; saml < response.length; saml++) {
        companyPublisherSsoDetailVM.ssoSamlDetail.push({
          Id: 0, ParameterName: response[saml].ParameterName, ParameterValue: response[saml].ParameterValue
        });
      }
    }
    $(".validation-summary-errors").hide();
    hideLoader();
    return false;
  }
  function onFailed(xhr) {
    hideLoader();
    if (!sessionTimeOutErrorHandler(xhr)) {
      displayValidationSummary(getApplicationErrorMessage(xhr));
    }
  }
  ajaxRequest("get", window.savePublisherSsoSamlDetailsUrl + "?ssoId=" + companyPublisherSsoDetailVM.ssoId())
    .done(onSuccess)
    .fail(onFailed);
}
function cancel() {
  companyPublisherSsoDetailVM.deletedSsoSaml([]);
  closeLightBox("divSsoSaml");
}
function openSsoSubscriptionLightBox(id) {
  var ssoId = $(id).attr("id").split("_");
  openLightBox("divSsoSubscription", 1000, window.getSubscriptionDetailsUrl, "", addRequestVerificationToken(JSON.stringify({ ssoId: ssoId[1] })));
}
function cancelSubscription() {
  closeLightBox("divSsoSubscription");
}

function IsValidDeleteSsoSamlId(ssoSamlId) {
  return (typeof ssoSamlId === "number" && ssoSamlId > 0);
}