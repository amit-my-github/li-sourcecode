var libraryAlertsViewModel = (

  function (window) {
    var isPreviewLock = false;
    var koSearchText = window.ko.observable("");
    var koSelectedOption = window.ko.observable();
    var koAlertPreview = window.ko.observable(null);
    var koIsCheckAllResult = window.ko.observable(false);
    var koCurrentPageIndex = window.ko.observable(1);
    var koTotalCount = window.ko.observable(0);
    var koTotalAlertCount = window.ko.observable(0);
    var koLibraryAlerts = window.ko.observableArray([]);
    var koSelectedAlerts = window.ko.observableArray([]);
    var koSortType = [];   
    function hideMetaDataLoading() {
      window.$(".dummy-detail-loader #dataLoading").hide();
      window.$(".dummy-detail-loader #dataLoading").remove();
    }

    function viewAlertPreview(alert) {
      if (!isPreviewLock) {
        var selectedIndexId = koLibraryAlerts.indexOf(alert);
        function onSuccess(result) {
          if (result != null) {
            if (result.SentAlertsInfo != null && result.SentAlertsInfo.length > 0) {
              result.SentAlertsInfo.forEach(function (item, index) {
                result.SentAlertsInfo[index].Info = moment(item.TimeSent).format("ddd") + " " + getMomentFullDateTime(item.TimeSent) + " (" + formatNumber(item.Count) + ")";
              });
            }
            koLibraryAlerts()[selectedIndexId].alertPreview(result);
            koLibraryAlerts()[selectedIndexId].isDisplayPreview(true);
            openMetaDataDetails(selectedIndexId);
            koLibraryAlerts()[selectedIndexId].alertSentTotalCount(result.TotalAwarenessSent);
          }
          hideMetaDataLoading();
          isPreviewLock = false;
        }
        function onFailed(xhr, errorThrown) {
          showAjaxRequestFailMessage(xhr, errorThrown);
          sessionTimeOutErrorHandler(xhr);
          isPreviewLock = false;
        }
        if (!isMetaDataAlreadyOpen(selectedIndexId)) {
          closeSelectedOpenMetaDataDetails(selectedIndexId, true);
          showMetaDataLoading("pr_" + selectedIndexId);
          isPreviewLock = true;
          ajaxRequest("post", window.getLibraryAlertPreviewUrl, JSON.stringify({ selectedAlertId: alert.Id }))
            .done(onSuccess)
            .fail(onFailed);
        } else {
          closeSelectedOpenMetaDataDetails(selectedIndexId, false);
        }
      }

    }

    function bindEvents() {
      window.$(".left-mob-display a").click(function () {
        window.$(".left-mob-display a").toggleClass("active");
        window.$(".data-content").toggleClass("active");
        window.$(".black-fly").show();
      });
      window.$("a.mobile-close-btn").click(function () {
        window.$(".data-content").removeClass("active");
        window.$(".black-fly").hide();
      });
      window.$(".accordion-block .accordion-title a").click(function (e) {
        e.preventDefault();
        window.$(this).parent(".accordion-title").toggleClass("active");
        window.$(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
      });

    }

    function init() {         
      bindEvents();
      koSelectedOption(window.selectedSortOption);
      window.$("#top-navigation #menu-digibieb").parent().addClass("active");
      window.$(".page-navigation #menu-digibieb-alertlist").parent().addClass("active bg-primary-active");
    }

    function openDeleteAlert(item, e) {
      var selectedItems = [];
      displayLoader();
      var action = e.currentTarget.attributes["data-action"].value;
      if (action === "single") {
        selectedItems.push({ Key: item.Id, value: item.Name });
      } else {

        for (var i = 0; i < koSelectedAlerts().length; i++) {
          selectedItems.push({ Key: koSelectedAlerts()[i].Key, value: koSelectedAlerts()[i].value });
        }
      }
      var deleteAlertViewModel =
      {
        SelectedAlerts: selectedItems
      };
      openLightBox("lightboxDeleteLibraryAlert", 0, window.deleteLibraryAlertLightBoxUrl, "", JSON.stringify(deleteAlertViewModel));
    }
    
    function getAlerts(scrollUp) {
      displayLoader();
      hideValidationSummary();        
      var alertListRequest =
      {
        PageNumber: koCurrentPageIndex(),
        SearchText: koSearchText(),
        SortBy: koSelectedOption()
      };      

      function onSuccess(result) {
        if (result != null && result.Count > 0) {
          for (var i = 0; i < result.DigibiebAlerts.length; i++) {
            if (!result.DigibiebAlerts[i].hasOwnProperty("isChecked")) {
              result.DigibiebAlerts[i].isChecked = window.ko.observable(false);
            }
            if (!result.DigibiebAlerts[i].hasOwnProperty("filterClass")) {
              result.DigibiebAlerts[i].filterClass = window.ko.observable("checkbox-icon ic-check-square-unchecked");
            }
            if (!result.DigibiebAlerts[i].hasOwnProperty("alertPreview")) {
              result.DigibiebAlerts[i].alertPreview = window.ko.observableArray([]);
            }
            if (!result.DigibiebAlerts[i].hasOwnProperty("isDisplayPreview")) {
              result.DigibiebAlerts[i].isDisplayPreview = window.ko.observable(false);
            }
            if (!result.DigibiebAlerts[i].hasOwnProperty("alertSentTotalCount")) {
              result.DigibiebAlerts[i].alertSentTotalCount = window.ko.observable(0);
            }
            if (!result.DigibiebAlerts[i].hasOwnProperty("alertSentPageIndex")) {
              result.DigibiebAlerts[i].alertSentPageIndex = window.ko.observable(1);
            }
            if (!result.DigibiebAlerts[i].hasOwnProperty("noalertsent")) {
              result.DigibiebAlerts[i].noalertsent = window.ko.observable(window.lastSendDateInapplicable);
            }
          }
          koSelectedAlerts([]);
          koLibraryAlerts(result.DigibiebAlerts);
          koTotalCount(result.Count);
          koTotalAlertCount(result.TotalAlertCount);
          initPaging(result.Count);
          if (scrollUp) {
            $("html, body").animate({ scrollTop: 0 }, 1000);
          }
          if (isMobileView() || isTabletView()) {
            window.$(".data-content").removeClass("active");
            window.$(".black-fly").hide();
          }
        } else {
          koTotalCount(0);
          koLibraryAlerts.removeAll();
          displayValidationSummary(window.noAlertFound);
        }
      }

      function onFailed(xhr) {
        if (!sessionTimeOutErrorHandler(xhr)) {
          displayValidationSummary(getApplicationErrorMessage(xhr));
        }
      }

      function onComplete() {
        hideLoader();
      }

      ajaxRequest("post", window.getLibraryAlertsUrl, JSON.stringify(alertListRequest))
        .done(onSuccess)
        .fail(onFailed).complete(onComplete);

    }

    function isMetaDataAlreadyOpen(selectedIndexId) {
      return window.$("#pr_" + selectedIndexId).closest(".search-item-outer").hasClass("opened");
    }

    function getPreviousSentAlterPreviewItem(item) {
      var selectedIndexId = koLibraryAlerts.indexOf(item);
      if (koLibraryAlerts()[selectedIndexId].alertSentPageIndex() > 0) {
        getAlertPreviewsSentDetails((koLibraryAlerts()[selectedIndexId].alertSentPageIndex() - 1), item);
      }
      return true;
    }

    function getNextSentAlterPreviewItem(item) {
      var selectedIndexId = koLibraryAlerts.indexOf(item);
      getAlertPreviewsSentDetails((koLibraryAlerts()[selectedIndexId].alertSentPageIndex() + 1), item);
      return true;
    }

    function searchTextKeyPress(item,e) {
      if (e.keyCode === 13) {
        e.preventDefault();
        if (koSearchText() !== "") {
          koSearchText(koSearchText().trim());
          koCurrentPageIndex(1);
          getAlerts(false);
        }
      }
      return true;
    }

    function filter() {
      if (typeof koSearchText() !== "undefined" && koSearchText() !== null && koSearchText().trim().length > 0) {
        koCurrentPageIndex(1);
        getAlerts(false);
      }
    }

    function deleteAlert() {
      window.$(".dummy-multi-selection-section").hide();
      var selectedIds = [];
      var x = window.$("form").serializeArray();
      window.$.each(x, function (i, field) {
        if (field.name == 'selectedItem.Key') {
          selectedIds.push({ key: field.value, value: '' });
        }
      });
      var deleteAlertViewModel =
      {
        SelectedAlerts: selectedIds
      };
      window.$.ajax({
        contentType: "application/json; charset=utf-8",
        type: "POST",
        cache: false,
        url: window.$("#frmLightBox")[0].action,
        data: JSON.stringify(deleteAlertViewModel),
        headers: { 'RequestVerificationToken': window.$("#antiForgeryToken").val() },
        dataType: 'json',
        success: function () {
          closeAllLightBox();
        },
        error: function (xhr, errorThrown) {
          showAjaxRequestFailMessage(xhr, errorThrown);
        }
        ,
        complete: function () {
          koSelectedAlerts([]);
          getAlerts(false);
        }
      });
    }

    function getAlertPreviewsSentDetails(pageIndex, item) {
      var selectedIndexId = koLibraryAlerts.indexOf(item);
      function onSuccess(result) {
        if (result != null) {
          if (result.SentAlertsInfo != null) {
            result.SentAlertsInfo.forEach(function (item, index) {
              result.SentAlertsInfo[index].Info = moment(item.TimeSent).format("ddd") + " " + getMomentFullDateTime(item.TimeSent) + " (" + formatNumber(item.Count) + ")";
            });
            koLibraryAlerts()[selectedIndexId].alertSentPageIndex(pageIndex);
            var sentAlertInfo = koLibraryAlerts()[selectedIndexId].alertPreview();
            sentAlertInfo.SentAlertsInfo = result.SentAlertsInfo;
            koLibraryAlerts()[selectedIndexId].alertPreview(sentAlertInfo);
          }
        }
        window.$(".dummy-detail-loader #dataLoading").hide();
        window.$(".dummy-detail-loader #dataLoading").remove();
      }
      function onFailed(xhr, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
        sessionTimeOutErrorHandler(xhr);
      }
      if (isMetaDataAlreadyOpen(selectedIndexId)) {
        isPreviewLock = true;
        ajaxRequest("post", window.libraryAlertsSentDetailsUrl, JSON.stringify({ selectedAlertId: item.Id, pageIndex: pageIndex, pageSize: 12 }))
          .done(onSuccess)
          .fail(onFailed);
      }
    }

    function select(item, e) {
      var action = e.currentTarget.attributes["data-action"].value;
      if (action === "single") {
        if ($(e.target).prop("checked")) {
          item.isChecked(true);
          koSelectedAlerts.push({ Key: item.Id, value: item.Name });
        } else {
          if (koSelectedAlerts().length > 0) {
            item.isChecked(false);
            koSelectedAlerts.remove(function (a) { return a.Key === item.Id });
          }
        }
      }
      if (action === "all") {
        if ($(e.target).prop("id") === "close-mso") {
          koSelectedAlerts.removeAll();
          ko.utils.arrayForEach(koLibraryAlerts(), function (item) {
            item.isChecked(false);
          });
        }
        if (typeof $(e.target).prop("checked") !== "undefined") {
          koSelectedAlerts.removeAll();
          var toggle = $(e.target).prop("checked");
          ko.utils.arrayForEach(koLibraryAlerts(), function (item) {
            if (toggle) {
              koSelectedAlerts.push({ Key: item.Id, value: item.Name });
            } else {
              koSelectedAlerts.remove(function (a) { return a.Key === item.Id });
            }
            item.isChecked(toggle);
          });
        }
        if ($(e.target).prop("id") === "chk-all-actions" || $(e.target).prop("id") === "chk-all-actions-1") {
          var chk, count = 0;
          if (koLibraryAlerts().length > 0) {
            koSelectedAlerts.removeAll();
            ko.utils.arrayForEach(koLibraryAlerts(), function (item) {
              if (item.isChecked()) {
                count++;
              }
            });
            if (count === koLibraryAlerts().length) {
              chk = false;
            } else {
              chk = true;
            }
            ko.utils.arrayForEach(koLibraryAlerts(), function (item) {
              if (chk) {
                koSelectedAlerts.push({ Key: item.Id, value: item.Name });
              } else {
                koSelectedAlerts.remove(function (a) { return a.Key === item.Id });
              }
              item.isChecked(chk);
            });
          }
        }
      }
      return true;
    }

    function initSaveAlert() {
      window.$("#slide-toggle").css('display', 'none');
      window.$(".uitgebreide").show();
      window.$("#IsAdvanceMode").val(true);
      if (window.$("#IsEmail").is(":checked")) {
        window.$("#div-Email").css('display', 'block');
        if (window.$("#hdnFrequency").val() === 'W') {
          window.$("#div-DropDownDays").css('display', 'block');
          window.$("#Day").val(window.$("#hdnDay").val());
        }
        window.$("#Frequency").val(window.$("#hdnFrequency").val());
      }
      setTopAlertForCenter();
    }

    function setTopAlertForCenter() {
      var wH = window.$(window).height();
      var lH = window.$("#lightboxSaveAlert").height();
      var scrollTop = window.$(window).scrollTop();
      var alertTop;
      alertTop = scrollTop;
      if (wH >= lH) {
        alertTop = (wH / 2 - lH / 2 + scrollTop);
      }
      window.$("#lightboxSaveAlert").css("top", alertTop);
    }

    function openLibraryAlertSharingAccessLightBox(item) {
      openLightBox("light-box-alert-share", 0, window.shareLibraryAlertAccessUrl, null, JSON.stringify({ alertId: item.Id, hash: item.Hash }), function () { initializeShareAlertBinding(); });
    }

    function openEditAlert(item) {
      var alertViewModel =
      {
        Id: item.Id,
        IsEdit: true
      };
      openLightBox("lightboxSaveAlert", 0, window.editSaveAlertUrl, "", JSON.stringify({ alertViewModel: alertViewModel }), function () { initSaveAlert(); });
    }

    function getSearchDetailElementId(selectedIndexId) {
      return window.$("#pr_" + selectedIndexId).attr("data-related");
    }

    function openMetaDataDetails(selectedIndexId) {
      var searchDetailid = getSearchDetailElementId(selectedIndexId);
      if (window.$("#" + searchDetailid)) {
        window.$("#" + searchDetailid).closest(".search-item-outer").toggleClass("opened");
      }
      if (window.$("#" + searchDetailid + ".search-detail")) {
        window.$("#" + searchDetailid + ".search-detail").slideDown();
      }
    }

    function closeSelectedOpenMetaDataDetails(selectedIndexId, isNewOpen) {
      var searchDetailid = getSearchDetailElementId(selectedIndexId);
      window.$("#" + searchDetailid + ".search-detail").slideToggle("slow");
      window.$("#pr_" + selectedIndexId).closest(".search-item-outer").removeClass("opened");
      if (isNewOpen) {
        koLibraryAlerts()[selectedIndexId].isDisplayPreview(false);
      } else {
        setTimeout(function () { koLibraryAlerts()[selectedIndexId].isDisplayPreview(false); }, 600);
      }
    }

    function showMetaDataLoading(selectedResultId) {
      var innerBox = window.$("#" + selectedResultId).closest(".search-item-outer").find(".search-item-inner");
      var outerBox = window.$("#" + selectedResultId).closest(".search-item-outer");
      window.$("#dataLoading").clone().appendTo(outerBox.find(".dummy-detail-loader"));
      var loader = window.$(".dummy-detail-loader #dataLoading");
      loader.css({ top: (innerBox.height() / 2), position: "absolute", width: isMobileView() ? "100%" : innerBox.width() });
      loader.show();
    }

    function showAllAlerts() {
      koCurrentPageIndex(1);
      koSearchText("");
      getAlerts(false);
    }

    function initPaging(totalCount) {
      $('#paging-area').pagination({
        items: totalCount,
        itemsOnPage: pageSize,
        cssStyle: 'paging-light-theme',
        prevText: previousButtonText,
        nextText: nextButtonText,
        ellipsePageSet: false,
        currentPage: koCurrentPageIndex(),
        onPageClick: function (pageNumber) {
          koCurrentPageIndex(pageNumber);
          getAlerts(true);
        }
      });
    }

    function alertExecution(item, e) {
      var action = e.currentTarget.attributes["data-action"].value;
      function onSuccess(result) {
        if (result != null && result !== "") {
          window.location = window.alertExecutionUrl.toLowerCase() + "?viewId=" + result.ViewId;
        }
      }
      function onFailed(xhr, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
        sessionTimeOutErrorHandler(xhr);
      }
      if (item.LastSendDate !== null && item.LastSendDate !== "") {
        ajaxRequest("post", window.getLastViewIdUrl, ko.toJSON({ alertId: item.Id }))
          .done(onSuccess)
          .fail(onFailed);
      }
      else if (action !== null && action !== "") {
        window.location = window.alertExecutionUrl.toLowerCase() + "?alertid=" + item.Id + "&executionmode=" + action;
      }
    }

    koSelectedOption.subscribe(function () {
      getAlerts(false);
    });

    return {
      selectedOption: koSelectedOption,
      selectedAlerts: koSelectedAlerts,
      isCheckAllResult: koIsCheckAllResult,
      totalCount: koTotalCount,
      currentPageIndex: koCurrentPageIndex,
      searchText: koSearchText,
      libraryAlerts: koLibraryAlerts,
      openDeleteLibraryAlertLightbox: openDeleteAlert,
      alertPreview: koAlertPreview,
      getPreviousSentAlterPreviewItem: getPreviousSentAlterPreviewItem,
      getNextSentAlterPreviewItem: getNextSentAlterPreviewItem,
      bindEvents: bindEvents,
      init: init,
      viewAlertPreview: viewAlertPreview,
      filter: filter,
      searchTextKeyPress: searchTextKeyPress,
      deleteAlert: deleteAlert,
      getAlertPreviewsSentDetails: getAlertPreviewsSentDetails,
      getDigibiebAlerts: getAlerts,
      openLibraryAlertSharingAccessLightBox: openLibraryAlertSharingAccessLightBox,
      openEditLibraryAlertLightbox: openEditAlert,
      select: select,
      showAllAlerts: showAllAlerts,
      sortType: koSortType,
      alertExecution: alertExecution,
      totalAlertCount: koTotalAlertCount
    };

  }(window));