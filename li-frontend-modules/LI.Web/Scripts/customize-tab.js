
$(document).ready(function () {
    $(function () {
    window.$tabsLink = $('.responsive-tab .cst-tabs-links');
    var $activeTab = $tabsLink.find('li.active > a');
    showActiveTab($activeTab);
    tabContentInsertMenuLink();
    var $activeIdMobile = $tabsLink.find('li.active-tab-mobile > a').attr('href');
    $($activeIdMobile).addClass('active-tab-mobile').find('.cst-content-link').addClass('active');
    
    $tabsLink.on('click', '> li > a', function () {
      $('.cst-tab-content').hide();
    });
    
    $('body').on('click', '.menu-icon', function () {
     var  $obj = $(this);
      $tabsLink.slideToggle();
      $obj.toggleClass('active');
    });
  });

  var showActiveTab = function($obj) {
    $obj.attr('href');
    $obj.parents('ul').find('li').removeClass('active');
    $obj.parents('li').addClass('active');
    var selectedTabText = $obj.text();
    $tabsLink.slideToggle();
    $('.selected-tab b').text(selectedTabText);
  };

  var tabContentInsertMenuLink = function () {
  var  selectedTabText = $tabsLink.find('li.active a').text();
  $('<h2 class="selected-tab bg-primary"><b>' + selectedTabText + '</b></h2>').insertAfter($tabsLink);
    $('.selected-tab').append('<span class="menu-icon"></span>');

    $tabsLink.hide();
  };
});
