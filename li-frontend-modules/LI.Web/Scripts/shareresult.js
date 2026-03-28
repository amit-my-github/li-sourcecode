function shareSearchResultsPostData() {
  var form = $("#frmLightBox");
  if (form.valid()) {
    // Post data on ShareDocument/Share for share data to email and Export to pdf
    displayLoader();
    var emailSubject = $("#EmailSubject").val();
    var emailgreeting = $("#EmailGreeting").val();
    var emailText = $("#EmailText").val();
    var emailsignature = $("#EmailSignature").val();
    var isSendCopyToYourself = $("#IsSendCopyToYourself").is(":checked");
    var otherEmailAddress = $("#txtAutocompleteList").val();
    var selectedchkId = [];
    var documentDetails;
    var selectEmail = [];
    var isShareEmail;
    var dossierId = 0;
    var searchType = "";
    var shareOrExportType = $("#ShareOrExportType").val();
    //isShareEmail  it's use for Check its need SocialMedil or Not 
    if (shareOrExportType == window.shareFromSocialMedia) {
      isShareEmail = true;
    } else {
      isShareEmail = false;
    }
    documentDetails = getSelectedDocuments();
    if (typeof documentDetails[0] !== 'undefined' && window.isMultipleSelection) {
      if (typeof window.isCallFromDossier !== 'undefined' && window.isCallFromDossier) {
        $.each(documentDetails, function (key, value) {
          if (value != null) {
            if (value.DossierSearchInformation.IsPendingNote) {
              selectedchkId.push({ DocumentId: value.DossierSearchInformation.NoteId, SpecialDocumentType: getDossierDocumentType(value.ResultDocumentType), IsPendingNote: value.DossierSearchInformation.IsPendingNote });
            } else {
              selectedchkId.push({ DocumentId: value.Id, SpecialDocumentType: getDossierDocumentType(value.ResultDocumentType), IsPendingNote: value.DossierSearchInformation.IsPendingNote });
            }
          }
        });
      } else {
        $.each(documentDetails, function (key, value) {
          if (value != null) {
            selectedchkId.push({ DocumentId: value.Id });
          }
        });
      }
    } else {
      var selectedDocumentId;
      var vm;
      if (typeof searchViewModel !== "undefined" && searchViewModel != null) {
        vm = searchViewModel;
        selectedDocumentId = $("#shareMediaId").val();
        for (var i = 0; i < vm.documents().length; i++) {
          if (vm.documents()[i].Id == selectedDocumentId) {
            selectedchkId.push({ DocumentId: vm.documents()[i].Id });
            break;
          }
        }
      }
      else {
        if (typeof selectedResultDocument != "undefined" && selectedResultDocument != null) {
          if (selectedResultDocument.DossierSearchInformation.IsPendingNote) {
            selectedchkId.push({ DocumentId: selectedResultDocument.DossierSearchInformation.NoteId, SpecialDocumentType: getDossierDocumentType(selectedResultDocument.ResultDocumentType), IsPendingNote: selectedResultDocument.DossierSearchInformation.IsPendingNote });
          } else {
            selectedchkId.push({ DocumentId: selectedResultDocument.Id, SpecialDocumentType: getDossierDocumentType(selectedResultDocument.ResultDocumentType), IsPendingNote: selectedResultDocument.DossierSearchInformation.IsPendingNote });
          }
        }
      }
    }

    if ($('.checkEmail:checked').length) {
      $('.checkEmail:checked').each(function () {
        selectEmail.push($(this).val());
      });
    }
    var searchResult = "";

    if (typeof dossierSearchVM !== 'undefined' && dossierSearchVM != null) {
      searchResult = dossierSearchVM.request;
      searchType = dossierSearchVM.request.SearchType;
    } else if (typeof searchViewModel !== 'undefined' && searchViewModel != null) {
      searchResult = searchViewModel.request;
      if (searchViewModel.request.ViewId !== '' && searchViewModel.request.ViewId !== null && searchViewModel.alertMetaData() != null) {
        searchType = searchViewModel.alertMetaData().ExecutionSearchType;
      } else {
        searchType = searchViewModel.request.SearchType;
      }
    }
    if (typeof searchResult.SearchType !== 'undefined' && searchResult.SearchType != null && searchResult.SearchType == 'ds') {
      dossierId = searchResult.DossierId;
    }

    var emailSearchResult =
    {
      SelectedDocuments: selectedchkId,
      DossierId: dossierId,
      SearchType: searchType
    };

    var model =
    {
      EmailRequest: emailSearchResult,
      EmailSubject: emailSubject,
      EmailText: emailText,
      EmailGreeting: emailgreeting,
      EmailSignature: emailsignature,
      IsSendCopyToYourself: isSendCopyToYourself,
      OtherEmailAddress: otherEmailAddress,
      EmailList: selectEmail,
      IsShareEmail: isShareEmail,
      ShareOrExportType: shareOrExportType
    };

    $.ajax({
      type: 'POST',
      url: window.shareEmailOrMediaUrl,
      data: addRequestVerificationToken(({ request: model })),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          closeAllLightBox();
          hideLoader();
        } else {
          showErrorMessage(result.response);
          hideLoader();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
  else {
    $(".validation-summary-errors").show();
    $("#actionMessages").hide();
  }
}

function shareSearchResultsExportToPdfData() {
  // Post data on ShareDocument/Share for share data to email and Export to pdf
  var form = $("#frmLightBox");
  if (form.valid()) {
    displayLoader();
    var emailSubject = $("#EmailSubject").val();
    var emailText = $("#EmailText").val();
    var isSendCopyToYourself = $("#IsSendCopyToYourself").is(":checked");
    var otherEmailAddress = $("#txtAutocompleteList").val();
    var isExportSubDossierCall = $("#IsExportSubDossierCall").val();
    var subDossierId = $("#SubDossierId").val();
    var selectEmail = [];
    var isShareEmail;
    var dossierId = $("#SelectedDocId").val();
    var hash = $("#Hash").val();
    var shareOrExportType = $("#ShareOrExportType").val();
    //isShareEmail  it's use for Check its need SocialMedil or Not 
    if (shareOrExportType == window.shareFromSocialMedia) {
      isShareEmail = true;

    } else {
      isShareEmail = false;
    }

    if ($('.checkEmail:checked').length) {
      $('.checkEmail:checked').each(function () {
        selectEmail.push($(this).val());
      });
    }
    var model =
    {
      EmailRequest: null,
      EmailSubject: emailSubject,
      EmailText: emailText,
      IsSendCopyToYourself: isSendCopyToYourself,
      OtherEmailAddress: otherEmailAddress,
      EmailList: selectEmail,
      IsShareEmail: isShareEmail,
      DossierId: dossierId,
      Hash: hash,
      DossierType: $("#DossierType").val(),
      ShareOrExportType: shareOrExportType,
      IsExportSubDossierCall: isExportSubDossierCall,
      SubDossierId: subDossierId
    };

    $.ajax({
      type: 'POST',
      url: window.shareEmailOrMediaUrl,
      data: addRequestVerificationToken(({ request: model })),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          closeAllLightBox();
          hideLoader();
        } else {
          clearActionMessages();
          $("#errorActionMessageBar").show();
          $("#errorActionMessageBar").find("span").html(result.response);
          hideLoader();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
  else {
    $(".validation-summary-errors").show();
    $("#actionMessages").hide();
  }
}

function shareOnFacebook() {
  // Post data on ShareDocument/SocialMediaShare for Facebook
  var socialMediaShareRequest =
  {
    ShareType: 'facebook',
    Title: $("#shareMediaTitle").val(),
    Url: $("#shareMediaUrl").val(),
    DocumentId: $("#shareMediaId").val(),
    IsPendingNote: $("#shareMediaIsPendingNote").val()
  };
  $.ajax({
    type: 'POST',
    url: window.socialMediaShare,
    data: addRequestVerificationToken({ socialMediaShareRequest: socialMediaShareRequest }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        window.open(result.response, 'facebookurl');
      }
    },
    error: function () {
      alert(window.applicationErrorMessage);
    }
  });
}

function shareOnTwitter() {
  // Post data on ShareDocument/SocialMediaShare for Twitter
  window.open('about:blank', 'twitterurl');
  var socialMediaShareRequest =
  {
    ShareType: 'twitter',
    Title: $("#shareMediaTitle").val(),
    Url: $("#shareMediaUrl").val(),
    DocumentId: $("#shareMediaId").val(),
    IsPendingNote: $("#shareMediaIsPendingNote").val()
  };
  $.ajax({
    type: 'POST',
    url: window.socialMediaShare,
    data: addRequestVerificationToken({ socialMediaShareRequest: socialMediaShareRequest }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        window.open(result.response, 'twitterurl');
      }
    },
    error: function () {
      alert(window.applicationErrorMessage);
    }
  });
}

function shareOnLinkedin() {
  // Post data on ShareDocument/SocialMediaShare for Linked in
  window.open('about:blank', 'linkedinurl');
  var socialMediaShareRequest =
  {
    ShareType: 'linkedin',
    Title: $("#shareMediaTitle").val(),
    Url: $("#shareMediaUrl").val(),
    DocumentId: $("#shareMediaId").val(),
    IsPendingNote: $("#shareMediaIsPendingNote").val()
  };
  $.ajax({
    type: 'POST',
    url: window.socialMediaShare,
    data: addRequestVerificationToken(({ socialMediaShareRequest: socialMediaShareRequest })),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        window.open(result.response, 'linkedinurl');
      }
    },
    error: function () {
      alert(window.applicationErrorMessage);
    }
  });
}

function deleteRecentEmailAddress(selectedItem) {
  var element = $(selectedItem).parent();
  var emailAddress = element.find(".user-email-address").text();
  if (emailAddress != null && emailAddress != '' && emailAddress != 'undefined') {
    $.ajax({
      type: 'POST',
      url: window.deleteRecentEmailAddressUrl,
      cache: false,
      data: addRequestVerificationToken({ email: emailAddress }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          element.remove();          
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
}