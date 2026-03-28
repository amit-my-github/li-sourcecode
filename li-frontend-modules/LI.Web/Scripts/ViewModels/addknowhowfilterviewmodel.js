var currentFilterId = "";
var filterType = "";
var maximumChildNode = -1;
var knowhowFilterViewModel = {
  filters: ko.observableArray([]),
  isSearchingInProgress: ko.observable(false),
  getKnowhowFilters: function () {
    displayKnowhowLoader();
    getKnowHowFilters("", parseCategories);
  },
  expandFilter: function (filter) {
    var vm = knowhowFilterViewModel;
    if (filter != null && !vm.isSearchingInProgress()) {
      filter.IsSearching(true);
      vm.isSearchingInProgress(true);
      highlightSelectedFilter(filter.Id);
      getKnowHowFilters(filter, parseFilter);
    }
  },
  collapseFilter: function (filter) {
    if (filter != null) {
      $("#" + filter.Id).removeClass("active-facet");
      filter.IsShowChild(false);
      filter.ChildFilters({});
      if (currentFilterId === filter.Id) {
        currentFilterId = "";
      }
    }
  },
  addFilter: function (filter) {
    if (filter != null) {
      var errorActionMessageBar = $("#errorActionMessageBar");
      function onSuccess(result) {
        if (result !== null && result === true) {
          hideKnowhowLoader();
          closeAllLightBox();
          knowhowList.getKnowhowRecord();
        } else {
          hideKnowhowLoader();
          errorActionMessageBar.show();
          errorActionMessageBar.find("span").html(result);
        }
      }
      function onFailed(xhr) {
        hideKnowhowLoader();
        if (xhr.status !== 0) {
          errorActionMessageBar.show();
          $(".validation-summary-errors").hide();
          errorActionMessageBar.find("span").html(getApplicationErrorMessage(xhr));
        }
        sessionTimeOutErrorHandler(xhr);
      }
      errorActionMessageBar.hide();
      displayKnowhowLoader();
      ajaxRequest("post", window.saveKnowhowFilterUrl, ko.toJSON({ filter: filter.Value, filterType: filter.FilterType }))
        .done(onSuccess)
        .fail(onFailed);
    }
  }
};

function hideKnowhowLoader() {
  var loader = $("#loading-middle");
  if (loader) {
    loader.hide();
  }
}

function displayKnowhowLoader() {
  var loader = $("#loading-middle");
  if (loader) {
    loader.show();
  }
}

function setHirarchicleFacetObject(filterItem, isShowChild, hasFacets, isSearching, navigationLevel, navigationId, isChildNode) {
  filterItem.ChildFilters = ko.observable({});
  filterItem.IsShowChild = ko.observable(isShowChild);
  filterItem.HasFacets = ko.observable(hasFacets);
  filterItem.IsSearching = ko.observable(isSearching);
  filterItem.Level = navigationLevel;
  filterItem.Id = navigationId + "_" + filterItem.Level;
  filterItem.IsChildNode = ko.observable(isChildNode);
  filterItem.IsAllowExpansion = ko.observable(isExpandable(filterItem.Id));
}

function isExpandable(id) {
  return !(maximumChildNode !== -1 && id.split("_").length >= parseInt(maximumChildNode) + 1);
}

function highlightSelectedFilter(filterId) {
  if (filterId !== "") {
    var facetsIds = getFacetHirarchy(filterId);
    $("span.active-facet", "#knowhow-list").removeClass("active-facet");
    for (var i = 0; i < facetsIds.length; i++) {
      $("#" + facetsIds[i]).addClass("active-facet");
    }
  }
}

function getFacetHirarchy(filterId) {
  var facetsIds = [];
  var regex = new RegExp("_[0-9]+$");
  var baseExistPoint = "filter";
  while (filterId !== baseExistPoint) {
    facetsIds.push(filterId);
    filterId = filterId.replace(regex, "");
  }
  return facetsIds;
}

function getKnowHowFilters(filter, callback) {
  $.ajax({
    type: "GET",
    url: window.getKnowhowFiltersUrl,
    data: addRequestVerificationToken({ filter: filter.Value != undefined ? filter.Value : null, filterType: filter.FilterType != undefined ? filter.FilterType : null }),
    dataType: "json",
    async: false,
    success: function (result) {
      if (callback != "undefined" && callback != null) {
        callback(filter, result);
      }
    },
    error: function (xhr) {
      hideKnowhowLoader();
      if (xhr.status !== 0) {
        var errorActionMessageBar = $("#errorActionMessageBar");
        errorActionMessageBar.show();
        $(".validation-summary-errors").hide();
        errorActionMessageBar.find("span").html(getApplicationErrorMessage(xhr));
      }
      sessionTimeOutErrorHandler(xhr);
      filter.IsSearching(false);
      knowhowFilterViewModel.isSearchingInProgress(false);
    }
  });
}

function parseCategories(filter, result) {
  var vm = knowhowFilterViewModel;
  if (result !== null && result !== false) {
    addFilterAdditionalProperties(result, "filter", false);
    vm.filters(result);
    $("#knowhow-list").show();
    hideKnowhowLoader();
  } else {
    vm.filters([]);
    $("#knowhow-list").hide();
    hideKnowhowLoader();
    var errorActionMessageBar = $("#errorActionMessageBar");
    errorActionMessageBar.show();
    errorActionMessageBar.find("span").html(window.noKnowhowRecordFound);
  }
}

function addFilterAdditionalProperties(result, parentId, isChildNode) {
  var level = 0;
  if (result != null && result.length > 0) {
    result.forEach(function (navGroup) {
      if (navGroup.NavigationItems.length > 0) {
        navGroup.NavigationItems.forEach(function (navItem) {
          setHirarchicleFacetObject(navItem, false, true, false, level++, parentId, isChildNode);
        });
      }
    });
  }
}

function parseFilter(filter, result) {
  if (result != null && result.length > 0) {
    addFilterAdditionalProperties(result, filter.Id, true);
    filter.ChildFilters(result);
    filter.IsShowChild(true);
  } else {
    filter.HasFacets(false);
  }
  filter.IsSearching(false);
  knowhowFilterViewModel.isSearchingInProgress(false);
}