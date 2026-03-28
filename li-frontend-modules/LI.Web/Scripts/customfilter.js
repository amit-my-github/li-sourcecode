var selectedGroupId;
var fillExistingcustomFilterDataUrl = "";
var existingGroupsCount = 0;
var customFilterSaveTotalSubsite = 0;
var customFilterTextFilterData;
var customFilterNewProfileData;

function initSaveCustomFilterLightBox() {
  var lightBoxObject = $('#lightboxSaveCustomFilter');
  selectedGroupId = $("#GroupId").val();
  $(".spinner").spinner({
    spin: function (event, ui) {
      if (ui.value < 0) {
        $(this).spinner("value", 0);
        return false;
      }
      return true;
    }
  });
  if ($("#IsEdit", lightBoxObject).val().toLowerCase() == "true") {
    if ($("#GroupIdDefault", lightBoxObject).val() != "") {
      $("#rb_ExistingGroup", lightBoxObject).prop("checked", true);
      $("#lbl_groupName", lightBoxObject).show();
      $("#drpDown_GroupName", lightBoxObject).show();
      $("#divGroupSorting", lightBoxObject).show();
      if ($("#GroupSortingPriority", lightBoxObject).val() == "") {
        $("#GroupSortingPriority", lightBoxObject).val($("#drpDown_GroupName", lightBoxObject).find('option:selected').attr('sortingprio'));
      }
    }
  } else {
    // resetGroupId Value
    $("#GroupId").val(0);
  }
  hideLoader();
}

$(document).on('change', '.rb_CustomFilter', function () {
  var lightBoxObject = $('#lightboxSaveCustomFilter');
  if ($('#rb_existingCustomFilter', lightBoxObject).is(":checked")) {
    $("#txt_Name", lightBoxObject).hide();
    $("#drpdown_Name", lightBoxObject).show();
    var id = $("#drpdown_Name", lightBoxObject).find('option:selected').attr('value');
    renderCustomFilterData(id);
  }
  else {
    $("#txt_Name", lightBoxObject).show();
    $("#drpdown_Name", lightBoxObject).hide();
    $("#Remarks", lightBoxObject).val("");
    $("#SortingPriority", lightBoxObject).val(0);
    $("#rb_NoGroup", lightBoxObject).prop("checked", true);
    $("#drpDown_GroupName", lightBoxObject).hide();
    $("#divGroupSorting", lightBoxObject).hide();
    $("#lbl_groupName", lightBoxObject).hide();
  }
});

$(document).on('change', '.rb_group', function () {
  var lightBoxObject = $('#lightboxSaveCustomFilter');
  if ($('#rb_ExistingGroup', lightBoxObject).is(":checked")) {
    $("#txt_GroupName", lightBoxObject).hide();
    $("#txt_GroupName", lightBoxObject).val("");
    $("#lbl_groupName", lightBoxObject).show();
    $("#drpDown_GroupName", lightBoxObject).show();
    //set the selected group in dropdown when the selected custom filter is not in any group.
    if ($("#GroupId", lightBoxObject).val() == null) {
      $("#GroupId", lightBoxObject).val($("#drpDown_GroupName", lightBoxObject).find('option:first-child').attr('value'));
    }
    //set the selected group in dropdown when the selected custom filter is in any group.
    if (selectedGroupId != null) {
      $("#drpDown_GroupName  option", lightBoxObject).each(function () {
        if (this.value == selectedGroupId) {
          $(this).attr("selected", "selected");
        }
      });
    }
    $("#divGroupSorting", lightBoxObject).show();
    $("#GroupSortingPriority", lightBoxObject).val($("#drpDown_GroupName", lightBoxObject).find('option:selected').attr('sortingprio'));
  } else if ($('#rb_NewGroup', lightBoxObject).is(":checked")) {
    $("#lbl_groupName", lightBoxObject).show();
    $("#drpDown_GroupName", lightBoxObject).hide();
    $("#txt_GroupName", lightBoxObject).show();
    $("#divGroupSorting", lightBoxObject).show();
    $('#GroupSortingPriority', lightBoxObject).val(0);
  } else if ($('#rb_NoGroup', lightBoxObject).is(":checked")) {
    $("#lbl_groupName", lightBoxObject).hide();
    $("#drpDown_GroupName", lightBoxObject).hide();
    $("#txt_GroupName", lightBoxObject).hide();
    $("#divGroupSorting", lightBoxObject).hide();
    // resetGroupId Value
    $("#GroupId", lightBoxObject).val(0);
  }
});


function renderCustomFilterData(id) {
  var lightBoxObject = $('#lightboxSaveCustomFilter');
  var customFilter;
  $.ajax({
    type: 'POST',
    cache: false,
    url: window.fillExistingcustomFilterDataUrl + id,
    data: addRequestVerificationToken({ id: id }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        customFilter = result.response;
        $("#Remarks", lightBoxObject).val(customFilter.Remarks);
        $("#SortingPriority", lightBoxObject).val(customFilter.SortingPriority);
        $("#GroupSortingPriority", lightBoxObject).val(customFilter.GroupSortingPriority);
        selectedGroupId = customFilter.GroupId;
        if (existingGroupsCount > 0 && customFilter.GroupId != null) {
          $("#rb_ExistingGroup", lightBoxObject).prop("checked", true);
          $("#lbl_groupName", lightBoxObject).show();
          $("#drpDown_GroupName", lightBoxObject).show();
          $("#drpDown_GroupName  option", lightBoxObject).each(function () {
            if (this.value == customFilter.GroupId) {
              $(this).attr("selected", "selected");
            } else {
              $(this).removeAttr("selected");
            }
          });
          // resetGroupId Value
          $("#divGroupSorting", lightBoxObject).show();
          if ($("#GroupSortingPriority", lightBoxObject).val() == "") {
            $("#GroupSortingPriority", lightBoxObject).val($("#drpDown_GroupName", lightBoxObject).find('option:selected').attr('sortingprio'));
          }
        } else {
          $("#rb_NoGroup", lightBoxObject).prop("checked", true);
          $("#lbl_groupName", lightBoxObject).hide();
          $("#drpDown_GroupName", lightBoxObject).hide();
          $("#txt_GroupName", lightBoxObject).hide();
          $("#divGroupSorting", lightBoxObject).hide();
          // resetGroupId Value
          $("#GroupId", lightBoxObject).val(0);
        }
        if (customFilter.SelectedSites != null && customFilter.SelectedSites.length > 0) {
          for (var i = 0; i < customFilterSaveTotalSubsite; i++) {
            var siteId = '#SiteSelectionItemsViewModels_' + i + '__Id';
            if ($(siteId, lightBoxObject).length > 0) {
              var siteChk = '#SiteSelectionItemsViewModels_' + i + '__IsSelected';
              if ($(siteChk, lightBoxObject).length > 0) {
                if (customFilter.SelectedSites.indexOf(parseInt($(siteId, lightBoxObject).val())) > -1) {
                  $(siteChk, lightBoxObject).prop("checked", true);
                } else {
                  $(siteChk, lightBoxObject).prop("checked", false);
                }
              }
            }
          }
        }
      }
    },
    error: function () {
      alert(window.applicationErrorMessage);
    }
  });
}

function CustomFilterDropDownSelectionChange() {
  var lightBoxObject = $('#lightboxSaveCustomFilter');
  var customfilterid = $("#drpdown_Name", lightBoxObject).find('option:selected').attr('value');
  renderCustomFilterData(customfilterid);
}

function GroupDropdownSelectionChange() {
  var lightBoxObject = $('#lightboxSaveCustomFilter');
  var sortingPriority = $("#drpDown_GroupName", lightBoxObject).find('option:selected').attr('sortingprio');
  $("#GroupSortingPriority").val(sortingPriority);
}

function saveCustomFilter() {
  saveCustomFilterClearActionMessages();
  var form = $("#frmLightBox");
  var saveCustomFilterPostUrl = form[0].action;
  var lightBoxObject = $('#lightboxSaveCustomFilter');
  var isEditMode = $('#IsEdit', lightBoxObject).val().toLowerCase() == "true" ? true : false;

  var customFilterViewModel =
  {
    CustomFilterId: null,
    Name: null,
    Remarks: $('#Remarks', lightBoxObject).val(),
    SortingPriority: $('#SortingPriority', lightBoxObject).val(),
    GroupName: null,
    GroupId: null,
    GroupSortingPriority: null,
    TextFilterData: [],
    IsEdit: isEditMode,
    CustomFilterList: [],
    ExistingGroupList: [],
    SiteSelectionItemsViewModels: [],
    GroupSortingPriorityList: [],
    Hash: '',
    ProfileDataFromNewSearch: ''
  };
  if (isEditMode) {
    customFilterViewModel.CustomFilterId = $('#CustomFilterId', lightBoxObject).val();
    customFilterViewModel.Name = $('#txt_Name', lightBoxObject).val();
    customFilterViewModel.Hash = $('#Hash', lightBoxObject).val();
  } else {
    if ($('#rb_existingCustomFilter', lightBoxObject).is(":checked")) {
      customFilterViewModel.CustomFilterId = $("#drpdown_Name", lightBoxObject).find('option:selected').attr('value');
    } else {
      customFilterViewModel.Name = $('#txt_Name', lightBoxObject).val();
    }
  }
  if (!$('#rb_NoGroup', lightBoxObject).is(":checked")) {
    if ($('#rb_NewGroup', lightBoxObject).is(":checked")) {
      customFilterViewModel.GroupName = $('#txt_GroupName', lightBoxObject).val();
    } else {
      customFilterViewModel.GroupId = $("#drpDown_GroupName", lightBoxObject).find('option:selected').attr('value');
    }
    customFilterViewModel.GroupSortingPriority = $('#GroupSortingPriority', lightBoxObject).val();
  }
  if (customFilterSaveTotalSubsite > 0) {
    for (var i = 0; i < customFilterSaveTotalSubsite; i++) {
      if ($('#SiteSelectionItemsViewModels_' + i + '__Id', lightBoxObject).length > 0) {
        var selectionItemsViewModel = {
          Id: $('#SiteSelectionItemsViewModels_' + i + '__Id', lightBoxObject).val(),
          Name: $('#SiteSelectionItemsViewModels_' + i + '__Name', lightBoxObject).val(),
          IsSelected: false
        };
        if ((customFilterSaveTotalSubsite > 0 && $('#SiteSelectionItemsViewModels_' + i + '__IsSelected', lightBoxObject).length > 0 && $('#SiteSelectionItemsViewModels_' + i + '__IsSelected', lightBoxObject).is(":checked")) || customFilterSaveTotalSubsite === 1) {
          selectionItemsViewModel.IsSelected = true;
        }
        customFilterViewModel.SiteSelectionItemsViewModels.push(selectionItemsViewModel);
      }
    }
  }
  if (!isEditMode) {
    if (customFilterNewProfileData != null) {
      customFilterViewModel.ProfileDataFromNewSearch = ko.toJSON(customFilterNewProfileData);
    }
    if (customFilterTextFilterData != null) {
      customFilterViewModel.TextFilterData = customFilterTextFilterData;
    }
  }


  if (form.valid()) {
    $.ajax({
      type: 'POST',
      cache: false,
      url: saveCustomFilterPostUrl,
      data: addRequestVerificationToken({ customFilterViewModel: customFilterViewModel }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          closeAllLightBox();
          if (window.location.href.toLowerCase().indexOf("comprehensivesearch") >= 0 || window.location.href.toLowerCase().indexOf("comprehensive") >= 0) {
            window.location = awarenessUrl + window.navigateToPersonalFilter;
          } else {
            refreshPage(window.location.href);
          }
        } else {
          if (result.response != null) {
            showErrorMessage(result.response.FrontEndActionMessageViewModel.Message);
          }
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

function saveCustomFilterClearActionMessages() {
  $(".validation-summary-errors").hide();
  $("#errorActionMessageBar").hide();
  $("#successActionMessageBar").hide();
}

