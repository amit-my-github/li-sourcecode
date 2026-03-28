var navigationLabels = [];
var fieldValueSeparator = ":";
var multipleFilterValueSeparator = "$$";
var jurisdictionHf = "Jurisdiction_HF";
var sourceHf = "Source_HF";
var internalNavigation = "Intern";
var companyName = "";
var issuingInstitutionHf = "IssuingInstitution_HF";
var categoriesHf = "Categories_HF";
var dossierTags = "Tags";
var documentLinkTypeField = "DOCUMENT_LINK";

function NavigationGroupItem(field, name, navigationItems, displayMoreLink, displayAllLink, isSelectionEnable, preventExcludeOption) {
  this.Field = field;
  this.Name = name;
  this.NavigationItems = navigationItems;
  this.DisplayMoreLink = displayMoreLink;
  this.DisplayAllLink = displayAllLink;
  this.IsSelectionEnable = isSelectionEnable;
  this.PreventExcludeOption = preventExcludeOption;
}

function fillDisplayNavigationGroup(navigationGroup, thresholdLimit, vm) {
  var navGroup;
  var navItem;
  var displayNavItems;
  var displayMore;

  for (var i = 0, len = navigationGroup.length; i < len; i++) {
    var recordLimit = thresholdLimit;
    var isSelectionEnable = true;
    var preventExcludeOption = false;
    navGroup = navigationGroup[i];
    displayNavItems = [];
    displayMore = false;
    var navItemsCount = navGroup.NavigationItems.length;
    if (navItemsCount < (thresholdLimit + navigationIncreaseByLimit)) {
      recordLimit = navItemsCount;
    }
    for (var k = 0; k < recordLimit; k++) {
      navItem = navGroup.NavigationItems[k];
      if (navItem != null) {
        displayNavItems.push(navItem);
      }
    }
    if (thresholdLimit === navigationMoreThreshold) {
      if (navGroup.NavigationItems.length >= (thresholdLimit + navigationIncreaseByLimit)) {
        displayMore = true;
      }
    }
    if (navGroup.Field === documentLinkTypeField) {
      isSelectionEnable = false;
      preventExcludeOption = true;
    }
    vm.displayNavigationGroup.push(new NavigationGroupItem(navGroup.Field, getNavigationLabel(navGroup), displayNavItems, displayMore, false, isSelectionEnable, preventExcludeOption));
  }
}

function getNavigationLabel(group) {
  if (!isEmpty(group.DisplayText)) {
    return group.DisplayText;
  }
  if (navigationLabels != null) {
    for (var i = 0, len = navigationLabels.length; i < len; i++) {
      if (navigationLabels[i].Key === group.Field) {
        return navigationLabels[i].Value;
      }
    }
  }
  return group.Field;
}

function fillDisplayNavigationItem(navigationGroup, thresholdLimit, vm) {
  var navItem;
  var navGroupIndex = vm.displayNavigationGroup.indexOf(navigationGroup);
  var localDispNavGroup = vm.displayNavigationGroup();
  var navGroup = vm.navigationGroup()[navGroupIndex];
  var recordLimit = thresholdLimit;
  var recordStartIndex = localDispNavGroup[navGroupIndex].NavigationItems.length;
  var displayNavGroup = localDispNavGroup[navGroupIndex];
  var displayNavItems = localDispNavGroup[navGroupIndex].NavigationItems;
  for (var i = recordStartIndex, j = recordLimit; i < j; i++) {
    navItem = navGroup.NavigationItems[i];
    if (navItem != null) {
      displayNavItems.push(navItem);
    }
  }
  displayNavGroup.NavigationItems = displayNavItems;
  displayNavGroup.DisplayMoreLink = false;
  if (thresholdLimit === navigationAllThreshold) {
    if (navGroup.NavigationItems.length > thresholdLimit) {
      displayNavGroup.DisplayAllLink = true;
    }
  } else {
    displayNavGroup.DisplayAllLink = false;
  }
  var selFilters = getSelectedFilters();
  vm.displayNavigationGroup([]);
  vm.displayNavigationGroup(localDispNavGroup);
  initiateSelectedFilters(selFilters);
  setNavigationArea();
}

function initiateSelectedFilters(selFilters) {
  if (selFilters != null && selFilters.length > 0) {
    for (var i = 0, j = selFilters.length; i < j; i++) {
      var selFilter = selFilters[i];
      if (selFilter.type === "Grp") {
        var navGroup = $("#" + selFilter.id);
        triStateRemoveClass(navGroup);
        navGroup.addClass("checked" + selFilter.state);
        var checkboxIconElement = $(navGroup).parent().find(".check-label .checkbox-icon");
        if (navGroup.hasClass("checked1")) {
          checkboxIconElement.removeClass("ic-check-square-unchecked").removeClass("disable-filter-checkbox").addClass("ic-check-square-checked");
        } else if (navGroup.hasClass("checked2")) {
          checkboxIconElement.removeClass("ic-check-square-unchecked").addClass("ic-check-square-checked").addClass("disable-filter-checkbox");
        } else if (navGroup.hasClass("checked0")) {
          checkboxIconElement.removeClass("ic-check-square-checked").removeClass("disable-filter-checkbox").addClass("ic-check-square-unchecked");
        }
      }
      if (selFilter.type === "Cat") {
        $("#" + selFilter.id).prop("checked", true);
        window.setCheckboxIcon($("#" + selFilter.id), false);
      }
    }
  }
}

function NavigationFilter(field, value, isNegative) {
  this.Field = (field === undefined ? "" : field);
  if (field === undefined) {
    this.Value = [];
  } else {
    if (!jQuery.isArray(value)) {
      this.Value = [value];
    } else {
      this.Value = value;
    }
  }
  this.IsNegative = (isNegative === undefined ? false : isNegative);
  this.getFilter = function () {
    var selectedFilters = "";
    $.each(this.Value, function () {
      if (selectedFilters !== "") {
        selectedFilters = selectedFilters + multipleFilterValueSeparator;
      }
      selectedFilters = selectedFilters + this;
    });
    return (this.IsNegative ? "-" : "") + this.Field + fieldValueSeparator + selectedFilters;
  };
  this.parse = function (filter) {
    this.Field = "";
    this.Value = [];
    this.IsNegative = false;
    if (filter != null && filter !== "") {
      filter = trimString(filter);
      if (filter.indexOf("-") === 0) {
        this.IsNegative = true;
        filter = filter.substring(1);
      }
      var index = filter.indexOf(fieldValueSeparator);
      if (index > -1) {
        var filterItems = filter.substring(index + 1).split(multipleFilterValueSeparator);
        this.Field = filter.substring(0, index);
        this.Value = filterItems;
      }
    }
  };
  this.isValid = function () {
    return this.Field != null && this.Field !== "" && this.Value != null && this.Value.length > 0;
  };
}

var hierarchicalFacet = {
  isMatch: function (field) {
    var searchString = "_HF";
    var position = field.length - searchString.length;
    var lastIndex = field.indexOf(searchString, position);
    return lastIndex !== -1 && lastIndex === position;
  },
  isJurisdictionHf: function (field) {
    return field === jurisdictionHf;
  },
  isSourceHf: function (field) {
    return field === sourceHf;
  },
  isIssuingInstitutionHf: function (field) {
    return field === issuingInstitutionHf;
  },
  getBreadcrumb: function (field, filter) {
    if (field !== "" && filter !== "") {
      var parts = filter.split("|");
      if (parts.length > 1) {
        var breadcrumb = "";
        for (var i = 1, len = parts.length; i < len; i++) {
          if (breadcrumb !== "") {
            breadcrumb = breadcrumb + " > ";
          }
          if (i === 1 && this.isJurisdictionHf(field) && parts.length > 2) {
            breadcrumb = breadcrumb + this.getText(parts[i]) + "/" + this.getText(parts[i + 1]);
            i++;
          }
          else if (i === 1 && this.isSourceHf(field) && parts.length > 2 && this.getText(parts[i]) === internalNavigation) {
            breadcrumb = breadcrumb + this.getText(parts[i + 1]);
            i++;
          }
          else if (this.isSourceHf(field) && this.getText(parts[i]) === internalNavigation) {
            breadcrumb = breadcrumb + companyName;
          }
          else {
            breadcrumb = breadcrumb + this.getText(parts[i]);
          }
        }
        return breadcrumb;
      }
    }
    return filter;
  },
  getText: function (value) {
    var items = value.split("_");
    if (items.length > 1) {
      return unescapeNavigationFilter(items[1]);
    } else {
      return unescapeNavigationFilter(value);
    }
  },
  removeLastItem: function (field, filter) {
    if (field !== "" && filter !== "") {
      var parts = filter.split("|");
      if (parts.length > 1) {
        var level = parseInt(parts[0]);
        if ((level === 1 && this.isJurisdictionHf(field)) || (level === 1 && this.isSourceHf(field) && this.getText(parts[1]) === internalNavigation) || level === 0) {
          return "";
        }
        var newValue = (level - 1) + "";
        for (var i = 1, len = parts.length - 1; i < len; i++) {
          newValue = newValue + "|" + parts[i];
        }
        return newValue;
      }
    }
    return "";
  },
  downgradeLastLevel: function (filter) {
    var newFilter = new NavigationFilter(filter.Field, []);
    var container = this;
    $.each(filter.Value, function () {
      var newValue = container.removeLastItem(filter.Field, this);
      if (newValue !== "" && newFilter.Value.indexOf(newValue) === -1) {
        newFilter.Value.push(newValue);
      }
    });
    return newFilter.isValid() ? newFilter.getFilter() : "";
  },
  downgrade: function (filter, uptoLevel) {
    var newFilter = new NavigationFilter(filter.Field, []);
    var container = this;
    $.each(filter.Value, function () {
      var newValue = container.remove(filter.Field, this, uptoLevel);
      if (newValue != "" && newFilter.Value.indexOf(newValue) === -1) {
        newFilter.Value.push(newValue);
      }
    });
    return newFilter.isValid() ? newFilter.getFilter() : "";
  },
  remove: function (field, filter, uptoLevel) {
    if (field !== "" && filter !== "") {
      var parts = filter.split("|");
      if (parts.length > 1) {
        var level = parseInt(parts[0]);
        if (uptoLevel > level || (level === 1 && this.isJurisdictionHf(field)) || (level === 1 && this.isSourceHf(field) && this.getText(parts[1]) === internalNavigation) || level === 0) {
          return "";
        }
        var newValue = uptoLevel + "";
        for (var i = 1, len = uptoLevel + 1; i <= len; i++) {
          newValue = newValue + "|" + parts[i];
        }
        return newValue;
      }
    }
    return "";
  }
};

var fieldCollapseFacet = {
  isMatch: function (field) {
    var searchString = "_FC";
    var position = field.length - searchString.length;
    var lastIndex = field.indexOf(searchString, position);
    return lastIndex !== -1 && lastIndex === position;
  },
  getBreadcrumbText: function (value) {
    if (value !== "") {
      var groups = value.split("#");
      if (groups.length > 1) {
        if (groups[0] === window.documentGroupType.Ecli) {
          return groups[1];
        } else {
          return this.getBookText(groups[1]);
        }
      } else {
        return this.getBookText(value);
      }
    }
    return value;
  },
  getBookText: function(value) {
    var parts = value.split("|");
    if (parts.length > 1) {
      var items = parts[parts.length - 1].split("_");
      if (items.length > 1) {
        return unescapeNavigationFilter(items[1]);
      } else {
        return unescapeNavigationFilter(items[0]);
      }
    }
    return value;
  }
};

function unescapeNavigationFilter(filter) {
  return filter.replace(/\\:/g, fieldValueSeparator);
}