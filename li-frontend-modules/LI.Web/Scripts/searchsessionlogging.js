var searchQueryLoggingUrl = "";
var paginationLoggingUrl = "";
var filterLoggingUrl = "";
var clickDocumentLoggingUrl = "";
var clickDwellStartLoggingUrl = "";
var clickDwellEndLoggingUrl = "";
var queryReformulationLoggingUrl = "";
var satisfactionScoreLoggingUrl = "";
var paginationWeight = 5;
var durationWeight = 20;

function SearchQueryParameter() {
  this.searchSessionId = "";
  this.Timestamp = "";
  this.SearchText = "";
}

function FilterParameter() {
  this.searchSessionId = "";
  this.Timestamp = "";
  this.Filters = [];
  this.TotalResult = 0;
  this.IsRemoved = false;
}

function ClickParameter() {
  this.searchSessionId = "";
  this.Timestamp = "";
  this.DocumentId = "";
  this.DocumentPosition = 0;
  this.TotalResult = 0;
}

function ClickDwellStartParameter() {
  this.searchSessionId = "";
  this.Timestamp = "";
  this.DwellId = "";
}

function ClickDwellEndParameter() {
  this.searchSessionId = "";
  this.Timestamp = "";
  this.DwellId = "";
  this.Duration = 0;

}

function PaginationParameter() {
  this.searchSessionId = "";
  this.Timestamp = "";
  this.PaginationCount = 0;
  this.TotalResult = 0;
}

function QueryReformulationParameter() {
  this.searchSessionId = "";
  this.Timestamp = "";
  this.SearchText = "";
  this.OldSearchText = "";
}

function UserSatisfactionParameter() {
  this.FilterCount = 0;
  this.PaginationCount = 0;
  this.DocumentCount = 0;
  this.FilterRemovedStartTime = null;
  this.FilterScore = 0;
  this.ClickDwellEndScore = 0;
  this.QueryReformulationScore = 0;
  this.PaginationScore = 0;
  this.IsDisplayMoreLink = false;
  this.IsExecutedScore = false;
  this.TotalDocument = 0;
}

function UserSatisfactionScoreParameter() {
  this.SearchSessionId = "";
  this.SatisfactionScore = 100;
}

function SearchSessionModel() {
  this.SearchQuery = new SearchQueryParameter();
  this.Filter = new FilterParameter();
  this.Click = new ClickParameter();
  this.ClickDwellStart = new ClickDwellStartParameter();
  this.ClickDwellEnd = new ClickDwellEndParameter();
  this.QueryReformulation = new QueryReformulationParameter();
  this.Pagination = new PaginationParameter();
  this.UserSatisfaction = new UserSatisfactionParameter();
  this.UserSatisfactionScore = new UserSatisfactionScoreParameter();
}

var ClickDwell = new DwellTime();

var searchSession = {
  searchText: "",
  IsClickDwell: false,
  IsQueryReformulation: false,
  searchSessionVM: null,
  scoreTimeout: null,
  searchSessionType: {
    QuerySearch: "qs",
    FilterSearch: "fs",
    ClickOnDocument: "cs",
    StartClickDwell: "cdws",
    EndClickDwell: "cdwe",
    SearchQueryReformulation: "qr",
    Pagination: "pagination",
    SatisfactionScore: "ss"
  },
  startSearchSession: function () {
    return this.setSearchSessionId(this.getNewSearchSessionId());
  },
  setSearchSessionId: function (sessionId) {
    if (searchSession !== undefined && this.searchSessionVM != null) {
      this.searchSessionVM.SearchQuery.searchSessionId = sessionId;
      this.searchSessionVM.Filter.searchSessionId = sessionId;
      this.searchSessionVM.Click.searchSessionId = sessionId;
      this.searchSessionVM.ClickDwellStart.searchSessionId = sessionId;
      this.searchSessionVM.ClickDwellEnd.searchSessionId = sessionId;
      this.searchSessionVM.QueryReformulation.searchSessionId = sessionId;
      this.searchSessionVM.Pagination.searchSessionId = sessionId;
      this.searchSessionVM.UserSatisfactionScore.SearchSessionId = sessionId;
      this.executeScore();
    }
  },
  getOldSearchSessionId: function () {
    return getCurrentSearchSessionId();
  },
  getNewSearchSessionId: function () {
    return getGuid();
  },
  getSearchText: function () {
    return this.searchText;
  },
  setSearchText: function (searchText) {
    if (searchSession !== undefined) {
      this.searchText = searchText;
      if (this.searchSessionVM !== undefined && this.searchSessionVM !== null && this.searchSessionVM.SearchQuery !== null && this.searchSessionVM.SearchQuery.SearchText === "") {
        this.searchSessionVM.SearchQuery.SearchText = searchText.trim();
        this.searchSessionVM.QueryReformulation.OldSearchText = searchText.trim();
        this.IsQueryReformulation = false;
      } else {
        var index = this.searchSessionVM.SearchQuery.SearchText.toLowerCase().localeCompare(searchText.toLowerCase().trim());
        if (index === 0) {
          this.IsQueryReformulation = false;
        } else {
          this.searchSessionVM.QueryReformulation.SearchText = searchText;
          this.IsQueryReformulation = true;
        }
      }
    }
  },
  getDwellId: function () {
    return this.getNewSearchSessionId();
  },
  setFilter: function (filters, isRemoved) {
    var filterValue = [];
    this.searchSessionVM.Filter.Filters = filterValue;
    if (filters != null && filters.length > 0) {
      for (var i = 0, len = filters.length; i < len; i++) {
        var filter = new NavigationFilter();
        filter.parse(filters[i]);
        if (filter.isValid()) {
          filterValue.push(filter.Value.join(","));
        }
      }
    }
    this.searchSessionVM.Filter.Filters = filterValue.join(", ");
    this.searchSessionVM.Filter.IsRemoved = isRemoved;
  },
  setTotalResult: function (totalResult) {
    this.searchSessionVM.Pagination.TotalResult = totalResult;
    this.searchSessionVM.Filter.TotalResult = totalResult;
    this.searchSessionVM.Click.TotalResult = totalResult;
  },
  setSearchSessionValues: function (searchSessionType) {
    this.resetTimeout();
    switch (searchSessionType) {
    case this.searchSessionType.SearchQueryReformulation:
      this.searchSessionVM.UserSatisfaction.QueryReformulationScore = 20;
      break;
    case this.searchSessionType.ClickOnDocument:
      this.searchSessionVM.UserSatisfaction.DocumentCount++;
      break;
    case this.searchSessionType.StartClickDwell:
      this.searchSessionVM.ClickDwellStart.DwellId = this.getDwellId();
      ClickDwell.start();
      this.IsClickDwell = true;
      break;
    case this.searchSessionType.EndClickDwell:
      this.searchSessionVM.ClickDwellEnd.DwellId = this.searchSessionVM.ClickDwellStart.DwellId;
      ClickDwell.stop();
      this.searchSessionVM.ClickDwellEnd.Duration = ClickDwell.elapsedSeconds;
      this.IsClickDwell = false;
      if (this.searchSessionVM.UserSatisfaction.DocumentCount > 0 && this.searchSessionVM.ClickDwellEnd.Duration < 60) {
        if (((this.searchSessionVM.UserSatisfaction.DocumentCount / this.searchSessionVM.UserSatisfaction.TotalDocument) * 100) >= 90) {
          this.searchSessionVM.UserSatisfaction.ClickDwellEndScore = 0;
        } else {
          if (this.searchSessionVM.UserSatisfaction.ClickDwellEndScore !== 20) {
            this.searchSessionVM.UserSatisfaction.ClickDwellEndScore += (5 * ((durationWeight / this.searchSessionVM.ClickDwellEnd.Duration) + 1));
            if (this.searchSessionVM.UserSatisfaction.ClickDwellEndScore > 20) {
              this.searchSessionVM.UserSatisfaction.ClickDwellEndScore = 20;
            }
          }
        }
      }
      break;
    case this.searchSessionType.Pagination:
      if (this.searchSessionVM.Pagination.PaginationCount > 1) {
        this.searchSessionVM.UserSatisfaction.PaginationScore += Math.pow(5, ((this.searchSessionVM.Pagination.PaginationCount / paginationWeight) + 1));
      }
      this.searchSessionVM.UserSatisfaction.IsDisplayMoreLink = false;
      break;
    case this.searchSessionType.FilterSearch:
      if (this.searchSessionVM.Filter.IsRemoved) {
        this.searchSessionVM.UserSatisfaction.FilterCount++;
        if (this.searchSessionVM.UserSatisfaction.FilterRemovedStartTime === null) {
          this.searchSessionVM.UserSatisfaction.FilterRemovedStartTime = new Date();
        }
        if (this.getTimeDifference(this.searchSessionVM.UserSatisfaction.FilterRemovedStartTime) <= 1 && this.searchSessionVM.UserSatisfaction.FilterCount > 2) {
          this.searchSessionVM.UserSatisfaction.FilterScore = 5;
        }
      }
      break;
    }
  },
  logSearchSession: function (searchSessionType) {
    this.setSearchSessionValues(searchSessionType);
    if (this.IsQueryReformulation) {
      var newSearchSessionId = this.getNewSearchSessionId();
      if (newSearchSessionId !== this.getOldSearchSessionId()) {
        doSearchSessionLogging(searchSession.searchSessionVM, this.searchSessionType.SearchQueryReformulation, newSearchSessionId);
      }
    } else {
      if (this.searchSessionVM !== null && !this.searchSessionVM.UserSatisfaction.IsExecutedScore) {
        doSearchSessionLogging(searchSession.searchSessionVM, searchSessionType, "");
      }
    }
  },

  getTimeDifference: function (dateTime) {
    var endTime = new Date();
    var startTime = new Date(dateTime);
    return Math.round((Math.abs(endTime.getTime() - startTime.getTime()) / 1000) / 60);
  },

  executeSearchSessionScore: function () {
    if (this.searchSessionVM !== null && !this.searchSessionVM.UserSatisfaction.IsExecutedScore) {
      if (this.searchSessionVM.UserSatisfaction.DocumentCount > 0) {
        this.searchSessionVM.UserSatisfactionScore.SatisfactionScore = Math.round(100 - (this.searchSessionVM.UserSatisfaction.FilterScore + this.searchSessionVM.UserSatisfaction.ClickDwellEndScore + this.searchSessionVM.UserSatisfaction.QueryReformulationScore + this.searchSessionVM.UserSatisfaction.PaginationScore));
        if (this.searchSessionVM.UserSatisfactionScore.SatisfactionScore < 0) {
          this.searchSessionVM.UserSatisfactionScore.SatisfactionScore = 0;
        }
      } else {
        this.searchSessionVM.UserSatisfactionScore.SatisfactionScore = 0;
      }
      this.logSearchSession(this.searchSessionType.SatisfactionScore);
      this.searchSessionVM.UserSatisfaction.IsExecutedScore = true;
    }
  },

  executeScore: function () {
    var that = this;
    that.scoreTimeout = setTimeout(function () {
      that.executeSearchSessionScore();
    }, 7200000);
  },

  resetTimeout: function () {
    if (this.scoreTimeout) {
      clearTimeout(this.scoreTimeout);
      this.scoreTimeout = null;
    }
    this.executeScore();
  }
};

function getCurrentSearchSessionId() {
  if (searchSession !== undefined && searchSession.searchSessionVM !== undefined && searchSession.searchSessionVM !== null && searchSession.searchSessionVM.SearchQuery !== null && searchSession.searchSessionVM.SearchQuery.searchSessionId !== "") {
    return searchSession.searchSessionVM.SearchQuery.searchSessionId;
  }
  return "";
}

function doSearchSessionLogging(searchSessionModel, searchSessionType, newSearchSessionId) {
  switch (searchSessionType) {
    case searchSession.searchSessionType.QuerySearch:
      logSearchSession(searchSessionModel.SearchQuery, searchQueryLoggingUrl, true);
      break;
    case searchSession.searchSessionType.StartClickDwell:
      logSearchSession(searchSessionModel.ClickDwellStart, clickDwellStartLoggingUrl, true);
      break;
    case searchSession.searchSessionType.EndClickDwell:
      logSearchSession(searchSessionModel.ClickDwellEnd, clickDwellEndLoggingUrl, true);
      break;
    case searchSession.searchSessionType.Pagination:
      logSearchSession(searchSessionModel.Pagination, paginationLoggingUrl, true);
      break;
    case searchSession.searchSessionType.FilterSearch:
      logSearchSession(searchSessionModel.Filter, filterLoggingUrl, true);
      break;
    case searchSession.searchSessionType.ClickOnDocument:
      logSearchSession(searchSessionModel.Click, clickDocumentLoggingUrl, true);
      break;
    case searchSession.searchSessionType.SearchQueryReformulation:
      logQueryReformulation(searchSessionModel.QueryReformulation, searchSessionType, newSearchSessionId, queryReformulationLoggingUrl);
      break;
    case searchSession.searchSessionType.SatisfactionScore:
      logSearchSession(searchSessionModel.UserSatisfactionScore, satisfactionScoreLoggingUrl, false);
      break;
  }
}

function logSearchSession(searchSessionModel, searchSessionLoggingUrl, isAsync) {
  $.ajax({
    type: "POST",
    url: searchSessionLoggingUrl,
    data: addRequestVerificationToken({ request: searchSessionModel }),
    dataType: "json",
    async: isAsync
  });
}

function logQueryReformulation(searchSessionModel, searchSessionType, newSearchSessionId, searchSessionLoggingUrl) {
  $.ajax({
    type: "POST",
    url: searchSessionLoggingUrl,
    data: addRequestVerificationToken({ request: searchSessionModel, newSearchSessionId: newSearchSessionId }),
    dataType: "json",
    async: true,
    success: function (result) {
      if (searchSessionType === searchSession.searchSessionType.SearchQueryReformulation) {
        if (result) {
          searchSession.IsQueryReformulation = false;
          if (searchSession.searchSessionVM !== null && !searchSession.searchSessionVM.UserSatisfaction.IsExecutedScore) {
            searchSession.executeSearchSessionScore();
          }
          searchSession.searchSessionVM = new SearchSessionModel();
          searchSession.setSearchSessionId(newSearchSessionId);
        } else {
          searchSession.setSearchSessionValues(searchSession.searchSessionType.SearchQueryReformulation);
          searchSession.searchSessionVM.SearchQuery.SearchText = "";
        }
        searchSession.setSearchText(searchSession.searchText);
        searchSession.IsClickDwell = false;
      }
    }
  });
}

function SearchSessionInit() {
  searchSession.searchSessionVM = new SearchSessionModel();
  searchSession.startSearchSession();
}