var bookshopOrder = [];
var operationStatus = { Success: "", TimeExpired: "", AlreadyAcknowledged: "", InvalidRequest: "", NotAuthenticRequest: "" };
var successOrderStatus = "";
var orderOnLabel = "";
var orderConfirmationMenuLabel = "";
var shopNotAvailableMessage = "";
var invalidRequestMessage = "";
var timeExpiredMessage = "";
var alreadyAcknowledgedMessage = "";
var orderDateFormat = "";
var orderTimeFormat = "";
var getBasketItemCountUrl = "";
var orderHistoryPageUrl = "";

$(function () {
  setBookshopOrderConfirmationSubMenu();
  ko.applyBindings(bookshopOrderConfirmationVM);
  bookshopOrderConfirmationVM.setOrderItems();
});

var bookshopOrderConfirmationVM = {
  basketItemList: ko.observableArray([]),
  isShowOrderedItems: ko.observable(false),
  isShowFinalPriceSection: ko.observable(false),
  orderStatus: ko.observable(""),
  orderDate: ko.observable(""),
  discount: ko.observable(0),
  orderTotal: ko.observable(0),
  orderCurrency: ko.observable(""),
  showOrderSummary: ko.observable(false),
  showAlreadyAcknowledgedMessage: ko.observable(false),
  setUrl: function(documentId) {
    var url = "";
    if (documentId !== "") {
      url = getSourcePermaLink(documentId);
    }
    return url;
  },
  setOrderItems: function() {
    var vm = bookshopOrderConfirmationVM;
    hideValidationSummary();
    displayLoader();
    if (typeof bookshopOrder !== "undefined" && bookshopOrder !== null && bookshopOrder.StatusCode !== "") {
      resetCartItems();
      if (bookshopOrder.StatusCode === operationStatus.Success &&
        bookshopOrder.BookshopOrderItems != null &&
        bookshopOrder.BookshopOrderItems.length > 0) {
        vm.showOrderSummary(true);
        vm.orderDate(moment(bookshopOrder.OrderDate).format(orderDateFormat) + " " + orderOnLabel + " " + moment(bookshopOrder.OrderDate).format(orderTimeFormat));
        if (bookshopOrder.OrderStatus === successOrderStatus) {
          vm.discount(bookshopOrder.Discount);
          vm.orderTotal(bookshopOrder.OrderTotal);
          vm.orderCurrency(bookshopOrder.OrderCurrency);
          vm.orderStatus(bookshopOrder.OrderStatus);
          parseOrderedItems(vm, bookshopOrder.BookshopOrderItems);
        }
      } else {
        showValidationMessage(bookshopOrder.StatusCode);
      } 
    } else {
      displayValidationSummary(shopNotAvailableMessage);
    }
    hideLoader();
  }
};

function showValidationMessage(status) {
  if (typeof status !== "undefined" && status !== "") {
    if (status === operationStatus.TimeExpired) {
      displayValidationSummary(timeExpiredMessage);
    } else if (status === operationStatus.AlreadyAcknowledged) {
      bookshopOrderConfirmationVM.showAlreadyAcknowledgedMessage(true);
    } else {
      displayValidationSummary(shopNotAvailableMessage);
    }
  }
}

function parseOrderedItems(vm, items) {
  var orderedItems = [];
  for (var i = 0, len = items.length; i < len; i++) {
    orderedItems.push(new OrderedItem(items[i].DocumentId, items[i].ProductTitle, items[i].Authors, items[i].Isbn, items[i].Publisher, items[i].ActualTotalPrice, items[i].RegularTotalPrice, items[i].ActualPrice, items[i].RegularPrice, items[i].HasDiscount, vm.orderCurrency));
  }
  vm.basketItemList.removeAll();
  vm.basketItemList(orderedItems);
  vm.isShowOrderedItems(true);
  vm.isShowFinalPriceSection(true);
}

function OrderedItem(documentId, productTitle, authors, isbn, publisher, actualTotalPrice, regularTotalPrice, actualPrice, regularPrice, hasDiscount, orderCurrency) {
  this.documentId = documentId;
  this.ProductTitle = productTitle;
  this.Authors = authors;
  this.Isbn = isbn;
  this.Publisher = publisher;
  this.ActualTotalPrice = actualTotalPrice;
  this.RegularTotalPrice = regularTotalPrice;
  this.ActualPrice = actualPrice;
  this.RegularPrice = regularPrice;
  this.HasDiscount = hasDiscount;
  this.IsNotAvailableForSale = false;
  this.IsNotAvailableInShop = false;
  this.OrderCurrency = orderCurrency;
  this.IsShowRemoveIcon = false;
  this.IsNotAvailableForPurchase = false;
}

function setBookshopOrderConfirmationSubMenu() {
  $("#top-navigation #menu-bookshop-order").parent().addClass("active");
  $("#menu-digibieb li", ".page-navigation").removeClass("active bg-primary-active");
  $("#menu-digibieb", ".page-navigation").append('<li class="active bg-primary-active"><a href="#" class="bg-primary-link">' + orderConfirmationMenuLabel + '</a></li>');
}

function resetCartItems() {
    $.ajax({
        type: "GET",
        url: window.getBasketItemCountUrl + '?reset=true',
        cache: false,
        success: function (result) {
            if (result != null && parseInt(result) >= 0) {
                var myNode = document.getElementById("sub-menu-bookshop-cart");
                for (var i = myNode.childNodes.length; i > 1; i--) {
                    myNode.removeChild(myNode.lastChild);
                }
                if (result > 0) {
                    var span = document.createElement('span');
                    span.id = 'cart-item-count';
                    span.className = 'font13 cart-items-count';
                    span.textContent = '(' + result + ')';
                    myNode.appendChild(span);
                }
            }
        }
    });
}

function showHover(img) {
  if (img) {
    img.src = window.applicationBasePath + "Content/Images/help_icon_hover.png";
  }
}

function showNormal(img) {
  if (img) {
    img.src = window.applicationBasePath + "Content/Images/help_icon.png";
  }
}

function navigateToOrderHistory() {
  window.location = orderHistoryPageUrl;
}