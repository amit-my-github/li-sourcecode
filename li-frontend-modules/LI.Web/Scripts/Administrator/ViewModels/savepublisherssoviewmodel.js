$(function () {
  ko.applyBindings(publisherSsoDetailVM);
});
$('#btnBack').click(function () {
	window.location = window.redirectUrl;
});
var Protocols = {
  httpGet: "http get",
  httpPost: "http post",
  saml: "SAML 2.0",
  soap: "SOAP",
  oauthpasswordgrantsdu: "OAUTH_PASSWORD_GRANT_SDU",
  oauthclientcredential: "OAUTH_CLIENT_CREDENTIAL",
  jwtbju: "JWT BJU",
  aes: "Aes256Cbc",
  oauthpasswordgrantbju: "OAUTH_PASSWORD_GRANT_BJU"
};
var isSamlUpdated = false;
var inputValidationPattern;
var publisherSsoDetailVM = {
  urlPrefixes: ko.observableArray([]),
  ssoSamlDetail: ko.observableArray([]),
  name: ko.observable(''),
  enabled: ko.observable(true),
  sessionRequestUrl: ko.observable(''),
  protocol: ko.observable(Protocols.httpGet.toString()),
  sessionRequestId: ko.observable(''),
  soapFunctionName: ko.observable(''),
  soapFunctionParameters: ko.observable(''),
  soapProxyClassFilePath: ko.observable(''),
  soapProxyClassType: ko.observable(''),
  useMtom: ko.observable(false),
  soapFunctionValue: ko.observable(''),
  urlParameters: ko.observable(''),
  agentConfigFilePath: ko.observable(''),
  extraUrlParameter: ko.observable(''),
  urlPrefix: ko.observable(''),
  id: ko.observable(),
  oauthScope: ko.observable(''),
  oauthUserName: ko.observable(''),
  authPassword: ko.observable(''),
  jwtSecret: ko.observable(''),
  jwtIssuer: ko.observable(''),
  saveUrlPrefix: function () {
    var urlPrefixes = $('#url-prefixes');
    urlPrefixes.removeClass("input-validation-error");
    $(".validation-summary-errors").remove();
    if (isUrlPrefixAlreadyExist(publisherSsoDetailVM.urlPrefix(), null)) {
      urlPrefixes.addClass("input-validation-error");
      showErrorMessage(window.alreadyExists);      
    }
    else if (urlPrefixes.val() == "") {
      urlPrefixes.addClass("input-validation-error");
      showErrorMessage(window.urlPrefixRequiredMessage);
    }
    else if (!inputValidation(urlPrefixes.val()))
    {
      urlPrefixes.addClass("input-validation-error");
      showErrorMessage(window.invalidInputErrorMessage);
    }
    else {
      addurlPrefixInUrlPrefixes();
      urlPrefixes.removeClass("input-validation-error");
      $(".validation-summary-errors").remove();
      clearActionMessages();
      publisherSsoDetailVM.urlPrefix('');
    }
  },
  removeUrlPrefix: function (selectedItem) {
      publisherSsoDetailVM.urlPrefixes.remove(function (item) {
      return item == selectedItem;
    });
  },
  removeSsoSmal: function (selectedItem) {
    publisherSsoDetailVM.ssoSamlDetail.remove(function (item) {
      return item == selectedItem;
    });
    isSamlUpdated = true;
  },
  saveSsoSmal: function () {
    var paramName = $('#param-name');
    var paramValue = $('#param-value');
    var isValidInput = false;
    var inputValidationError = "input-validation-error";
    paramName.removeClass(inputValidationError);
    paramValue.removeClass(inputValidationError);    
    if (isSamlParamNameAlreadyExist(paramName.val(), null)) {
      paramName.addClass(inputValidationError);
      showErrorMessage(window.alreadyExists);
    }
    else if (paramName.val() == "") {
      paramName.addClass(inputValidationError);
      paramValue.removeClass(inputValidationError);
      showErrorMessage(window.samlParameterNameRequiredMessage);
    }
    else if (paramValue.val() == "") {
      paramValue.addClass(inputValidationError);
      paramName.removeClass(inputValidationError);
      showErrorMessage(window.samlParameterValueRequiredMessage);
    }
    else if (!inputValidation(paramName.val())) {
      paramName.addClass(inputValidationError);
      paramValue.removeClass(inputValidationError);
      showErrorMessage(window.invalidInputErrorMessage);
    }
    else if (!inputValidation(paramValue.val())) {
      paramName.removeClass(inputValidationError);
      paramValue.addClass(inputValidationError);
      showErrorMessage(window.invalidInputErrorMessage);
    }
    else {
      isValidInput = true;
    }

    if (isValidInput) {
      if (publisherSsoDetailVM.ssoSamlDetail().ParameterValue != 0) {
        paramValue.removeClass(inputValidationError);
        $(".validation-summary-errors").remove();
      }
      $.ajax({
        type: 'POST',
        url: window.validateSsoSamlUrl,
        cache: false,
        data: addRequestVerificationToken({ samlParameterValue: $('#param-value').val() }),
        dataType: 'json',
        success: function (response) {
          if (response) {
            addSsoSmal();
            paramName.removeClass(inputValidationError);
            paramValue.removeClass(inputValidationError);
            $(".validation-summary-errors").remove();
            clearActionMessages();
            paramName.val('');
            paramValue.val('');
          }
          else{
            paramValue.addClass(inputValidationError);
            showErrorMessage(window.samlParameterInvalidMessage);
          }
        },
        error: function (xhr, textStatus, errorThrown) {
          showAjaxRequestFailMessage(xhr, errorThrown);
        }
      });
    }
  },
};
publisherSsoDetailVM.protocol.subscribe(function (newValue) {
  $("#jwt-bju").hide();
  if (newValue == Protocols.httpPost.toString() || newValue == Protocols.httpGet.toString()) {
    $("#soap-function-name").prop('disabled', true);
    $("#soap-function-value").prop('disabled', true);
    $("#soap-function-parameters").prop('disabled', true);
    $("#soap-proxyclass-filepath").prop('disabled', true);
    $("#soap-proxyclass-type").prop('disabled', true);
    $("#use-mtom").prop('disabled', true);
    $("#session-request-url").prop('disabled', false);
    $("#session-request-id").prop('disabled', false);
    $("#extra-url-parameter").prop('disabled', false);
    $("#url-parameters").prop('disabled', true);
    $("#agent-config-filepath").prop('disabled', true);
    $("#sso-saml").hide();
    $("#sso-oauth").hide();
 }
  if (newValue == Protocols.saml.toString()) {
    $("#soap-function-name").prop('disabled', true);
    $("#soap-function-value").prop('disabled', true);
    $("#soap-function-parameters").prop('disabled', true);
    $("#soap-proxyclass-filepath").prop('disabled', true);
    $("#soap-proxyclass-type").prop('disabled', true);
    $("#use-mtom").prop('disabled', true);
    $("#session-request-url").prop('disabled', true);
    $("#url-parameters").prop('disabled', false);
    $("#agent-config-filepath").prop('disabled', false);
    $("#session-request-id").prop('disabled', true);
    $("#extra-url-parameter").prop('disabled', true);
    $("#sso-saml").show();
    $("#saml-data").show();
    $("#sso-oauth").hide();
 }
  if (newValue == Protocols.soap.toString()) {
    $("#soap-function-name").prop('disabled', false);
    $("#soap-function-value").prop('disabled', false);
    $("#soap-function-parameters").prop('disabled', false);
    $("#soap-proxyclass-filepath").prop('disabled', false);
    $("#soap-proxyclass-type").prop('disabled', false);
    $("#use-mtom").prop('disabled', false);
    $("#session-request-url").prop('disabled', false);
    $("#agent-config-filepath").prop('disabled', true);
    $("#url-parameters").prop('disabled', true);
    $("#session-request-id").prop('disabled', false);
    $("#extra-url-parameter").prop('disabled', false);
    $("#sso-saml").hide();
    $("#sso-oauth").hide();
  }
  if (newValue == Protocols.oauthpasswordgrantsdu.toString() || newValue == Protocols.oauthclientcredential.toString() || newValue == Protocols.oauthpasswordgrantbju.toString()) {
    $("#soap-function-name").prop('disabled', true);
    $("#soap-function-value").prop('disabled', true);
    $("#soap-function-parameters").prop('disabled', true);
    $("#soap-proxyclass-filepath").prop('disabled', true);
    $("#soap-proxyclass-type").prop('disabled', true);
    $("#use-mtom").prop('disabled', true);
    $("#session-request-url").prop('disabled', false);
    $("#agent-config-filepath").prop('disabled', true);
    $("#url-parameters").prop('disabled', true);
    if (newValue == Protocols.oauthpasswordgrantsdu.toString()) {
      $("#session-request-id").prop('disabled', true);
    }
    if (newValue == Protocols.oauthpasswordgrantbju.toString()) {
      $("#session-request-id").prop('disabled', false);
    }
    $("#extra-url-parameter").prop('disabled', false);
    $("#sso-saml").hide();
    $("#saml-data").hide();
    $("#sso-oauth").show();
    if (newValue == Protocols.oauthclientcredential.toString()) {
      $("#param - scope").prop('disabled', true);
    }
  }
  if (newValue == Protocols.jwtbju.toString() || newValue == Protocols.aes.toString()) {
    $("#session-request-url").prop('disabled', true).prop('value','');
    $("#soap-function-name").prop('disabled', true).prop('value', '');
    $("#soap-function-value").prop('disabled', true).prop('value', '');
    $("#soap-function-parameters").prop('disabled', true).prop('value', '');
    $("#soap-proxyclass-filepath").prop('disabled', true).prop('value', '');
    $("#soap-proxyclass-type").prop('disabled', true).prop('value', '');
    $("#use-mtom").prop('disabled', true).prop("checked", false);
    $("#url-parameters").prop('disabled', true).prop('value', '');
    $("#agent-config-filepath").prop('disabled', true).prop('value', '');
    $("#session-request-id").prop('disabled', false);
    $("#extra-url-parameter").prop('disabled', false);
    $("#sso-saml").hide();
    $("#saml-data").hide();
    $("#sso-oauth").hide();
    $("#jwt-bju").show();
  }
});
function isUrlPrefixAlreadyExist(urlPrefix, index) {
  var isExist = false;
  if (urlPrefix != '') {
    var listIndex = -1;
    var prefixList = $.grep(publisherSsoDetailVM.urlPrefixes(), function (prefix) {
      if (index != null) {
        listIndex++;
        return prefix.UrlPrefix == urlPrefix && index != listIndex;
      } else {
        return prefix.UrlPrefix == urlPrefix;
      }
    });
    if (prefixList != null && prefixList.length > 0) {
      isExist = true; 
    }
  }
  return isExist;
}
function isSamlParamNameAlreadyExist(paramName,index) {
  var isExist = false;
  if (paramName != '') {
    var listIndex = -1;
    var nameList = $.grep(publisherSsoDetailVM.ssoSamlDetail(), function (name) {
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
function editUrlPrefix(id) {
  var urlIds = $(id).attr("id").split("-");
  var index = urlIds[1];
  $("#t-" + index).show();
  $("#t-" + index).val(publisherSsoDetailVM.urlPrefixes()[index].UrlPrefix);
  $("#l-" + index).hide();
  $("#u-" + index).show();
  $("#e-" + index).hide();
  $("#c-" + index).show();
}
function updateUrlPrefix(id) {
  var urlPrefixes = $('#url-prefixes');
  var urlIds = $(id).attr("id").split("-");
  var index = urlIds[1];
  var urlPrefix = $("#t-" + index).val();
  var object = { Id: publisherSsoDetailVM.id(), UrlPrefix: urlPrefix };
  if (urlPrefix == "") {
    $("#t-" + index).addClass("input-validation-error");
    showErrorMessage(window.urlPrefixRequiredMessage);
  } else {
    if (isUrlPrefixAlreadyExist(urlPrefix, index)) {
      $("#t-" + index).addClass("input-validation-error");
      var message = window.alreadyExists;
      showErrorMessage(message);
    } else {
      publisherSsoDetailVM.urlPrefixes.splice(index, 1); //delete
      publisherSsoDetailVM.urlPrefixes.splice(index, 0, object); //add
      $("#t-" + index).hide();
      $("#l-" + index).show();
      $("#u-" + index).hide();
      $("#e-" + index).show();
      $("#c-" + index).hide();
      urlPrefixes.removeClass("input-validation-error");
      $(".validation-summary-errors").remove();
      clearActionMessages();
    }
  }
}
function cancelUrlPrefix(id) {
  var urlIds = $(id).attr("id").split("-");
  var index = urlIds[1];
  $("#t-" + index).hide();
  $("#l-" + index).show();
  $("#u-" + index).hide();
  $("#e-" + index).show();
  $("#c-" + index).hide();
}
function addurlPrefixInUrlPrefixes() {
  var urlPrefixes = $('#url-prefixes');
  var inputValidaionError = "input-validation-error";
  if (urlPrefixes.val() == "") {
    urlPrefixes.addClass(inputValidaionError);
    showErrorMessage(window.urlPrefixRequiredMessage);
  }
  else {
    publisherSsoDetailVM.urlPrefixes.push({ Id: publisherSsoDetailVM.id(), UrlPrefix: urlPrefixes.val() });
    urlPrefixes.removeClass("input-validation-error");
    $(".validation-summary-errors").remove();
    clearActionMessages();
  }
}
function savePublisherSso() {
  if (validateData()) {
    var savePublisherSsoViewModel = {
      Name: $('#name').val(),
      Enabled: $('#rb-yes').is(":checked"),
      SessionRequestUrl: $('#session-request-url').val(),
      Protocol: publisherSsoDetailVM.protocol(),
      SessionRequestId: $('#session-request-id').val(),
      SoapFunctionName: $('#soap-function-name').val(),
      SoapFunctionParameters: $('#soap-function-parameters').val(),
      SoapProxyClassFilePath: $('#soap-proxyclass-filepath').val(),
      SoapProxyClassType: $('#soap-proxyclass-type').val(),
      UseMtom: $('#use-mtom').is(":checked"),
      SoapFunctionValue: $('#soap-function-value').val(),
      UrlParameters: $('#url-parameters').val(),
      AgentConfigFilePath: $('#agent-config-filepath').val(),
      ExtraUrlParameter: $('#extra-url-parameter').val(),
      UrlPrefixes: publisherSsoDetailVM.urlPrefixes(),
      SsoSamlDetail: publisherSsoDetailVM.ssoSamlDetail(),
      Id: publisherSsoDetailVM.id(),
      IsSamlUpdated: isSamlUpdated,
      OAuthScope: $('#param-scope').val(),
      OAuthUserName: $('#param-user-name').val(),
      OAuthPassword: $('#param-password').val(),
      JwtSecret: $("#jwt-secret").val(),
      JwtIssuer: $("#jwt-issuer").val()
    };
    $.ajax({
      type: 'POST',
      url: window.savePublisherSsoUrl,
      cache: false,
      data: addRequestVerificationToken({ savePublisherSsoViewModel: savePublisherSsoViewModel }),
      dataType: 'json',
      success: function (result) {
        if (result.response.Status) {
          var message = "";
          if (result.response.Companies != null && result.response.Companies.length > 0) {
            message = window.companySubscribedMessage;
            for (var i = 0; i < result.response.Companies.length; i++) {
              if (result.response.Companies.length == 1) {
                message += result.response.Companies[i];
              } else {
                message += result.response.Companies[i] + ",";
              }
            }
            message = message.replace(/,\s*$/, "");
            showErrorMessage(message);
            $("#errorActionMessageBar").show();
          }
          else if (result.response.Status == window.alreadyExistsStatus) {
            hideLoader();
            $("#show-error").show();
            message = window.alreadyExists;
            showErrorMessage(message);
          }
          else {
            $(".validation-summary-errors").hide();
            window.location = window.redirectUrl;
          }
        }
      },
      error: function(xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  } 
}
function addSsoSmal() {
  publisherSsoDetailVM.ssoSamlDetail.push({ ParameterName: $("#param-name").val(), ParameterValue: $("#param-value").val() });
  isSamlUpdated = true;
}
function editSsoSmal(id) {
  var smalIds = $(id).attr("id").split("_");
  var index = smalIds[1];
  $("#l-name_" + index).hide();
  $("#l-value_" + index).hide();
  $("#t-name_" + index).show();
  $("#t-name_" + index).val(publisherSsoDetailVM.ssoSamlDetail()[index].ParameterName);
  $("#t-value_" + index).show();
  $("#t-value_" + index).val(publisherSsoDetailVM.ssoSamlDetail()[index].ParameterValue);
  $("#u-smal_" + index).show();
  $("#e-smal_" + index).hide();
  $("#c-smal_" + index).show();
}
function updateSsoSmal(id) {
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
  var object = { ParameterName: textParamName.val(), ParameterValue: textParamValue.val() };
  if (isSamlParamNameAlreadyExist(textParamName.val(), index)) {
    paramName.addClass(inputValidationError);
    showErrorMessage(window.alreadyExists);
  } else {
    publisherSsoDetailVM.ssoSamlDetail.splice(index, 1); //delete
    publisherSsoDetailVM.ssoSamlDetail.splice(index, 0, object); //add
    textParamName.hide();
    textParamValue.hide();
    labelParamName.show();
    labelParamValue.show();
    updateSaml.hide();
    editSaml.show();
    cancelSaml.hide();
    paramName.removeClass(inputValidationError);
    $(".validation-summary-errors").remove();
    clearActionMessages();
    isSamlUpdated = true;
  }
}
function cancelSsoSmal(id) {
  var ssoIds = $(id).attr("id").split("_");
  var index = ssoIds[1];
  $("#t-name_" + index).hide();
  $("#t-value_" + index).hide();
  $("#l-name_" + index).show();
  $("#l-value_" + index).show();
  $("#u-smal_" + index).hide();
  $("#e-smal_" + index).show();
  $("#c-smal_" + index).hide();
}
function validateData() {
  var inputValidationError = "input-validation-error";
  var message = "";
  var isValid = true;
  var name = $('#name');
  var urlParameters = $('#url-parameters');
  var urlPrefixes = $('#url-prefixes');
  var agentConfigFilePath = $('#agent-config-filepath');
  var paramName = $('#param-name');
  var paramValue = $('#param-value');
  var sessionRequestUrl = $('#session-request-url');
  var soapFunctionName = $('#soap-function-name');
  var soapFunctionValue = $('#soap-function-value');
  var soapFunctionParameters = $('#soap-function-parameters');
  var soapProxyClassFilePath = $('#soap-proxyclass-filepath');
  var soapProxyClassType = $('#soap-proxyclass-type');
  var sessionRequestId = $('#session-request-id');
  var extraUrlParameter = $('#extra-url-parameter');
  var oauthScope = $('#param-scope');
	var oauthUserName = $('#param-user-name');
	var oauthPassword = $('#param-password');
	var jwtSecret = $("#jwt-secret");
	var jwtIssuer = $("#jwt-issuer");
  name.removeClass(inputValidationError);
  urlPrefixes.removeClass(inputValidationError);
  sessionRequestUrl.removeClass(inputValidationError);
  sessionRequestId.removeClass(inputValidationError);
  extraUrlParameter.removeClass(inputValidationError);
  soapProxyClassFilePath.removeClass(inputValidationError);
  paramName.removeClass(inputValidationError);
  paramValue.removeClass(inputValidationError);
  agentConfigFilePath.removeClass(inputValidationError);
  jwtSecret.removeClass(inputValidationError);
  jwtIssuer.removeClass(inputValidationError);
  urlParameters.removeClass(inputValidationError);
  soapFunctionName.removeClass(inputValidationError);
  soapFunctionValue.removeClass(inputValidationError);
  soapProxyClassType.removeClass(inputValidationError);
  soapFunctionParameters.removeClass(inputValidationError);
  oauthScope.removeClass(inputValidationError);
  oauthUserName.removeClass(inputValidationError);
  oauthPassword.removeClass(inputValidationError);
  $(".validation-summary-errors").remove();
  if ($('#rb-saml').is(":checked")) {
    if (name.val() == "") {
      name.addClass(inputValidationError);
      message += window.nameRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(name.val()) == false) {
      name.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && publisherSsoDetailVM.urlPrefixes().length == 0) {
      urlPrefixes.addClass(inputValidationError);
      message += window.urlPrefixRequiredMessage;
      isValid = false;
    }
    if (isValid && urlParameters.val() == "") {
      urlParameters.addClass(inputValidationError);
      message += window.urlParametersRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(urlParameters.val()) == false) {
      urlParameters.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && agentConfigFilePath.val() == "") {
      agentConfigFilePath.addClass(inputValidationError);
      message += window.agentConfigFilePathRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(agentConfigFilePath.val()) == false) {
      agentConfigFilePath.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && publisherSsoDetailVM.ssoSamlDetail().length == 0) {
      if (paramName.val() == "") {
        paramName.addClass(inputValidationError);
        message += window.samlParameterNameRequiredMessage;
        paramName.addClass(inputValidationError);
        isValid = false;
      }
      if (isValid && inputValidation(paramName.val()) == false) {
        paramName.addClass(inputValidationError);
        message += window.invalidInputErrorMessage;
        isValid = false;
      }
      if (isValid && paramValue.val() == "") {
        paramValue.addClass(inputValidationError);
        message += window.samlParameterValueRequiredMessage;
        paramValue.addClass(inputValidationError);
        isValid = false;
      }
      if (isValid && inputValidation(paramValue.val()) == false) {
        paramValue.addClass(inputValidationError);
        message += window.invalidInputErrorMessage;
        isValid = false;
      }
      if (isValid && paramName.val() != "" && paramValue.val() != "" && publisherSsoDetailVM.ssoSamlDetail().length == 0) {
        paramName.addClass(inputValidationError);
        paramValue.addClass(inputValidationError);
        message += window.samlParameterNameRequiredMessage;
        message += window.samlParameterValueRequiredMessage;
        isValid = false;
      }
    }
    if (message != "") {
      showErrorMessage(message);
      $("#errorActionMessageBar").show();
    }
  }
  if (isValid && $('#rb-soap').is(":checked")) {
    if (name.val() == "") {
      name.addClass(inputValidationError);
      message += window.nameRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(name.val()) == false) {
      name.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && publisherSsoDetailVM.urlPrefixes().length == 0) {
      urlPrefixes.addClass(inputValidationError);
      message += window.urlPrefixRequiredMessage;
      isValid = false;
    }
    if (isValid && sessionRequestUrl.val() == "") {
      sessionRequestUrl.addClass(inputValidationError);
      message += window.sessionRequestUrlRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(sessionRequestUrl.val()) == false) {
      sessionRequestUrl.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && soapFunctionName.val() == "") {
      soapFunctionName.addClass(inputValidationError);
      message += window.soapFunctionNameRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(soapFunctionName.val()) == false) {
      soapFunctionName.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && inputValidation(soapFunctionValue.val()) == false) {
      soapFunctionValue.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && soapFunctionParameters.val() == "") {
      soapFunctionParameters.addClass(inputValidationError);
      message += window.sessionRequestUrlRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(soapFunctionParameters.val()) == false) {
      soapFunctionParameters.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && soapProxyClassFilePath.val() == "") {
      soapProxyClassFilePath.addClass(inputValidationError);
      message += window.soapProxyClassFilePathRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(soapProxyClassFilePath.val()) == false) {
      soapProxyClassFilePath.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && soapProxyClassType.val() == "") {
      soapProxyClassType.addClass(inputValidationError);
      message += window.soapProxyClassTypeRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(soapProxyClassType.val()) == false) {
      soapProxyClassType.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && sessionRequestId.val() == "") {
      sessionRequestId.addClass(inputValidationError);
      message += window.sessionRequestIdRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(sessionRequestId.val()) == false) {
      sessionRequestId.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && inputValidation(extraUrlParameter.val()) == false) {
      extraUrlParameter.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (message != "") {
      showErrorMessage(message);
      $("#errorActionMessageBar").show();
    }
  }
  if (isValid && ($('#rb-get').is(":checked") || $('#rb-post').is(":checked"))) {
    if (name.val() == "") {
      name.addClass(inputValidationError);
      message += window.nameRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(name.val()) == false) {
      name.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && publisherSsoDetailVM.urlPrefixes().length == 0) {
      urlPrefixes.addClass(inputValidationError);
      message += window.urlPrefixRequiredMessage;
      isValid = false;
    }
    if (isValid && sessionRequestUrl.val() == "") {
     sessionRequestUrl.addClass(inputValidationError);
      message += window.sessionRequestUrlRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(sessionRequestUrl.val()) == false) {
      sessionRequestUrl.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && sessionRequestId.val() == "") {
      sessionRequestId.addClass(inputValidationError);
      message += window.sessionRequestIdRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(sessionRequestId.val()) == false) {
      sessionRequestId.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (message != "") {
      showErrorMessage(message);
      $("#errorActionMessageBar").show();
    }
  }
  if (isValid && $('#rb-oauthsdu').is(":checked") || $('#rb-oauthbju').is(":checked") || $('#rb-auth-client-credential').is(":checked")) {
    if (name.val() == "") {
      name.addClass(inputValidationError);
      message += window.nameRequiredMessage;
      isValid = false;
    }
    if (inputValidation(name.val()) == false) {
      name.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && publisherSsoDetailVM.urlPrefixes().length == 0) {
      urlPrefixes.addClass(inputValidationError);
      message += window.urlPrefixRequiredMessage;
      isValid = false;
    }
    if (isValid && sessionRequestUrl.val() == "") {
      sessionRequestUrl.addClass(inputValidationError);
      message += window.sessionRequestUrlRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(sessionRequestUrl.val()) == false) {
      sessionRequestUrl.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if ($('#rb-oauthsdu').is(":checked")) {
      if (isValid && oauthScope.val() == "") {
        oauthScope.addClass(inputValidationError);
        message += window.oauthScopeRequiredMessage;
        oauthScope.addClass(inputValidationError);
        isValid = false;
      }
    }
    if ($('#rb-oauthbju').is(":checked") || $('#rb-auth-client-credential').is(":checked")) {
      if (isValid && sessionRequestId.val() == "") {
        $('#session-request-id').removeAttr("disabled");
        sessionRequestId.addClass(inputValidationError);
        message += window.sessionRequestIdRequiredMessage;
        isValid = false;
      }
      if (isValid && inputValidation(sessionRequestId.val()) == false) {
        sessionRequestId.addClass(inputValidationError);
        message += window.invalidInputErrorMessage;
        isValid = false;
      }
    }
    if ($('#rb-oauthbju').is(":checked")) {
      if (isValid && oauthScope.val() == "") {
        oauthScope.addClass(inputValidationError);
        message += window.oauthScopeRequiredMessage;
        oauthScope.addClass(inputValidationError);
        isValid = false;
      }
    }

    if (isValid && oauthUserName.val() == "") {
      oauthUserName.addClass(inputValidationError);
      message += window.oauthUserNameRequiredMessage;
      oauthUserName.addClass(inputValidationError);
      isValid = false;
    }
    if (isValid && oauthPassword.val() == "") {
      oauthPassword.addClass(inputValidationError);
      message += window.oauthPasswordRequiredMessage;
      oauthPassword.addClass(inputValidationError);
      isValid = false;
    }
    if (isValid && inputValidation(oauthScope.val()) == false) {
      oauthScope.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && inputValidation(oauthUserName.val()) == false) {
      oauthUserName.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && inputValidation(oauthPassword.val()) == false) {
      oauthPassword.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (message != "") {
      showErrorMessage(message);
      $("#errorActionMessageBar").show();
    }
  }
  if (isValid && $('#rb-jwtbju').is(":checked") || $('#rb-aes').is(":checked")) {
    if (name.val() == "") {
      name.addClass(inputValidationError);
      message += window.nameRequiredMessage;
      isValid = false;
    }
    if (inputValidation(name.val()) == false) {
      name.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && publisherSsoDetailVM.urlPrefixes().length == 0) {
      urlPrefixes.addClass(inputValidationError);
      message += window.urlPrefixRequiredMessage;
      isValid = false;
    }
    if (isValid && jwtSecret.val() == "") {
      jwtSecret.addClass(inputValidationError);
      message += window.jwtSecretRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(jwtSecret.val()) == false) {
      jwtSecret.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }
    if (isValid && jwtIssuer.val() == "") {
      jwtIssuer.addClass(inputValidationError);
      message += window.jwtIssuerRequiredMessage;
      isValid = false;
    }
    if (isValid && inputValidation(jwtIssuer.val()) == false) {
      jwtIssuer.addClass(inputValidationError);
      message += window.invalidInputErrorMessage;
      isValid = false;
    }

    if (message != "") {
      showErrorMessage(message);
      $("#errorActionMessageBar").show();
    }
  }
  return isValid;
}

function inputValidation(inputValue) {
  var returnValue = true;
  if (inputValue) {
    var matches = inputValue.match(window.inputValidationPattern);
    if (matches) {
      if (matches.length > 0) {
        returnValue = false;
      }
    }
  }
  return returnValue;
}