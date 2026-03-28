var filterTypes = { BooleanQueryFilter: "BQF", LawAreaFilter: "LF" };
var filterElements = { SuggestedQueryTerm: "#suggested-query-terms", SuggestedLawAreaFilter: "#suggested-other-filters" };
var newKeywordElement = "#new-search-keyword";
$(document).ready(function () {
  $("textarea").on("keyup", function () {
      $(this).val(removeUnsafeCharacter($(this).val()));
      $(this).parent().find(".counter").text($(this).val().length);       
    });
  $("#boolean-query").on("input", function () {    
    if ($(this).val().length == 0) {
      $("#back-to-query-terms-badges-view").hide();
      $("#execute-search").prop("disabled", true);
    } else {
      $("#back-to-query-terms-badges-view").show();
      $("#execute-search").prop("disabled", false);
    }
  });
  $(newKeywordElement)    
    .on("input", function () {
      setNewKeywordElements();
    })
    .on("focusout", function () {
      $(this).val($(this).val().trim());
    })
    .on("keypress", function (e) {
      if (e.which == 13) {
        queryAssistant.addNewKeywordToBooleanQuery();
      }
    });
});

var queryAssistant = {
  menu: "#menu-query-assistant",
  sidebarId: "#query-assistant",
  resultSectionId: "#query-assistant-result",
  loadQueryAssistantSearchDataUrl: "",
  saveQueryAssistantSearchUrl: "",
  getQueryAssistantSuggestionsUrl: "",
  executeQueryAssistantSearchUrl: "",
  validateBooleanQueryUrl: "",
  reconstructBooleanQueryUrl: "",
  resetQueryAssistantUrl: "",
  searchDescription:"",
  actualSuggestedQueryTerms: [],
  actualLawAreas: [],
  deletedQueryTerms: [],
  queryTermsBooleanQuery: "",
  boolQueryFilterLimit: 5,
  LawAreasLimit: 5,
  isRenderAllQueryTerms: false,
  isRenderAllOtherTerms: false,
  maxAllowedCharacters: 1000,
  messages: { "MaxAllowedCharactersMessage": "", "QueryAssistantAddYourStoryMessage": "", BooleanQueryIsRequiredMessage: "", RemoveFilter: "", RemoveSearchTerm: ""},  
  show: function () {
    var $sidebar = $(this.sidebarId);
    if ($sidebar.is(':visible')) {
      this.close();
      return;
    }    
    $(this.menu).addClass("active");
    this.hideErroMessage();
    $("#query-assistant-loader").show();
    $(".offcanvas .offcanvas-body .offcanvas-content").hide();            
    window.setSidebarElement(this.sidebarId);
    $sidebar.show();    
    $("#search-description").val("");
    this.searchDescription = "";
    ajaxRequest("POST", this.loadQueryAssistantSearchDataUrl)
      .done(function (queryAssistantSearch) {
        if (queryAssistantSearch != null) {
          $("#search-description").val(queryAssistantSearch.SearchDescription);
          $("#search-description").parent().find(".counter").text(queryAssistantSearch.SearchDescription.length);
          queryAssistant.searchDescription = queryAssistantSearch.SearchDescription;
          queryAssistant.setQueryAssistantSearch(queryAssistantSearch);
        }
        else {
          resetQueryAssistantPanel();
        }
      })
      .fail(function (xhr) {
        queryAssistant.showErrorMessage(xhr);
      })
      .complete(function () {
        $("#query-assistant-loader").hide();
        $(".offcanvas .offcanvas-body .offcanvas-content").slideDown();  
        if (typeof (justiBotIntroTour) !== "undefined" && justiBotIntroTour.isRunning && justiBotIntroTour.currentStep() === 2) {
          window.justiBotIntroTour.nextStep();
        }
      });    
  },
  saveQueryAssistantData: function () {
    this.removeUnsafeCharacterInputs();    
    var request = {
      SearchDescription: $("#search-description").val(),
      Query: $("#boolean-query").val().trim(),
      LawAreas: this.actualLawAreas,
      DeletedQueryTerms: this.deletedQueryTerms
    };
    if (request.Query != "") {
      ajaxRequest("POST", this.saveQueryAssistantSearchUrl, JSON.stringify({ queryAssistantViewModel: request }))
        .done(function () {
          queryAssistant.cleanup();
        });
    }
  },
  setQueryAssistantSearch: function (data) {
    if (data != null) {
      var isValidQueryAssistantSearch = false;
      $("#boolean-query-filters .no-filter-message").hide();
      $("#law-areas .no-filter-message").hide();
      if (data.Query != "") {
        isValidQueryAssistantSearch = true;
        queryAssistant.queryTermsBooleanQuery = data.Query;
        $("#boolean-query").val(queryAssistant.queryTermsBooleanQuery);      
        $("#back-to-query-terms-badges-view").show();
        $("#boolean-query-editor .counter").text(data.Query.length);        
      } 
      if (data.QueryTerms != null && data.QueryTerms.length > 0) {
        isValidQueryAssistantSearch = true;
        queryAssistant.actualSuggestedQueryTerms = data.QueryTerms;
        queryAssistant.renderSuggestedFilters(filterElements.SuggestedQueryTerm, filterTypes.BooleanQueryFilter,
          queryAssistant.actualSuggestedQueryTerms.slice(0, queryAssistant.boolQueryFilterLimit));
        
        $("#show-boolean-query").show();
        if (queryAssistant.actualSuggestedQueryTerms.length > queryAssistant.boolQueryFilterLimit) {
          $("#show-all-query-terms").show();
        }
        else {
          $("#show-all-query-terms").hide();
        }
      }
      else {
        this.isRenderAllQueryTerms = true;
        $("#show-all-query-terms").hide();        
        $("#boolean-query-filters .no-filter-message").show();
      }      
      if (data.LawAreas != null && data.LawAreas.length > 0) {        
        queryAssistant.actualLawAreas = data.LawAreas;
        queryAssistant.renderSuggestedFilters(filterElements.SuggestedLawAreaFilter, filterTypes.LawAreaFilter, queryAssistant.actualLawAreas.slice(0, queryAssistant.LawAreasLimit));        
        if (queryAssistant.actualLawAreas.length > queryAssistant.LawAreasLimit) {
          this.isRenderAllOtherTerms = false;
          $("#show-all-filters").show();          
        } else {          
          this.isRenderAllOtherTerms = true;
          $("#show-all-filters").hide();
        }
      } else {
        $("#law-areas .no-filter-message").show();        
        this.isRenderAllOtherTerms = true;
        $("#show-all-filters").hide();
      }
      if (isValidQueryAssistantSearch) {
        $(queryAssistant.resultSectionId).slideDown("slow");
        $("#execute-search").prop("disabled", false);
      } else {
        $("#execute-search").prop("disabled", true);
      }
    }
  },
  renderSuggestedFilters: function (element, type, items) {
    $(element).html("");
    if (items.length > 0) {
      var templateText = $("#filter-template").html().trim();
      var title = type == filterTypes.BooleanQueryFilter ? queryAssistant.messages.RemoveSearchTerm : queryAssistant.messages.RemoveFilter;
      $.each(items, function (_index, item) {
        var termHtml = templateText.replace(/{{Term}}/ig, item).replace(/{{FilterType}}/ig, type).replace(/{{Title}}/ig, title);
        $(element).append(termHtml);
      });
    }
  },
  getSuggestions: function () {
    var searchDescription = $("#search-description").val().trim();
    $("#search-description").val(searchDescription)
    $(".query-assistant-message", ".offcanvas .offcanvas-body .offcanvas-content").hide();
    this.hideErroMessage(); 
    if (searchDescription.length > 0 && searchDescription.length <= this.maxAllowedCharacters) {
      $("#generate-query-loader", "#query-assistant").show();
      $(queryAssistant.resultSectionId).hide();
      $("#get-suggestions").prop('disabled', true);
      ajaxRequest("POST", this.getQueryAssistantSuggestionsUrl, JSON.stringify({ searchDescription: searchDescription }))
        .done(function (response) {
          queryAssistant.cleanup();
          if (response != null) {
            if (response.Data != null) {
              queryAssistant.searchDescription = searchDescription;
              queryAssistant.setQueryAssistantSearch(response.Data);
            }
            else if (response.Message != "") {
              $(".query-assistant-message", ".offcanvas .offcanvas-body .offcanvas-content").text(response.Message).show();
            }
          }
        })
        .fail(function (xhr) {
          queryAssistant.showErrorMessage(xhr);
        })
        .complete(function () {
          $("#get-suggestions").prop('disabled', false);
          $("#generate-query-loader", "#query-assistant").hide();
          if (typeof (justiBotIntroTour) !== "undefined" && justiBotIntroTour.isRunning && justiBotIntroTour.currentStep() === 5) {
            window.justiBotIntroTour.nextStep();
          }
        });
    }
    else if (searchDescription.length > this.maxAllowedCharacters) {
      $("#search-description-error-message").text(this.messages.MaxAllowedCharactersMessage);
      $("#search-description-error-message").show();
    }
    else {      
      $("#search-description-error-message").text(this.messages.QueryAssistantAddYourStoryMessage);
      $("#search-description-error-message").show();
    }
  },
  addNewKeywordToBooleanQuery: function () {
    var newKeyword = $("#new-search-keyword").val().trim();    
    if (newKeyword.length > 0) {      
      this.hideErroMessage();
      $("#reconstruct-query-loader").show();
      ajaxRequest("POST", this.reconstructBooleanQueryUrl, JSON.stringify({ query: queryAssistant.queryTermsBooleanQuery, addKeyword: newKeyword, removeKeywords: queryAssistant.deletedQueryTerms }))
        .done(function (response) {
          if (response != null) {
            queryAssistant.queryTermsBooleanQuery = response.Query;
            queryAssistant.actualSuggestedQueryTerms = response.QueryTerms;
            queryAssistant.deletedQueryTerms = [];
            if (response.Message != "") {
              $("#query-terms-badges-view .error-message").text(response.Message);
              $("#query-terms-badges-view .error-message").show();
            } else {
              $("#new-search-keyword").val("");
              queryAssistant.displayAllQueryTerms();
              $("#add-new-keyword").prop("disabled", true);
            }            
          }
        })
        .fail(function (xhr) { queryAssistant.showErrorMessage(xhr); })
        .complete(function () {
          $("#reconstruct-query-loader").hide();          
          $("#boolean-query").val(queryAssistant.queryTermsBooleanQuery);
          if (queryAssistant.queryTermsBooleanQuery.length > 0) {
            $("#show-boolean-query").show();
            $("#boolean-query").parent().find(".counter").text(queryAssistant.queryTermsBooleanQuery.length);            
          } else {
            $("#boolean-query").parent().find(".counter").text(0);
          }
          $("#boolean-query").trigger("input");
        });
    }
  },
  removeFilter: function (element) {    
    var type = $(element).attr("data-filter-type");    
    var removeText = $(element).closest(".delete-container").find(".filter-text").text().trim();
    if (type == filterTypes.BooleanQueryFilter) {      
      if (this.actualSuggestedQueryTerms.indexOf(removeText) > -1) {        
        this.deletedQueryTerms.push(removeText);
        $(element).closest(".delete-container").fadeOut("slow");        
        this.actualSuggestedQueryTerms = removeItem(this.actualSuggestedQueryTerms, removeText);
        if (this.actualSuggestedQueryTerms.length == 0) {          
          $("#query-assistant-error-message").text(this.messages.BooleanQueryIsRequiredMessage).show();          
          $("#boolean-query-filters .no-filter-message").show();
          $("#show-boolean-query").hide();
          $("#boolean-query").val("");
          $("#back-to-query-terms-badges-view").hide();
          $("#boolean-query").parent().find(".counter").text($("#boolean-query").val().trim().length);
          $("#execute-search").prop("disabled", true);          
        } else if (this.actualSuggestedQueryTerms.length <= queryAssistant.boolQueryFilterLimit) {          
          this.isRenderAllQueryTerms = true;
          $("#show-all-query-terms").hide();
        }
        var booleanQueryFilters = this.isRenderAllQueryTerms ? queryAssistant.actualSuggestedQueryTerms : queryAssistant.actualSuggestedQueryTerms.slice(0, queryAssistant.boolQueryFilterLimit);
        queryAssistant.renderSuggestedFilters(filterElements.SuggestedQueryTerm, filterTypes.BooleanQueryFilter, booleanQueryFilters);
      }      
    }
    else if (type == filterTypes.LawAreaFilter) {      
      if (this.actualLawAreas.indexOf(removeText) > -1) {
        $(element).closest(".delete-container").fadeOut("slow");
        this.actualLawAreas = removeItem(this.actualLawAreas, removeText);
        if (this.actualLawAreas.length == 0) {
          $("#law-areas .no-filter-message").show();
        } else if (this.actualLawAreas.length <= queryAssistant.LawAreasLimit) {          
          this.isRenderAllOtherTerms = true;
          $("#show-all-filters").hide();
        }
      }
      var otherFilters = this.isRenderAllOtherTerms ? queryAssistant.actualLawAreas : queryAssistant.actualLawAreas.slice(0, queryAssistant.LawAreasLimit);
      queryAssistant.renderSuggestedFilters(filterElements.SuggestedLawAreaFilter, filterTypes.LawAreaFilter, otherFilters);
    }    
    if ($("#boolean-query").val().trim() == "") {
      $("#execute-search").prop("disabled", true);
    }
  },
  switchToQueryTermView: function () {    
    var newBooleanQuery = $("#boolean-query").val();
    this.hideErroMessage();
    if (newBooleanQuery != "") {
      if (newBooleanQuery.length > this.maxAllowedCharacters) {
        $("#boolean-query-editor .error-message").text(this.messages.MaxAllowedCharactersMessage);
        $("#boolean-query-editor .error-message").show();
        return;
      }
      $("#query-validation-loader").show();
      var isValid = false;
      this.isRenderAllQueryTerms = false;
      $("#show-all-query-terms").hide();
      ajaxRequest("POST", this.validateBooleanQueryUrl, JSON.stringify({ query: newBooleanQuery }))
        .done(function (response) {
          if (response != null) {
            if (response.IsValid) {
              if (response.NewFilters.length > 0) {
                $("#boolean-query-filters .no-filter-message").hide();
                queryAssistant.queryTermsBooleanQuery = newBooleanQuery;
                queryAssistant.actualSuggestedQueryTerms = response.NewFilters;
                queryAssistant.renderSuggestedFilters(filterElements.SuggestedQueryTerm, filterTypes.BooleanQueryFilter, queryAssistant.actualSuggestedQueryTerms.slice(0, queryAssistant.boolQueryFilterLimit));
                if (queryAssistant.actualSuggestedQueryTerms.length > queryAssistant.boolQueryFilterLimit) {
                  queryAssistant.isRenderAllQueryTerms = false;
                  $("#show-all-query-terms").show();
                } else {
                  queryAssistant.isRenderAllQueryTerms = true;
                  $("#show-all-query-terms").hide();
                }
                isValid = true;
              }
            } else {
              $("#boolean-query-editor .error-message").text(response.Message);
              $("#boolean-query-editor .error-message").show();
              isValid = false;
            }
          }
        })
        .fail(function (xhr) { queryAssistant.showErrorMessage(xhr); })
        .complete(function () {
          if (isValid) {
            $("#boolean-query-editor").hide();
            $("#query-terms-badges-view").show();
          }
          $("#query-validation-loader").hide();
        });
    }
    else {
      this.actualSuggestedQueryTerms = [];
      queryAssistant.renderSuggestedFilters(filterElements.SuggestedQueryTerm, filterTypes.BooleanQueryFilter, this.actualSuggestedQueryTerms);
      $("#boolean-query-editor").hide();
      $("#query-terms-badges-view").show();
    }
  },
  switchToBooleanQueryView: function () {
    $("#boolean-query-editor .error-message").hide();
    this.hideErroMessage();
    if (queryAssistant.deletedQueryTerms.length > 0) {
      $("#reconstruct-query-loader").show();
      ajaxRequest("POST", this.reconstructBooleanQueryUrl, JSON.stringify({ query: queryAssistant.queryTermsBooleanQuery, addKeyword: "", removeKeywords: queryAssistant.deletedQueryTerms }))
        .done(function (response) {
          if (response != null) {
            queryAssistant.queryTermsBooleanQuery = response.Query;
            queryAssistant.actualSuggestedQueryTerms = response.QueryTerms;            
            queryAssistant.deletedQueryTerms = [];
          }
        })
        .fail(function (xhr) { queryAssistant.showErrorMessage(xhr); })
        .complete(function () {
          $("#reconstruct-query-loader").hide();
          $("#boolean-query").val(queryAssistant.queryTermsBooleanQuery);
          $("#query-terms-badges-view").hide();                              
          setBooleanQueryLength();
          $("#boolean-query-editor").show();         
        });
    } else {
      $("#boolean-query").val(queryAssistant.queryTermsBooleanQuery);            
      setBooleanQueryLength();
      $("#query-terms-badges-view").hide();
      $("#boolean-query-editor").show();
    }            
  },
  displayAllQueryTerms: function () {
    queryAssistant.renderSuggestedFilters(filterElements.SuggestedQueryTerm, filterTypes.BooleanQueryFilter, queryAssistant.actualSuggestedQueryTerms); this.isRenderAllQueryTerms = true;
    $("#show-all-query-terms").hide();
    if (typeof (justiBotIntroTour) !== "undefined" && justiBotIntroTour.isRunning && justiBotIntroTour.currentStep() === 8) {
      window.justiBotIntroTour.isHideTour(true);
      window.justiBotIntroTour.nextStep();
    }
  },
  displayAllOtherTerms: function () {
    queryAssistant.renderSuggestedFilters(filterElements.SuggestedLawAreaFilter, filterTypes.LawAreaFilter, queryAssistant.actualLawAreas);
    this.isRenderAllOtherTerms = true;
    $("#show-all-filters").hide();
  },
  execute: function () {
    this.hideErroMessage();
    var newBooleanQuery = $("#boolean-query").val().trim();
    if (newBooleanQuery.length > this.maxAllowedCharacters) {
      $("#boolean-query-editor .error-message").text(this.messages.MaxAllowedCharactersMessage);
      $("#boolean-query-editor .error-message").show();
      return;
    }
    $("#execute-search").prop('disabled', true);
    var request = {
      SearchDescription: this.searchDescription,
      Query: newBooleanQuery,
      LawAreas: this.actualLawAreas,
      DeletedQueryTerms: this.deletedQueryTerms
    };    
    ajaxRequest("POST", this.executeQueryAssistantSearchUrl, JSON.stringify({ queryAssistantViewModel: request }))
      .done(function (response) {
        if (response != null) {
          if (response.IsValid) {
            queryAssistant.deletedQueryTerms = [];
            queryAssistant.close(response.RedirectUrl);
          }
          else if (response.Message != "") {
            $("#query-assistant-error-message").text(response.Message).show();
          }
        }
      })
      .fail(function () {
        $("#execute-search").prop('disabled', false);
        queryAssistant.showErrorMessage(xhr);
      })
      .complete(function () {
        $("#execute-search").prop('disabled', false);
      });    
  },  
  close: function (redirectUrl) {    
    $(this.sidebarId).hide();
    $(this.menu).removeClass("active");
    if (typeof redirectUrl == "string" && redirectUrl != null && redirectUrl != "") {
      if (typeof (justiBotIntroTour) !== "undefined" && justiBotIntroTour.isRunning && justiBotIntroTour.currentStep() === 10) {
        redirectUrl = redirectUrl + "&tour=" + encodeURIComponent(tourCode.JustiBot.toUpperCase());
        window.justiBotIntroTour.isHideTour(true);
      }
      window.location = redirectUrl;
    } else {
      this.saveQueryAssistantData();
    }
  },
  showErrorMessage: function (xhr) {
    hideValidationSummary();
    if (!sessionTimeOutErrorHandler(xhr)) {
      displayValidationSummary(getApplicationErrorMessage(xhr));
    }
  },
  hideErroMessage: function () {
    hideValidationSummary();
    $(".error-message", ".offcanvas-body").text("").hide();
    $("#boolean-query-filters .no-filter-message").hide();
  },
  cleanup: function () {    
    $("#boolean-query").val("");
    $(filterElements.SuggestedQueryTerm).html("");
    $(filterElements.SuggestedLawAreaFilter).html("");
    this.isRenderAllQueryTerms = false;
    this.isRenderAllOtherTerms = false;    
    this.actualSuggestedQueryTerms = [];
    this.actualLawAreas = [];
    this.deletedQueryTerms = [];
  },
  removeUnsafeCharacterInputs: function () {
    $("#search-description").val(removeUnsafeCharacter($("#search-description").val()));
    $("#boolean-query").val(removeUnsafeCharacter($("#boolean-query").val()));
    if (this.actualLawAreas.length > 0) {
      var lawAreas = this.actualLawAreas;
      this.actualLawAreas = [];
      $.each(lawAreas, function (_index, lawArea) {
        queryAssistant.actualLawAreas.push(removeUnsafeCharacter(lawArea));
      });
    }
  },
  reset: function () {
    ajaxRequest("post", this.resetQueryAssistantUrl)
      .done(function () {
        resetQueryAssistantPanel();
        if (/\/search/gi.test(window.location.pathname))
        {
          redirectToBasicSearch();
        }
      });
  }
}

function resetQueryAssistantPanel(){
  $("#search-description").val("").trigger("keyup").trigger("focusin");
  $(queryAssistant.resultSectionId).hide();
  queryAssistant.cleanup();
}

function removeItem(items, removeItem) {
  return $.grep(items, function (value) {
    return value != removeItem;
  });
}

function setBooleanQueryLength() {
  if (queryAssistant.queryTermsBooleanQuery.length > 0) {
    $("#boolean-query").parent().find(".counter").text(queryAssistant.queryTermsBooleanQuery.length);
    $("#back-to-query-terms-badges-view").show();
  } else {
    $("#boolean-query").parent().find(".counter").text(0);
    $("#back-to-query-terms-badges-view").hide();
  }
}

function setupQueryTermView() {
  $("#boolean-query-editor").hide();
  $("#query-terms-badges-view").show();
  setNewKeywordElements();
}

function setNewKeywordElements() {
  var newKeyword = removeUnsafeCharacter($(newKeywordElement).val());
  $(newKeywordElement).val(newKeyword);  
  $("#add-new-keyword").prop("disabled", newKeyword.trim().length == 0);
}

function redirectToBasicSearch() {
  window.location.href = window.newSearchResultUrl + "?q=*";
}