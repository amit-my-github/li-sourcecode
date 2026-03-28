$(window).scroll(function(){
    let headerElement  = $(".pre-login header");    
    if ($(window).scrollTop() >= 1 || ($(document).height() - $(window).height() < 40)) {    
      headerElement.addClass("sticky-top").removeClass("py-xl-4").removeClass("border-white").addClass("border-light-subtle");        
    }
    else {
      headerElement.removeClass("sticky-top").addClass("py-xl-4").addClass("border-white").removeClass("border-light-subtle");
    }
  });