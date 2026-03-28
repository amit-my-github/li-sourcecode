/*Dependency: searchviewmodel.js*/
var breadCrumbAllResultText = "";
var breadCrumbAllDossierText = "";
var navigationGroupSortingPriorities = [];
var breadCrumbSearchTextPrefix = "";
var dossierTagFilterField = "";
var dossierBreadcrumbItems = null;
var breadcrumbType = {
  All: "ALL",
  Navigation: "NF",
  AutoFilter: "AF",
  SearchText: "ST",
  DossierTag: "DT",
  AllDossier: "AD"
};
var commentRegExp = new RegExp("/\\*(.*?)\\*/", "g");
var customFilterField = "";
var collectionFilterField = "";

function BreadcrumbItem(index, value, text, type, sortingPriority, field, isNegative) {
  this.Index = index;
  this.Key = getGuid();
  this.Value = value;
  this.Type = type;
  this.SortingPriority = sortingPriority;
  this.IsNegative = (isNegative === undefined ? false : isNegative);
  this.IsHierarchicalFacet = field != null && field !== "" ? hierarchicalFacet.isMatch(field) : false;
  var comments = extractComment(value);
  if (comments != null && comments.length > 0) {
    this.Text = getTextFromComment(comments);
  } else {
    this.Text = unescapeNavigationFilter(text);
  }
  if (type === breadcrumbType.AutoFilter) {
    var subItems = [];
    subItems.push(new BreadcrumbSubItem(0, value, text, []));
    this.SubItems = subItems;
  } else {
    this.SubItems = setBreadcrumbSubItem(value);
  }
}

function BreadcrumbSubItem(index, value, text, parts) {
  this.Index = index;
  this.Value = value;
  this.Text = unescapeNavigationFilter(text);
  this.Parts = parts;
}

function BreadcrumbSubItemPart(index, level, text) {
  this.Index = index;
  this.Level = level;
  this.Text = unescapeNavigationFilter(text);
}

function setBreadcrumbs(autoFilters, filters, searchText) {
  var breadcrumbs = [];
  if (dossierBreadcrumbItems != null && dossierBreadcrumbItems.isDossierResultPage) {
    breadcrumbs.push(new BreadcrumbItem(breadcrumbs.length, "", breadCrumbAllDossierText, breadcrumbType.AllDossier, getBreadcrumbSortingPriority(breadcrumbType.AllDossier), null, false));
    breadCrumbAllResultText = dossierBreadcrumbItems.Name;
  } 
  breadcrumbs.push(new BreadcrumbItem(breadcrumbs.length, "", breadCrumbAllResultText, breadcrumbType.All, getBreadcrumbSortingPriority(breadcrumbType.All), null, false));
  if (searchText != null && searchText != "") {
    breadcrumbs.push(new BreadcrumbItem(breadcrumbs.length, "", breadCrumbSearchTextPrefix + searchText, breadcrumbType.SearchText, getBreadcrumbSortingPriority(breadcrumbType.SearchText), null, false));
  }
  if (autoFilters != null && autoFilters.length > 0) {
    for (var j = 0, len1 = autoFilters.length; j < len1; j++) {
      breadcrumbs.push(new BreadcrumbItem(breadcrumbs.length, autoFilters[j].Filter, autoFilters[j].DisplayText, breadcrumbType.AutoFilter, getBreadcrumbSortingPriority(breadcrumbType.AutoFilter), null, autoFilters[j].IsNegative));
    }
  }
  if (filters != null && filters.length > 0) {
    for (var i = 0, len = filters.length; i < len; i++) {
      var filter = new NavigationFilter();
      filter.parse(filters[i]);
      if (filter.isValid()) {
        var breadcrumb = breadcrumbType.Navigation;
        if (filter.Field === dossierTagFilterField) {
          breadcrumb = breadcrumbType.DossierTag;
        }
        breadcrumbs.push(new BreadcrumbItem(breadcrumbs.length, filters[i], getNavigationBreadcrumbText(filter), breadcrumb, getBreadcrumbSortingPriority(breadcrumb, filter.Field, i), filter.Field, filter.IsNegative));
      }
    }
  }
  return breadcrumbs.sort(function (a, b) { return a.SortingPriority - b.SortingPriority; });
}

function getBreadcrumbSortingPriority(type, field, index) {
  if (field === undefined) {
    field = "";
  }
  if (index === undefined) {
    index = 0;
  }
  if (type === breadcrumbType.All || type === breadcrumbType.AllDossier) {
    return -999999999;
  }
  else if (type === breadcrumbType.DocumentLink) {
    return -99999999;
  }
  else if (type === breadcrumbType.AutoFilter) {
    return -99999998;
  }
  else if (type === breadcrumbType.SearchText) {
    return -99999997;
  }
  else if (type === breadcrumbType.DossierTag) {
    return -99999995;
  }
  else if (hierarchicalFacet.isMatch(field)) {
    var sorting = (-100000 * (11 - getNavigationGroupSortingPriority(field))) + index;
    return sorting;
  }
  else if (field === customFilterField) {
    return -99999994;
  }
  else if (field === collectionFilterField)
  {
    return -99999993;
  }
  return index;
}

function getNavigationGroupSortingPriority(group) {
  for (var i = 0, len = navigationGroupSortingPriorities.length; i < len; i++) {
    if (navigationGroupSortingPriorities[i].Field == group) {
      return parseInt(navigationGroupSortingPriorities[i].Value);
    }
  }
  return 0;
}

function getNavigationBreadcrumbText(filter) {
  var text = "";
  for (var j = 0, len1 = filter.Value.length; j < len1; j++) {
    var formattedText = getFormattedFilterText(filter.Field, filter.Value[j].toString());
    if (formattedText === "" || formattedText == null) {
      continue;
    }
    if (text !== "") {
      text = text + ", ";
    }
    text = text + formattedText;
  }
  return text;
}

function getFormattedFilterText(field, filter) {
  if (hierarchicalFacet.isMatch(field)) {
    return hierarchicalFacet.getBreadcrumb(field, filter);
  }
  if (fieldCollapseFacet.isMatch(field)) {
    return fieldCollapseFacet.getBreadcrumbText(filter);
  }
  if (field === customFilterField) {
    return getCustomFilterText(filter);
  }
  if (field === collectionFilterField) {
    return getCollectionFilterText(filter);
  }
  return filter;
}

function setBreadcrumbSubItem(value) {
  var subItems = [];
  if (value != null && value !== "") {
    var comments = extractComment(value);
    if (comments != null && comments.length > 0) {
      subItems.push(new BreadcrumbSubItem(0, value, getTextFromComment(comments), []));
    } else {
      var filter = new NavigationFilter();
      filter.parse(value);
      for (var j = 0, len1 = filter.Value.length; j < len1; j++) {
        var formattedText = getFormattedFilterText(filter.Field, filter.Value[j].toString());
        if ((filter.Field === customFilterField || filter.Field === collectionFilterField) && formattedText === "") {
          continue;
        }
        subItems.push(new BreadcrumbSubItem(j, filter.Value[j].toString(), formattedText, getBreadcrumbParts(filter.Field, filter.Value[j].toString())));
      }
    }
  }
  return subItems;
}

function getBreadcrumbParts(field, filter) {
  var filterParts = [];
  if (field != "" && filter !== "") {
    var parts = filter.split("|");
    if (parts.length > 1) {
      for (var i = 1, len = parts.length; i < len; i++) {
        var text;
        if (i == 1 && hierarchicalFacet.isJurisdictionHf(field) && parts.length > 2) {
          text = hierarchicalFacet.getText(parts[i]) + "/" + hierarchicalFacet.getText(parts[i + 1]);
          i++;
        }
        else if (i == 1 && hierarchicalFacet.isSourceHf(field) && parts.length > 2 && hierarchicalFacet.getText(parts[i]) === internalNavigation) {
          text = hierarchicalFacet.getText(parts[i + 1]);
          i++;
        }
        else if (hierarchicalFacet.isSourceHf(field) && hierarchicalFacet.getText(parts[i]) === internalNavigation) {
          text = companyName;
        }
        else {
          text = hierarchicalFacet.getText(parts[i]);
        }
        filterParts.push(new BreadcrumbSubItemPart(filterParts.length, i - 1, text));
      }
    }
  }
  return filterParts;
}

function removeBreadcrumb(breadcrumb, vm) {
  var selectedIndexId;
  switch (breadcrumb.Type) {
    case breadcrumbType.AutoFilter:
      selectedIndexId = vm.request.ExcludedFilters.indexOf(breadcrumb.Value);
      if (selectedIndexId === -1) {
        vm.request.ExcludedFilters.push(breadcrumb.Value);
      }
      if (vm.autoFilters() != null && vm.autoFilters().length > 0) {
        var newValues = [];
        for (var j = 0, len1 = vm.autoFilters().length; j < len1; j++) {
          if (vm.autoFilters()[j].Filter !== breadcrumb.Value) {
            newValues.push(vm.autoFilters()[j]);
          }
        }
        vm.autoFilters(newValues);
      }
      break;
    case breadcrumbType.Navigation:
    case breadcrumbType.DossierTag:
      var filter = new NavigationFilter();
      filter.parse(breadcrumb.Value);
      if (filter.isValid()) {
        if (hierarchicalFacet.isMatch(filter.Field) && !(filter.IsNegative && isFilterWithSameFieldExist(filter.Field, vm))) {
          var newValue = hierarchicalFacet.downgradeLastLevel(filter);
          if (newValue !== "") {
            var index = vm.request.Filters.indexOf(breadcrumb.Value);
            if (index > -1) {
              vm.request.Filters[index] = newValue;
            }
            break;
          }
        }
      }
      selectedIndexId = vm.request.Filters.indexOf(breadcrumb.Value);
      if (selectedIndexId > -1) {
        vm.request.Filters.splice(selectedIndexId, 1);
      }
      break;
    case breadcrumbType.SearchText:
      vm.request.SearchText = "";
      break;
    default:
      break;
  }
}

function isFilterWithSameFieldExist(field, vm) {
  for (var i = 0, len = vm.request.Filters.length; i < len; i++) {
    var currentFilter = new NavigationFilter();
    currentFilter.parse(vm.request.Filters[i]);
    if (currentFilter.Field === field && !currentFilter.IsNegative) {
      return true;
    }
  }
  return false;
}

function refineBreadcrumb(parent, breadcrumb, vm) {
  switch (parent.Type) {
    case breadcrumbType.All:
      vm.request.Filters = [];
      if (vm.hasOwnProperty("isParliamentHistorySearch") && typeof vm.isParliamentHistorySearch === "function" && vm.isParliamentHistorySearch() && vm.request.SearchText !== "") {
        vm.request.SearchText = "";
        $("#txtReferenceSearch").val("");
      }
      if (vm.autoFilters() != null && vm.autoFilters().length > 0) {
        for (var j = 0, len1 = vm.autoFilters().length; j < len1; j++) {
          var selectedIndexId = vm.request.ExcludedFilters.indexOf(vm.autoFilters()[j].Filter);
          if (selectedIndexId === -1) {
            vm.request.ExcludedFilters.push(vm.autoFilters()[j].Filter);
          }
        }
        vm.autoFilters([]);
      }
      break;
    case breadcrumbType.Navigation:
      var filterCount = vm.request.Filters.length;
      if (filterCount > 0) {
        if (parent.IsHierarchicalFacet) {
          if (breadcrumb != null) {
            var filter = new NavigationFilter();
            filter.parse(parent.Value);
            if (filter.isValid()) {
              var newValue = hierarchicalFacet.downgrade(filter, breadcrumb.Level);
              if (newValue !== "") {
                var index = vm.request.Filters.indexOf(parent.Value);
                if (index > -1) {
                  vm.request.Filters[index] = newValue;
                }
              }
            }
          }
        }
      }
      break;
    default:
      break;
  }
}

function getBreadcrumbString(breadcrumbs, skipFirst) {
  var breadcrumb = "";
  if (breadcrumbs.length > 0) {
    for (var i = skipFirst ? 1 : 0, j = breadcrumbs.length; i < j; i++) {
      breadcrumb = breadcrumb + (breadcrumbs[i].IsNegative ? "-" : "") + breadcrumbs[i].Text + " > ";
    }
    if (breadcrumb !== "") {
      breadcrumb = breadcrumb.substring(0, breadcrumb.length - 3);
    }
  }
  return breadcrumb;
}

function getCustomFilterText(id) {
  var name = "";

  if (searchViewModel.displayCustomFilters() != null && searchViewModel.displayCustomFilters().length > 0) {
    ko.utils.arrayForEach(searchViewModel.displayCustomFilters(), function (item) {
      var mainFilters = item;
      if (mainFilters.IsGroup) {
        ko.utils.arrayForEach(mainFilters.Filters, function (innerItem) {
          var subFilters = innerItem;
          if (subFilters.Id == id) {
            name = subFilters.Name;
          }
        });
      } else if (mainFilters.Id == id) {
        name = mainFilters.Name;
      }
    });
  }

  var selectedCustomFilters;
  if (searchViewModel.appliedCustomFilters() != null && searchViewModel.appliedCustomFilters().length > 0) {
    selectedCustomFilters = $.grep(searchViewModel.appliedCustomFilters(), function (key) {
      return key.Id == id;
    });
  }
  if (selectedCustomFilters != null && selectedCustomFilters[0] != null) {
    name = selectedCustomFilters[0].Name;
  }
  return name;
}

function extractComment(filter) {
  var comments = null;
  if (filter != null && filter !== "") {
    comments = filter.match(commentRegExp);
  }
  return comments;
}

function cleanComment(comment) {
  if (comment != null && comment !== "") {
    comment = comment.replace("/*", "").replace("*/", "");
  }
  return comment;
}

function getTextFromComment(comments) {
  var text = "";
  for (var i = 0, j = comments.length; i < j; i++) {
    if (text !== "") {
      text = text + ", ";
    }
    text = text + cleanComment(comments[i]);
  }
  return text;
}

function getCollectionFilterText(id) {
  var name = "";

  if (searchViewModel.displayCollectionFilters() != null && searchViewModel.displayCollectionFilters().length > 0) {
    ko.utils.arrayForEach(searchViewModel.displayCollectionFilters(), function (item) {
      if (item.Id == id) {
        name = item.Name;
      }
    });
  }

  var selectedCollectionFilters;
  if (searchViewModel.appliedCollectionFilters() != null && searchViewModel.appliedCollectionFilters().length > 0) {
    selectedCollectionFilters = $.grep(searchViewModel.appliedCollectionFilters(), function (key) {
      return key.Id == id;
    });
  }
  if (selectedCollectionFilters != null && selectedCollectionFilters[0] != null) {
    name = selectedCollectionFilters[0].Name;
  }
  return name;
}
