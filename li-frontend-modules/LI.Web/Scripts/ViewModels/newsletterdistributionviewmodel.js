var saveNewsletterRecipientActionUrl = "";
function initializeNewsletterRecipientBinding() {
    ko.applyBindings(newsletterRecipientVM, document.getElementById("sharing-container"));
    window.initSharingData();
    autocompleteUserDepartment();
}
var subscribeTypeOptions = {
    None: "N",
    Weekly: "W",
    TwoWeek: "T",
    Montly: "M",
    Daily: "D"
};
var newsletterRecipientVM = {
    sharingType: ko.observable(SharingTypeObj.privateSharing.toString()),
    subscribeFromDate: ko.observable(""),
    subscriptionType: ko.observable(subscribeTypeOptions.None),
    sharingList: ko.observableArray([]),
    isAddExternalRecipient: ko.observable(false),
    useBccToSendNewsletter: ko.observable(false),
    isAllowDeletionAfterNewsletterSent: ko.observable(true),
    recipients: ko.observableArray([]),
    isReadOnlyMode: ko.observable(false),
    shouldShowMessage: ko.observable(false),
    isSendEnabled: ko.observable(false),
    removeSharing: function (sharingItem) {
        if (sharingItem.ItemType == 'User') {
            newsletterRecipientVM.sharingList.remove(function (item) {
                return item.ItemType == sharingItem.ItemType && item.UserId == sharingItem.UserId;
            });
            var isExist = false;
            var items = $.grep(newsletterRecipientVM.sharingList(),
                function (item) {
                    if (item.ItemType == 'User') {
                        if (item.UserStatus == 'D') {
                            isExist = true;
                        }
                    }
                });
            if (items != null && items.length > 0) {
                isExist = true;
            }
            if (!isExist) {
                $("#errorNewsLetterActionsMessageBar").hide();
                $("#errorNewsLetterActionMessageBar").hide();
            }
        }
        else if (sharingItem.ItemType == 'Department') {
            newsletterRecipientVM.sharingList.remove(function (item) {
                return item.ItemType == sharingItem.ItemType && item.Department == sharingItem.Department;
            });
        }
        isSendEnable();
    },
    removeRecipient: function (recipient) {
        newsletterRecipientVM.recipients.remove(function (item) {
            return item == recipient;
        });
        isSendEnable();
    },
    addRecipient: function () {
        var lightBoxObject = $('#sharing-container');
        var emails = $('#recipient-textbox', lightBoxObject).val();
        if (emails != '') {
            var externalEmails = emails.replace(/[ ,]+/g, ";");
            var arrEmail = externalEmails.split(';');
            if (arrEmail.length > 0) {
                for (var i = 0; i < arrEmail.length; i++) {
                    if (arrEmail[i] != '') {
                        var email = $.trim(arrEmail[i]);
                        if (!isRecipientExist(email)) {
                            newsletterRecipientVM.recipients.push(email);
                        }
                    }
                }
            }
        }
        $('#recipient-textbox', lightBoxObject).val('');
        isSendEnable();
    }
};

newsletterRecipientVM.sharingType.subscribe(function (newValue) {
    if (newValue == SharingTypeObj.privateSharing.toString()) {
        newsletterRecipientVM.subscriptionType(subscribeTypeOptions.None);
    }
    if (newValue == SharingTypeObj.groupSharing.toString()) {
        window.setTimeout(function () { autocompleteUserDepartment(); }, 1000);
    }
    isSendEnable();
});

newsletterRecipientVM.isAddExternalRecipient.subscribe(function () {
    isSendEnable();
});

newsletterRecipientVM.subscriptionType.subscribe(function (value) {
    if (value != subscribeTypeOptions.None && newsletterRecipientVM.subscribeFromDate().trim() == "") {
        newsletterRecipientVM.subscribeFromDate(getDateInFormat(new Date()));
    }
});

function isSharingItemExist(sharingItem) {
    var isExist = false;
    if (newsletterRecipientVM.sharingList != null) {
        var items = $.grep(newsletterRecipientVM.sharingList(), function (item) {
            if (item.ItemType == 'User') {
                return item.ItemType == sharingItem.ItemType && item.UserId == sharingItem.UserId;
            } else {
                return item.ItemType == sharingItem.ItemType && item.Department == sharingItem.Department;
            }
        });
        if (items != null && items.length > 0) {
            isExist = true;
        }
    }
    return isExist;
}

function addItemInSharingList(sharingItem) {
    newsletterRecipientVM.sharingList.push(sharingItem);
    isSendEnable();
}

function saveNewsletterRecipientAccess() {
    $.ajax({
        type: 'POST',
        url: saveNewsletterRecipientActionUrl,
        data: addRequestVerificationToken({ newsletterRecipientViewModel: getNewsletterRecipientViewModel(false) }),
        dataType: 'json',
        success: function (result) {
            if (result.success) {
                if (result.selfRedirect != null && result.selfRedirect) {
                    closeAllLightBox();
                    refreshPage(window.location.href);
                }
            } else {
                showSendNewsletterMessage(true, result.response);
                newsletterRecipientVM.recipients([]);
            }
        },
        error: function (xhr, textStatus, errorThrown) {
            showAjaxRequestFailMessage(xhr, errorThrown);
        }
    });
}

function isRecipientExist(recipient) {
    var isExist = false;
    if (newsletterRecipientVM.recipients != null) {
        var items = $.grep(newsletterRecipientVM.recipients(), function (item) {
            return item == recipient;
        });
        if (items != null && items.length > 0) {
            isExist = true;
        }
    }
    return isExist;
}

function getDateInFormat(date) {
    if (date !== "") {
        var dd = date.getDate();
        dd = dd < 10 ? "0" + dd : dd;
        var mm = date.getMonth() + 1;
        mm = mm < 10 ? "0" + mm : mm;
        var yy = date.getFullYear();
        var convertDate = dd + "-" + mm + "-" + yy;
        return (convertDate);
    }
    return "";
}

function sendNewsletter(isPreview) {
    var vm = newsletterRecipientVM;
    if (!isPreview && vm.sharingList().length == 0 && vm.recipients().length == 0 && vm.sharingType() != SharingTypeObj.companySharing.toString()) {
        return false;
    }
    displayLoader();
    $.ajax({
        type: "POST",
        cache: false,
        url: window.sendNewsletterUrl,
        data: addRequestVerificationToken({ newsletterRecipientViewModel: getNewsletterRecipientViewModel(isPreview) }),
        dataType: "json",
        success: function (result) {
            hideLoader();
            if (result.success) {
                if (result.response != undefined && result.response != "") {
                    showSendNewsletterMessage(false, result.response);
                } else {
                    closeAllLightBox();
                    refreshPage(window.location.href);
                }
            } else {
                if (result.response === window.sendNewsletterAtleastOneRecipientRequiredMessage) {
                    vm.sharingList.removeAll();
                    vm.recipients.removeAll();
                }
                showSendNewsletterMessage(true, result.response);
            }
        },
        error: function (xhr, textStatus, errorThrown) {
            hideLoader();
            showAjaxRequestFailMessage(xhr, errorThrown);
        }
    });
    return true;
}

function showSendNewsletterMessage(isError, message) {
    $("#errorActionMessageBar").show();
    if (isError) {
        $("#send-nl-message-success-img").hide();
        $("#send-nl-message-fail-img").show();
    } else {
        $("#send-nl-message-fail-img").hide();
        $("#send-nl-message-success-img").show();
    }
    $("#errorActionMessage").text(message);
}

function getNewsletterRecipientViewModel(isPreview) {
    var lightBoxObject = $('#sharing-container');
    var vm = newsletterRecipientVM;
    var newsletterRecipientViewModel =
    {
        NewsletterId: $('#NewsletterId', lightBoxObject).val(),
        Hash: $('#Hash', lightBoxObject).val(),
        DistributionType: vm.sharingType(),
        UserDistribution: vm.sharingList(),
        IsAddExternalRecipient: vm.isAddExternalRecipient(),
        UseBccToSendNewsletter: vm.useBccToSendNewsletter(),
        IsAllowDeletionAfterNewsletterSent: vm.isAllowDeletionAfterNewsletterSent(),
        Recipients: vm.recipients(),
        SubscribeFrom: vm.subscribeFromDate(),
        SubscriptionType: vm.subscriptionType(),
        IsEditMode: $("#IsEditMode", lightBoxObject).val(),
        PreviousSubscribeDate: $("#PreviousSubscribeDate", lightBoxObject).val(),
        ParentNewsletterId: $("#ParentNewsletterId").val(),
        IsPreview: isPreview
    };
    return newsletterRecipientViewModel;
}

function isSendEnable() {
    var vm = newsletterRecipientVM;
    vm.isSendEnabled(false);
    if (vm.sharingType() == SharingTypeObj.privateSharing.toString()) {
        vm.isSendEnabled(false);
    }
    if ((vm.sharingType() == SharingTypeObj.companySharing.toString()) || (vm.sharingType() == SharingTypeObj.groupSharing.toString() && vm.sharingList().length > 0) || (vm.isAddExternalRecipient() && vm.recipients().length > 0)) {
        vm.isSendEnabled(true);
    }
}

function showPendingNoteWarningMessage(message) {
  $("#pendingNoteMessageBar").show();
  $("#pendingNote-message-fail-img").show();
  $("#pendingNoteMessage").text(message);
}