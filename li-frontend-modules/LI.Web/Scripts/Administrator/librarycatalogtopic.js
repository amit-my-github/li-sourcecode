var previousButtonText = "Previous";
var nextButtonText = "Next";
var loadAddEditTopicUrl = "";
var loadDeleteCatalogTopicUrl = "";
var getTopicsUrl = "";

$(function () {
  $("#top-navigation #menu-library-catalog").parent().addClass("active");
  $(".page-navigation #submenu-topic").parent().addClass("active bg-primary-active");
  ko.applyBindings(libraryCatalogTopicListVM);
  openLibraryCatalogTopicPanel();
});

var libraryCatalogTopicListVM = {
  startOffset: ko.observable(0),
  topics: ko.observableArray([]),
  totalCount: ko.observable(0),
  currentPageIndex: ko.observable(1),
  getTopics: function () {
    var vm = libraryCatalogTopicListVM;
    hideValidationSummary();

    function onSuccess(result) {
      if (result.response != null && result.response.LibraryCatalogTopic != null && result.response.TotalResult > 0) {
        vm.topics(result.response.LibraryCatalogTopic);
        vm.totalCount(result.response.TotalResult);
        if (vm.currentPageIndex() == 1) {
           initPaging();
          $("#paging-area").show();
        }
      } else {
        vm.topics([]);
        $("#paging-area").hide();
      }
      hideLoader();
    }

    function onFailed(xhr) {
      $("#top-content").show();
      $("#page-content").show();
      hideValidationSummary();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    vm.startOffset((vm.currentPageIndex() - 1) * pageSize);
    displayLoader();
    ajaxRequest("post", window.getTopicsUrl, JSON.stringify({ startOffset: vm.startOffset() }))
      .done(onSuccess)
      .fail(onFailed);
  },
  loadAddLibraryCatalogTopic: function (item) {
    openAddEditDeleteLightBox(item, window.loadAddEditTopicUrl);
  },
  loadDeleteLibraryCatalogTopic: function (item) {
    openAddEditDeleteLightBox(item, window.loadDeleteCatalogTopicUrl);
  }
};

function openLibraryCatalogTopicPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    var accordionTitle = $(this).parent(".accordion-title");
    accordionTitle.toggleClass("active");
    accordionTitle.parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}

function initPaging() {
  $("#paging-area").pagination({
    items: libraryCatalogTopicListVM.totalCount(),
    itemsOnPage: pageSize,
    cssStyle: "paging-light-theme",
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    onPageClick: function (pageNumber) {
      libraryCatalogTopicListVM.currentPageIndex(pageNumber);
      libraryCatalogTopicListVM.getTopics();
    }
  });
}

function openAddNewLibraryCatalogTopic() {
  var libraryCatalogTopicViewModel = {
    TopicId: $("#TopicId").val(),
    Topic: $("#Topic").val()
  }
  openLightBox("catalog-topic", null, window.loadAddEditTopicUrl, "", JSON.stringify({ libraryCatalogTopicViewModel: libraryCatalogTopicViewModel }));
}

function saveLibraryCatalogTopic() {
  var form = $("#formLightBoxLibraryCatalogTopic");
  var saveCatalogTopicUrl = form[0].action;
  if (form.valid()) {
    var libraryCatalogTopicViewModel = {
      TopicId: $("#TopicId").val(),
      Topic: $("#Topic").val()
    }

    function onSuccess(result) {
      if (result.success) {
        closeAllLightBox();
        window.location.reload();
      } else {
        if (result.response.FrontEndActionMessageViewModel.Message != null &&
          result.response.FrontEndActionMessageViewModel.Message != '') {
          showErrorMessage(result.response.FrontEndActionMessageViewModel.Message);
        }
      }
    }
    function onFailed(xhr, textStatus, errorThrown) {
      if (!sessionTimeOutErrorHandler(xhr)) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    }
    ajaxRequest("post",
      saveCatalogTopicUrl,
      JSON.stringify({ libraryCatalogTopicViewModel: libraryCatalogTopicViewModel }))
      .done(onSuccess)
      .fail(onFailed);
  }
}


function deleteLibraryCatalogTopic() {
  var form = $("#frmDeleteTopicLightBox");
  var deleteTopicUrl = form[0].action;
  $.ajax({
    type: "POST",
    cache: false,
    url: deleteTopicUrl,
    data: addRequestVerificationToken({ id: $("#TopicId").val() }),
    dataType: "json",
    success: function (result) {
      if (result) {
        closeAllLightBox();
        window.location.reload();
      } else {
        if (result.response.FrontEndActionMessageViewModel.Message != null &&
          result.response.FrontEndActionMessageViewModel.Message != '') {
          showErrorMessage(result.response.FrontEndActionMessageViewModel.Message);
        }
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function openAddEditDeleteLightBox(item, url) {
  var libraryCatalogTopicViewModel = {
    TopicId: item.TopicId,
    Topic: item.Topic
  }
  openLightBox("catalog-topic", null, url, "", JSON.stringify({ libraryCatalogTopicViewModel: libraryCatalogTopicViewModel }));
}