/* صفّي عام: أستثني كل السلايدرات المتخصصة (sv2, swiperCoach, swiperCoachV2, swiperMeals, swiperMealsV2, mySwiper)
   لأنها أُهيّأت أعدداً شديداً قبل ذلك — تهيئة مزدوجة على نفس العنصر تسبّب تقطيع الحركة والخشونة */
var swiper = new Swiper(
  ".swiper:not(.sv2):not(.swiperCoach):not(.swiperCoachV2):not(.swiperMeals):not(.swiperMealsV2):not(.mySwiper)", {
  //centeredSlides: true,
  //  loop: true,
  //  freeMode: true,
  grabCursor: true,
  navigation: {
    nextEl: ".swiper-button-next",
    prevEl: ".swiper-button-prev",
  },

  breakpoints: {
    640: {
      slidesPerView: 2,
      spaceBetween: 20,
    },
    768: {
      slidesPerView: 4,
      spaceBetween: 40,
    },
    1024: {
      slidesPerView: 6,
      spaceBetween: 20,
    },
  },
});

var swiperCoach = new Swiper(".swiperCoach", {
  //centeredSlides: true,
  //  loop: true,
  //  freeMode: true,
  grabCursor: true,
  navigation: {
    nextEl: ".swiper-button-next",
    prevEl: ".swiper-button-prev",
  },
  breakpoints: {
    400: {
      slidesPerView: 1,
      spaceBetween: 20,
    },
    640: {
      slidesPerView: 2,
      spaceBetween: 20,
    },
    768: {
      slidesPerView: 3,
      spaceBetween: 30,
    },
    1024: {
      slidesPerView: 4,
      spaceBetween: 50,
    },
  },
});

var swiperCoachV2 = new Swiper(".swiperCoachV2", {
  //centeredSlides: true,
  //  loop: true,
  //  freeMode: true,
  grabCursor: true,
  navigation: {
    nextEl: ".swiper-button-next",
    prevEl: ".swiper-button-prev",
  },
  breakpoints: {
    400: {
      slidesPerView: 1,
      spaceBetween: 20,
    },
    640: {
      slidesPerView: 1,
      spaceBetween: 20,
    },
    768: {
      slidesPerView: 2,
      spaceBetween: 30,
    },
    1024: {
      slidesPerView: 3,
      spaceBetween: 30,
    },
  },
});

var swiperMeals = new Swiper(".swiperMeals", {
  // effect: "cards",
  grabCursor: true,
  spaceBetween: 30,
  loop: true,
  autoplay: true,
  slidesPerView: 1,

  speed: 200,
  navigation: {
    nextEl: ".swiper-button-next",
    prevEl: ".swiper-button-prev",
  },
  pagination: {
    el: ".swiper-pagination",
  },
});

var swiperMealsV2 = new Swiper(".swiperMealsV2", {
  // effect: "cards",
  grabCursor: true,
  spaceBetween: 50,
  loop: true,
  autoplay: true,
  slidesPerView: 1,
  //   centeredSlides: true,
  speed: 200,
  navigation: {
    nextEl: ".swiper-button-next",
    prevEl: ".swiper-button-prev",
  },
  pagination: {
    el: ".swiper-pagination",
  },
});

var swiperV2 = new Swiper(".sv2", {
  //centeredSlides: true,
  //  loop: true,
  grabCursor: true,
  slidesPerView: 1.15, // معاينة بسيطة للبطاقة التالية على الموبايل
  spaceBetween: 16, // فراغ موحّد بين البطاقات بدل التصاقها

  /* حركة أنعم: وأسرع استجابة للسحب وقصور ذاتي انسيابي عند رمي الإصبع */
  speed: 450, // سرعة انتقال ناعمة عند الضغط على الأسهم
  touchRatio: 1.1, // متابعة أوثق لتعبير الإصبع (سحب يتحرك معه بشكل أكثر ملاصقة)
  resistanceRatio: 0.85, // مرونة أكبر في نهاية القائمة بدل توقف عناد
  freeMode: {
    enabled: true,
    sticky: false,
    momentum: true, // قصور ذاتي يكمل الحركة بسلاسة بعد رفع الإصبع
    momentumRatio: 0.9,
    momentumVelocityRatio: 0.9,
    momentumBounceRatio: 1,
    minimumVelocity: 0.02,
  },
  navigation: {
    nextEl: ".swiper-button-next",
    prevEl: ".swiper-button-prev",
  },

  breakpoints: {
    640: {
      slidesPerView: 2,
      spaceBetween: 20,
    },
    1024: {
      slidesPerView: 4,
      spaceBetween: 24,
    },
  },
});
