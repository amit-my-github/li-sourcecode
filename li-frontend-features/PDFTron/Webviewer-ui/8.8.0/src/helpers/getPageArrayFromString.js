import core from 'core';

export default (customInput, pageLabels, totalPages = core.getTotalPages(), currentPage = core.getCurrentPage(), onError = () => {}) => {
  // By default we use total pages of loaded doc. But we could also use this for a doc
  // that is not loaded (like in page replacement) so we want the option to pass it as a param

  const pagesToPrint = [];

  // no input, assume every page
  if (!customInput) {
    for (let i = 1; i <= totalPages; i++) {
      pagesToPrint.push(i);
    }
    return pagesToPrint;
  }

  const pageGroups = customInput.split(',');
  pageGroups.forEach((pageGroup) => {
    const range = pageGroup.split('-');
    const isSinglePage = range.length === 1;
    const isRangeOfPages = range.length === 2;

    if (isSinglePage) {
      let pagerange = getPagesToPrint(range[0], currentPage, totalPages);
      range[0] = currentPage;
      range[1] = pagerange[pagerange.length - 1];
    }
    addRangeOfPagesTo(pagesToPrint, range, pageLabels, onError);
    // if (isSinglePage) {
    //   const page = getPageNumber(range[0], pageLabels, onError);
    //   pagesToPrint.push(page);
    // } else if (isRangeOfPages) {
    //   addRangeOfPagesTo(pagesToPrint, range, pageLabels, onError);
    // }
  });

  return pagesToPrint
    .filter((pageNumber, index, pagesToPrint) => {
      const isUnique = pagesToPrint.indexOf(pageNumber) === index;
      const isValidPageNumber = pageNumber > 0 && pageNumber <= totalPages;
      return isUnique && isValidPageNumber;
    })
    .sort((a, b) => a - b);
};

const addRangeOfPagesTo = (pagesToPrint, range, pageLabels, onError) => {
  const start = getPageNumber(range[0], pageLabels, onError);
  let end;

  if (range[1] === '') {
    // range like 4- means page 4 to the end of the document
    end = core.getTotalPages();
  } else {
    end = getPageNumber(range[1], pageLabels, onError);
  }

  for (let i = start; i <= end; i++) {
    pagesToPrint.push(i);
  }
};

const getPageNumber = (character, pageLabels, onError) => {
  let pageIndex = -1;
  if (character !== undefined) {
    character = character.toString();
    pageIndex = pageLabels.indexOf(character);
  }
  let pageNumber;

  if (pageIndex === -1) {
    pageNumber = pageIndex;
    onError && onError(character);
    console.warn(`${character} is not a valid page label`);
  } else {
    pageNumber = pageIndex + 1;
  }

  return pageNumber;
};

const getPagesToPrint = (pageString, currentPageNumber, getPageCount ) => {
  debugger;
  let pageList = [];
  let page = '';
  let m = 0;
  if (parseInt(pageString) <= getPageCount) {
    for (let i = currentPageNumber; i < currentPageNumber + parseInt(pageString); i++) {
      if (page == '') {
        page = currentPageNumber;
        pageList.push(String(page));
      } else {
        page = currentPageNumber + m;
        if (page <= getPageCount) {
          pageList.push(String(page));
        }
      }
      m++;
    }
  }
  return pageList;
};
