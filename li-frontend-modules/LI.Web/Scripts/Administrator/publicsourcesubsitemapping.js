var publicSourcePartialAccess = "";
var publicSourceFullAccess = "";
var publicSourceNoAccess = "";

function checkSourceGroup(srcGroup, id) {
  $('#tb' + id).find('input[type="checkbox"][class="checkbox children"]').parent().each(function () {
    $(this).find('input[type="checkbox"][class="checkbox children"]').prop("checked", srcGroup.checked);
  });
  setHeaderText(id);
}

function checkSourceCategory(srcCategory, id, id1) {
  $('#tb' + id).find('tr #td' + id1).find('input[type="checkbox"]').each(function () {
    $(this).prop("checked", srcCategory.checked);
  });
  var srcGroup = $('#chk-all' + id);
  var checkedChildrenCount = $("#tb" + id).find('input[type="checkbox"][class="checkbox children"]:checked').length;
  var totalChildrenCount = $("#tb" + id).find('input[type="checkbox"][class="checkbox children"]').length;
  if (checkedChildrenCount == totalChildrenCount) {
    $(srcGroup).prop("checked", true);
  }
  else {
    $(srcGroup).prop("checked", false);
  }
  setHeaderText(id);
}

function innerCheckSourceCategory(srcCategory, id, id1) {
  var totalCheckboxCount = 0;
  var totalCheckedCheckboxCount = 0;
  for (var i = 0; i < $('#tb' + id).find('tr').length; i++) {
    totalCheckboxCount = totalCheckboxCount + $('#tb' + id).find('tr #td' + i).find('input[type="checkbox"]').length;
    totalCheckedCheckboxCount = totalCheckedCheckboxCount + $('#tb' + id).find('tr #td' + i).find('input[type="checkbox"]:checked').length;
  }
  if (totalCheckboxCount > 0 && totalCheckedCheckboxCount > 0 && totalCheckboxCount == totalCheckedCheckboxCount) {
    $('#chk-all' + id).prop("checked", true);
  } else {
    $('#chk-all' + id).prop("checked", false);
  }
  var checkedChildrenCount = $('#tb' + id).find('tr #td' + id1).find('input[type="checkbox"]:checked').length;
  var totalChildrenCount = $('#tb' + id).find('tr #td' + id1).find('input[type="checkbox"]').length;
  if (checkedChildrenCount == totalChildrenCount) {
    $('#tb' + id).find('tr #tdchildren' + id1).find('input[type="checkbox"]').prop("checked", true);
  }
  else {
    $('#tb' + id).find('tr #tdchildren' + id1).find('input[type="checkbox"]').prop("checked", false);
  }
  setHeaderText(id);
}

function checkPublicSourceLoad(id) {
  var totalCheckboxCount = 0;
  var totalCheckedCheckboxCount = 0;
  for (var i = 0; i < $('#tb' + id).find('tr').length; i++) {
    var innerCheckboxTotalCount = $('#tb' + id).find('tr #td' + i).find('input[type="checkbox"]').length;
    var innerCheckboxCheckedCount = $('#tb' + id).find('tr #td' + i).find('input[type="checkbox"]:checked').length;
    totalCheckboxCount = totalCheckboxCount + innerCheckboxTotalCount;
    totalCheckedCheckboxCount = totalCheckedCheckboxCount + innerCheckboxCheckedCount;
    if (innerCheckboxTotalCount > 0 && innerCheckboxCheckedCount > 0 && innerCheckboxTotalCount == innerCheckboxCheckedCount) {
      $('#tb' + id).find('tr #tdchildren' + i).find('input[type="checkbox"]').prop("checked", true);
    } else {
      $('#tb' + id).find('tr #tdchildren' + i).find('input[type="checkbox"]').prop("checked", false);
    }
  }
  if (totalCheckboxCount > 0 && totalCheckedCheckboxCount > 0 && totalCheckboxCount == totalCheckedCheckboxCount) {
    $('#chk-all' + id).prop("checked", true);
  } else {
    $('#chk-all' + id).prop("checked", false);
  }
  setHeaderText(id);
}

function setHeaderText(id) {
  if ($('#chk-all' + id).is(':checked') && $('#chk-all-language' + id).is(':checked')) {
    $('#select-text' + id).text(window.publicSourceFullAccess);
  } else {
    var innerCheckboxTotalCount = 0;
    var innerCheckboxCheckedCount = 0;
    for (var i = 0; i < $('#tb' + id).find('tr').length; i++) {
      var subSiteCheckboxCheckedLength = $('#tb' + id).find('tr #td' + i).find('input[type="checkbox"]:checked').length;
      innerCheckboxTotalCount = $('#tb' + id).find('tr #td' + i).find('input[type="checkbox"]').length;
      innerCheckboxCheckedCount = subSiteCheckboxCheckedLength <= 0 ? $('#tb' + id).find('tr #tdLanguage' + i).find('input[type="checkbox"]:checked').length : subSiteCheckboxCheckedLength;
      if (innerCheckboxCheckedCount > 0) break;
    }
    if (innerCheckboxCheckedCount > 0) {
      $('#select-text' + id).text(window.publicSourcePartialAccess);
    }
    if (innerCheckboxTotalCount > 0 && innerCheckboxCheckedCount == 0) {
      $('#select-text' + id).text(window.publicSourceNoAccess);
    }
  }
}

function checkSourceLanguageCategory(srcCategory, id, languageAccessId) {
  $('#tb' + id).find("tr #tdLanguage" + languageAccessId).find('input[type="checkbox"]').each(function () {
    $(this).prop("checked", srcCategory.checked);
  });
  var srcGroup = $("#chk-all-language" + id);
  var checkedChildrenCount = $("#tb" + id).find('input[type="checkbox"][class="checkbox language-Access"]:checked').length;
  var totalChildrenCount = $("#tb" + id).find('input[type="checkbox"][class="checkbox language-Access"]').length;
  if (checkedChildrenCount == totalChildrenCount) {
    $(srcGroup).prop("checked", true);
  }
  else {
    $(srcGroup).prop("checked", false);
  }
  setHeaderText(id);
}

function innerCheckSourceLanguageCategory(srcCategory, id, languageAccessId) {
  var totalCheckboxCount = 0;
  var totalCheckedCheckboxCount = 0;
  for (var i = 0; i < $("#tb" + id).find('tr').length; i++) {
    totalCheckboxCount = totalCheckboxCount + $("#tb" + id).find("tr #tdLanguage" + i).find('input[type="checkbox"]').length;
    totalCheckedCheckboxCount = totalCheckedCheckboxCount + $("#tb" + id).find("tr #tdLanguage" + i).find('input[type="checkbox"]:checked').length;
  }
  if (totalCheckboxCount > 0 && totalCheckedCheckboxCount > 0 && totalCheckboxCount === totalCheckedCheckboxCount) {
    $("#chk-all-language" + id).prop("checked", true);
  } else {
    $("#chk-all-language" + id).prop("checked", false);
  }
  var checkedChildrenCount = $("#tb" + id).find("tr #tdLanguage" + languageAccessId).find('input[type="checkbox"]:checked').length;
  var totalChildrenCount = $("#tb" + id).find("tr #tdLanguage" + languageAccessId).find('input[type="checkbox"]').length;
  if (checkedChildrenCount == totalChildrenCount) {
    $('#tb' + id).find('tr #tdLanguageAccess' + languageAccessId).find('input[type="checkbox"]').prop("checked", true);
  }
  else {
    $('#tb' + id).find('tr #tdLanguageAccess' + languageAccessId).find('input[type="checkbox"]').prop("checked", false);
  }
  setHeaderText(id);
}

function checkSourceLanguageGroup(srcGroup, id) {
  $('#tb' + id).find('input[type="checkbox"][class="checkbox language-Access"]').parent().each(function () {
    $(this).find('input[type="checkbox"][class="checkbox language-Access"]').prop("checked", srcGroup.checked);
  });
  setHeaderText(id);
}

function checkPublicSourceLanguageLoad(id) {
  var totalCheckboxCount = 0;
  var totalCheckedCheckboxCount = 0;
  for (var i = 0; i < $('#tb' + id).find('tr').length; i++) {
    var innerCheckboxTotalCount = $('#tb' + id).find('tr #tdLanguage' + i).find('input[type="checkbox"]').length;
    var innerCheckboxCheckedCount = $('#tb' + id).find('tr #tdLanguage' + i).find('input[type="checkbox"]:checked').length;
    totalCheckboxCount = totalCheckboxCount + innerCheckboxTotalCount;
    totalCheckedCheckboxCount = totalCheckedCheckboxCount + innerCheckboxCheckedCount;
    if (innerCheckboxTotalCount > 0 && innerCheckboxCheckedCount > 0 && innerCheckboxTotalCount == innerCheckboxCheckedCount) {
      $('#tb' + id).find('tr #tdLanguageAccess' + i).find('input[type="checkbox"]').prop("checked", true);
    } else {
      $('#tb' + id).find('tr #tdLanguageAccess' + i).find('input[type="checkbox"]').prop("checked", false);
    }
  }
  if (totalCheckboxCount > 0 && totalCheckedCheckboxCount > 0 && totalCheckboxCount == totalCheckedCheckboxCount) {
    $('#chk-all-language' + id).prop("checked", true);
  } else {
    $('#chk-all-language' + id).prop("checked", false);
  }
  setHeaderText(id);
}