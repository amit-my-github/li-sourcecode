var subSiteInformation = '';
var pubContractInfo = '';
var noContractText = '';
var contractText = '';
var publicationTitleTextMaxLength = 100;
var getPublisherContractUrl = '';
var savePublisherContractUrl = '';
var contractType = 'allin';
var defaultSubSiteId = 0;
var exportUrl = '';
var noAccessCodeAssignmentText = '';
var editCompanyPageUrl = '';
var contractTypes = [];
$(function () {
  initialize();
  ko.applyBindings(publisherVM);
  $("#top-navigation .customers").parent().addClass("active");
  $(".page-navigation #submenu-contract").parent().addClass("active bg-primary-active");
  openInternalContentPanel();
});

var publisherVM = {
  savedPublisher: [],
  companySubSiteAccess: ko.observableArray([]),
  publisherContract: ko.observableArray([]),
  subSiteId: ko.observable(0),
  savePublisherContract: function () {
    var savePublisherContractRequestViewModel = {
      PublishersId: [],
      PublisherContract: [],
      PublicationChanged: [],
      PublisherChanged: []
    };
    var vm = publisherVM;
    if (vm.publisherContract() !== null && vm.publisherContract().length > 0) {
      ko.utils.arrayForEach(vm.publisherContract(), function (item) {
        var pubTilte = [];
        var publisherObj = item;
        if (publisherObj.ContractType() === contractType) {
          savePublisherContractRequestViewModel.PublishersId.push(publisherObj.Id);
        }
        var pStartDate = null;
        var pEndDate = null;
        if (publisherObj.PublisherContractStart !== '') {
          pStartDate = publisherObj.PublisherContractStart;
        }
        if (publisherObj.PublisherContractEnd !== '') {
          pEndDate = publisherObj.PublisherContractEnd;
        }
        var savedPublisherObj = ko.utils.arrayFirst(vm.savedPublisher, function (savedItem) {
          return savedItem.Id === publisherObj.Id;
        });
        if (savedPublisherObj) {
            if (publisherObj.PublisherContractStart !== savedPublisherObj.PublisherContractStart || publisherObj.PublisherContractEnd !== savedPublisherObj.PublisherContractEnd || publisherObj.Remarks !== savedPublisherObj.Remarks || publisherObj.ContractType() !== savedPublisherObj.ContractType) {
            savePublisherContractRequestViewModel.PublisherChanged.push({ Name: publisherObj.Name, Start: publisherObj.PublisherContractStart, End: publisherObj.PublisherContractEnd, Remarks: publisherObj.Remarks, ContractType: publisherObj.ContractType() === contractType ? contractType : '' });
          } 
        }
        ko.utils.arrayForEach(publisherObj.TitleContracts(), function (pubItem) {
          var startDate = null;
          var endDate = null;
          if (pubItem.PublicationContractStart !== '') {
            startDate = pubItem.PublicationContractStart;
          }
          if (pubItem.PublicationContractEnd !== '') {
            endDate = pubItem.PublicationContractEnd;
          }
          pubTilte.push({ Id: pubItem.Id, PublisherId: publisherObj.Id, StartDate: startDate, EndDate: endDate, Type: 'R' });
          var savedPublicationObj = ko.utils.arrayFirst(savedPublisherObj.TitleContracts, function (savedItem) {

            return savedItem.Id === pubItem.Id;
          });
          if (savedPublicationObj) {
            if (pubItem.PublicationContractStart !== savedPublicationObj.PublicationContractStart) {
              savePublisherContractRequestViewModel.PublicationChanged.push({ Name: publisherObj.Name, Start: pubItem.PublicationContractStart, End: pubItem.PublisherContractEnd, Title: pubItem.Title });
            } else if (pubItem.PublicationContractEnd !== savedPublicationObj.PublicationContractEnd) {
              savePublisherContractRequestViewModel.PublicationChanged.push({ Name: publisherObj.Name, Start: pubItem.PublicationContractStart, End: pubItem.PublicationContractEnd, Title: pubItem.Title });
            }
          }
        });
        
        if (pubTilte.length > 0) {
          savePublisherContractRequestViewModel.PublisherContract.push({ Id: publisherObj.Id, StartDate: pStartDate, EndDate: pEndDate, Remarks: publisherObj.Remarks, ContractType: publisherObj.ContractType() === contractType ? contractType : '', PublicationTitleContracts: pubTilte });
        } else {
          savePublisherContractRequestViewModel.PublisherContract.push({ Id: publisherObj.Id, StartDate: pStartDate, EndDate: pEndDate, Remarks: publisherObj.Remarks, ContractType: publisherObj.ContractType() === contractType ? contractType : '', PublicationTitleContracts: null });
        }
      });
      var form = $("#frmLightBox");
      if (!form.valid()) {
        $(".validation-summary-errors").show();
        return;
      }
      displayLoader();
      $(".message-bar").hide();
      $.ajax({
        type: 'POST',
        url: window.savePublisherContractUrl,
        cache: false,
        data: addRequestVerificationToken({ subSiteId: vm.subSiteId(), saveRequestViewModel: savePublisherContractRequestViewModel }),
        dataType: 'json',
        success: function (result) {
          if (result.Status.toLowerCase() === 'success') {
            if (result.FrontEndActionMessageViewModel !== null) {
              showSuccessMessage(result.FrontEndActionMessageViewModel.Message);
              $("html, body").animate({ scrollTop: 0 }, 1000);
            }
            if (result.PublisherContractViewModel !== null && result.PublisherContractViewModel.PublishersContracts !== null && result.PublisherContractViewModel.PublishersContracts.length > 0) {
              var tempPubContractInfo = result.PublisherContractViewModel.PublishersContracts;
              if (tempPubContractInfo) {
                var arr = [];
                var pub = null;
                for (var i = 0, len = tempPubContractInfo.length; i < len; i++) {
                  if (tempPubContractInfo[i].Id === 0) {
                    pub = tempPubContractInfo[i];
                    pub.Name = window.noAccessCodeAssignmentText;
                  } else {
                    vm.savedPublisher.push({ Id: tempPubContractInfo[i].Id, Name: tempPubContractInfo[i].Name, ContractType: tempPubContractInfo[i].ContractType === '' ? '-1' : tempPubContractInfo[i].ContractType, Remarks: tempPubContractInfo[i].Remarks, PublisherContractStart: tempPubContractInfo[i].ContractStartDate !== null ? getDate(tempPubContractInfo[i].ContractStartDate) : '', PublisherContractEnd: tempPubContractInfo[i].ContractEndDate !== null ? getDate(tempPubContractInfo[i].ContractEndDate) : '', TitleContracts: getTitleContractData(tempPubContractInfo[i].TitleContracts) });
                    arr.push(new PublisherContract(tempPubContractInfo[i].Id, tempPubContractInfo[i].Name, tempPubContractInfo[i].ContractType, tempPubContractInfo[i].Remarks, tempPubContractInfo[i].ContractStartDate, tempPubContractInfo[i].ContractEndDate, getPublicationData(tempPubContractInfo[i].TitleContracts)));
                  }
                }
                if (pub !== null) {
                  vm.savedPublisher.push({ Id: pub.Id, Name: pub.Name, ContractType: pub.ContractType === '' ? '-1' : pub.ContractType, Remarks: pub.Remarks, PublisherContractStart: pub.ContractStartDate, PublisherContractEnd: pub.ContractEndDate, TitleContracts: getTitleContractData(pub.TitleContracts) });
                  arr.push(new PublisherContract(pub.Id, pub.Name, pub.ContractType, pub.Remarks, pub.ContractStartDate, pub.ContractEndDate, getPublicationData(pub.TitleContracts)));
                }
                vm.publisherContract(arr);

              }
            }
          } else if (result.Status.toLowerCase() === 'invalid_contract_date') {
            showErrorMessage(result.FrontEndActionMessageViewModel.Message);
            $("html, body").animate({ scrollTop: 0 }, 1000);
          }
        },
        complete: function () {
          hideLoader();
          openInternalContentPanel();

        },
        error: function (xhr, textStatus, errorThrown) {
          showAjaxRequestFailMessage(xhr, errorThrown);
          hideLoader();
        }
      });
    }
  },
  datePickerBinding: function (event) {
    var selector = '#' + 'tab_' + event.Id + ' .date-calendar-box';
    $(selector).each(function () {
      $(this).attr("autocomplete", "off").datepicker({
        changeMonth: true,
        changeYear: true,
        showButtonPanel: true,
        showOtherMonths: true,
        selectOtherMonths: true,
        dateFormat: 'dd-mm-yy',
        yearRange: "1990:2050"
      });
    });
  },
  changeSubSite: function () {
    $(".message-bar").hide();
    getPublisherContractBySubSiteId();
  }
};

function initialize() {
  var vm = publisherVM;
  if (window.defaultSubSiteId > 0) {
    vm.subSiteId(window.defaultSubSiteId);
  }
  if (window.subSiteInformation !== '') {
    var subSiteData = JSON.parse(window.subSiteInformation);
    if (subSiteData != null && subSiteData !== '') {
      vm.companySubSiteAccess(subSiteData);
    }
  }
  if (window.pubContractInfo !== '') {
    var tempPubContractInfo = JSON.parse(window.pubContractInfo);
    if (tempPubContractInfo) {
      var arr = [];
      var pub = null;
      for (var i = 0, len = tempPubContractInfo.length; i < len; i++) {
        if (tempPubContractInfo[i].Id === 0) {
          pub = tempPubContractInfo[i];
          pub.Name = window.noAccessCodeAssignmentText;
        } else {
          vm.savedPublisher.push({ Id: tempPubContractInfo[i].Id, Name: tempPubContractInfo[i].Name, ContractType: tempPubContractInfo[i].ContractType === '' ? '-1' : tempPubContractInfo[i].ContractType, Remarks: tempPubContractInfo[i].Remarks, PublisherContractStart: tempPubContractInfo[i].ContractStartDate !== null ? getDate(tempPubContractInfo[i].ContractStartDate) : '', PublisherContractEnd: tempPubContractInfo[i].ContractEndDate !== null ? getDate(tempPubContractInfo[i].ContractEndDate) : '', TitleContracts: getTitleContractData(tempPubContractInfo[i].TitleContracts) });
          arr.push(new PublisherContract(tempPubContractInfo[i].Id, tempPubContractInfo[i].Name, tempPubContractInfo[i].ContractType, tempPubContractInfo[i].Remarks, tempPubContractInfo[i].ContractStartDate, tempPubContractInfo[i].ContractEndDate, getPublicationData(tempPubContractInfo[i].TitleContracts)));
        }
      }
      if (pub !== null) {
        vm.savedPublisher.push({ Id: pub.Id, Name: pub.Name, ContractType: pub.ContractType === '' ? '-1' : pub.ContractType, Remarks: pub.Remarks, PublisherContractStart: pub.ContractStartDate, PublisherContractEnd: pub.ContractEndDate, TitleContracts: getTitleContractData(pub.TitleContracts) });
        arr.push(new PublisherContract(pub.Id, pub.Name, pub.ContractType, pub.Remarks, pub.ContractStartDate, pub.ContractEndDate, getPublicationData(pub.TitleContracts)));
      }
      vm.publisherContract(arr);
    }
  }
}

function PublisherContract(id, name, contractType, remarks, startDate, endDate, publicationContract) {
  this.Id = id;
  this.Name = name;
  this.ContractType = ko.observable(contractType);
  this.Remarks = remarks;
  this.PublisherContractStart = startDate !== null ? getDate(startDate) : '';
  this.PublisherContractEnd = endDate !== null ? getDate(endDate) : '';
  this.TitleContracts = ko.observableArray(publicationContract);
  this.IsContractDefine = startDate !== null || endDate !== null || isPublicationTitleContractDefine(this.TitleContracts) || contractType === 'allin';
}

function PublicationTitleContract(id, title, code, startDate, endDate) {
  this.Id = id;
  this.Title = title;
  this.Code = code;
  this.PublicationContractStart = startDate !== null ? getDate(startDate) : '';
  this.PublicationContractEnd = endDate !== null ? getDate(endDate) : '';
  this.IsPublicationTitleContractDefine = startDate !== null || endDate !== null;
}

function getPublicationData(publicationContract) {
  var publicationContractItems = [];
  for (var i = 0, len = publicationContract.length; i < len; i++) {
    publicationContractItems.push(new PublicationTitleContract(publicationContract[i].Id, publicationContract[i].Title, publicationContract[i].Code, publicationContract[i].ContractStartDate, publicationContract[i].ContractEndDate));
  }
  return publicationContractItems;
}

function getTitleContractData(publicationContract) {
  var publicationContractItems = [];
  for (var i = 0, len = publicationContract.length; i < len; i++) {
    publicationContractItems.push({ Id: publicationContract[i].Id, Title: publicationContract[i].Title, Code: publicationContract[i].Code, PublicationContractStart: publicationContract[i].ContractStartDate !== null ? publicationContract[i].ContractStartDate : '', PublicationContractEnd: publicationContract[i].ContractEndDate !== null ? publicationContract[i].ContractEndDate : '' });
  }
  return publicationContractItems;
}

function isPublicationTitleContractDefine(publicationContract) {
  for (var i = 0, len = publicationContract().length; i < len; i++) {
    if (publicationContract()[i].IsPublicationTitleContractDefine) {
      return true;
    }
  }
  return false;
}

function getDate(date) {
  var contractDate = new Date(date);
  var mm = contractDate.getMonth() + 1;
  var dd = contractDate.getDate();
  var customDate = (dd <= 9 ? 0 + '' + dd : dd) + '-' + (mm <= 9 ? 0 + '' + mm : mm) + '-' + contractDate.getFullYear();
  return customDate.substring(0, 10);
}

function trimText(value) {
  var textMaxLength = window.publicationTitleTextMaxLength;
  if (typeof textMaxLength !== 'number') {
    textMaxLength = 100;
  }
  if (typeof value !== "undefined" && value !== null && value.length > textMaxLength) {
    return value.substring(0, textMaxLength - 1) + ' [...] ';
  }
  return value;
}

function getPublisherContractBySubSiteId() {
  var vm = publisherVM;
  displayLoader();
  $.ajax({
    type: 'GET',
    url: window.getPublisherContractUrl,
    cache: false,
    data: { subSiteId: vm.subSiteId() },
    success: function (result) {
      if (result) {
        if (result.PublishersContracts != null) {
          var temp = result.PublishersContracts;
          var arr = [];
          var pub = null;
          for (var i = 0, len = temp.length; i < len; i++) {
            if (temp[i].Id === 0) {
              pub = temp[i];
              pub.Name = window.noAccessCodeAssignmentText;
            } else {
              arr.push(new PublisherContract(temp[i].Id, temp[i].Name, temp[i].ContractType, temp[i].Remarks, temp[i].ContractStartDate, temp[i].ContractEndDate, getPublicationData(temp[i].TitleContracts)));
              vm.savedPublisher.push({ Id: temp[i].Id, Name: temp[i].Name, ContractType: temp[i].ContractType === '' ? '-1' : temp[i].ContractType, Remarks: temp[i].Remarks, PublisherContractStart: temp[i].ContractStartDate !== null ? getDate(temp[i].ContractStartDate) : '', PublisherContractEnd: temp[i].ContractEndDate !== null ? getDate(temp[i].ContractEndDate) : '', TitleContracts: getTitleContractData(temp[i].TitleContracts) });
            }
          }
          if (pub !== null) {
            arr.push(new PublisherContract(pub.Id, pub.Name, pub.ContractType, pub.Remarks, pub.ContractStartDate, pub.ContractEndDate, getPublicationData(pub.TitleContracts)));
            vm.savedPublisher.push({ Id: pub.Id, Name: pub.Name, ContractType: pub.ContractType === '' ? '-1' : pub.ContractType, Remarks: pub.Remarks, PublisherContractStart: pub.ContractStartDate !== null ? getDate(pub.ContractStartDate) : '', PublisherContractEnd: pub.ContractEndDate !== null ? getDate(pub.ContractEndDate) : '', TitleContracts: getTitleContractData(pub.TitleContracts) });
          }
          vm.publisherContract([]);
          vm.publisherContract(arr);
        } else {
          vm.publisherContract([]);
          if (result.FrontEndActionMessageViewModel !== null) {
            showErrorMessage(result.FrontEndActionMessageViewModel.Message);
            $("html, body").animate({ scrollTop: 0 }, 1000);
          }
        }
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    },
    complete: function () {
      hideLoader();
      openInternalContentPanel();
    }
  });
}

function openInternalContentPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
  bindClick();
}

function bindClick() {
  $("#btnBack").click(function () {
    window.location = editCompanyPageUrl;
  });
}



