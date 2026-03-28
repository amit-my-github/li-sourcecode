$(document).ready(function () {
  $("#top-navigation .customers").parent().addClass("active");
  $(".page-navigation #submenu-knowhow").parent().addClass("active bg-primary-active");
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
  window.initViewModelWithData();
});

var saveKnowhowUrl = '';
var deleteKnowhowUrl = '';
var sendMailUrl = '';
var knowhowUrl = '';
var companylistUrl = '';
var itemAlreadyExist = '';
var knowhowType = '';

var actionMode = {
  Add: "ADD",
  Edit: "EDIT",
  Delete: "DELETE"
};

var knowhowVM = {
  name: ko.observable(''),
  email: ko.observable(''),
  telephone: ko.observable(''),
  technicalPersonName: ko.observable(''),
  technicalPersonEmail: ko.observable(''),
  technicalPersonTelephone: ko.observable(''),
  companyId: ko.observable(0),
  customerId: ko.observable(0),
  selectedRegistrationOption: ko.observable(0),
  selectedLibraryItemOption: ko.observable(0),
  selectedPriority: ko.observable(0),
  selectedIntegratedItem: ko.observable(initilizeObject(null)),
  cachedItem: ko.observable(initilizeObject(null)),
  selectedItemIndex: ko.observable(0),
  mode: ko.observable(''),
  note: ko.observable(''),
  sendMail: ko.observable(false),
  syncProgramDownloadPath: ko.observable(''),
  changeOperationMode: ko.observable(false),
  integrationItems: ko.observableArray([]),
  libraryItems: ko.observableArray([]),
  metadataType: ko.observableArray([]),
  registrationCodes: ko.observableArray([]),
  removeintegrationItems: ko.observableArray([]),
  removeIntegartionItem: function (index) {
    $("#errorActionMessageBar").hide();
    $(".validation-summary-errors").hide();
    var match = knowhowVM.integrationItems()[index];
    if (match) {
      knowhowVM.mode(actionMode.Delete);
      match.Operation = actionMode.Delete;
      knowhowVM.integrationItems.remove(match);
      if (!knowhowVM.changeOperationMode()) {
        knowhowVM.removeintegrationItems.push(match);
      }
    }
    $(".validation-summary-errors").hide();
  },
  editIntegrationItem: function (item, itemIndex) {
    $("#errorActionMessageBar1").hide();
    $(".validation-summary-errors").hide();
    knowhowVM.selectedItemIndex(itemIndex);
    openDialog("divaddEditLibrary", 0);
    knowhowVM.mode(actionMode.Edit);
    knowhowVM.selectedLibraryItemOption(item.KnowhowLibrarySystemId);
    knowhowVM.selectedPriority(item.Priority);
    var integrationDetails = initilizeObject(item);
    knowhowVM.selectedIntegratedItem(integrationDetails);
    knowhowVM.cachedItem(item);
  },
  addIntegrationItem: function () {
    var form = $("#frmLightBox");
    if (form.valid()) {
      $("#errorActionMessageBar").hide();
      $("#errorActionMessageBar1").hide();
      $(".validation-summary-errors").hide();
      openDialog("divaddEditLibrary", 0);
      var index = 0;
      if (knowhowVM.libraryItems().length > 0) {
        var libItem = knowhowVM.libraryItems()[0];
        if (libItem && libItem.Id) {
          index = libItem.Id;
        }
      }
      knowhowVM.mode(actionMode.Add);
      knowhowVM.selectedLibraryItemOption(index);
      knowhowVM.selectedPriority(0);
      knowhowVM.selectedIntegratedItem(initilizeObject(null));
    } else {
      $("#frmLightBox .validation-summary-errors").show();
    }
  },
  saveIntegrationItem: function (item) {
    var form = $("#frmLightBox1");
    $("#errorActionMessageBar").hide();
    if (form.valid()) {
      var integrationDetails = initilizeObject(item.selectedIntegratedItem());
      if (knowhowVM.mode() == actionMode.Add) {
          knowhowVM.integrationItems.push(integrationDetails);
        } else {
          knowhowVM.integrationItems.replace(knowhowVM.cachedItem(), integrationDetails);
          knowhowVM.integrationItems.valueHasMutated();
        }
        knowhowVM.saveKnowhowObject();
        knowhowVM.closePopupWindow();
     } else {
      $("#frmLightBox1 .validation-summary-errors").show();
    }
  },
  getSelectedLibraryName: function (id) {
    if (knowhowVM.libraryItems().length > 0) {
      var libName = ko.utils.arrayFirst(knowhowVM.libraryItems(), function (item) {
        return item.Id == id;
      }).Name;
      return libName;
    }
    return '';
  },
  saveKnowhowObject: function () {
    var knowhowViewModel = {
      Name: knowhowVM.name(),
      Email: knowhowVM.email(),
      Telephone: knowhowVM.telephone(),
      TechnicalPersonName: knowhowVM.technicalPersonName(),
      TechnicalPersonEmail: knowhowVM.technicalPersonEmail(),
      TechnicalPersonTelephone: knowhowVM.technicalPersonTelephone(),
      RegistrationCodeId: knowhowVM.selectedRegistrationOption(),
      SyncProgramDownloadPath: knowhowVM.syncProgramDownloadPath(),
      CompanyId: knowhowVM.companyId(),
      IntegrationItems: [],
      SendMail: knowhowVM.sendMail,
      RegistrationCodes: []
    };
    var i;
    if (knowhowVM.removeintegrationItems().length > 0) {
      for (i = 0; i < knowhowVM.removeintegrationItems().length; i++) {
        knowhowViewModel.IntegrationItems.push(knowhowVM.removeintegrationItems()[i]);
      }
    }
    if (knowhowVM.integrationItems().length > 0) {
      for (i = 0; i < knowhowVM.integrationItems().length; i++) {
        knowhowViewModel.IntegrationItems.push(knowhowVM.integrationItems()[i]);
      }
    }

    if (knowhowVM.changeOperationMode()) {
      for (i = 0; i < knowhowVM.integrationItems().length; i++) {
        if (knowhowVM.integrationItems()[i].Operation == actionMode.Edit) {
          knowhowVM.integrationItems()[i].Operation = actionMode.Add;
        }
      }
    }
    if (!$('#divactiveform').hasClass('active')) {
      $('#divactiveform').addClass('active');
    }

    var form = $("#frmLightBox");
    if (form.valid()) {
      displayLoader();
      $.ajax({
        type: 'POST',
        url: saveKnowhowUrl,
        cache: false,
        data: addRequestVerificationToken({ knowhowViewModel: knowhowViewModel }),
        dataType: 'json',
        success: function (result) {
          if (result.success) {
            hideLoader();
            $(".validation-summary-errors").hide();
            knowhowVM.changeOperationMode(false);
            if (result.response) {
              if (result.response.SendMail) {
                window.location = knowhowUrl + "?isSendMailMode=true";
              } else {
                if (result.response.IntegrationItems != null) {
                  knowhowVM.integrationItems('');
                  knowhowVM.integrationItems(result.response.IntegrationItems);
                  knowhowVM.integrationItems.valueHasMutated();
                }
                if (result.response.FrontEndActionMessageViewModel.MessageType == '0') {
                  showSuccessMessage(result.response.FrontEndActionMessageViewModel.Message);
                } else {
                  showErrorMessage(result.response.FrontEndActionMessageViewModel.Message);
                }
              }
            }
          } else {
            hideLoader();
            $("#show-error").show();
          }
        },
        error: function (xhr, textStatus, errorThrown) {
          showAjaxRequestFailMessage(xhr, errorThrown);
        }
      });
    } else {
      $("#frmLightBox .validation-summary-errors").show();
    }
  },
  deleteKnowhowObject: function () {

    $.ajax({
      type: 'POST',
      url: deleteKnowhowUrl,
      data: addRequestVerificationToken({ id: knowhowVM.companyId }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          window.location = companylistUrl;
          knowhowVM.closePopupWindow();
        } else {
          $("#show-error").show();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  openConfirmationDialog: function () {
    openDialog("divdeletelibrary");
  },
  knowhowSendMail: function () {
    var knowhowViewModel = {
      Name: knowhowVM.name(),
      Email: knowhowVM.email(),
      Telephone: knowhowVM.telephone(),
      TechnicalPersonName: knowhowVM.technicalPersonName(),
      TechnicalPersonEmail: knowhowVM.technicalPersonEmail(),
      TechnicalPersonTelephone: knowhowVM.technicalPersonTelephone(),
      SyncProgramDownloadPath: knowhowVM.syncProgramDownloadPath(),
      CompanyId: knowhowVM.companyId(),
      IntegrationItems: [],
      SendMail: false,
      Note: '',
      RegistrationCodes: [],
      RegistrationCodeId: 0
    };
    var i;
    if (knowhowVM.removeintegrationItems().length > 0) {
      for (i = 0; i < knowhowVM.removeintegrationItems().length; i++) {
        knowhowViewModel.IntegrationItems.push(knowhowVM.removeintegrationItems()[i]);
      }
    }
    if (knowhowVM.integrationItems().length > 0) {
      for (i = 0; i < knowhowVM.integrationItems().length; i++) {
        knowhowViewModel.IntegrationItems.push(knowhowVM.integrationItems()[i]);
      }
    }
    knowhowViewModel.RegistrationCodes = knowhowVM.registrationCodes();
    knowhowViewModel.RegistrationCodeId = knowhowVM.selectedRegistrationOption();
    knowhowViewModel.Note = knowhowVM.note();
    $.ajax({
      type: 'POST',
      url: sendMailUrl,
      data: addRequestVerificationToken({ knowhowViewModel: knowhowViewModel }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          if (result.response) {
            showSuccessMessage(result.response.FrontEndActionMessageViewModel.Message);
          }
        } else {
          $("#show-error").show();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  cancelSendMail: function () {
    window.location = knowhowUrl;
  },
  closePopupWindow: function() {
    $(".popup").hide();
    $("#fade").hide();
  }
};

ko.applyBindings(knowhowVM);

function convertToObservable(list) {
  var newList = [];
  $.each(list, function (i, obj) {
    var newObj = {};
    Object.keys(obj).forEach(function (key) {
      newObj[key] = ko.observable(obj[key]);
    });
    newList.push(newObj);
  });
  return newList;
}

function openDialog(lightBoxId, lightBoxWidth) {
  var dlgWidth = 450;
  if (lightBoxWidth != "" && typeof (lightBoxWidth) != "undefined") {
    dlgWidth = lightBoxWidth;
  }
  if (lightBoxWidth > 0) {
    if (!isMobileView()) {
      $("#" + lightBoxId).width(dlgWidth);
    }
  }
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
  hideLoader();
}

function initilizeObject(item) {
  return {
    Id: item ? item.Id : 0,
    AccountName: item ? item.AccountName : '',
    AccountPassword: item ? item.AccountPassword : '',
    RemotePath: item ? item.RemotePath : '',
    CustomerBaseUrl: item ? item.CustomerBaseUrl : '',
    Priority: item ? knowhowVM.selectedPriority() : 0,
    Threshold: item ? item.Threshold : null,
    AccessCode: item ? item.AccessCode : '',
    IsActive: item ? item.IsActive : false,
    Operation: item ? knowhowVM.mode() : '',
    KnowhowLibrarySystemId: item ? knowhowVM.selectedLibraryItemOption() : 0,
    LibrarySystemName: item ? knowhowVM.getSelectedLibraryName(knowhowVM.selectedLibraryItemOption()) : '',
    KnowhowCustomerId: item ? knowhowVM.customerId() : 0,
    
  };
}

function displayPassword() {
  if (knowhowVM.selectedIntegratedItem().AccountPassword != null && knowhowVM.selectedIntegratedItem().AccountPassword != "") {
   $('#accountPassword').attr('type', 'text');
   setTimeout(function () { $('#accountPassword').attr('type', 'password'); }, 2000);
  } 
}

