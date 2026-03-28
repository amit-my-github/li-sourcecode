var anchorInfo = "a.round-info";
var anchorProduct = "a.round-product";
var anchorMenu = "a.round-menu";

$(document).ready(function () {
    $(".topmenu-mobile").click(function () {
        $("#public-page-top-navigation").toggle();
    });
    if (isMobileView() || isTabletView()) {
        $(".topmenu-mobile").click(function() {
            $(this).toggleClass("open");
        });
        $("nav ul li.info-dropdown").click(function () {
            $(anchorInfo).parent().addClass("active");
            $(".topnav-dropdown").slideToggle();
        });
        $("nav ul li.product-dropdown").click(function () {
            $(anchorProduct).parent().addClass("active");
            $(".product-topnav-dropdown").slideToggle();
        });
        $("nav ul li.menu-dropdown").click(function () {
            $(anchorMenu).parent().addClass("active");
            $(".menu-topnav-dropdown").slideToggle();
        });
    } else {
        $("nav ul li.info-dropdown").mouseover(function () {
            $(anchorInfo).parent().addClass("active");
            $(".topnav-dropdown").show();
        }).mouseleave(function () {
            $(anchorInfo).parent().removeClass("active");
            $(".topnav-dropdown").hide();
        });
        $("nav ul li.product-dropdown").mouseover(function () {
            $(anchorProduct).parent().addClass("active");
            $(".product-topnav-dropdown").show();
        }).mouseleave(function () {
            $(anchorProduct).parent().removeClass("active");
            $(".product-topnav-dropdown").hide();
        });
        $("nav ul li.menu-dropdown").mouseover(function () {
            $(anchorMenu).parent().addClass("active");
            $(".menu-topnav-dropdown").show();
        }).mouseleave(function () {
            $(anchorMenu).parent().removeClass("active");
            $(".menu-topnav-dropdown").hide();
        });
    }
    $(".popup").hide();
    $("#openVideo").click(function (e) {
      e.preventDefault();
      $(".popup .popup-video").show();
      $("#video-iframe").attr("src", $(this).attr('href'));
      $("#fade").show();
      $(".popup").fadeIn("fast");
    });
    $("#closeVideo").click(function () {
      closeVideo();
    });
    $("body #fade").click(function () {
    if ($(".popup-video").is(':visible')) {
      closeVideo();
    }
  });
});

function closeVideo() {
  $("#fade").hide();
  $(".popup-video").fadeOut("fast");
}