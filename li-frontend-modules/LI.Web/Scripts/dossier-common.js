var openLinkAlertToDossierUrl = "";

function openLinkAlertToDossier() {
  var dossierDocumentId = 0;
  var subDossierId = null;
  var dossierId = null;
  var dossierHash = null;
  if (isLinkToAlertFromDossierPage()) {
    dossierId = selectedDossierDocument.Id;
    dossierHash = selectedDossierDocument.Hash;
  }
  else if (isLinkToAlertFromDossierResultPage()) {
    dossierId = typeof dossierSearchVM.request.DossierId === "number" ? dossierSearchVM.request.DossierId : 0;
    subDossierId = selectedResultDocument.DossierSearchInformation.SubDossierId;
    dossierDocumentId = selectedResultDocument.DossierSearchInformation.DossierDocumentId;
    dossierHash = GetDossierIdHash();
  }
  var linkAlertDossierViewModel =
  {
    DossierId: dossierId,
    SubDossierId: subDossierId,
    Hash: dossierHash,
    DossierDocumentId: dossierDocumentId
  };
  displayLoader();
  openLightBox("divLinkAlertToDossier", 500, openLinkAlertToDossierUrl, "", JSON.stringify({ linkAlertDossierViewModel: linkAlertDossierViewModel }));
}

function isLinkToAlertFromDossierPage() {
  var pageUrl = window.location.href;
  return pageUrl.toLowerCase().indexOf("dossiers") >= 0 && !isDossierResultPage(pageUrl) && typeof selectedDossierDocument !== "undefined" && selectedDossierDocument !== null;
}

function isLinkToAlertFromDossierResultPage() {
  return isDossierResultPage(window.location.href) && selectedResultDocument !== "undefined" && selectedResultDocument !== null && typeof dossierSearchVM !== "undefined" && typeof dossierSearchVM.request !== "undefined";
}

function addAlertInDossier() {
  var selectedAlertId = $("#AlertId").val();
  if (selectedAlertId > 0) {
    var selectedAlertName = $("#AlertId option:selected").text();
    var linkedAlert = {
      DossierAlertMapId: 0,
      AlertId: selectedAlertId,
      AlertName: selectedAlertName,
      Deleted: 0,
      NewResults: 0
    };
    window.alertList.push(linkedAlert);
    $("<div/>", { "id": "alert-" + selectedAlertId, "class": "share-row-item" }).appendTo($("#popup-scroll"));
    $("#alert-" + selectedAlertId).append($("<div/>", { "class": "tag-desc-share", "html": "<span>" + selectedAlertName + "</span>" }));
    $("#alert-" + selectedAlertId).append($("<p/>", { "class": "tag-delete" }).append($("<a/>", { "href": "javascript:void(0)", "class": "delete-icon", "id": "alert-delete-" + selectedAlertId, "title": window.titleDisconnectAlert, "click": function () { removeAlert(this); } })));
    $("#alert-" + selectedAlertId).append($("<div/>", { "class": "clear" }));
    $("#AlertId option:selected").remove();
    window.isAddedOrDeletedAlert = true;
  }
}

function removeAlert(element) {
  var alertId = Number(element.id.replace("alert-delete-", ""));
  $("#AlertId").append(new Option($("#alert-" + alertId + " span").text(), alertId));
  $("#alert-" + alertId).remove();
  var result = window.alertList.filter(function (obj) {
    return Number(obj.AlertId) === alertId;
  });
  var index = window.alertList.indexOf(result[0]);
  if (index > -1 && result[0].DossierAlertMapId === 0) {
    window.alertList.splice(index, 1);
  } else if (index > -1) {
    window.alertList[index].Deleted = true;
    window.isAddedOrDeletedAlert = true;
  } 
}

function validateLinkedAlertList() {
  return typeof window.alertList !== "undefined" && window.alertList !== null && window.alertList.length > 0 && window.isAddedOrDeletedAlert;
}

function linkAlertToDossier() {
  if (validateLinkedAlertList()) {
    displayLoader();
    var linkAlertDossierViewModel = {
      DossierId: $("#DossierId").val(),
      SubDossierId: $("#SubDossierId").val(),
      Hash: $("#Hash").val(),
      AlertId: $("#AlertId").val(),
      DossierDocumentId: $("#DossierDocumentId").val(),
      LinkedAlerts: window.alertList
    };
    $.ajax({
      type: "POST",
      cache: false,
      url: window.saveLinkAlertToDossierUrl,
      data: addRequestVerificationToken({ linkAlertDossierViewModel: linkAlertDossierViewModel }),
      dataType: "json",
      success: function (result) {
        if (result.success) {
          var selectedDossier = null;
          if (isLinkToAlertFromDossierPage() && selectedDossierDocument.hasOwnProperty("IsDossierMappedWithAlert")) {
            selectedDossier = selectedDossierDocument;
          }
          else if (isLinkToAlertFromDossierResultPage()) {
            var vm = dossierSearchVM;
            var selectedDocumentIndex = vm.resultDocuments.indexOf(selectedResultDocument);
            if (selectedDocumentIndex >= 0) {
              vm.getSubdossierSubtitleText(result.response.DocumentData.DossierDocumentId, "sc_" + selectedDocumentIndex, result.response.DocumentData.NewsletterHeaderData.LinkedAlertCount);
            }
            selectedDossier = selectedResultDocument;
          }
          setDossierMappedWithAlert(selectedDossier);
          closeAllLightBox();
          hideLoader();
        } else {
          showErrorMessage(result.response.FrontEndActionMessageViewModel.Message);
          hideLoader();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
        closeAllLightBox();
        hideLoader();
      }
    });
  } else {
    showErrorMessage(window.addOrDeleteAlertMessage);
  }
}

function setDossierMappedWithAlert(dossierObject) {
  if (dossierObject != null && dossierObject.hasOwnProperty("IsDossierMappedWithAlert")) {
    var remainingLinkedAlerts = window.alertList.filter(function (obj) {
      return obj.Deleted !== true;
    });
    if (remainingLinkedAlerts.length > 0) {
      dossierObject.IsDossierMappedWithAlert(true);
    } else {
      dossierObject.IsDossierMappedWithAlert(false);
    }
  }
}