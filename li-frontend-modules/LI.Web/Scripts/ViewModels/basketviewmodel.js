$(function () {
  $("#top-navigation #menu-bookshop-order").parent().addClass("active");
  $(".page-navigation #sub-menu-bookshop-cart").parent().addClass("active bg-primary-active");
  ko.applyBindings(basketVM);
  basketVM.getBasketItems();
});

var basketVM = {
  basketItemList: ko.observableArray([]),
  discount: ko.observable(0),
  orderTotal: ko.observable(0),
  orderStatus: ko.observable(""),
  isShowBasket: ko.observable(false),
  isShowFinalPriceSection: ko.observable(false),
  isEnableOrderButton: ko.observable(true),
  isShowRemoveInvalidProductMessage: ko.observable(false),
  orderCurrency: ko.observable(""),
  isEmptyCart: ko.observable(false),
  getBasketItems: function () {
    var vm = basketVM;
    hideValidationSummary();
    displayLoader();

    function onSuccess(result) {
      if (result != null) {
        if (result.BookshopBasketItems != null && result.BookshopBasketItems.length > 0 && result.StatusCode === window.success) {
          vm.discount(result.Discount);
          vm.orderTotal(result.OrderTotal);
          vm.orderCurrency(result.OrderCurrency);
          parseBasketItems(vm, result.BookshopBasketItems);
          vm.isShowBasket(true);
          vm.isShowFinalPriceSection(true);
          if (vm.isShowRemoveInvalidProductMessage()) {
            displayValidationSummary(window.removeInvalidProductMessage);
          }
        } else if (result.StatusCode === window.emptyBasket) {
          vm.basketItemList.removeAll();
          vm.isEmptyCart(true);
        } else if (result.StatusCode === window.shopNotAvailable) {
          displayValidationSummary(window.shopNotAvailableMessage);
          vm.basketItemList.removeAll();
        } else {
          displayValidationSummary(window.invalidResponseMessage);
          vm.basketItemList.removeAll();
        }
      } else {
        displayValidationSummary(window.invalidResponseMessage);
        vm.basketItemList.removeAll();
      }
      hideLoader();
    }

    function onFailed(xhr) {
      onAjaxCallFailed(xhr);
    }

    ajaxRequest("get", window.getBasketUrl)
      .done(onSuccess)
      .fail(onFailed);
  },
  deleteBook: function (book) {
    var vm = basketVM;
    hideValidationSummary();
    var bookDeleteRequest = { id: book.Isbn }
    displayLoader();
    function onSuccess(status) {
      if (status != null && status === window.success) {
        $.ajax({
          url: window.getBasketUrl,
          type: 'GET',
          dataType: 'json',
          success: function (result) {
            if (result != null) {
              if (result.BookshopBasketItems != null && result.BookshopBasketItems.length > 0 && result.StatusCode === window.success) {
                vm.discount(result.Discount);
                vm.orderTotal(result.OrderTotal);
                vm.orderCurrency(result.OrderCurrency);
                vm.isEnableOrderButton(true);
                vm.isShowRemoveInvalidProductMessage(false);
                parseBasketItems(vm, result.BookshopBasketItems);
                vm.isShowBasket(true);
                vm.isShowFinalPriceSection(true);
                if (vm.isShowRemoveInvalidProductMessage()) {
                  displayValidationSummary(window.removeInvalidProductMessage);
                }
              } else if (result.StatusCode === window.emptyBasket) {
                vm.basketItemList.removeAll();
                vm.isEmptyCart(true);
                vm.isShowBasket(false);
              } else if (result.StatusCode === window.shopNotAvailable) {
                displayValidationSummary(window.shopNotAvailableMessage);
                vm.basketItemList.removeAll();
                vm.isShowBasket(false);
              } else {
                displayValidationSummary(window.invalidResponseMessage);
                vm.basketItemList.removeAll();
                vm.isShowBasket(false);
              }
            } else {
              displayValidationSummary(window.invalidResponseMessage);
              vm.basketItemList.removeAll();
              vm.isShowBasket(false);
            }
            hideLoader();
          },
          error: function (xhr) {
            onAjaxCallFailed(xhr);
          }
        });
      } else if (status != null && status === window.shopNotAvailable) {
        displayValidationSummary(window.shopNotAvailableMessage);
        vm.basketItemList.removeAll();
        vm.isShowBasket(false);
        hideLoader();
      } else {
        displayValidationSummary(window.invalidResponseMessage);
        vm.basketItemList.removeAll();
        vm.isShowBasket(false);
        hideLoader();
      }
    }

    function onFailed(xhr) {
      onAjaxCallFailed(xhr);
    }
    function onComplete() {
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
    ajaxRequest("post", window.deleteBookUrl, ko.toJSON(bookDeleteRequest)).done(onSuccess).fail(onFailed).complete(onComplete);
  },
  checkOut: function () {
    hideValidationSummary();

    function onSuccess(isNonVerifiedEmailAddress) {
      if (!isNonVerifiedEmailAddress) {
        $.ajax({
          type: "GET",
          url: window.getGetCheckoutTokenUrl,
          dataType: 'json',
          success: function (token) {
            if (token != null && token !== "") {
              window.location = window.checkoutUrl + '?token=' + token;
            }
          }
        });
      } else {
        displayLoader();
        openLightBox("divSelection", 1000, window.loadUserEmailVerificationUrl, "", JSON.stringify({}));
      }
      hideLoader();
    }

    function onFailed(xhr) {
      onAjaxCallFailed(xhr);
    }

    ajaxRequest("get", window.getEmailVerificationStatusUrl)
      .done(onSuccess)
      .fail(onFailed);
  }
};

function parseBasketItems(vm, items) {
  var basketItems = [];
  if (typeof items !== "undefined" && items !== null) {
    for (var i = 0, len = items.length; i < len; i++) {
      basketItems.push(new BasketItem(items[i].ProductTitle, items[i].Authors, items[i].Isbn, items[i].Publisher, items[i].ActualTotalPrice, items[i].RegularTotalPrice, items[i].ActualPrice, items[i].RegularPrice, items[i].HasDiscount, items[i].IsNotAvailableForSale, items[i].IsNotAvailableInShop, vm.orderCurrency, items[i].IsNotAvailableForPurchase));
      if (items[i].IsNotAvailableForSale || items[i].IsNotAvailableInShop || items[i].IsNotAvailableForPurchase) {
        vm.isEnableOrderButton(false);
        vm.isShowRemoveInvalidProductMessage(true);
      }
    }
    vm.basketItemList.removeAll();
    vm.basketItemList(basketItems);
  }
}

function BasketItem(productTitle, authors, isbn, publisher, actualTotalPrice, regularTotalPrice, actualPrice, regularPrice, hasDiscount, isNotAvailableForSale, isNotAvailableInShop, orderCurrency, isNotAvailableForPurchase) {
  this.ProductTitle = productTitle;
  this.Authors = authors;
  this.Isbn = isbn;
  this.Publisher = publisher;
  this.ActualTotalPrice = actualTotalPrice;
  this.RegularTotalPrice = regularTotalPrice;
  this.ActualPrice = actualPrice;
  this.RegularPrice = regularPrice;
  this.HasDiscount = hasDiscount;
  this.IsNotAvailableForSale = isNotAvailableForSale;
  this.IsNotAvailableInShop = isNotAvailableInShop;
  this.OrderCurrency = orderCurrency;
  this.IsShowRemoveIcon = true;
  this.IsNotAvailableForPurchase = isNotAvailableForPurchase;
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

function onAjaxCallFailed(xhr) {
  $("#top-content").show();
  $("#page-content").show();
  hideValidationSummary();
  ajaxCallFailure(xhr);
}