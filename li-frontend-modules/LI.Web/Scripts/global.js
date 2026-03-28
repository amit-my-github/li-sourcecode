var applicationBasePath = "/";
var applicationErrorMessage = "";
var timestamp = "";
var errorIdText = "";
var currentSiteName = "";
var currentSiteCode = "";
var navigationMoreThreshold = 0;
var navigationAllThreshold = 0;
var websiteBaseUrl = "";
var moreDotsValue = "[...]";
var unsafeCharacters = "";
var navigationIncreaseByLimit = 0;
var increaseCharMaxLengthBy = 4;
var sharingTypePrivate;
var sharingTypeGroup;
var sharingTypeDept;
var sharingTypeCompany;
var sharingTypeOpenbaar;
var holdFormSubmissionTimer;
var twoLetterISOLanguageName = "nl";
var fullLanguageCode = "nl-NL";

if (!Array.prototype.indexOf) {
  Array.prototype.indexOf = function (searchElement /*, fromIndex */) {
    "use strict";
    if (this == null) {
      throw new TypeError();
    }
    var t = Object(this);
    var len = t.length >>> 0;
    if (len === 0) {
      return -1;
    }
    var n = 0;
    if (arguments.length > 1) {
      n = Number(arguments[1]);
      if (n != n) { // shortcut for verifying if it's NaN
        n = 0;
      } else if (n != 0 && n != Infinity && n != -Infinity) {
        n = (n > 0 || -1) * Math.floor(Math.abs(n));
      }
    }
    if (n >= len) {
      return -1;
    }
    var k = n >= 0 ? n : Math.max(len - Math.abs(n), 0);
    for (; k < len; k++) {
      if (k in t && t[k] === searchElement) {
        return k;
      }
    }
    return -1;
  };
}

function isDesktopView() {
  return $(window).width() > 1024;
}

function isTabletView() {
  return $(window).width() <= 1024 && $(window).width() >= 768;
}

function isMobileView() {
  return $(window).width() < 768;
}

function closeAllLightBox() {
  $(".popup").remove();
  $("#fade").hide();
}

function sessionTimeOutErrorHandler(xhr) {
  var redirecturl = xhr.getResponseHeader("location");
  if (xhr.status == 401) {
    if (redirecturl != null) {
      window.location.href = redirecturl;
    }
    return true;
  } else {
    return false;
  }
}

function getApplicationErrorMessage(xhr) {
  return addErrorId(xhr, applicationErrorMessage);
}

function addErrorId(xhr, message) {
  var errorId = xhr.getResponseHeader("ErrorId");
  var datetime = xhr.getResponseHeader("DateTime");
  return message + " " + (errorId != null && errorId !== "" ? errorIdText + errorId : "") + " " + (datetime != null && errorId !== "" ? timestamp + " " + datetime : "");
}

function showAjaxRequestFailMessage(xhr, errorThrown) {
  if (xhr.status == 0) {
    //Request abort/ page refresh
    return;
  } else {
    alert(getApplicationErrorMessage(xhr));
  }
}

function getChkStatus(chk) {
  var chkObj = $(chk);
  if (chkObj.hasClass("checked0")) { return "0"; }
  else if (chkObj.hasClass("checked1")) { return "1"; }
  else if (chkObj.hasClass("checked2")) { return "2"; }
}

function clickChk(chk) {
  var chkObj = $(chk);
  var status = getChkStatus(chk);
  var hdn = $("#" + chk.id.replace("_a", ""));
  chkObj.removeClass("checked0");
  chkObj.removeClass("checked1");
  chkObj.removeClass("checked2");
  if (status == "0" || status == "2") {
    chkObj.addClass("checked1");
    hdn.attr("value", "1");
  }
  else if (status == "1") {
    chkObj.addClass("checked0");
    hdn.attr("value", "0");
  }
  window.setCheckboxIcon(chkObj, false);
}

function setChkStatus(chk, status) {
  var hdn = $("#" + chk.id.replace("_a", ""));
  var chkObj = $(chk);
  chkObj.removeClass("checked0");
  chkObj.removeClass("checked1");
  chkObj.removeClass("checked2");
  chkObj.addClass("checked" + status);
  hdn.attr("value", status);
}

function triStateRemoveClass(chk) {
  var chkObj = $(chk);
  chkObj.removeClass("checked0");
  chkObj.removeClass("checked1");
  chkObj.removeClass("checked2");
}

function fireDefaultButton(event, target, shouldHoldFormSubmission) {
  if (event.keyCode == 13) {
    var src = event.srcElement || event.target;
    if (src &&
        ((src.tagName.toLowerCase() == "input") &&
         (src.type.toLowerCase() == "submit" || src.type.toLowerCase() == "button")) ||
        ((src.tagName.toLowerCase() == "a") &&
         (src.href != null) && (src.href != "")) ||
        (src.tagName.toLowerCase() == "textarea")) {
      return true;
    }
    var defaultButton = document.getElementById(target);
    if (typeof shouldHoldFormSubmission !== "undefined" && shouldHoldFormSubmission === true) {
      if ($(defaultButton).length > 0 && !$(defaultButton).hasClass("hold-submit")) {
        $(defaultButton).addClass("hold-submit");
        if (holdFormSubmissionTimer !== null) window.clearTimeout(holdFormSubmissionTimer);
        holdFormSubmissionTimer = window.setTimeout(function () { $(defaultButton).removeClass("hold-submit"); }, 3000);
      } else {
        return false;
      }
    }
    if (defaultButton) {
        return simulateButtonClick(defaultButton, event);
    }
  }
  return true;
}

function simulateButtonClick(element, event) {  
  if (element) {
    if (element.click) {
      element.click();
    } else {
      var clickEvent = new MouseEvent("click", {
        view: window,
        bubbles: true,
        cancelable: true,
        clientX: 0,        
        clientY: 0,
        screenX: 0,
        screenY: 0,
        ctrlKey: false,
        shiftKey: false,
        altKey: false,
        metaKey: false
      })
      if (!element.dispatchEvent(clickEvent)) {
        return true;
      }
    }
    event.cancelBubble = true;
    if (event.stopPropagation) {
      event.stopPropagation();
    }
    return false;
  }
  return true;
}

function displayLoader() {
  if ($('#loading-middle')) {
    $('#loading-middle').show();
  }
  if ($('#fadeloader')) {
    $('#fadeloader').show();
  }
}

function hideLoader() {
  if ($('#loading-middle')) {
    $('#loading-middle').hide();
  }
  if ($('#fadeloader')) {
    $('#fadeloader').hide();
  }
}

// Note: Whenever change the logic of this function then please also verify CommonFunction.CheckMaxLengthAndApplyFormatText of C#.
function checkMaxLengthAndApplyFormatText(titleValue, maxCharLength, shouldTruncateMiddle, increaseCharMaxLength) {
  if (titleValue != null && titleValue.length > 0) {
    if (shouldTruncateMiddle) {
      increaseCharMaxLength += 2;
    }
    var calculatedLength = trimString(titleValue).length - maxCharLength;
    if (calculatedLength > increaseCharMaxLength) {
      titleValue = trimString(titleValue);
      if (shouldTruncateMiddle) {
        var leftCharsLen = Math.Ceil(maxCharLength / 2);
        var rightCharsLen = Math.floor(maxCharLength / 2);
        var leftString = titleValue.substr(0, parseInt(leftCharsLen));
        var rightString = titleValue.substr(titleValue.length - parseInt(rightCharsLen), titleValue.length);
        titleValue = leftString + " " + moreDotsValue + " " + rightString;
      } else {
        titleValue = titleValue.substr(0, maxCharLength) + " " + moreDotsValue;
      }
    }
  }
  return titleValue;
}

function trimString(value) {
  if (value != null && value.toString() != "") {
    return value.replace(/(?:^\s+)|(?:\s+$)/g, '');
  }
  return value;
}

function removeUnsafeCharacter(value) {
  var characters = unsafeCharacters.split("|");
  for (var i = 0, j = characters.length; i < j; i++) {
    value = value.replace(new RegExp(characters[i], 'g'), "");
  }
  return value;
}

function getLocalUrl() {
  var url = window.location.href;
  var queryString = "";
  var queryStringStartIndex = url.indexOf("?");
  if (queryStringStartIndex > -1) {
    queryString = url.substring(queryStringStartIndex + 1);
    url = url.substring(0, queryStringStartIndex);
  }
  var parts = url.split("/");
  var pageName = "";
  if (parts != null && parts.length > 0) {
    pageName = parts[parts.length - 1];
    if (pageName == "" && parts.length > 1) {
      pageName = parts[parts.length - 2];
    }
  }
  var localUrl = pageName;
  if (queryString != "") {
    localUrl = localUrl + "?" + queryString;
  }
  return localUrl;
}

var SharingItemType = {
  User: "User",
  Department: "Department"
};

var SharingTypeObj = {
  privateSharing: 2501,
  groupSharing: 2502,
  companySharing: 2504,
  getText: function (typeId) {
    if (typeId == this.privateSharing) {
      return sharingTypePrivate;
    } else if (typeId == this.groupSharing) {
      return sharingTypeGroup;
    } else if (typeId == 2503) {
      return sharingTypeDept;
    } else if (typeId == this.companySharing) {
      return sharingTypeCompany;
    } else if (typeId == -1) {
      return sharingTypeOpenbaar;
    }
  }
};

function jumpToDoc(obj, addTop) {
  if (typeof (obj) != "undefined" && obj != null && obj.length > 0) {
    var y = obj.offset().top + addTop;
    var x = obj.offset().left;
    window.setTimeout(function () { window.scrollTo(x, y); }, 500);
  }
}

function stopEventPropagation(event) {
  if (event.stopPropagation) {
    event.stopPropagation();
  } else {
    event.returnValue = false;
    event.cancelBubble = true;
  }
}

function handleAjaxError(xhr, errorThrown, messageElementId) {
  hideLoader();
  if (xhr.status == 400) {
    var element = $("#" + messageElementId);
    element.show();
    element.text(errorThrown);
  } else {
    alert(applicationErrorMessage);
  }
}

function getParameterByName(name) {
  name = name.replace(/[[]/, "\\[").replace(/\]/, "\\]");
  var regex = new RegExp("[\\?&]" + name + "=([^&#]*)"),
      results = regex.exec(location.search);
  return results === null ? "" : decodeURIComponent(results[1].replace(/\+/g, " "));
}

function makeFocus(jObj, adjustTopValue, scrollTimeout) {
  if (typeof (jObj) != "undefined" && jObj != null && jObj.length > 0) {
    var y = jObj.offset().top + adjustTopValue;
    var x = jObj.offset().left;
    $(jObj).animate({ backgroundColor: '#F0E68C' }, 'slow');
    setTimeout(function () {
      $(jObj).animate({ backgroundColor: '#ffffff' }, 'slow');
    }, scrollTimeout * 4);
    window.setTimeout(function () { window.scrollTo(x, y); }, scrollTimeout);
  }
}

function replaceQueryStringParameterValue(url, key, value) {
  var expression = new RegExp("([?&])" + key + "=.*?(&|$)", "i");
  var replacedUrl;
  if (url.match(expression)) {
    replacedUrl = url.replace(expression, '$1' + key + "=" + value + '$2');
  }
  else {
    var separator = url.indexOf('?') !== -1 ? "&" : "?";
    replacedUrl = url + separator + key + "=" + value;
  }
  return replacedUrl;
}

function isEmpty(value) {
  return value == null || value == "" || value == "null";
}

function getGuid() {
  var d = new Date().getTime();
  if (window.performance && typeof window.performance.now === "function") {
    d += window.performance.now(); //use high-precision timer if available
  }
  var uuid = 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
    var r = (d + Math.random() * 16) % 16 | 0;
    d = Math.floor(d / 16);
    return (c == 'x' ? r : (r & 0x3 | 0x8)).toString(16);
  });
  return uuid;
}

function selectAllText(containerid) {
  var obj = document.getElementById(containerid);
  if (document.body.createTextRange) {
    var range1 = document.body.createTextRange();
    range1.moveToElementText(obj);
    range1.select();
  } else {
    var selection = window.getSelection();
    var range = document.createRange();
    range.selectNodeContents(obj);
    selection.removeAllRanges();
    selection.addRange(range);
  }
}
function getHostname(url) {
  var anc = document.createElement("a");
  anc.href = url;
  return anc.hostname;
}
function isSafeRedirectUrl(url) {
  var hostUrl = window.location.hostname;
  var redirectUrl = getHostname(url);
  return (hostUrl.toLowerCase() === redirectUrl.toLowerCase());
}

function preventDefaultBehavior(event) {
  if (event.keyCode == 13) {
    event.preventDefault();
  }
}

var countryLanguageCodes = ["fr-BE", "nl-BE"];
var countryLanguageCodesForJQueryPlugins = ["nl-BE"];
function getLanguageCode(twoLetterIsoLanguageCode, languageCode, isForJqueryPlugins) {
  var languageCodes = isForJqueryPlugins ? countryLanguageCodesForJQueryPlugins : countryLanguageCodes;
  var code = twoLetterIsoLanguageCode;
  if (languageCodes.indexOf(languageCode) > -1) {
    code = languageCode.toLowerCase();
  }
  return code;
}