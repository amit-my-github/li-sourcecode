$(document).ready(function () {
  $(".left-mob-display a").removeClass("active");

  openCompanyListPanel();
  companyListHideShow(false);
  $(".left-mob-display a").click(function () {
    $(".left-mob-display a").toggleClass("active");
    //$(".data-content").toggle();
    $(".data-content").toggleClass("active");
    $(".black-fly").show();
  });
  
  $("a.mobile-close-btn").click(function () {
    //$(".data-content").toggle();
    $(".data-content").removeClass("active");
    $(".black-fly").hide();
  });
});

function openCompanyListPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}

function companyListHideShow(show) {
  if (show) {
    $("#divCompanyList").show();
  } else {
    $("#divCompanyList").hide();
  }
}

function recentlyViewedCompanyListHideShow(show) {
  if (show) {
    $("#divRecentlyViewedCompanyList").show();
  } else {
    $("#divRecentlyViewedCompanyList").hide();
  }
}

function checkSourceGroup(srcGroup) {
  var status = getChkStatus(srcGroup);
  var sourceGroupId = $(srcGroup).attr("id");
  var subGroup;
  if (status == "0") {
    if (sourceGroupId == "chk-all" || sourceGroupId == "chk-all-actions") {
      $('input[type="checkbox"]').not("#" + sourceGroupId).prop("checked", false);
    }
    else {
      $('input[type="checkbox"][group-type="' + $(srcGroup).attr("group-type") + '"]').prop("checked", false);
    }
    if ($('a[expandable=true]')) {
      subGroup = $('a[name=' + sourceGroupId + ']');
      triStateRemoveClass(subGroup);
      subGroup.addClass("checked0");
    }
  }
  else {
    if (sourceGroupId == "chk-all" || sourceGroupId == "chk-all-actions") {
      $('input[type="checkbox"]').not("#" + sourceGroupId).prop("checked", true);
    }
    else {
      $('input[type="checkbox"][group-type="' + $(srcGroup).attr("group-type") + '"]').prop("checked", true);
    }
    if ($('a[expandable="true"]')) {
      subGroup = $('a[name=' + sourceGroupId + ']');
      triStateRemoveClass(subGroup);
      subGroup.addClass("checked1");
    }
    $('#mso-area').show();
  }
  var selectedCompanyIds = [];
  var companyDetailsViewModels = companyListVM.selectedCompanies() != null ? companyListVM.selectedCompanies() : [];
  if ($("#chk-all").attr('value') == 1) {
      $("[type='checkbox'][class='checkbox children']:checked").each(function (index) {
          var id = $(this).attr('data-id');
          companyDetailsViewModels.forEach(function (result, index) {
              if (result['Id'] === id) {
                  companyDetailsViewModels.splice(index, 1);
              }
          });
          selectedCompanyIds.push($(this).attr('data-id'));
            if ($('input[type="checkbox"][class="checkbox children"][data-id=' + selectedCompanyIds[index] + ']:checked').length == 1) {
                companyDetailsViewModels.push({ Id: selectedCompanyIds[index], Name: $(this).attr('data-name') });
            } else {
                if (companyDetailsViewModels.length > 0) {
                    companyDetailsViewModels.forEach(function(result, index) {
                        if (result['Id'] === selectedCompanyIds[index]) {
                            companyDetailsViewModels.splice(index, 1);
                        }
                    });
                }
            }
        });
  }
  else {
      if (companyDetailsViewModels.length > 0) {
          $("[type='checkbox'][class='checkbox children']").each(function () {
              var id = $(this).attr('data-id');
              companyDetailsViewModels.forEach(function (result, index) {
                  if (result['Id'] === id) {
                      companyDetailsViewModels.splice(index, 1);
                  }
              });
          });
      }
  }
  companyListVM.selectedCompanies(companyDetailsViewModels);
  setCountMessage();
  changeActionOptionsStatus();
  operationsToolBarHideShow();
}

function setCountMessage() {
  var count = checkedCompanyCount();
  if (count == 0) {
    $('#checked-company-message').html(window.noCompaniesSelected);
  }
  else if (count == 1) {
    $('#checked-company-message').html('1 ' + window.singleCompanySelected);
  }
  else if (count > 1) {
    $('#checked-company-message').html(count.toString() + ' ' + window.multipleCompaniesSelected);
  }

  var totalCompanies = totalCompaniesCount();
  $('.mso-multi-selection .select-text span').removeClass();
  if (totalCompanies == 0) {
    $('.mso-multi-selection .select-text span').addClass('select-none');
  }
  else if (count < totalCompanies) {
    $('.mso-multi-selection .select-text span').addClass('select-partial');
  }
  else if (count == totalCompanies) {
    $('.mso-multi-selection .select-text span').addClass('select-all');
  }
}

function changeActionOptionsStatus() {
  if (companyListVM.selectedCompanies().length > 0) {
      $('#remove-selected-company').removeClass().addClass('remove-company').attr('onclick', 'removeCompanies();');
      $('#mso-area').show();
  }
  else {
    $('#remove-selected-company').removeClass().addClass('remove-company-disable').attr('onclick', 'javascript:void(0)');
  }
}

function checkedCompanyCount() {
    var count = companyListVM.selectedCompanies() != null ? companyListVM.selectedCompanies().length : 0;
    return count;
}

function totalCompaniesCount() {
    var count = companyListVM.totalResult();
    return count;
}

function checkSourceCategory(srcCategory) {
  var groupName = $(srcCategory).attr("group-type");
  var srcGroup;
  var checkedChildernCount;
  var totalChildrenCount;
  if (groupName != null) {
    srcGroup = $('.tristatechk[group-type=' + groupName + ']');
    checkedChildernCount = $('input[type="checkbox"][class="checkbox children"][group-type=' + groupName + ']:checked').length;
    totalChildrenCount = $('input[type="checkbox"][class="checkbox children"][group-type=' + groupName + ']').length;
  }
  else {
    srcGroup = $('.tristatechk');
    checkedChildernCount = $('input[type="checkbox"][class="checkbox children"]:checked').length;
    totalChildrenCount = $('input[type="checkbox"][class="checkbox children"]').length;
  }

  $(srcGroup).removeClass("checked0");
  $(srcGroup).removeClass("checked1");
  $(srcGroup).removeClass("checked2");
  
  if (checkedChildernCount == 0) {
    $(srcGroup).addClass("checked0");
  }
  else {
    if (checkedChildernCount == totalChildrenCount) {
      $(srcGroup).addClass("checked1");
    }
    else {
      $(srcGroup).addClass("checked2");
    }
  }
  getSelectedCompanies($(srcCategory).attr('data-id'));
    setCountMessage();
    changeActionOptionsStatus();
    operationsToolBarHideShow();
}

function getSelectedCompanies(selectedId) {
    var companyDetailsViewModels = companyListVM.selectedCompanies() != null ? companyListVM.selectedCompanies() : [];
    //if checked true then push else remove
    if ($('input[type="checkbox"][class="checkbox children"][data-id=' + selectedId + ']:checked').length == 1) {
        companyDetailsViewModels.push({ Id: selectedId, Name: $('input[type="checkbox"][class="checkbox children"][data-id='+selectedId+']').attr('data-name') });
    } else {
        if (companyDetailsViewModels.length > 0) {
            companyDetailsViewModels.forEach(function (result, index) {
                if (result['Id'] === selectedId) {
                    companyDetailsViewModels.splice(index, 1);
                }
            });
        }
    }
    companyListVM.selectedCompanies(companyDetailsViewModels);
}

function recheckGroupCheckBox() {
  setCountMessage();
  var checkedChildernCount = checkedCompanyCount();
  var totalChildrenCount = totalCompaniesCount();

  $("#chk-all").removeClass("checked0");
  $("#chk-all").removeClass("checked1");
  $("#chk-all").removeClass("checked2");
  $('#mso-area').show();
  if (checkedChildernCount == 0) {
    $("#chk-all").addClass("checked0");
    $('#mso-area').hide();
  }
  else {
    if (checkedChildernCount == totalChildrenCount) {
      $("#chk-all").addClass("checked1");
    }
    else {
      $("#chk-all").addClass("checked2");
    }
  }
}

function checkAllHandler() {
  $("#chk-all").removeClass("checked0");
  $("#chk-all").removeClass("checked1");
  $("#chk-all").removeClass("checked2");

  $("#chk-all").addClass("checked0");
  $('#divCompanyList input[type="checkbox"]').prop("checked", false);
  $('#mso-area').hide();
  companyListVM.selectedCompanies([]);
}

function removeCompanies() {
  displayLoader();
  var selectedCompanyDetails = companyListVM.selectedCompanies() != null ? companyListVM.selectedCompanies() : [];
  var companyDetailsViewModels = [];
  setCompanyPageNumberSessionStorageData(1);
  selectedCompanyDetails.forEach(function (selectedCompany) {
      var companyDetailsViewModel = {
          Id: selectedCompany.Id,
          Name: selectedCompany.Name
      };
      companyDetailsViewModels.push(companyDetailsViewModel);
  });
  openLightBox("lightboxRemoveCompanies", 0, window.removeCompaniesUrl, "", addRequestVerificationToken(JSON.stringify({ companyDetailsViewModels: companyDetailsViewModels })));
}

function operationsToolBarHideShow() {
    if (companyListVM.selectedCompanies().length > 0) {
        $('#mso-area').show();
    } else {
        $('#mso-area').hide();
    }
}