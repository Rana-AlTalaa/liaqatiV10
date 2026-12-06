# الهوية البصرية ونظام التصميم المعتمد — منصة «لياقتي» (`Liaqati Design System`)

> **المرجع الدائم للمشروع (`liaqatiV10`)**  
> صُمّم هذا الدليل ليكون المصدر الموحّد (Single Source of Truth) لتطبيق هوية بصرية متماسكة وعالية التباين على **كامل المشروع**: الواجهة العامة (`Pages/`)، لوحة تحكم المدير والخبراء (`Areas/Admin/`)، صفحات الحسابات والهوية (`Areas/Identity/`)، والبطاقات المولّدة بـ JavaScript (`wwwroot/jsapi/`).  
> للمعاينة البصرية الحيّة في المتصفح، افتح الملف المرافق: [brand-preview.html](file:///C:/Users/user/Desktop/Folders/liaqatiV10/DOCS/brand-preview.html).

---

## 1. شخصية العلامة التجارية وفلسفة التصميم

- **الشخصية البصرية**: حيوية رياضية متوازنة، ثقة طبية/غذائية، وبساطة عربية عصرية سهلة القراءة.
- **الركائز الثلاث**:
  1. **الوضوح أولاً (Clarity & Contrast)**: تباين لوني لا يقل عن `4.5:1` للنصوص والأزرار (معايير WCAG AA)، وتجنب الألوان الفاتحة فوق خلفيات بيضاء (كما كان يحدث مع `#B9AFF5` أو `#A566C8` في النصوص الدقيقة).
  2. **وحدة المنصة (Cross-Area Consistency)**: توحيد الخطوط، الحواف، الظلال، والأزرار بين الواجهة العامة وصفحات الدخول ولوحة التحكم بدل التشتّت الحالي بين 3 خطوط و8 أنماط ألوان متضاربة.
  3. **الأصالة العربية (`RTL-First`)**: كل المسافات، الأيقونات الاتجاهية، والتخطيطات مصممة بالمنطق الفيزيائي/المنطقي العربي (`inset-inline-start`, `padding-inline`) مع أرقام متوازنة (`tabular-nums`) للأسعار والسعرات وإحصائيات لوحة التحكم.

---

## 2. الشعار وقواعد استخدامه (`Logo Guidelines`)

الشعار الفعلي للمنصة يتكوّن من **الرمز الحركي (شخص يرفع الدمبل في قوس انسيابي)** + **المخطوطة العربية «لياقتي»**، والمحفوظ في:
- [wwwroot/logo.png](file:///C:/Users/user/Desktop/Folders/liaqatiV10/wwwroot/logo.png) (الشعار الكامل بالبنفسجي).
- [wwwroot/Images/footer-logo.png](file:///C:/Users/user/Desktop/Folders/liaqatiV10/wwwroot/Images/footer-logo.png) (الرمز فقط بدرجة لافندر هادئة).
- [Pages/Shared/HeaderLogo.cshtml](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Pages/Shared/HeaderLogo.cshtml) (نسخة SVG ثنائية اللون قابلة للتلوين عبر CSS).

### قواعد الاستخدام
| الخلفية | النسخة المعتمدة | اللون المسموح للشعار |
|---|---|---|
| **خلفية بيضاء أو رمادية فاتحة** (`#FFFFFF`, `#F9FAFB`) | الشعار الكامل (`logo.png` أو SVG) | `--brand-600` (`#8E3AB8`) أو `--brand-500` (`#A566C8`) |
| **خلفية بنفسجية داكنة أو متدرجة** (الهيرو أو اللوحة الجانبية) | النسخة البيضاء النقية (`SVG`) | `#FFFFFF` بنسبة شفافية `100%` |
| **خلفية الفوتر البنفسجي الفاتح** (`--brand-50`) | الشعار الكامل أو الرمز | `--brand-700` (`#7E2FA5`) أو `--brand-deep` (`#632189`) |
| **المساحة الآمنة والحد الأدنى** | هامش حر لا يقل عن `25%` من ارتفاع الرمز حول الشعار | الحد الأدنى للعرض على الويب: `110px` للشعار الكامل، `36px` للرمز منفرداً |

> **ممنوعات الشعار**: لا يُوضع الشعار البنفسجي `#A566C8` فوق خلفية بنفسجية فاتحة، ولا يُمطّ غير تناسبياً، ولا تُغيّر ألوانه إلى ألوان خارج الباليت (مثل الأخضر أو الأحمر).

---

## 3. نظام الألوان الكامل (`Color Palette & Semantic Tokens`)

تم البناء على التوكنز الأولية الموجودة في [brand.css](file:///C:/Users/user/Desktop/Folders/liaqatiV10/wwwroot/css/brand.css) وتوسيعها لتغطي كل احتياجات الواجهة العامة ولوحة الإدارة والمخططات البيانية:

### 3.1 الألوان الأساسية للعلامة (Brand Purple Scale)
| التوكن (`CSS Variable`) | الكود | التباين فوق الأبيض | الاستخدام الدقيق |
|---|---|---|---|
| `--brand-50` | `#F6F1FC` | — | خلفية لطيفة للأقسام، تظليل الصفوف المحددة في الجداول، خلفية الشعار بالصفحات الداخلية |
| `--brand-100` | `#EDE3FA` | — | خلفية البطاقات المميزة، التنبيهات المعلوماتية، وشارات المدة/التصنيف (`--brand-light` سابقاً) |
| `--brand-200` | `#DAC6F5` | — | حدود التركيز الناعمة والخطوط الفاصلة الزخرفية |
| `--brand-300` | `#B9AFF5` | — | اللافندر الناعم (`--brand-soft`): خلفيات زخرفية، شارات غير تفاعلية مع نص `--brand-900` |
| `--brand-400` | `#BE8ADC` | — | درجة التزيين والفوتر (`--brand-footer`): أشرطة خفيفة وعناصر بصرية ثانوية |
| `--brand-500` | `#A566C8` | `3.9:1` | **لون الشعار والهوية الأساسي**: الأيقونات الكبيرة، الحدود النشطة، والتدرجات — **لا يُستخدم للنصوص الصغيرة فوق الأبيض** |
| `--brand-600` | `#8E3AB8` | **`6.1:1` (AA+)** | **الخلفية الرسمية للأزرار الرئيسية**، التبويب النشط، وحالة Checked |
| `--brand-700` | `#7E2FA5` | **`7.4:1` (AAA)** | **النصوص والروابط البنفسجية فوق الأبيض**، وحالة `:hover` للأزرار الرئيسية |
| `--brand-800` | `#632189` | **`9.7:1` (AAA)** | العناوين الرئيسية القوية (`--brand-deep`)، الخلفيات الداكنة للهوية، ونصوص الشارات فوق `--brand-100` |
| `--brand-900` | `#3F1359` | **`14.1:1` (AAA)** | تباين فائق للتدرجات العميقة والنصوص فوق `--brand-300` |

### 3.2 اللون المكمّل الحيوي (`Energy Coral Accent`)
لون الطاقة والحركة الذي يكسر رتابة البنفسجي في نقاط الجذب الرياضية والأسعار المخفّضة:
- `--accent-500: #FF725E` — نقاط القوائم البارزة، خطوط التمييز الرأسية، شارات التخفيضات.
- `--accent-600: #E5533F` — خلفية زر Call-to-Action ثانوي دافئ أو شارات التحديات.
- `--accent-100: #FFEAE6` — خلفية ناعمة لشارات الخصم أو التنبيهات الحماسية (مع نص `#A92B1B`).

### 3.3 الألوان الدلالية (`Semantic & Data Colors`)
| الحالة | اللون الأساسي | الخلفية الفاتحة (`*-soft`) | لون النص فوق الخلفية الفاتحة | الاستخدام |
|---|---|---|---|---|
| **نجاح / مكتمل (`--success`)** | `#1F9D6B` | `#E8F6EF` | `#146B49` | إتمام الطلب، تمت الإضافة للسلة، الحساب موثّق |
| **تحذير / قيد الانتظار (`--warning`)** | `#E8A33D` | `#FDF3E3` | `#8A5A12` | بانتظار الرد، تنبيهات الصلاحية، طلب قيد المعالجة |
| **خطر / خطأ / سعر بارز (`--danger`)** | `#D64545` | `#FDECEA` | `#A92323` | حذف، أخطاء التحقق، الحساب المعطّل |
| **معلومات (`--info`)** | `#3B82F6` | `#EFF6FF` | `#1D4ED8` | إرشادات، عدد المشاهدات، إشعارات معلوماتية |
| **تقييم النجوم (`--rating`)** | `#F5B301` | `#FEF9E7` | `#8A6500` | النجوم الممتلئة (والنجوم الفارغة `#E3DDF1`) |

### 3.4 الرماديات والأسطح (`Neutrals & Surfaces`)
تُنهي الفوضى الحالية بين `#f9f9f9` و`#f5f6f1` و`#f5f7fb` و`#F2EEFB`:
- `--gray-950: #0F172A` (العناوين الداكنة جداً)
- `--gray-900: #111827` (النص الأساسي والعناوين)
- `--gray-700: #374151` (نصوص الفقرات والـ Labels)
- `--gray-500: #6B7280` (النصوص الثانوية والتلميحات)
- `--gray-300: #CBD5E1` (حدود الحقول عند المرور، والأيقونات المعطّلة)
- `--gray-200: #E5E7EB` (حدود البطاقات والجداول والفواصل)
- `--gray-100: #F3F4F6` (فواصل الجداول والخلفيات المحايدة)
- `--gray-50: #F9FAFB` (أرضية الصفحات الداخلية والحقول المعطّلة)
- `--surface-card: #FFFFFF` (خلفية البطاقات والـ Modals)
- `--surface-auth: #F2EEFB` (خلفية صفحات المصادقة)
- `--surface-admin: #F6F5FA` (خلفية لوحة التحكم بلمسة لافندر شبه محايدة)

### 3.5 التدرجات المعتمدة (`Brand Gradients`)
- **تدرج الهوية الرئيسي**: `linear-gradient(135deg, #632189 0%, #8E3AB8 55%, #A566C8 100%)`
- **تدرج لوحة الإدارة والهيدر**: `linear-gradient(120deg, #5E2184 0%, #8E3AB8 60%, #A566C8 100%)`
- **تدرج الأقسام الفاتحة (مثل قسم التطبيق)**: `linear-gradient(180deg, #F6F1FC 0%, #EDE3FA 100%)`
- **تدرج الفوتر**: خلفية `rgba(190, 138, 220, 0.14)` مع حد علوي `1px solid #DAC6F5`.

### 3.6 خريطة توحيد الألوان القديمة المتضاربة
عند تطبيق الهوية على الملفات القديمة، تُستبدل الألوان الشاذة التالية فوراً:
| اللون القديم ومكانه | البديل المعتمد في الهوية |
|---|---|
| `#a864c8` في `User/css/index.css` و`landing.css` | `--brand-600` (`#8E3AB8`) للأزرار / `--brand-500` (`#A566C8`) للزخرفة |
| `#9d3fd4` في `User/css/index.css` | `--brand-700` (`#7E2FA5`) |
| `#FB0000` و`#e63950` في `tabs.css` و`index.css` | `--danger` (`#D64545`) أو `--brand-800` (`#632189`) للأسعار غير المخفضة |
| `#4287f5` في `styleICart.css` و`rgba(66,150,203,0.88)` في `Filter.css` | `--brand-700` (`#7E2FA5`) أو خلفية تعتيم `rgba(17, 24, 39, 0.55)` |
| `#205e61` في مؤشرات الكاروسيل و`#1E6F5C` في `tabs.css` | `--brand-600` (`#8E3AB8`) و`--success` (`#1F9D6B`) |
| `#EF8D44` في `Consulting.css` | `--accent-500` (`#FF725E`) أو `--warning` (`#E8A33D`) |

---

## 4. نظام الخطوط والطباعة (`Typography`)

حالياً تتوزع الصفحات بين `Tajawal` (الرئيسية والهوية) و`Almarai` (المنتجات والسلة والاستشارات) و`Cairo` (الفلاتر ولوحة التحكم).
**القرار المعتمد**: توحيد **كامل المنصة** على عائلة خط واحدة عالية القراءة باللغة العربية: **`Tajawal`** (مع `Cairo` و`sans-serif` كبديل احتياطي فقط)، وتضمينه صراحةً في `<head>` داخل كل من [Pages/Shared/\_Layout.cshtml](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Pages/Shared/_Layout.cshtml) و[Areas/Admin/Pages/Shared/\_Layout.cshtml](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Areas/Admin/Pages/Shared/_Layout.cshtml):

```html
<link rel="preconnect" href="https://fonts.googleapis.com" />
<link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
<link href="https://fonts.googleapis.com/css2?family=Tajawal:wght@400;500;700;800&display=swap" rel="stylesheet" />
```

### سلم الأحجام والأوزان (`Type Scale`)
| المستوى | المتغيّر | الحجم | الوزن | ارتفاع السطر | الاستخدام |
|---|---|---|---|---|---|
| **Hero Title** | `--text-hero` | `clamp(2rem, 4.2vw, 3.25rem)` | `800` | `1.25` | العناوين الرئيسية في الهيرو فقط |
| **H1 (عنوان الصفحة)** | `--text-3xl` | `clamp(1.5rem, 2.5vw, 2.1rem)` | `800` | `1.35` | عنوان كل صفحة داخلية أو قسم رئيسي |
| **H2 (عنوان فرعي)** | `--text-2xl` | `clamp(1.25rem, 1.8vw, 1.55rem)` | `700` | `1.4` | عناوين الأقسام والبطاقات الكبيرة |
| **H3 (عنوان بطاقة)** | `--text-lg` | `1.125rem` (`18px`) | `700` | `1.45` | عناوين البطاقات والجداول والمودالات |
| **Body (النص الأساسي)** | `--text-base` | `0.95rem`–`1rem` (`15–16px`) | `400` / `500` | `1.75` | الفقرات، تفاصيل البرامج، والوصفات |
| **UI / Label** | `--text-sm` | `0.875rem` (`14px`) | `700` | `1.5` | تسميات الحقول، الأزرار، وروابط القائمة |
| **Caption / Badge** | `--text-xs` | `0.75rem` (`12px`) | `700` | `1.4` | الشارات، التواريخ، رسائل التحقق |

- **الأرقام والأسعار والعدادات**: تطبيق `font-variant-numeric: tabular-nums;` على الأسعار، عدادات لوحة التحكم، السعرات الحرارية، والترقيم حتى لا تتحرك الأعمدة أفقياً.

---

## 5. المسافات، الحواف، والظلال (`Spacing, Radius & Elevation`)

### 5.1 مقياس المسافات (`4px / 8px Base Grid`)
- `--space-1: 4px`, `--space-2: 8px`, `--space-3: 12px`, `--space-4: 16px`, `--space-5: 20px`, `--space-6: 24px`, `--space-8: 32px`, `--space-10: 40px`, `--space-12: 48px`, `--space-16: 64px`.
- تباعد البطاقات في الشبكات: `gap: 20px` (موبايل) و`24px` (ديسكتوب).
- تباعد الأقسام في الصفحات: `padding-block: 48px` إلى `64px` (متسق مع هدف `spacing-tighten.css`).

### 5.2 توحيد الحواف (`Border Radius`)
تُلغى القيم المتضاربة (`4px`, `5px`, `7px`, `14px`, `15px`, `20px`, `40px`) وتُوحّد في 4 درجات فقط:
- `--radius-sm: 8px`: التنبيهات الصغيرة، الصفوف الداخلية، أزرار الجدول، والشارات المربعة.
- `--radius-md: 12px`: **البطاقات القياسية، الحقول المستطيلة، والجداول** (متطابق مع `--radius` في `brand.css`).
- `--radius-lg: 18px`: بطاقات الكتالوج المميزة، الصور البطولية، والـ Modals.
- `--radius-pill: 999px`: **الأزرار الرئيسية، حقول البحث الدائرية، والشارات (Badges)**.

### 5.3 الظلال (`Elevation`)
- `--shadow-sm: 0 2px 8px rgba(99, 33, 137, 0.06);` — لحقول الفلاتر والقوائم الصغيرة.
- `--shadow-card: 0 6px 20px rgba(99, 33, 137, 0.08);` — للبطاقات القياسية.
- `--shadow-card-hover: 0 14px 32px rgba(99, 33, 137, 0.14);` — عند التمرير على البطاقات التفاعلية.
- `--shadow-btn: 0 4px 14px rgba(142, 58, 184, 0.28);` — للأزرار الرئيسية.
- `--shadow-focus: 0 0 0 3px rgba(165, 102, 200, 0.24);` — حلقة التركيز الموحّدة للوصول (`:focus-visible`).

---

## 6. الأيقونات ومعالجة الوسائط (`Iconography & Media`)

- **المكتبة القياسية**: اعتماد **Bootstrap Icons (`bi-*`)** كمكتبة رئيسية موحّدة في كل الموقع، مع السماح بأيقونات **Boxicons (`bx-*`)** أو **Feather** فقط داخل القوالب التي تعتمدها حالياً حتى استبدالها تدريجياً.
- **نسب الصور القياسية (`aspect-ratio`)**:
  - صور المنتجات والتمارين والوصفات في البطاقات: `aspect-ratio: 4 / 3` مع `object-fit: cover`.
  - صور المقالات: `aspect-ratio: 16 / 10`.
  - صور الخبراء والمستخدمين: `1 / 1` دائرية (`border-radius: 50%`) بإطار `2px solid var(--brand-100)`.
  - الصورة البديلة عند الغياب: `/Images/default.png` بوضع `object-fit: cover` وخلفية `--brand-50`.

---

## 7. مكتبة المكوّنات المعيارية (`UI Components Spec`)

### 7.1 الأزرار (`.btn-brand*`)
- **الرئيسي (`.btn-brand`)**: خلفية `--brand-600`، نص `#FFFFFF`، حافة `--radius-pill`، ارتفاع `46px` (أو `38px` لـ `.btn-brand--sm` و`52px` لـ `.btn-brand--lg`)، ظل `--shadow-btn`، وعند Hover يصبح `--brand-700`.
- **المحدّد (`.btn-brand-outline`)**: خلفية `#FFFFFF`، حدود `1.5px solid var(--brand-600)`، نص `--brand-700`؛ عند Hover خلفية `--brand-50`.
- **الناعم (`.btn-brand-soft`)**: خلفية `--brand-100`، نص `--brand-800`؛ مثالي لإجراءات لوحة التحكم السريعة وشارات الفلترة.
- **الحماسي (`.btn-brand-accent`)**: خلفية `--accent-600` (`#E5533F`) أو `--accent-500`، نص `#FFFFFF`؛ لدعوات الاشتراك والتخفيضات.
- **الخطر (`.btn-brand-danger`)**: خلفية `--danger`، نص `#FFFFFF`.

### 7.2 الحقول والنماذج (`.form-brand`)
- ارتفاع الحقول القياسي: `48px–50px`، حدود `1px solid var(--gray-200)`، خلفية `#FFFFFF`.
- نوع الحواف: `--radius-pill` في صفحات الدخول والبحث السريع، و`--radius-md` (`12px`) في نماذج لوحة التحكم متعددة الحقول.
- عند التركيز (`:focus`): حدود `--brand-500` + `--shadow-focus`.
- عند الخطأ (`.is-invalid` / `.input-validation-error`): حدود `--danger` مع رسالة بحجم `0.78rem` ولون `--danger`.

### 7.3 البطاقات الموحدة (`.card-brand`)
توحيد بطاقات المنتجات والبرامج والوصفات والمقالات (سواء في Razor Pages أو المولّدة عبر `wwwroot/jsapi/`) على هيكل واحد:
1. **غلاف الصورة**: `aspect-ratio: 4 / 3`، شارة علوية اختيارية (التصنيف أو الخصم)، وزر المفضلة الدائري `40×40px` في الزاوية العلوية (`inset-inline-end: 12px`).
2. **جسم البطاقة (`padding: 16px`)**:
   - شارة فرعية (اسم التصنيف أو المدة أو السعرات) بخلفية `--brand-50` ونص `--brand-700`.
   - عنوان من سطر أو سطرين (`--gray-900`, `font-weight: 700`).
   - نجوم التقييم (`--rating` + `--gray-300`).
3. **ذيل البطاقة**: السعر بخط `800` (`--brand-800` أو `--accent-600` عند الخصم) + زر الإجراء الدائري/الكبسولي.

### 7.4 شريط التنقل والفوتر
- **شريط التنقل (`DesktopNav` & `MobileNav`)**:
  - خلفية بيضاء نصف شفافة مع ضبابية `rgba(255, 255, 255, 0.92)` + `backdrop-filter: blur(12px)` وحد سفلي `1px solid var(--gray-200)`.
  - نص الروابط `--gray-700`، والرابط النشط بلون `--brand-700` ومؤشر سفلي `3px solid var(--brand-600)`.
  - زر الدخول/الإجراء على شكل `.btn-brand` بالكامل (`border-radius: 999px`).
  - القائمة المنسدلة للحساب بعرض `230px`، حواف `--radius-md`، وظل `--shadow-card`.
- **الفوتر (`Footer`)**:
  - خلفية `--brand-50` (`#F6F1FC`) مع شريط سفلي للحقوق بخط `--gray-700` وحد علوي `--brand-200` وتحديث سنة الحقوق ديناميكياً (`@DateTime.Now.Year`).

### 7.5 لوحة التحكم والجداول (`Areas/Admin/`)
- **الخط والخلفية**: التحوّل من `Cairo` و`#f5f6f1` إلى `Tajawal` وخلفية `--surface-admin` (`#F6F5FA`).
- **البطاقات الإحصائية (KPI Cards)**: خلفية بيضاء، حد `1px solid var(--gray-200)`، حافة `--radius-md` (`12px`)، شريط لوني جانبي أو خلفية أيقونة خفيفة من التوكنز الدلالية (`--brand-50`, `--success-soft`, `--warning-soft`, `--info-soft`).
- **الجداول (`Tables.css`)**:
  - رأس الجدول بتدرج الهوية المعتمد (`linear-gradient(120deg, #632189, #8E3AB8)`), نص أبيض، وحواف علوية `12px`.
  - أزرار الإجراءات: تعديل (`.btn-brand-outline`)، تفاصيل (خلفية `--success-soft` ونص `--success-text`)، حذف (خلفية `--danger-soft` ونص `--danger-text`).
  - الصف المحدد (`.is-selected`): خلفية `--brand-50`.
- **الرسوم البيانية (`ApexCharts`)**: ترتيب الألوان القياسي للسلاسل: `['#8E3AB8', '#FF725E', '#1F9D6B', '#E8A33D', '#3B82F6']`.

---

## 8. ملف التوكنز الكامل الجاهز للتطبيق (`brand.css` Master Tokens)

عند البدء بمرحلة تطبيق الهوية على المشروع، يُحدّث [wwwroot/css/brand.css](file:///C:/Users/user/Desktop/Folders/liaqatiV10/wwwroot/css/brand.css) ليشمل التوكنز الموسّعة + Aliases للتوافق العكسي مع `User/css/index.css`:

```css
:root {
  /* === Brand Purple Scale === */
  --brand-50:  #F6F1FC;
  --brand-100: #EDE3FA;
  --brand-200: #DAC6F5;
  --brand-300: #B9AFF5;
  --brand-400: #BE8ADC;
  --brand-500: #A566C8;
  --brand-600: #8E3AB8;
  --brand-700: #7E2FA5;
  --brand-800: #632189;
  --brand-900: #3F1359;

  /* === Aliases (للتوافق مع identity.css و User/css/index.css) === */
  --brand-footer:  var(--brand-400);
  --brand-soft:    var(--brand-300);
  --brand-light:   var(--brand-100);
  --brand-deep:    var(--brand-800);
  --primary-color: var(--brand-600);
  --secondary-color: var(--brand-500);
  --primary-soft:  var(--brand-300);
  --primary-light: var(--brand-100);
  --primary-footer: var(--brand-400);
  --primary-dark:  var(--brand-700);

  /* === Energy Coral Accent === */
  --accent:        #FF725E;
  --accent-500:    #FF725E;
  --accent-600:    #E5533F;
  --accent-100:    #FFEAE6;
  --accent-orange: var(--accent-500);

  /* === Semantic Colors === */
  --success:       #1F9D6B;
  --success-soft:  #E8F6EF;
  --success-text:  #146B49;
  --warning:       #E8A33D;
  --warning-soft:  #FDF3E3;
  --warning-text:  #8A5A12;
  --danger:        #D64545;
  --danger-soft:   #FDECEA;
  --danger-text:   #A92323;
  --info:          #3B82F6;
  --info-soft:     #EFF6FF;
  --info-text:     #1D4ED8;
  --rating:        #F5B301;

  /* === Neutrals & Surfaces === */
  --gray-950: #0F172A;
  --gray-900: #111827;
  --gray-700: #374151;
  --gray-500: #6B7280;
  --gray-300: #CBD5E1;
  --gray-200: #E5E7EB;
  --gray-100: #F3F4F6;
  --gray-50:  #F9FAFB;
  --surface-card:  #FFFFFF;
  --surface-auth:  #F2EEFB;
  --surface-admin: #F6F5FA;

  /* === Shape, Spacing & Elevation === */
  --radius-sm:   8px;
  --radius:      12px;
  --radius-md:   12px;
  --radius-lg:   18px;
  --radius-pill: 999px;

  --shadow-sm:         0 2px 8px rgba(99, 33, 137, 0.06);
  --shadow-card:       0 6px 20px rgba(99, 33, 137, 0.08);
  --shadow-card-hover: 0 14px 32px rgba(99, 33, 137, 0.14);
  --shadow-btn:        0 4px 14px rgba(142, 58, 184, 0.28);
  --shadow-focus:      0 0 0 3px rgba(165, 102, 200, 0.24);

  /* === Typography === */
  --font: "Tajawal", "Cairo", sans-serif;
  --leading: 1.75;
  --leading-heading: 1.35;
}
```

---

## 9. خطة التطبيق التدريجي على المشروع (`Rollout Checklist`)

عندما تقرر البدء بتطبيق هذه الهوية على المشروع بالكامل، يُنفَّذ التطبيق بالترتيب التالي لضمان عدم تعارض الأنماط:

1. **الأساس المشترك (`wwwroot/css/brand.css` + قوالب `_Layout`)**:
   - تحديث `brand.css` بالتوكنز الكاملة وكلاسات `.btn-brand*` و`.card-brand` و`.badge-brand*`.
   - ربط خط `Tajawal` و`brand.css` صراحةً في `<head>` داخل [Pages/Shared/\_Layout.cshtml](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Pages/Shared/_Layout.cshtml) و[Areas/Admin/Pages/Shared/\_Layout.cshtml](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Areas/Admin/Pages/Shared/_Layout.cshtml).
2. **تنظيف واجهة المستخدم العامة (`wwwroot/User/css/*` & `wwwroot/css/landing.css`)**:
   - حذف تعريف `:root` المكرّر في `User/css/index.css` والاعتماد على `brand.css`.
   - إزالة قواعد `* { font-family: Almarai; }` و`Cairo !important` من `Products.css`, `Consulting.css`, `Favaretes.css`, `tabs.css`, `styleICart.css`, `Filter.css`.
   - توحيد `DesktopNav.cshtml`, `MobileNav.cshtml` (إظهار لوحة التحكم للخبير أيضاً)، و`Footer.cshtml` (تحديث سنة الحقوق وتوحيد الروابط).
3. **توحيد البطاقات المولّدة بالـ JavaScript (`wwwroot/jsapi/*`)**:
   - توحيد قوالب HTML داخل `ProductsModelApp.js`, `ProgramModelApp.js`, `MealPlanModelApp.js`, `HealthyRecipeModelApp.js`, `UserModelApp.js`, و`Pagination.js` لاستخدام كلاسات `.card-brand` و`.ex-card` و`.page-link` الموحدة.
4. **توحيد لوحة تحكم الإدارة والخبراء (`Areas/Admin/`)**:
   - تحديث `wwwroot/assets/css/Tables.css` و`Dashboard/Index.cshtml` لاستخدام متغيرات `brand.css`، خط `Tajawal`، وألوان `ApexCharts` الخماسية المعتمدة.
