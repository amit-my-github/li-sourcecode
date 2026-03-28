var autocompleteUserDepartmentServiceUrl = "";
var dossierType = '';
var selectedCompanyId = null;

function autocompleteUserDepartment() {
    var options;
    jQuery(function () {
        options = {
            serviceUrl: autocompleteUserDepartmentServiceUrl,
            deferRequestBy: 500, minChars: 2,
            triggerSelectOnValidInput: false,
            isAllowEmptySearch: true,
            autoSelectFirst: true,
            params: { "dossierType": dossierType, companyId: selectedCompanyId },
            newsletterValue: true,
            onSelect: function (result) {
                $("#SelectedData").val(result.value);
                var name = result.value;
                var shareObject = null;
                if (result.itemType == "User") {
                    if (result.UserStatus == "D") {
                        if ($('#errorNewsLetterActionMessageBar:visible').length == 0 && $('#errorNewsLetterActionsMessageBar:visible').length == 0) {
                            $("#errorNewsLetterActionsMessageBar").show();
                        }
                    }
                  shareObject = { UserId: result.data, UserName: name, Department: null, AccessType: "L", ItemType: result.itemType, Email: result.Email, IsInvitationAccepted: null, CompId: 0, UserStatus: result.UserStatus };
                }
                else if (result.itemType == "Department") {
                  shareObject = { UserId: 0, UserName: null, Department: name, DisplayText: result.DisplayText, AccessType: "L", ItemType: result.itemType, Email: null, IsInvitationAccepted: null, CompId: 0, UserStatus: null };
                }
                if (shareObject != null) {
                    if (!isSharingItemExist(shareObject)) {
                        addItemInSharingList(shareObject);
                    }
                }
                $("#txtUserDeptAutocomplete").val("");
            }
        };
        $('#txtUserDeptAutocomplete').autocomplete(options);
    });
}

function validateUsersFromEmails() {
    var form = $("#frmLightBox");
    var usersValue = $("#txtUserDeptAutocomplete").val();
    if (form.valid()) {
        if (usersValue != "") {
            var arrUsers = usersValue.trim().split(/\s*;\s*/);
            if (arrUsers.length > 0) {
                var bulkUserModel = {
                    UserEmails: arrUsers,
                    DossierType: dossierType
                };
                $.ajax({
                    type: 'POST',
                    url: validateBulkUserEmails,
                    data: addRequestVerificationToken({ validateBulkUserListViewModel: bulkUserModel }),
                    dataType: 'json',
                    success: function (result) {
                        hideLoader();
                        if (result) {
                            if (result.validUserDetails.length > 0) {
                                for (var i = 0; i < result.validUserDetails.length; i++) {
                                    var selectedDataValues = result.validUserDetails[i];
                                    var shareObject = { UserId: selectedDataValues.UserId, UserName: selectedDataValues.Name, Department: null, AccessType: "L", ItemType: "User", Email: selectedDataValues.Email, IsInvitationAccepted: null, CompId: 0 };
                                    if (!isSharingItemExist(shareObject)) {
                                        addItemInSharingList(shareObject);
                                    }
                                }
                            }
                            if (result.invalidEmails.length > 0 || result.validEmails.length > 0) {
                                addInvalidAndValidEmailsInList(result.invalidEmails, result.validEmails);
                            }
                        }
                        $("#txtUserDeptAutocomplete").val("");
                    },
                    error: function (xhr, textStatus, errorThrown) {
                        hideLoader();
                        showAjaxRequestFailMessage(xhr, errorThrown);
                    }
                });
            }
        }
    }
}