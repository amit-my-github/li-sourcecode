var sectionType = {
  Source: "Source",
  Dossier: "Dossier",
  Awareness: "Awareness",
  Rss: "Rss",
  CustomLink: "CustomLink"
};

$(function () {
  $.ajaxSetup({
    cache: false
  });

});

function openLightBox(lightBoxId, lightBoxWidth, lightBoxUrl, lightBoxParentId, lightBoxModelData, callback) {
  //remove parent div if it already exists.
  if (lightBoxParentId != '') {
    if ($("#" + lightBoxParentId)) {
      $("#" + lightBoxParentId).remove();
    }
  }
  // remove div if it already exists.
  if ($("#" + lightBoxId)) {
    $("#" + lightBoxId).remove();
  }
  var dialogDiv = "<div id='" + lightBoxId + "'></div>";
  var dlgWidth = 450;
  if (lightBoxWidth != "" && typeof (lightBoxWidth) != "undefined") {
    dlgWidth = lightBoxWidth;
  }
  var reqType = "GET";
  if (lightBoxModelData != null && lightBoxModelData != '' && lightBoxModelData.length > 0) {
    reqType = "POST";
  }
  displayLoader();
  $.ajax({
    contentType: "application/json; charset=utf-8",
    type: reqType,
    url: lightBoxUrl,
    datatype: "html",
    data: lightBoxModelData,
    headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
    success: function (data) {
      $('body').append(dialogDiv);
      $("#" + lightBoxId).addClass("popup");
      if (lightBoxWidth > 0) {
        if (!isMobileView()) {
          $("#" + lightBoxId).width(dlgWidth);
        }
      }

      $("#" + lightBoxId).html(data);
      $("#" + lightBoxId).show();

      $("#fade").show();
      // Enable client side validation
      $.validator.unobtrusive.parse($("#" + lightBoxId));
      // Setup the ajax submit logic
      wireUpForm(lightBoxId);
      var wH = $(window).height();
      var lH = $("#" + lightBoxId).height();
      var scrollTop = $(window).scrollTop();
      var lTop;
      lTop = scrollTop;
      $("#" + lightBoxId).css("top", lTop);
      if (wH >= lH) {
        lTop = ($(window).height() / 2 - $("#" + lightBoxId).height() / 2 + scrollTop);
        $("#" + lightBoxId).css("top", lTop);
      }
      else if (wH < scrollTop) {
        lTop = scrollTop;
        $("#" + lightBoxId).css("top", lTop);
      }
      if (!isMobileView()) {
        $("#" + lightBoxId).css("left", ($(window).width() / 2 - $("#" + lightBoxId).width() / 2));
      }
      if (callback && typeof (callback) === "function") {
        callback();
      }
      hideLoader();
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      if (!sessionTimeOutErrorHandlerLightbox(xhr, lightBoxId)) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    }
  }).complete(function () {
    if (lightBoxId == "divSaveDocument" && typeof (window.dossiersIntroTour) !== "undefined" && window.dossiersIntroTour.isRunning && window.dossiersIntroTour.currentStep() === 1) {
      window.dossiersIntroTour.tourExit();
      window.dossiersIntroTour.goToStepId = 3;
      window.dossiersIntroTour.start();
    } else if (lightBoxId == "divSearchProfile" && typeof (window.searchIntroTour) !== "undefined" && window.searchIntroTour.isRunning && window.searchIntroTour.currentStep() === 12) {
      window.searchIntroTour.tourExit();
      window.searchIntroTour.isResumeTour = true;
      window.searchIntroTour.goToStepId = 14;
      window.searchIntroTour.start();
    } else if (lightBoxId == "lightboxSaveAlert" && typeof (alertPageIntroTour) !== "undefined" && alertPageIntroTour.isRunning && alertPageIntroTour.currentStep() === 3) {
      window.alertPageIntroTour.tourExit();
      window.alertPageIntroTour.goToStepId = 5;
      window.alertPageIntroTour.start();
    } else if (lightBoxId == "lightboxContainer" && typeof (sourceIntroTour) !== "undefined" && sourceIntroTour.isRunning && sourceIntroTour.currentStep() === 4) {
      window.sourceIntroTour.tourExit();
      window.sourceIntroTour.isResumeTour = true;
      window.sourceIntroTour.goToStepId = 6;
      window.sourceIntroTour.start();
    } else if (lightBoxId == "divSaveDocumentInDossier" && typeof (sourceIntroTour) !== "undefined" && sourceIntroTour.isRunning && sourceIntroTour.currentStep() === 6) {
      window.sourceIntroTour.tourExit();
      window.sourceIntroTour.isResumeTour = true;
      window.sourceIntroTour.goToStepId = 8;
      window.sourceIntroTour.start();
    } else if (lightBoxId == "divSaveDocument" && typeof (sourceIntroTour) !== "undefined" && sourceIntroTour.isRunning && sourceIntroTour.currentStep() === 7) {
      window.sourceIntroTour.tourExit();
      window.sourceIntroTour.isResumeTour = true;
      window.sourceIntroTour.goToStepId = 9;
      window.sourceIntroTour.start();
    } else if (lightBoxId == "divSaveDocument" && typeof (window.newslettersIntroTour) !== "undefined" && window.newslettersIntroTour.isRunning && window.newslettersIntroTour.currentStep() === 1) {
      window.newslettersIntroTour.tourExit();
      window.newslettersIntroTour.goToStepId = 3;
      window.newslettersIntroTour.start();
    } else if (lightBoxId == "light-box-dossier-share" && typeof (window.newslettersIntroTour) !== "undefined" && window.newslettersIntroTour.isRunning && window.newslettersIntroTour.currentStep() === 4) {
      window.newslettersIntroTour.tourExit();
      window.newslettersIntroTour.goToStepId = 6;
      window.newslettersIntroTour.start();
    } else if (lightBoxId == "lightboxSaveAlert" && typeof (window.newslettersIntroTour) !== "undefined" && window.newslettersIntroTour.isRunning && window.newslettersIntroTour.currentStep() === 15) {
      window.newslettersIntroTour.tourExit();
      window.newslettersIntroTour.goToStepId = 17;
      window.newslettersIntroTour.start();
    }
  });
}

function wireUpForm(lightBoxId) {
  $('#frmLightBox').submit(function () {
    if ($('#frmLightBox').valid()) {
      displayLoader();
      $.ajax({
        url: this.action,
        type: this.method,
        data: $(this).serialize(),
        success: function (result) {
          // Check whether the post was successful
          hideLoader();
          if (result.success) {
            if (result.selfRedirect && result.response != "" && result.response != undefined) {
              window.location = result.response;
            } else if (result.selfRedirect) {
              var currentLocation = window.location.href;
              window.location = currentLocation;
            } else if (result.pageRefresh && result.response != "" && result.response != undefined) {
              closeLightBox(lightBoxId);
              refreshHomepage(result.response);
            } else if (result.pageRefresh) {
              closeLightBox(lightBoxId);
              refreshPage(window.location.href);
            }
          } else {
            // Reload the dialog to show model errors                    
            $("#" + lightBoxId).html(result);
            //$("#" + lightBoxId).show();
            // Enable client side validation
            $.validator.unobtrusive.parse($("#" + lightBoxId));
            // Setup the ajax submit logic
            wireUpForm(lightBoxId);
          }
        },
        error: function (xhr, errorType, exception) {
          hideLoader();
          if (!sessionTimeOutErrorHandler(xhr, lightBoxId)) {
            showAjaxRequestFailMessage(xhr, exception);
          }
        }
      });
    }
    return false;
  });
}

function refreshPage(pageUrl) {
  if (pageUrl.toLowerCase().indexOf("awareness") >= 0) {
    awarenessListVM.searchAwareness();
  }
  else if (pageUrl.toLowerCase().indexOf("dossiers") >= 0 && !(isDossierResultPage(pageUrl))) {
    dossierListVM.searchDossier();
  }
  else if (pageUrl.toLowerCase().indexOf("dossierresults") >= 0) {
    refreshDossierResultPage();
  }
  else if (isDossierResultPage(pageUrl)) {
    refreshDossierResultPage();
  }
}

function refreshDossierResultPage() {
  dossierSearchVM.searchDocument();
}

function isDossierResultPage(pageUrl) {
  var isDossierResult = false;
  if (pageUrl.toLowerCase().indexOf("dossiers") >= 0) {
    var dossierSubString = pageUrl.substring(pageUrl.toLowerCase().indexOf("dossiers"), pageUrl.length - 1);
    if (dossierSubString != null && dossierSubString != '' && dossierSubString.length > 0) {
      dossierSubString = dossierSubString.substring(dossierSubString.toLowerCase().indexOf("dossiers") + ("dossiers").length);
      if (dossierSubString.length > 1 && dossierSubString[0] == '/' && !(dossierSubString[1] == '?' || dossierSubString[1] == '#' || pageUrl.toLowerCase().indexOf("dossiers/public") >= 0)) {
        isDossierResult = true;
      }
    }
  }
  return isDossierResult;
}

function refreshHomepage(section) {
  if (section == sectionType.Source) {
    homepageSourceList.getHomepageSourceList();
  }
  else if (section == sectionType.Dossier) {
    homepageDossierList.getHomepageDossierList();
  }
  else if (section == sectionType.Awareness) {
    homepageAwarenessList.getHomepageAwarenessList();
  }
  else if (section == sectionType.Rss) {
    customToastr.success(window.rssFeedSaveSuccessMessage);
    window.isReloadFunction = 1;
    rssList.getRssList();
  }
  else if (section == sectionType.CustomLink) {
    customToastr.success(window.customLinkSaveSuccessMessage);
    window.isReloadFunction = 1;
    homepageCustomLinks.getCustomLinks();
  }
}

function closeLightBox(id) {
  $("#" + id).remove();
  $("#fade").hide();
}

function sessionTimeOutErrorHandlerLightbox(xhr, lightBoxId) {
  if (xhr.status == 401) {
    closeLightBox(lightBoxId);
    window.location.href = websiteBaseUrl + "?logoff=S";
    return true;
  } else {
    return false;
  }
}

function fireDefaultButtonWithTour(event, target, shouldHoldFormSubmission) {
  if (event.keyCode === 13) {
    if ((typeof (window.alertPageIntroTour) !== "undefined" && window.alertPageIntroTour.isRunning && window.alertPageIntroTour.currentStep() === 4) || (typeof (window.newslettersIntroTour) !== "undefined" && window.newslettersIntroTour.isRunning)) {
      return false;
    } else {
      return fireDefaultButton(event, target, shouldHoldFormSubmission);
    }
  }
  return true;
}

function closeAllLightBoxWithTour(divId) {
  if (($("#divSaveDocumentInDossier").is(":visible") || $("#divSaveDocument").is(":visible") || $("#light-box-dossier-header-add").is(":visible") || $("#lightboxSaveAlert").is(":visible") || $("#light-box-dossier-share").is(":visible")) && ((typeof (dossiersIntroTour) !== "undefined" && dossiersIntroTour.isRunning) || (typeof (alertPageIntroTour) !== "undefined" && alertPageIntroTour.isRunning) || (typeof (window.newslettersIntroTour) !== "undefined" && window.newslettersIntroTour.isRunning) || (typeof (sourceIntroTour) !== "undefined" && sourceIntroTour.isRunning && sourceIntroTour.currentStep() === 8))) return;
  var isSearchProfileLightBox = $("#divSearchProfile").is(":visible");
  if (typeof divId !== "undefined" && divId !== null && $("#" + divId)) {
    $("#" + divId + ".popup").remove();
  } else {
    $(".popup").remove();
  }
  $("#fade").hide();
  if (isSearchProfileLightBox && typeof (searchIntroTour) !== "undefined" && searchIntroTour.isRunning && searchIntroTour.currentStep() === 13) {
    searchIntroTour.nextStep();
  }
}