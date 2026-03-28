var isLocalStorageSupported = (function () {
  try {
    var x = '__storage_test__';
    localStorage.setItem(x, x);
    localStorage.removeItem(x);
    return true;
  } catch (e) {
    return false;
  }
}());

function deleteLocalStorageLog(userId) {
  if (userId != null && isLocalStorageSupported && localStorage.getItem("docVisit_" + userId) != null) {
    var visitedDocuments = checkLocalStorageLogTime(JSON.parse(localStorage["docVisit_" + userId]).docs);
    localStorage.removeItem("docVisit_" + userId);
    if (visitedDocuments.length != 0) {
      var documentVisited = {
        docs: visitedDocuments
      };
      localStorage["docVisit_" + userId] = JSON.stringify(documentVisited);
    }
  }
  if (userId != null && isLocalStorageSupported && localStorage.getItem("sourceVisited_" + userId) != null) {
    var visitedSources = JSON.parse(localStorage["sourceVisited_" + userId]).source;
    if (typeof visitedSources[0] === "string") {
      localStorage.removeItem("sourceVisited_" + userId);
    }
  }
  if (userId != null && isLocalStorageSupported && localStorage.getItem("docVisitText_" + userId) != null) {
    localStorage.removeItem("docVisitText_" + userId);
  }
  if (userId != null && isLocalStorageSupported && localStorage.getItem("docVisitSource_" + userId) != null) {
    localStorage.removeItem("docVisitSource_" + userId);
  }
}

function checkLocalStorageLogTime(visitedDocuments) {
  var tempAry = [];
  visitedDocuments.forEach(function (data) {
    var currentDateInMilliSeconds = new Date().setHours(0, 0, 0, 0);
    var visitedDateInMilliSeconds = new Date(data[1]).setHours(0, 0, 0, 0);
    if (currentDateInMilliSeconds !== visitedDateInMilliSeconds) {
      tempAry.push(data);
    }
  });
  tempAry.forEach(function (tempData) {
    var index = visitedDocuments.indexOf(tempData);
    if (index > -1) {
      visitedDocuments.splice(index, 1);
    }
  });
  return visitedDocuments;
}

function saveVisitedDocument(userId, documentId) {
  if (isLocalStorageSupported) {
    if (userId != null && documentId != null) {
      var documentAry = [];
      if (localStorage.getItem("docVisit_" + userId) != null) {
        documentAry = JSON.parse(localStorage["docVisit_" + userId]).docs;
        localStorage.removeItem("docVisit_" + userId);
      }
      var result = checkDuplicate(documentId, documentAry);
      if (result == -1) {
        documentAry.push([documentId, new Date()]);
      } else {
        documentAry.splice(result, 1);
        documentAry.push([documentId, new Date()]);
      }
      if (documentAry.length > 0) {
        var documentVisited = {
          docs: documentAry
        };
        localStorage["docVisit_" + userId] = JSON.stringify(documentVisited);
      }
    }
  }
}

function deleteDuplicateDocuments(userId, docs) {
  if (userId != null && isLocalStorageSupported && docs != null && docs.length > 0) {
    var visitedDocuments = deleteDuplicate(userId, docs);
    localStorage.removeItem("docVisit_" + userId);
    if (visitedDocuments.length != 0) {
      var documentVisited = {
        docs: visitedDocuments
      };
      localStorage["docVisit_" + userId] = JSON.stringify(documentVisited);
    }
  }
}

function deleteDuplicate(userId, docs) {
  var visitedDocuments = [];
  if (localStorage.getItem("docVisit_" + userId) != null) {
    visitedDocuments = JSON.parse(localStorage["docVisit_" + userId]).docs;
    docs.forEach(function (data) {
      visitedDocuments.forEach(function (data1) {
        if (data == data1[0]) {
          var index = visitedDocuments.indexOf(data1);
          if (index > -1) {
            visitedDocuments.splice(index, 1);
          }
        }
      });
    });
  }
  return visitedDocuments;
}

function checkDuplicate(documentId, docAry) {
  var result = -1;
  if (docAry.length > 0) {
    docAry.forEach(function (data) {
      if (data[0] == documentId) {
        result = docAry.indexOf(data);
      }
    });
  }
  return result;
}

function saveVisitedSources(userId, sources) {
  if (isLocalStorageSupported) {
    if (userId != null && sources != null) {
      var sourceVisited = [];
      if (localStorage.getItem("sourceVisited_" + userId) != null) {
        sourceVisited = JSON.parse(localStorage["sourceVisited_" + userId]).source;
        localStorage.removeItem("sourceVisited_" + userId);
        var duplicateSources = [];
        sourceVisited.forEach(function (src) {
          if (sources == src[0]) {
            duplicateSources.push(src);
          }
        });
        duplicateSources.forEach(function (data) {
          var index = sourceVisited.indexOf(data);
          if (index > -1) {
            sourceVisited.splice(index, 1);
          }
        });
      }
      sourceVisited.push([sources, new Date()]);
      if (sourceVisited.length > 0) {
        var sourcesVisited = {
          source: sourceVisited
        };
        localStorage["sourceVisited_" + userId] = JSON.stringify(sourcesVisited);
      }
    }
  }
}

function deleteDuplicateSources(userId, sources) {
  if (userId != null && isLocalStorageSupported && sources != null) {
    if (localStorage.getItem("sourceVisited_" + userId) != null) {
      var visitedSources = JSON.parse(localStorage["sourceVisited_" + userId]).source;
      localStorage.removeItem("sourceVisited_" + userId);
      var duplicateSources = [];
      visitedSources.forEach(function (src) {
        sources.forEach(function (source) {
          if (source == src[0]) {
            duplicateSources.push(src);
          }
        });
      });
      duplicateSources.forEach(function (data) {
        var index = visitedSources.indexOf(data);
        if (index > -1) {
          visitedSources.splice(index, 1);
        }
      });
      if (visitedSources.length > 0) {
        var sourceVisited = {
          source: visitedSources
        };
        localStorage["sourceVisited_" + userId] = JSON.stringify(sourceVisited);
      }
    }
  }
}

function checkVisitedDateWithPublicationDate(userId, sourceName, publicationDate) {
  var isShowVisited = false;
  if (userId != null && isLocalStorageSupported && sourceName != null && publicationDate != null) {
    if (localStorage.getItem("sourceVisited_" + userId) != null) {
      var visitedSources = JSON.parse(localStorage["sourceVisited_" + userId]).source;
      var currentDate = new Date().setHours(0, 0, 0, 0);
      visitedSources.forEach(function (src) {
        var sourceVisitedDate = new Date(src[1]).setHours(0, 0, 0, 0);
        var sourcePublicationDate = new Date(publicationDate).setHours(0, 0, 0, 0);
        if (sourceName == src[0] && sourcePublicationDate <= sourceVisitedDate && sourceVisitedDate == currentDate) {
          isShowVisited = true;
        }
      });
      if (isShowVisited) {
        return false;
      }
    }
  }
  return true;
}