//Ref: https: //github.com/diy/jquery-infinitescroll

;(function($) {
	
	$.fn.infiniteScroll = function() {
		var $container = $(this);
		var $window    = $(window);
		var $body      = $('body');
		var action     = 'init';
		var waiting    = false;
		var moreExists = true;
		var topMoreExists = true;
		var lastScrollTop = 0;
		var mouseIn = false;
	  var lastScrollLeft = 0;
		
		// defaults
		// -----------------------------------------------------------------------------
		var options = {
			thresholdTop : 80,
      thresholdBottom : 80,
			onBottom  : function() {},
			onEnd     : null,
			onTop  : function() {},
			onStart: null,
			onRightEnd: function () { },
			onLeftEnd: function (){},
			innerContainer : null,
      enableScrollOnMouseEnterEvent: false,
      onMouseEnterScroll  : function() {},
      onMouseLeaveScroll: function () { },
      onScrollStop: function () { }
		};
		
		// parse arguments
		// -----------------------------------------------------------------------------
		if (arguments.length) {
			if (typeof arguments[0] === 'string') {
				action = arguments[0];
				if (arguments.length > 1 && typeof arguments[1] === 'object') {
					options = $.extend(options, arguments[1]);
				}
			} else if (typeof arguments[0] === 'object') {
				options = $.extend(options, arguments[0]);
			}
		}
		
		// initialize
		// -----------------------------------------------------------------------------
		if (action === 'init') {
			var onScroll = function() {
			  var st = $container.scrollTop();
			  var tmpScroll = lastScrollTop;
        lastScrollTop = st;
			  
        var sl = $container.scrollLeft();
        var tmpScrollLeft = lastScrollLeft;
			  lastScrollLeft = sl;

        var isLock = $container.data('infinite-scroll-lock') != null ? $container.data('infinite-scroll-lock') : false;        
        //console.info('Lock=' + isLock + " & waiting=" + waiting);

				if (waiting || isLock) return;			
				
        //console.info(st + ' > ' + tmpScroll);
				if (st > tmpScroll && !isHorizontalScroll) {
					// downscroll code
					if (!moreExists) return;

					var dy = options.innerContainer.height() - st + 20 - $container.height();
					//console.info(dy);
					if (dy < options.thresholdBottom) {
						waiting = true;
						options.onBottom(function(more) {
							if (more === false) {
								moreExists = false;
								if (typeof options.onEnd === 'function') {
									options.onEnd();
								}
							}
							waiting = false;
						});
					}
					options.onScrollStop(750);
				} else if (st != tmpScroll && !isHorizontalScroll) {
				  options.onScrollStop(750);
					// upscroll code
					if (!topMoreExists) return;
          
					if (st < options.thresholdTop) {
						waiting = true;            
						options.onTop(function(more) {
							if (more === false) {
								topMoreExists = false;
								if (typeof options.onStart === 'function') {
									options.onStart();
								}
							}
							waiting = false;
						});
					}
				} else if (sl > tmpScrollLeft && isHorizontalScroll) {
				  // right scroll code
				  if (!moreExists) return;
          var dy = options.innerContainer.prop("scrollWidth") - sl + 26 - $container.width();
				  if (dy < options.thresholdBottom) {
				    waiting = true;
				    options.onRightEnd(function (more) {
				      if (more === false) {
				        moreExists = false;
				        if (typeof options.onEnd === 'function') {
				          options.onEnd();
				        }
				      }
				      waiting = false;
				    });
				  }
				  options.onScrollStop(750);
				} else if (sl != tmpScrollLeft && isHorizontalScroll) {
				  // left scroll code
				  if (!topMoreExists) return;
          if (sl < options.thresholdTop) {
				    waiting = true;
				    options.onLeftEnd(function(more) {
				      if (more === false) {
				        topMoreExists = false;
				        if (typeof options.onStart === 'function') {
				          options.onStart();
				        }
				      }
				      waiting = false;
				    });
          }
          options.onScrollStop(750);
				}
			}

			var onMouseEnter = function(event) {
				event.stopPropagation();
        if (waiting || mouseIn) return;
        
				if(options.innerContainer.height() <  $container.height()) {   
          mouseIn = true;       
					options.onMouseEnterScroll(function() {							
					});
				}
			}

      var onMouseLeave = function(event) {
				event.stopPropagation();       
        if (!mouseIn) return;
        
				if(options.innerContainer.height() <  $container.height()) {   
          mouseIn = false;         
					options.onMouseLeaveScroll(function() {							
					});
				}
			}
						
			$container.data('infinite-scroll', options);
      $container.data('infinite-scroll-lock', false);			
			$container.on('scroll', onScroll);
      if(options.enableScrollOnMouseEnterEvent) {      
			  $container.on('mouseenter', onMouseEnter);
        $container.on('mouseleave', onMouseLeave);
      }
		}
		
		// reinitialize (for when content changes)
		// -----------------------------------------------------------------------------
		if (action === 'reset') {
			var options = $container.data('infinite-scroll');			
			$container.off('scroll');
      if(options.enableScrollOnMouseEnterEvent) {
        $container.off('mouseenter');
        $container.off('mouseleave');
      }
			$container.infiniteScroll(options);     
		}

    //lock scroll event
    if (action === 'lock') {
      $container.data('infinite-scroll-lock', true);
    }

    //lock scroll event
    if (action === 'unlock') {
      $container.data('infinite-scroll-lock', false);
    }
		
		return this;
	};
	
})(jQuery);