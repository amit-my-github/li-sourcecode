var callFrom = {
  SearchResult: "SR",
  SourcesSearch: "SS",
  SourcePreview: "SP",
  Search: "SE",
  ComprehensiveSearch: "NCS",
  DossierSearch: "DS",
  EcliSearch: "SE_ECLI",
  SourceAndCatalog: "sc"
};
var isAvailable = true;
var callfrom = "";
var toastrTimeout = 7000;
$(document).ready(function () {
  $("div[name='addConnectionBlock']").click(function () {
    var lastnameId = $('div[id^="div_IsNewsletterChild_"]:last').attr('id');
    var splitId = lastnameId.split('_');
    var index = Number(splitId[2]) + 2;
    var newsletterDiv = $('div[id^="div_IsNewsletterChild_"]:last');
    var connectionBlock = newsletterDiv.clone().prop('id', 'div_IsNewsletterChild_' + index);
    $(connectionBlock).find('[id^="DossierId_"]').attr("id", "DossierId_" + index);
    $(connectionBlock).find('[id^="DossierId_"]  option:selected').removeAttr('selected');
    $(connectionBlock).find('[id^="DossierId_"]').removeAttr('disabled');
    $(connectionBlock).find('[id^="SubDossierId_"]').removeAttr('disabled');
    $(connectionBlock).find('[id^="SubDossierId_"]').attr("id", "SubDossierId_" + index);
    $(connectionBlock).find('[id^="newsletter-name_"]').attr("id", "newsletter-name_" + index);
    $(connectionBlock).find('[id^="subdossier-name_"]').attr("id", "subdossier-name_" + index);
    $(connectionBlock).find('[id^="create-subdossier_"]').attr("id", "create-subdossier_" + index).attr("style", "display: none;");
    $(connectionBlock).find('[id^="create-newsletter_"]').attr("id", "create-newsletter_" + index).attr("style", "display: none;");
    if (index != 2) {
      $(connectionBlock).find('[id^="removeLink_"]').attr("id", "removeLink_" + index);
    }
    $(connectionBlock).insertAfter('div[id^="div_IsNewsletterChild_"]:last');
    $("#div_IsNewsletterChild_" + index).show();
    $("#SubDossierId_" + index + " option").filter(function () {
      return ($(this).val().trim() != "" && $(this).val().trim() != "-1" && $(this).val().trim() != "0");
    }).remove();
  });


  $("#IsShowOnHomepage").change(function () {
    if (typeof (alertPageIntroTour) !== "undefined" && alertPageIntroTour.isRunning && alertPageIntroTour.currentStep() === 8) {
      if ($(this).is(":checked")) {
        alertPageIntroTour.nextStep();
      }
    }
  });
});

$(".slide-toggle").click(function (e) {
  $(".uitgebreide").css('display', 'block');
  $(".slide-toggle").css('display', 'none');
  $("#IsAdvanceMode").val(true);
  if ($('#IsCallFromHomepage').val() === '' || $('#IsCallFromHomepage').val() != "True") {
    $('#IsEmail').attr("checked", true);
    $("#div_Email").show();
  }
  $("#Frequency").val('N');
  if (typeof (alertPageIntroTour) !== "undefined" && alertPageIntroTour.isRunning && alertPageIntroTour.currentStep() === 6) {
    alertPageIntroTour.nextStep();
  }
  if (typeof (window.newslettersIntroTour) !== "undefined" && window.newslettersIntroTour.isRunning && window.newslettersIntroTour.currentStep() === 18) {
    window.newslettersIntroTour.nextStep();
  }
});

$("#IsEmail").change(function () {
  if (this.checked) {
    $("#div_Email").show();

  } else {
    $("#div_Email").hide();
    if (typeof (window.newslettersIntroTour) !== "undefined" && window.newslettersIntroTour.isRunning && window.newslettersIntroTour.currentStep() === 19) {
      window.newslettersIntroTour.nextStep();
    }
  }
});

$("#IsNewsletter").change(function () {
  if (this.checked) {
    $("#div_IsNewsletter").show();
    if (typeof (window.newslettersIntroTour) !== "undefined" && window.newslettersIntroTour.isRunning && window.newslettersIntroTour.currentStep() === 20) {
      window.newslettersIntroTour.nextStep();
    }
  } else {
    $("#div_IsNewsletter").hide();
  }
});

$("#Frequency").change(function () {
  if ($(this).val() == "W") {
    $("#div_DropDownDays").show();
  } else {
    $("#div_DropDownDays").hide();
  }
});


$(document).on('change', 'select[id^="DossierId_"]', function () {
  var dossierid = this.id;
  var index = dossierid.replace("DossierId_", "");
  var alertSubdossierList = {
    SubDossierId: null,
    DossierId: 0,
    NewsletterName: "",
    SubDossierName: "",
    Index: index,
    LinkedAlertNewsletterId: 0,
    IsDeleted: false
  };
  $('#create-newsletter_' + index).hide();
  $('#newsletter-name_' + index).val('');
  if ($(this).val() !== '' && $(this).val() !== 'null') {
    if ($(this).val() === '-1') {
      $('#create-newsletter_' + index).show();
      $("#SubDossierId_" + index + ' option:not(:first)').remove();
      $("#SubDossierId_" + index).append($("<option/>").val(-1).text(window.createSubDossierOption));
    } else {
      var selectedOptions = $("[id^='DossierId_']");
      for (var i = 0; i < selectedOptions.length; i++) {
        if (selectedOptions[i].id != this.id) {
          if ($(this).val() != "" && $('#div_IsNewsletterChild_' + selectedOptions[i].id.replace("DossierId_", "")).css('display') != 'none') {
            if (selectedOptions[i].value == $(this).val()) {
              $('#errormessage').css('display', 'block');
              $(".validation-summary-errors").hide();
              $(".message-bar").css('display', 'none');
              $(this).val("");
            } else {
              $('#errormessage').css('display', 'none');
            }
          }
        }
      }
      if ($(this).val() == "") {
        $("#SubDossierId_" + index + " option").filter(function () {
          return ($(this).val().trim() != "" && $(this).val().trim() != "-1" && $(this).val().trim() != "0");
        }).remove();
      } else {
        for (var j = 0; j < window.linkedAlertDossier.length; j++) {
          if (window.linkedAlertDossier[j].DossierId == $(this).val() && window.linkedAlertDossier.length != 0 && window.linkedAlertDossier[j].IsDeleted == true) {
            $("#div_IsNewsletterChild_" + selectedOptions[j].id.replace("DossierId_", "")).show();
            window.linkedAlertDossier[j].IsDeleted = false;
            $("#div_IsNewsletterChild_" + index).remove();
            isAvailable = false;
          }
        }
        getSubDossierListForSaveAlert($(this).val(), index);
      }
      var data = window.linkedAlertDossier.filter(function (obj) {
        return obj.Index == index;
      });
      var indexValue = window.linkedAlertDossier.indexOf(data[0]);
      if (indexValue > -1) {
        window.linkedAlertDossier[indexValue].DossierId = $(this).val();
      } else {
        alertSubdossierList.DossierId = $(this).val();
        if (isAvailable) {
          window.linkedAlertDossier.push(alertSubdossierList);
        }
      }
      if (typeof (window.newslettersIntroTour) !== "undefined" && window.newslettersIntroTour.isRunning && window.newslettersIntroTour.currentStep() === 21) {
        window.newslettersIntroTour.nextStep();
      }
    }
  } else {
    var dt = window.linkedAlertDossier.filter(function (obj) {
      return obj.Index == index;
    });
    var indexDt = window.linkedAlertDossier.indexOf(dt[0]);
    if (indexDt > -1) {
      window.linkedAlertDossier[indexDt].DossierId = $(this).val();
    } else {
      alertSubdossierList.DossierId = $(this).val();
      if (isAvailable) {
        window.linkedAlertDossier.push(alertSubdossierList);
      }
    }
  }
});

$(document).on('change', 'select[id^="SubDossierId_"]', function () {
  var subDossierId = $(this).val();
  var subDossierElementId = this.id;
  var index = subDossierElementId.replace("SubDossierId_", "");
  $('#create-subdossier_' + index).hide();
  $('#subdossier-name_' + index).val('');
  if (subDossierId === '-1') {
    $('#create-subdossier_' + index).show();
    if (typeof (window.newslettersIntroTour) !== "undefined" && window.newslettersIntroTour.isRunning && window.newslettersIntroTour.currentStep() === 22) {
      window.newslettersIntroTour.nextStep();
    }
  }
  var dossierId = $('#DossierId_' + index).val();
  var result = window.linkedAlertDossier.filter(function (obj) {
    return obj.DossierId == dossierId && obj.IsDeleted == false;
  });
  var arrayindex = window.linkedAlertDossier.indexOf(result[0]);
  if (arrayindex > -1) {
    window.linkedAlertDossier[arrayindex].SubDossierId = subDossierId === "0" ? null : $(this).val();
  }
});

function getSubDossierListForSaveAlert(id, index) {
  $.ajax({
    type: 'POST',
    cache: false,
    url: window.fillSubDossierDataUrl + id,
    data: addRequestVerificationToken({ id: id }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        if (result.response) {
          $('#create-subdossier_' + index).hide();
          $('#SubDossierId_' + index + ' option:not(:first)').remove();
          $("#SubDossierId_" + index).append($("<option/>").val(-1).text(window.createSubDossierOption));
          $.each(result.response, function (key, value) {
            $("#SubDossierId_" + index).append($("<option/>").val(key).text(value));
          });
        }

      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function saveAlertRequest(actionId) {
  if ($('#IsCallFromHomepage').val() === 'True' && actionId != "btnSaveAlert") {
    $("#div_SaveAlert").css('display', 'block');
    $("#div_ConfirmSaveDateFilterPopUp").css("display", "none");
    return;
  }
  var list = $('[id^="DossierId_"]');
  var index;
  for (var i = 0; i < list.length; i++) {
    index = list[i].id.replace("DossierId_", "");
    var dossierId = $('#DossierId_' + index).val();
    var subDossierId = $("#SubDossierId_" + index).val();
    if ($("#DossierId_" + index).val() == '-1') {
      var dossierName = $.trim($("#newsletter-name_" + index).val());
      var alertSubdossierList = {
        SubDossierId: null,
        DossierId: -1,
        DossierName: dossierName,
        SubDossierName: null,
        Index: index,
        LinkedAlertNewsletterId: 0,
        IsDeleted: false
      };
      if (subDossierId == '-1' || subDossierId == "" || subDossierId == "0") {
        var data = window.linkedAlertDossier.filter(function (obj) {
          return obj.Index == index;
        });
        var indexValue = window.linkedAlertDossier.indexOf(data[0]);
        var subDossierName = $.trim($("#subdossier-name_" + index).val());
        if (indexValue > -1) {
          window.linkedAlertDossier[indexValue].DossierName = dossierName;
          window.linkedAlertDossier[indexValue].DossierId = -1;
          if (subDossierId == "-1") {
            window.linkedAlertDossier[indexValue].SubDossierName = subDossierName;
            window.linkedAlertDossier[indexValue].SubDossierId = -1;
          } else {
            window.linkedAlertDossier[indexValue].SubDossierName = null;
            window.linkedAlertDossier[indexValue].SubDossierId = null;
          }
        } else {
          if (subDossierId === "-1" && subDossierName !== null && subDossierName !== "") {
            alertSubdossierList.SubDossierName = subDossierName;
            alertSubdossierList.SubDossierId = -1;
          }
          window.linkedAlertDossier.push(alertSubdossierList);
        }
      }
    }
    else if (subDossierId == '-1') {
      var result = window.linkedAlertDossier.filter(function (obj) {
        return obj.DossierId == dossierId && obj.IsDeleted == false;
      });
      var arrayindex = window.linkedAlertDossier.indexOf(result[0]);
      if (arrayindex > -1) {
        window.linkedAlertDossier[arrayindex].SubDossierName = $("#subdossier-name_" + index).val();
        window.linkedAlertDossier[arrayindex].SubDossierId = -1;
      }
    }
  }
  var form = $("#frmLightBox");
  if (form.valid()) {
    var lightBoxObject = $('#lightboxSaveAlert');
    $(".validation-summary-errors").hide();
    var alertViewModel = {
      Name: '',
      Remarks: '',
      IsShowOnHomepage: false,
      IsEmail: true,
      Frequency: '',
      Day: '',
      IsNewsletter: false,
      SubDossierId: null,
      DossierId: null,
      SearchInfo: null,
      SearchType: '',
      IsEdit: null,
      Id: null,
      IsAdvanceMode: false,
      DateFilterStartValue: '',
      DateFilterEndValue: '',
      Sources: [],
      Hash: '',
      AppliedFilterSuggestions: [],
      DossierName: '',
      SubDossierName: '',
      MappedAlertDossiers: window.linkedAlertDossier,
      IsSeparateCc: false,
      IsMultiSourceSelected: false
    };
    alertViewModel.Hash = $('#Hash', lightBoxObject).val();
    alertViewModel.Name = $('#txt_Name', lightBoxObject).val();
    if ($('#IsEditSearchProfile').val() === 'True') {
      alertViewModel.IsEditSearchProfile = true;
      alertViewModel.Id = $('#hdnAlertId').val();
    }
    if ($("#IsSeparateCc").is(":checked")) {
      alertViewModel.IsSeparateCc = true;
    }
    if (actionId === "btnOverrideNo") {
      $("#frmLightBox").submit(function (e) {
        e.preventDefault();
      });
      $("#div_SaveAlert").css('display', 'block');
      $("#div_ConfirmSaveDateFilterPopUp").css("display", "none");
      return;
    } else {
      if (actionId === 'btnEditAlert') {
        alertViewModel.IsEdit = true;
        alertViewModel.Id = $('#hdnAlertId').val();
      }
      if ($('#IsCallFromHomepage').val() === 'True') {
        alertViewModel.IsShowOnHomepage = true;
        if (!$("#IsShowOnHomepage").is(":checked")) {
          alertViewModel.IsShowOnHomepage = false;
        }
        alertViewModel.IsCallFromHomepage = true;
        alertViewModel.IsEmail = false;
        if ($("#IsEmail").is(":checked")) {
          alertViewModel.IsEmail = true;
          alertViewModel.Frequency = $("#Frequency", lightBoxObject).find('option:selected').attr('value');
          if (alertViewModel.Frequency === 'W') {
            alertViewModel.Day = $("#Day", lightBoxObject).find('option:selected').attr('value');
          }
        }
      }
      if ($('#IsAdvanceMode').val() === 'true') {
        alertViewModel.IsAdvanceMode = true;
        alertViewModel.Remarks = $('#Remarks', lightBoxObject).val();
        if ($("#IsShowOnHomepage").is(":checked")) {
          alertViewModel.IsShowOnHomepage = true;
        }
        if ($("#IsEmail").is(":checked")) {
          alertViewModel.IsEmail = true;
          alertViewModel.Frequency = $("#Frequency", lightBoxObject).find('option:selected').attr('value');
          if (alertViewModel.Frequency === 'W') {
            alertViewModel.Day = $("#Day", lightBoxObject).find('option:selected').attr('value');
          }
        } else {
          alertViewModel.IsEmail = false;
        }

        if ($("#IsNewsletter").is(":checked")) {
          alertViewModel.IsNewsletter = true;
          for (var d = 0; d < window.linkedAlertDossier.length; d++) {
            if (window.linkedAlertDossier[d].DossierId != null && window.linkedAlertDossier[d].DossierId == -1 && (window.linkedAlertDossier[d].DossierName == null || window.linkedAlertDossier[d].DossierName == '') && window.linkedAlertDossier[d].IsDeleted == false) {
              $('#newsletter-name_' + window.linkedAlertDossier[d].Index, lightBoxObject).addClass("input-validation-error");
              showErrorMessage(window.newsletterRequiredMessage);
              return;
            }
            if (window.linkedAlertDossier[d].SubDossierId != null && window.linkedAlertDossier[d].SubDossierId == -1 && (window.linkedAlertDossier[d].SubDossierName == null || window.linkedAlertDossier[d].SubDossierName == '') && window.linkedAlertDossier[d].IsDeleted == false) {
              $('#subdossier-name_' + window.linkedAlertDossier[d].Index, lightBoxObject).addClass("input-validation-error");
              showErrorMessage(window.subDossierRequiredMessage);
              return;
            }
          }
        }
      }
      if (actionId !== "btnEditAlert") {
        callfrom = $("#CallFrom").val();
        if ($('#IsCallFromHomepage').val() === 'True') {
          callfrom = "";
          alertViewModel.SearchType = "bs";
          alertViewModel.SearchInfo = new InitSearchInfoForBs($('#txt_Name', lightBoxObject).val(), window.defaultSortByNsp, "");
        }
        switch (callfrom) {
          case callFrom.Search:
            var newSearch = getSearchInformationFromSE();
            if (newSearch) {
              if (searchViewModel.request.SearchType === searchTypes.ComprehensiveSearch && searchViewModel.request.AdvanceSearch != null) {
                alertViewModel.SearchInfo = new InitSearchInfoForCs(searchViewModel.request.SearchText, newSearch.SortBy, newSearch.BreadCrumb, searchViewModel.request.AdvanceSearch.DateFilterField, null, searchViewModel.request.AdvanceSearch.TitleSearchText, searchViewModel.request.AdvanceSearch.AuthorSearchText, newSearch.IsExtendedSearch, searchViewModel.request.AdvanceSearch.IsBooleanWildcardSearch, ko.toJSON(searchViewModel.request.AdvanceSearch.AdvanceFilters));
                alertViewModel.DateFilterStartValue = searchViewModel.request.AdvanceSearch.DateFilterStartValue;
                alertViewModel.DateFilterEndValue = searchViewModel.request.AdvanceSearch.DateFilterEndValue;
              }
              else if (searchViewModel.request.SearchType === searchTypes.SourcesSearch && newSearch.Sources != null && newSearch.Sources.length > 0) {
                alertViewModel.Sources = newSearch.Sources;
                alertViewModel.SearchInfo = new InitSearchInfoForSource(newSearch.BreadCrumb);
              }
              else if (searchViewModel.request.SearchType === searchTypes.ParliamentHistorySearch) {
                if (typeof searchViewModel.request.SpecialFeatureSearch !== "undefined" && searchViewModel.request.SpecialFeatureSearch !== null) {
                  alertViewModel.SearchInfo = new InitSearchInfoForSpecialFeatureParliamentHistorySearch(newSearch.SearchText, newSearch.BreadCrumb, searchViewModel.request.SpecialFeatureSearch.DocumentId, searchViewModel.request.SpecialFeatureSearch.SpecialFeatureName, newSearch.DocumentTitle);
                }
              } else {
                alertViewModel.SearchInfo = new InitSearchInfoForBs(newSearch.SearchText, newSearch.SortBy, newSearch.BreadCrumb);
              }
            }
            if (newSearch.AppliedFilterSuggestions != null && newSearch.AppliedFilterSuggestions.length > 0) {
              alertViewModel.AppliedFilterSuggestions = newSearch.AppliedFilterSuggestions;
            }
            alertViewModel.SearchType = newSearch.SearchType;
            alertViewModel.Filters = newSearch.Filters;
            alertViewModel.ExcludedFilters = newSearch.ExcludedFilters;
            validateNewSearchAndSaveAlert(searchViewModel.autoFilters(), searchViewModel.request.Filters, alertViewModel, actionId, alertViewModel.DateFilterStartValue, alertViewModel.DateFilterEndValue, null);
            break;
          case callFrom.EcliSearch:
            var ecliSearchInfo = getSearchInformationForEcliAlert($('#EcliFilter').val());
            alertViewModel.SearchInfo = new InitSearchInfoForBs(ecliSearchInfo.SearchText, ecliSearchInfo.SortBy, ecliSearchInfo.BreadCrumb);
            alertViewModel.SearchType = ecliSearchInfo.SearchType;
            alertViewModel.Filters = ecliSearchInfo.Filters;
            validateNewSearchAndSaveAlert(null, ecliSearchInfo.Filters, alertViewModel, actionId, alertViewModel.DateFilterStartValue, alertViewModel.DateFilterEndValue, null);
            break;
          case callFrom.DossierSearch:
            var dossierSearchInformation = getSearchInfoFromDossierSearch();
            alertViewModel.SearchInfo = new InitSearchInfoForDs(dossierSearchInformation.SearchText, dossierSearchInformation.SortBy, dossierSearchInformation.BreadCrumb, dossierSearchInformation.DossierId);
            alertViewModel.SearchType = dossierSearchInformation.SearchType;
            alertViewModel.Filters = dossierSearchInformation.Filters;
            alertViewModel.ExcludedFilters = dossierSearchInformation.ExcludedFilters;
            validateNewSearchAndSaveAlert(null, dossierSearchVM.request.Filters, alertViewModel, actionId, null, null, null);
            break;
          case callFrom.SourcesSearch:
            var srcSearchInfo = getSearchInforFromSource();
            alertViewModel.SearchInfo = new InitSearchInfoForSource(srcSearchInfo.BreadCrumb);
            alertViewModel.Sources = srcSearchInfo.Sources;
            alertViewModel.SearchType = srcSearchInfo.SearchType;
            saveAlert(alertViewModel, actionId);
            break;
          case callFrom.SourcePreview:
            var srcSearchPreviewInfo = getSearchInforFromSource();
            alertViewModel.SearchInfo = new InitSearchInfoForSource(srcSearchPreviewInfo.BreadCrumb);
            alertViewModel.Sources = srcSearchPreviewInfo.Sources;
            alertViewModel.SearchType = srcSearchPreviewInfo.SearchType;
            saveAlert(alertViewModel, actionId);
            break;
          case callFrom.ComprehensiveSearch:
            var csSearchInformation = getSearchInforFromCS();
            if (csSearchInformation) {
              alertViewModel.SearchInfo = new InitSearchInfoForCs(csSearchInformation.SearchText, csSearchInformation.SortBy, csSearchInformation.BreadCrumb, csSearchInformation.DatumPublication, csSearchInformation.NotSearchText, csSearchInformation.TitleSearchText, csSearchInformation.AuthorText, csSearchInformation.IsExtendedSearch, csSearchInformation.IsBooleanWildcardSearch, csSearchInformation.ComprehensiveSearchBreadcrumb);
            }
            alertViewModel.SearchType = csSearchInformation.SearchType;
            alertViewModel.DateFilterStartValue = csSearchInformation.CSFromDate;
            alertViewModel.DateFilterEndValue = csSearchInformation.CSToDate;
            validateNewSearchAndSaveAlert(null, comprehensiveSearchVM.request.Filters, alertViewModel, actionId, alertViewModel.DateFilterStartValue, alertViewModel.DateFilterEndValue, csSearchInformation.SearchText);
            break;
          case callFrom.SourceAndCatalog:
            var scSearchInformation = getSearchInforFromSource();
            alertViewModel.SearchInfo = new InitSearchInfoForSource(scSearchInformation.BreadCrumb, sourceVM.sourceListRequest.SearchText, sourceVM.sourceListRequest.SortBy);
            alertViewModel.Filters = sourceVM.sourceListRequest.NavigationFilters;
            alertViewModel.SearchType = scSearchInformation.SearchType;
            validateNewSourceAndCatalogAlert(alertViewModel, actionId);
            break;
        }
        if ($('#IsCallFromHomepage').val() === 'True' && actionId === "btnSaveAlert") {
          saveAlert(alertViewModel, actionId);
        }
      } else {
        saveAlert(alertViewModel, actionId);
      }
    }
  } else {
    $(".message-bar").css('display', 'none');
    $(".validation-summary-errors").show();
    $('#errormessage').css('display', 'none');
  }
}

function initSaveAlert() {
  $(".slide-toggle").css('display', 'none');
  $(".uitgebreide").show();
  $("#IsAdvanceMode").val(true);
  if ($("#IsEmail").is(":checked")) {
    $("#div_Email").css('display', 'block');
    if ($("#hdnFrequency").val() === 'W') {
      $("#div_DropDownDays").css('display', 'block');
      $("#Day").val($("#hdnDay").val());
    }
    $("#Frequency").val($("#hdnFrequency").val());
  }
  setTopAlertForCenter();
}

function setTopAlertForCenter() {
  var wH = $(window).height();
  var lH = $("#lightboxSaveAlert").height();
  var scrollTop = $(window).scrollTop();
  var alertTop;
  alertTop = scrollTop;
  if (wH >= lH) {
    alertTop = (wH / 2 - lH / 2 + scrollTop);
  }
  $("#lightboxSaveAlert").css("top", alertTop);
}

function InitSearchInfoForCs(searchText, sortBy, breadCrumb, datumPublication, notSearchText, titleSearchText, authorText, isExtendedSearch, isBooleanWildcardSearch, csBreadcrumb) {
  this.SearchText = searchText;
  this.SortBy = sortBy;
  this.BreadCrumb = breadCrumb;
  this.DatumPublication = datumPublication;
  this.NotSearchText = notSearchText;
  this.ComprehensiveSearchTitleText = titleSearchText;
  this.ComprehensiveSearchAuthorText = authorText;
  this.IsExtended = isExtendedSearch;
  this.IsBooleanWildcardSearch = isBooleanWildcardSearch;
  this.ComprehensiveSearchBreadcrumb = csBreadcrumb;
}

function InitSearchInfoForBs(searchText, sortBy, breadCrumb) {
  this.SearchText = searchText;
  this.SortBy = sortBy;
  this.BreadCrumb = breadCrumb;
}

function InitSearchInfoForDs(searchText, sortBy, breadCrumb, dossierId) {
  this.SearchText = searchText;
  this.SortBy = sortBy;
  this.BreadCrumb = breadCrumb;
  this.DossierId = dossierId;
}

function InitSearchInfoForSpecialFeatureParliamentHistorySearch(searchText, breadCrumb, documentId, specialFeatureName, documentTitle) {
  this.SearchText = searchText;
  this.BreadCrumb = breadCrumb;
  this.DocumentId = documentId;
  this.SpecialFeatureName = specialFeatureName;
  this.ParliamentHistorySearch = documentTitle;
}

function InitSearchInfoForSource(breadCrumb, searchText, sortBy) {
  this.BreadCrumb = breadCrumb;
  this.SearchText = searchText;
  this.SortBy = sortBy;
}

function validateAndSaveAlertForDossier(actionId, navigationFilters, alertViewModel) {
  if (actionId === "btnConfirmSaveDateFilter") {
    saveAlert(alertViewModel, actionId);
    return;
  }
  var isContainDateFilter = false;
  var dateFieldsArray = dateFields.split(",");
  if (navigationFilters != null && navigationFilters.length > 0) {
    isContainDateFilter = isNavigationFiltersContainDateFilters(navigationFilters, dateFieldsArray);
  }
  if (isContainDateFilter) {
    $("#div_SaveAlert").css("display", "none");
    $("#div_ConfirmSaveDateFilterPopUp").css("display", "block");
  } else {
    saveAlert(alertViewModel, actionId);
  }
}

function validateNewSearchAndSaveAlert(autoFilters, navigationFilters, alertViewModel, actionId, fromDate, toDate, searchText) {
  if (actionId === "btnConfirmSaveDateFilter") {
    saveAlert(alertViewModel, actionId);
    return;
  }
  var isContainDateFilter = false;
  var dateFieldsArray = dateFields.split(",");
  if ((fromDate != null && fromDate !== "") || (toDate != null && toDate !== "")) {
    isContainDateFilter = true;
  }
  if (!isContainDateFilter && autoFilters != null && autoFilters.length > 0) {
    isContainDateFilter = isAutoFiltersContainDateFilters(autoFilters, dateFieldsArray);
  }
  if (!isContainDateFilter && navigationFilters != null && navigationFilters.length > 0) {
    isContainDateFilter = isNavigationFiltersContainDateFilters(navigationFilters, dateFieldsArray);
  }
  if (isContainDateFilter) {
    $("#div_SaveAlert").css("display", "none");
    $("#div_ConfirmSaveDateFilterPopUp").css("display", "block");
  } else {
    validateCustomFilterAndSaveAlertForNewSearch(navigationFilters, alertViewModel, actionId, searchText);
  }
}

function validateNewSourceAndCatalogAlert(alertViewModel, actionId) {
  if (actionId === "btnConfirmNotToSaveFilters") {
    saveAlert(alertViewModel, actionId);
    return;
  }
  if (sourceVM.sourceListRequest.AlphabeticalFilters != null &&
    sourceVM.sourceListRequest.AlphabeticalFilters.length > 0) {
    $("#div_SaveAlert").css("display", "none");
    $("#div_ConfirmNotToSaveFiltersPopUp").css("display", "block");
  } else if (sourceVM.sourceListRequest.NavigationFilters != null &&
    sourceVM.sourceListRequest.NavigationFilters.length > 0) {
    var isShowSaveFiltersPopUp = false;
    for (var i = 0; i < sourceVM.sourceListRequest.NavigationFilters.length; i++) {
      if (typeof sourceVM.sourceListRequest.NavigationFilters[i] !== 'object' &&
        sourceVM.sourceListRequest.NavigationFilters[i].match(window.sourceCollection)) {
        isShowSaveFiltersPopUp = true;
        break;
      }
    }
    if (isShowSaveFiltersPopUp) {
      $("#div_SaveAlert").css("display", "none");
      $("#div_ConfirmNotToSaveFiltersPopUp").css("display", "block");
    } else {
      saveAlert(alertViewModel, actionId);
    }
  } else {
    saveAlert(alertViewModel, actionId);
  }
}

function isAutoFiltersContainDateFilters(autoFiltes, dateFieldsArray) {
  var isContainDateFilter = false;
  if (dateFieldsArray) {
    $.each(autoFiltes, function (autoFilterIndex, autoFilterItem) {
      if (autoFilterItem.Filter != null) {
        isContainDateFilter = checkDateFilterExistence(autoFilterItem.Filter, dateFieldsArray, true);
        if (isContainDateFilter) {
          return false;
        }
      }
    });
  }
  return isContainDateFilter;
}

function isNavigationFiltersContainDateFilters(navigationFilters, dateFieldsArray) {
  var isContainDateFilter = false;
  if (dateFieldsArray) {
    $.each(navigationFilters, function (navigationFilterIndex, navigationFilterItem) {
      if (navigationFilterItem != null) {
        isContainDateFilter = checkDateFilterExistence(navigationFilterItem, dateFieldsArray, true);
        if (isContainDateFilter) {
          return false;
        }
      }
    });
  }
  return isContainDateFilter;
}

function saveAlert(alertViewModel, actionId) {
  $.map(window.linkedAlertDossier, function (a) {
    return (delete a["Index"]);
  });
  alertViewModel.MappedAlertDossiers = window.linkedAlertDossier;
  if (actionId === "btnSaveAlert") {
    var subdossierId = getParameterByName("subdossierid");
    if (subdossierId != "") {
      alertViewModel.SubDossierId = parseInt(subdossierId);
    }
  }
  $.ajax(
    {
      type: "POST",
      cache: false,
      url: $("#frmLightBox")[0].action,
      data: addRequestVerificationToken(ko.toJS(alertViewModel)),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          switch (result.response.Response) {
            case "MAX_LIMIT_REACHED":
              if (alertViewModel.IsCallFromHomepage) {
                $(".alert-message-bar").css('display', 'none');
              }
              customToastr.warning(result.response.FrontEndActionMessageViewModel.Message);
              refreshConnectionBlockWithIndex();
              break;
            case "MAX_AWARENESS_FOR_HOMEPAGE_LIMIT_REACHED":
              if (alertViewModel.IsCallFromHomepage) {
                $("#div_SaveAlert").css('display', 'none');
                $(".alert-message-bar").css('display', 'none');
                $("#div_ConfirmSaveDateFilterPopUp").css("display", "none");
                $("#div_ConfirmNotToSaveFiltersPopUp").css("display", "none");
                customToastr.warning(result.response.FrontEndActionMessageViewModel.Message);
                closeAllLightBox();
                refreshConnectionBlockWithIndex();
              } else {
                customToastr.warning(result.response.FrontEndActionMessageViewModel.Message);
                closeAllLightBox();
                refreshConnectionBlockWithIndex();
              }
              break;
            case "MAX_DOSSIERS_REACHED":
            case "DUPLICATE_DOSSIER_NAME":
              customToastr.warning(result.response.FrontEndActionMessageViewModel.Message);
              refreshConnectionBlockWithIndex();
              break;
            case "SUCCESS":
              closeAllLightBox();
              if (actionId !== "btnEditAlert" && callfrom !== '' && callfrom !== undefined && !(typeof (alertPageIntroTour) !== "undefined" && alertPageIntroTour.isRunning && alertPageIntroTour.currentStep() === 9) && !(typeof (window.newslettersIntroTour) !== "undefined" && window.newslettersIntroTour.isRunning && window.newslettersIntroTour.currentStep() === 25)) {
                customToastr.success(result.response.FrontEndActionMessageViewModel.Message, null,
                  {
                    timeOut: toastrTimeout,
                    onclick: function () {
                      window.open(window.websiteBaseUrl + "awareness?sort=" + window.alertSortByDate, '_blank');
                    }
                  });
              }
              if (alertViewModel.IsCallFromHomepage) {
                if (alertViewModel.IsShowOnHomepage) {
                  homepageAwarenessList.getHomepageAwarenessList();
                }
              }
              else {
                if (actionId === "btnEditAlert") {
                  awarenessListVM.searchAwareness();
                }
                if (typeof (alertPageIntroTour) !== "undefined" && alertPageIntroTour.isRunning && alertPageIntroTour.currentStep() === 9) {
                  backToTop();
                  if (isMobileView()) {
                    setTimeout(function () {
                      if ($(".topmenu-mobile").is(":visible")) {
                        $(".topmenu-mobile").trigger("click");
                      }
                      $(".top-bar").css("cssText", "z-index: 1000 !important;position : absolute");
                    }, 1000);
                  }
                  setTimeout(function () {
                    alertPageIntroTour.nextStep();
                  }, isMobileView() ? 2000 : 200);
                }
                if (typeof (window.newslettersIntroTour) !== "undefined" && window.newslettersIntroTour.isRunning && window.newslettersIntroTour.currentStep() === 25) {
                  backToTop();
                  setTimeout(function () {
                    window.newslettersIntroTour.nextStep();
                  }, 200);
                }
              }
          }
        } else {
          customToastr.error(result.response.FrontEndActionMessageViewModel.Message);
          $('#errormessage').css('display', 'none');
          refreshConnectionBlockWithIndex();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
}

function checkDateFilterExistence(filter, dateFieldsArray, isCheckWithColon) {
  var isContainDateFilter = false;
  for (var i = 0; i < dateFieldsArray.length; i++) {
    var dateField = dateFieldsArray[i] + ((isCheckWithColon != null && isCheckWithColon) ? ":" : "");
    if (filter.toLowerCase().indexOf(dateField.toLowerCase()) >= 0) {
      isContainDateFilter = true;
      break;
    }
  }
  return isContainDateFilter;
}

function validateCustomFilterAndSaveAlertForNewSearch(navigationFilters, alertViewModel, actionId, searchText) {
  var customFilter = null;
  var customfilterIds = null;

  $.each(navigationFilters, function (navigationFilterIndex, navigationFilterItem) {
    if (navigationFilterItem != null) {
      if (navigationFilterItem.indexOf("CustomFilters:") >= 0) {
        customFilter = navigationFilterItem;
        return false;
      }
    }
  });

  if (customFilter) {
    var customFilterValue = customFilter.split(":");
    if (customFilterValue != null && customFilterValue[1] != null) {
      customfilterIds = customFilterValue[1].split("$$").map(function (item) {
        return parseInt(item, 10);
      });
    }
  }
  if ((customfilterIds != null && customfilterIds.length > 0) || (searchText != null && searchText !== "")) {
    function onSuccess(result) {
      if (result) {
        $("#div_SaveAlert").css("display", "none");
        $("#div_ConfirmSaveDateFilterPopUp").css("display", "block");
      } else {
        saveAlert(alertViewModel, actionId);
      }
    }

    function onFailed() {
      saveAlert(alertViewModel, actionId);
    }

    ajaxRequest("post", window.hasDateFieldUrl, ko.toJSON({ customFilterIds: customfilterIds, searchText: searchText }))
      .done(onSuccess)
      .fail(onFailed);
  } else {
    saveAlert(alertViewModel, actionId);
  }
}

function removeConnectionBlock(data) {
  var id = data.id;
  var index = id.replace("removeLink_", "");
  var dataIndex = window.linkedAlertDossier.filter(function (obj) {
    return obj.Index == index;
  });
  var indexValue = window.linkedAlertDossier.indexOf(dataIndex[0]);
  if (indexValue > -1) {
    if (window.linkedAlertDossier[indexValue].LinkedAlertNewsletterId == 0) {
      window.linkedAlertDossier.splice(indexValue, 1);
      $("#div_IsNewsletterChild_" + index).remove();
    } else {
      window.linkedAlertDossier[indexValue].IsDeleted = true;
      $("#div_IsNewsletterChild_" + index).hide();
    }
  } else {
    $("#div_IsNewsletterChild_" + index).remove();
  }
}

function refreshConnectionBlockWithIndex() {
  for (var i = 0; i < window.linkedAlertDossier.length; i++) {
    window.linkedAlertDossier[i].Index = i + 1;
  }
}