$(function () {
  $("#top-navigation #menu-bookshop-order").parent().addClass("active");
  ko.applyBindings(checkoutVM);
  checkoutVM.getBasketItems();
});

var checkoutVM = {
  basketItemList: ko.observableArray([]),
  discount: ko.observable(0),
  orderStatus: ko.observable(""),
  orderTotal: ko.observable(0),
  isShowBasket: ko.observable(false),
  isShowFinalPriceSection: ko.observable(false),
  orderCurrency: ko.observable(""),
  isEmptyCart: ko.observable(false),
  productCount: ko.observable(0),
  isShowRemoveInvalidProductMessage: ko.observable(false),
  isUserConsent: ko.observable(false),
  getBasketItems: function() {
    var vm = checkoutVM;
    hideValidationSummary();
    displayLoader();

    if (window.frontEndActionMessage !== "") {
      vm.isShowBasket(false);
      hideLoader();
    } else {
      function onSuccess(result) {
        if (result != null) {
          if (result.BookshopBasketItems != null && result.BookshopBasketItems.length > 0 && result.StatusCode === window.success) {
            vm.discount(result.Discount);
            vm.orderTotal(result.OrderTotal);
            vm.orderCurrency(result.OrderCurrency);
            vm.productCount(result.ProductCount);
            parseBasketItems(vm, result.BookshopBasketItems);
            vm.isShowBasket(!vm.isShowRemoveInvalidProductMessage());
            countDownTimer();
          } else if (result.StatusCode === window.emptyBasket) {
            vm.basketItemList.removeAll();
            vm.isEmptyCart(true);
          } else {
            displayValidationSummary(window.shopNotAvailableMessage);
            vm.basketItemList.removeAll();
          }
        } else {
          displayValidationSummary(window.shopNotAvailableMessage);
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
    }
  },
  payOrder: function() {
    var bankCode = $("#Bank").val();
    var vm = checkoutVM;
    var isUserConsent = vm.isUserConsent();
    hideValidationSummary();
    if (bankCode != null && bankCode !== "") {
      if (isUserConsent) {
        displayLoader();

        function onSuccess(result) {
          if (result != null) {
            if (result.ProviderRedirectUrl != null && result.ProviderRedirectUrl !== "" && result.Status === window.success) {
              window.location = result.ProviderRedirectUrl;
            } else if (result.Status === window.sessionTimeout) {
              $('#confirm-order').prop("disabled", true);
              $('#confirm-order').addClass('bookshop-disable-button');
              window.location = window.cartUrl;
            } else if (result.Status === window.invalidRequest) {
              displayValidationSummary(window.bankSelectionRequiredMessage);
              $("html, body").animate({ scrollTop: 0 }, 500);
            } else if (result.Status === window.noUserConsent) {
              displayValidationSummary(window.checkoutUserConsentRequiredMessage);
            } else if (result.Status === window.shopNotAvailable) {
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
        }

        function onFailed(xhr) {
          onAjaxCallFailed(xhr);
        }

        ajaxRequest("post", window.payOrderUrl, JSON.stringify({ bankCode: bankCode, isUserConsent: isUserConsent }))
          .done(onSuccess)
          .fail(onFailed);
      } else {
        displayValidationSummary(window.checkoutUserConsentRequiredMessage);
      }
    } else {
      displayValidationSummary(window.bankSelectionRequiredMessage);
      $("html, body").animate({ scrollTop: 0 }, 500);
    }
  }
};

function parseBasketItems(vm, items) {
  var basketItems = [];
  if (typeof items !== "undefined" && items !== null) {
    for (var i = 0, len = items.length; i < len; i++) {
      basketItems.push(new BasketItem(items[i].ProductTitle, items[i].Authors, items[i].Isbn, items[i].Publisher, items[i].ActualTotalPrice, items[i].RegularTotalPrice, items[i].ActualPrice, items[i].RegularPrice, items[i].HasDiscount, items[i].IsNotAvailableForSale, items[i].IsNotAvailableInShop, vm.orderCurrency, items[i].IsNotAvailableForPurchase));
      if (items[i].IsNotAvailableForSale || items[i].IsNotAvailableInShop || items[i].IsNotAvailableForPurchase) {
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
  this.IsShowRemoveIcon = false;
  this.IsNotAvailableForPurchase = isNotAvailableForPurchase;
}

function countDownTimer() {
  var countDownTime = new Date(new Date().getTime() + window.sessionTimeoutMinute * 60000);
  var element = $('#bookshop-session-time-out')[0];
  var timeout = setInterval(function () {
    var now = new Date().getTime();
    var timeLeft = countDownTime - now;
    var minutes = Math.floor((timeLeft % (1000 * 60 * 60)) / (1000 * 60));
    var seconds = Math.floor((timeLeft % (1000 * 60)) / 1000);
    if (element) {
      element.innerHTML = minutes + "m " + seconds + "s ";
    }
    $('#confirm-order').click(function () {
      if ($("#Bank").val() !== "") {
        clearInterval(timeout);
      }
    });
    if (timeLeft < 0) {
      clearInterval(timeout);
      element.innerHTML = 0 + "m " + 0 + "s ";
      $('#confirm-order').prop("disabled", true);
      $('#confirm-order').addClass('bookshop-disable-button');
      window.location = window.cartUrl;
    }
  }, 1000);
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