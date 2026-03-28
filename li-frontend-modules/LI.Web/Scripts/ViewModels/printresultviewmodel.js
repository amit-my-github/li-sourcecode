var printResultVM = {
  TotalCount: 0,
  SearchText: "",
  SearchDate: "",
  PrintResultDocuments: [],
  CallerType: "",
  SearchType: "",
  formattedTotalCount: function () {
    return formatNumber(printResultVM.TotalCount);
  },
  setPrintResultModel: function (totalCount, searchText, searchDate, printResultDocuments, callerType, searchType) {
    this.SearchText = searchText;
    this.TotalCount = totalCount;
    this.SearchDate = searchDate;
    this.PrintResultDocuments = printResultDocuments;
    this.CallerType = callerType;
    this.SearchType = searchType;
  }
};