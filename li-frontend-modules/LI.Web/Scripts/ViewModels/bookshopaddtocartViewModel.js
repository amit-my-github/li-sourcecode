var request = "";
var continueShoppingAction = "";
var goToCartAction = "";
var addToCartUrl = "";
var addToCartVm = {
    selectedBook: ko.observable(),
    section: ko.observable("message"),
    bindTitle: function (title, source) {
        var bind = "";
        if (title !== null && source !== null) {
            if (title !== source) {
                bind = source + " - " + title;
            } else {
                bind = source;
            }
        } else if (title === null && source !== null) {
            bind = source;
        } else if (title !== null) {
            bind = title;
        }
        return bind;
    },
    closeAllLightBox: function () {
        $(".popup").remove();
        $("#fade").hide();
    },
    backToOrder: function() {
        $(".popup").remove();
        $("#fade").hide();
        logBookshopOrderActionEvent(window.continueShoppingAction);

    },
    refresh: function () {
        $(".popup").remove();
        $("#fade").hide();
    },
    addToCart: function () {
        $.ajax({
            type: "POST",
            url: window.addToCartUrl,
            cache: false,
            data: {
                isbn: window.request.Isbn
            },
            headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
            success: function (result) {
                if (result.Status !== null && result.Status === "SUCCESS") {
                    addToCartVm.section("cart");
                    addToCartVm.selectedBook(new Book(result.BookDetails.Title, result.BookDetails.Author, result.BookDetails.Isbn, result.BookDetails.Source, result.BookDetails.Publisher, result.BookDetails.Price, result.BookDetails.FormattedPrice, result.BookDetails.Summary, result.BookDetails.IsFree));
                    hideValidationSummary();
                    clearActionMessages();
                    showSuccessMessage(result.FrontEndActionMessageViewModel.Message);
                }
                else if (result.Status !== null && result.Status === "USER_EMAIL_NOT_VERIFIED") {
                    addToCartVm.section("email");
                    addToCartVm.selectedBook("");
                    hideValidationSummary();
                    clearActionMessages();
                    showErrorMessage(result.FrontEndActionMessageViewModel.Message);
                } else {
                    addToCartVm.section("message");
                    addToCartVm.selectedBook("");
                    hideValidationSummary();
                    clearActionMessages();
                    showErrorMessage(result.FrontEndActionMessageViewModel.Message);
                }
            },
            error: function (xhr) {
                displayValidationSummary(getApplicationErrorMessage(xhr));
            },
            complete: function () {
               $.ajax({
                    type: "GET",
                    url: window.getBasketItemCountUrl + '?reset=true',
                    cache: false,
                    success: function (result) {
                        if (result != null && parseInt(result) > 0) {
                            var myNode = document.getElementById("sub-menu-bookshop-cart");
                            for (var i = myNode.childNodes.length; i > 1; i--) {
                                myNode.removeChild(myNode.lastChild);
                            }
                            var span = document.createElement('span');
                            span.id = 'cart-item-count';
                            span.className = 'font13 cart-items-count';
                            span.textContent = '(' + result + ')';
                            myNode.appendChild(span);
                            
                        } 
                    },
                    complete: function() {
                        adjustTop();
                        hideLoader();
                        $("#divSelection").show();
                    }
                });
            }
        });
    },
    showAllSummary: function (data) {
        data.IsShowMore(true);
        return true;
    },
    backToCart: function () {
        logBookshopOrderActionEvent(window.goToCartAction);
        window.location = window.cartUrl;
    }
}

function Book(title, author, isbn, source, publisher, price, bookPrice, summary, isFree) {
    this.Title = title;
    this.Author = author;
    this.Isbn = isbn;
    this.Publisher = publisher;
    this.Price = price;
    this.BookPrice = bookPrice;
    this.IsShowMore = ko.observable(!(typeof summary !== "undefined" &&
        summary !== null &&
        summary.length > window.digibiebMaxAllowedSummary));
    this.Summary =
        (typeof summary !== "undefined" && summary !== null && summary.length > window.digibiebMaxAllowedSummary)
        ? summary.substr(0, window.digibiebMaxAllowedSummary)
        : summary;
    this.FullSummary = summary;
    this.Source = source;
    this.IsFree = isFree;
}


function adjustTop() {
    var wH = $(window).height();
    var lH = $("#divSelection").height();
    var scrollTop = $(window).scrollTop();
    var lTop = $(window).scrollTop();
    if (wH >= lH) {
        lTop = ($(window).height() / 2 - $("#divSelection").height() / 2 + scrollTop);
        $("#divSelection").css("top", lTop);
    }
    else if (wH < scrollTop) {
        lTop = scrollTop;
        $("#divSelection").css("top", lTop);
    }
    
}

function logBookshopOrderActionEvent(actionEvent) {
    $.ajax({
        type: 'POST',
        url: window.logBookshopOrderEventUrl,
        data: addRequestVerificationToken({ action: actionEvent }),
        dataType: 'json',
        async: true
    });
}