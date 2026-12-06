$(".toggle-nav").click(function () {
    $('.nav-menu').css("left", "0px");
});
$(".mobile-back").click(function () {
    $('.nav-menu').css("left", "-410px");
});


var savedWrapper = localStorage.getItem("page-wrapper");
var savedBodyWrapper = localStorage.getItem("page-body-wrapper");
$(".page-wrapper").attr("class", "page-wrapper " + (savedWrapper || "compact-wrapper"));
$(".page-body-wrapper").attr("class", "page-body-wrapper " + (savedBodyWrapper || "sidebar-icon"));

// left sidebar and horizotal menu
function initSidebarAccordion() {
    if (jQuery('#pageWrapper').data('accordion-init')) return;
    jQuery('#pageWrapper').data('accordion-init', true);

    const setupAccordionGroup = (titleSelector, contentSelector) => {
        jQuery(titleSelector).append('<div class="according-menu"><i class="bi bi-chevron-left"></i></div>');
        jQuery(titleSelector).click(function () {
            jQuery(titleSelector).removeClass('active');
            jQuery(titleSelector).find('div').replaceWith('<div class="according-menu"><i class="bi bi-chevron-left"></i></div>');
            jQuery(contentSelector).slideUp('normal');
            if (jQuery(this).next().is(':hidden') === true) {
                jQuery(this).addClass('active');
                jQuery(this).find('div').replaceWith('<div class="according-menu"><i class="bi bi-chevron-down"></i></div>');
                jQuery(this).next().slideDown('normal');
            } else {
                jQuery(this).find('div').replaceWith('<div class="according-menu"><i class="bi bi-chevron-left"></i></div>');
            }
        });
        jQuery(contentSelector).hide();
    };

    setupAccordionGroup('.submenu-title', '.submenu-content');
    setupAccordionGroup('.menu-title', '.menu-content');
}

if ($('#pageWrapper').hasClass('compact-wrapper')) {
    initSidebarAccordion();
} else if ($('#pageWrapper').hasClass('horizontal-wrapper')) {
    var contentwidth = Number(jQuery(window).width()) || 0;
    if (contentwidth < 992) {
        $('#pageWrapper').removeClass('horizontal-wrapper').addClass('compact-wrapper');
        $('.page-body-wrapper').removeClass('horizontal-menu').addClass('sidebar-icon');
        initSidebarAccordion();
    }
}

// toggle sidebar
var $nav = $('.main-nav');
var $header = $('.page-main-header');
var $toggle_nav_top = $('#sidebar-toggle');

$(window).on('resize', function () {
    $nav = $('.main-nav');
    $header = $('.page-main-header');
    $toggle_nav_top = $('#sidebar-toggle');
});

var $body_part_side = $('.body-part');
$body_part_side.on('click', function () {
    $toggle_nav_top.attr('checked', false);
    $nav.addClass('close_icon');
    $header.addClass('close_icon');
});

$toggle_nav_top.on('click', function () {
    $nav = $('.main-nav');
    $header = $('.page-main-header');
    $nav.toggleClass('close_icon');
    $header.toggleClass('close_icon');
});
// document sidebar
$('.mobile-sidebar').click(function () {
    $('.document').toggleClass('close')
});

// $(".mobile-sidebar").click(function(){
//   $("p").toggleClass("main");
// });

//    responsive sidebar
var $window = $(window);
var widthwindow = $window.width();
(function ($) {
    "use strict";
    if (widthwindow + 17 <= 993) {
        $toggle_nav_top.attr('checked', false);
        $nav.addClass("close_icon");
        $header.addClass("close_icon");
    }
})(jQuery);
$(window).resize(function () {
    var widthwindaw = $window.width();
    if (widthwindaw + 17 <= 991) {
        $toggle_nav_top.attr('checked', false);
        $nav.addClass("close_icon");
        $header.addClass("close_icon");
    } else {
        $toggle_nav_top.attr('checked', true);
        $nav.removeClass("close_icon");
        $header.removeClass("close_icon");
    }
});

// horizontal arrowss
var view = $("#mainnav");
var move = "500px";
var leftsideLimit = -500

// var Windowwidth = jQuery(window).width();
// get wrapper width
var getMenuWrapperSize = function () {
    return $('.sidebar-wrapper').innerWidth();
}
var menuWrapperSize = getMenuWrapperSize();

if ((menuWrapperSize) >= '1660') {
    var sliderLimit = -3000

} else if ((menuWrapperSize) >= '1440') {
    var sliderLimit = -3600
} else {
    var sliderLimit = -4200
}

$("#left-arrow").addClass("disabled");
$("#right-arrow").click(function () {
    var currentPosition = parseInt(view.css("marginLeft"));
    if (currentPosition >= sliderLimit) {
        $("#left-arrow").removeClass("disabled");
        view.stop(false, true).animate({
            marginLeft: "-=" + move
        }, {
            duration: 400
        })
        if (currentPosition == sliderLimit) {
            $(this).addClass("disabled");
            console.log("sliderLimit", sliderLimit);
        }
    }
});

$("#left-arrow").click(function () {
    var currentPosition = parseInt(view.css("marginLeft"));
    if (currentPosition < 0) {
        view.stop(false, true).animate({
            marginLeft: "+=" + move
        }, {
            duration: 400
        })
        $("#right-arrow").removeClass("disabled");
        $("#left-arrow").removeClass("disabled");
        if (currentPosition >= leftsideLimit) {
            $(this).addClass("disabled");
        }
    }

});

// page active
$(".main-navbar").find("a").removeClass("active");
$(".main-navbar").find("li").removeClass("active");

var current = window.location.pathname
$(".main-navbar ul>li a").filter(function () {

    var link = $(this).attr("href");
    if (link) {
        if (current.indexOf(link) != -1) {
            $(this).parents().children('a').addClass('active');
            $(this).parents().parents().children('ul').css('display', 'block');
            $(this).addClass('active');
            $(this).parent().parent().parent().children('a').find('div').replaceWith('<div class="according-menu"><i class="bi bi-chevron-down"></i></div>');
            $(this).parent().parent().parent().parent().parent().children('a').find('div').replaceWith('<div class="according-menu"><i class="bi bi-chevron-down"></i></div>');
            return false;
        }
    }
});

