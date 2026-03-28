function editDossier() {
  editDossierClearActionMessages();
  var editDossierViewModel =
 {
   DossierId: $('#DossierId').val(),
   Name: $('#Name').val(),
   Remarks: $('#Remarks').val(),
   Hash: $('#Hash').val(),
   OwnerId: $('#OwnerId').val()
 };
  var form = $('#frmLightBox');
  if (form.valid()) {
    $.ajax({
      type: 'POST',
      cache: false,
      url: window.editDossierPostUrl,
      data: addRequestVerificationToken({ editDossierViewModel: editDossierViewModel }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          editDossierCallBack();
          refreshPage(window.location.href);
        } else {
          showErrorMessage(result.response.FrontEndActionMessageViewModel.Message);
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  } else {
    $(".validation-summary-errors").show();
  }
}

function editDossierClearActionMessages() {
  $(".validation-summary-errors").hide();
  $("#errorActionMessageBar").hide();
  $("#successActionMessageBar").hide();
}

function tagDossier() {
  $("#action-message-bar").hide();
  var id = $('#DossierId').val();
  var addTags = $('#AddTags').val();
  var selectedTagsItem = [];
  $('.popup-scroll-container input:checked').each(function () {
    selectedTagsItem.push(this.id);
  });

  var tagItemsViewModels = JSON.parse(object);
  var tagDossierViewModel =
  {
    DossierId: id,
    SelectedTagsItem: selectedTagsItem,
    AddTags: addTags,
    TagItemsViewModels: tagItemsViewModels,
    Hash: $('#Hash').val(),
  };
  var form = $('#frmLightBox');
  if (form.valid()) {
    $.ajax({
      type: 'POST',
      cache: false,
      url: tagDossierPostUrl,
      data: addRequestVerificationToken({ tagDossierViewModel: tagDossierViewModel }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          closeAllLightBox();
          refreshPage(window.location.href);
        } else {
          $("#action-message-bar").show();
          $("#actionMessage").text(result.response);
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
}

function changeDossierOwner() {
  displayLoader();
  var dossierOwnerList = [];
  var x = $("#frmLightBox").serializeArray();
  var controlcount = 0;
  $.each(x, function (i, field) {
    if (field.name == 'modelitem.Owners.Keys') {
      dossierOwnerList.push({ DossierId: $('#l_' + controlcount).val(), NewOwnerId: field.value,MappedAlertIds:[] });
      controlcount++;
    }
  });
  if (dossierOwnerList.length > 0) {
    if ($("#hdnNewsletter").val() === 'true') {
      $("input:checkbox[chktype='mapped_alert']").each(function () {
        if ($(this).is(':checked')) {
          dossierOwnerList[0].MappedAlertIds.push($(this).attr("id"));
        }
      });
    }
  }
  $.ajax({
    type: 'POST',
    cache: false,
    url: saveChangeDossierOwnerUrl,
    data: addRequestVerificationToken({ dossierOwners: dossierOwnerList }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        closeAllLightBox();
        hideLoader();
        refreshPage(window.location.href);
      } else {
        $("#error-message-bar").show();
        $("#errorMessage").text(result.response);
        hideLoader();
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function deleteDossier() {
  var form = $("#frmLightBox");
  var deleteDossierPostUrl = form[0].action;
  var selectedIds = JSON.parse(window.selectedDossiers);
  var selectedDossiers = [];
  
  for (var i = 0; i < selectedIds.length; i++) {
    selectedDossiers.push({ DossierId: selectedIds[i].DossierId, DossierName: selectedIds[i].DossierName });
  }
  
  var deleteDossierViewModel =
  {
    SelectedDossiers: selectedDossiers,
    IsSendNotificationEmailToSharedUsers: $('#IsSendNotificationEmailToSharedUsers').prop('checked')
  };
  $.ajax({
    type: 'POST',
    cache: false,
    url: deleteDossierPostUrl,
    data: addRequestVerificationToken({ deleteDossierModel: deleteDossierViewModel }),
    dataType: 'json',
    success: function () {
      closeAllLightBox();
      var pageUrl = window.location.href;
      refreshPage(pageUrl);
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}
