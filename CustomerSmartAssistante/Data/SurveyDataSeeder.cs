using CustomerSmartAssistante.Models.DbContext;
using CustomerSmartAssistante.Models.Survey;

namespace CustomerSmartAssistante.Data
{
    public static class SurveyDataSeeder
    {
        public static async Task SeedSurveyDataAsync(IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<UserDbContext>();

                if (!context.Products.Any())
                {
                    await SeedProducts(context);
                    await SeedQuestions(context);
                }
            }
        }

        private static async Task SeedProducts(UserDbContext context)
        {
            var products = new[]
            {
                new Product { Code = "P01", NameArabic = "حساب جاري عادي" },
                new Product { Code = "P02", NameArabic = "حساب سوبر كاش" },
                new Product { Code = "P03", NameArabic = "حساب المرتب" },
                new Product { Code = "P04", NameArabic = "حساب المعاش" },
                new Product { Code = "P05", NameArabic = "حساب أصحاب الأنشطة" },
                new Product { Code = "P06", NameArabic = "حساب توفير عادي" },
                new Product { Code = "P07", NameArabic = "توفير بعائد شهري" },
                new Product { Code = "P08", NameArabic = "توفير بعائد ربع سنوي" },
                new Product { Code = "P09", NameArabic = "توفير الشباب" },
                new Product { Code = "P10", NameArabic = "حساب عملات" },
                new Product { Code = "P11", NameArabic = "حساب شباب" },
                new Product { Code = "P12", NameArabic = "حسابات إسلامية" },
                new Product { Code = "P13", NameArabic = "كبار العملاء" },
                new Product { Code = "P14", NameArabic = "شهادات الادخار" },
                new Product { Code = "P15", NameArabic = "شهادة القمة" },
                new Product { Code = "P16", NameArabic = "شهادة ابن مصر" },
                new Product { Code = "P17", NameArabic = "شهادات بعائد ثابت" },
                new Product { Code = "P18", NameArabic = "شهادات بعائد متغير" },
                new Product { Code = "P19", NameArabic = "شهادات ثلاثية" },
                new Product { Code = "P20", NameArabic = "ودائع قصيرة" },
                new Product { Code = "P21", NameArabic = "ودائع طويلة" }
            };

            context.Products.AddRange(products);
            await context.SaveChangesAsync();
        }

        private static async Task SeedQuestions(UserDbContext context)
        {
            // Question 1: العمر
            await CreateQuestion(context, 1, "كام سنك؟", new[]
            {
                ("أقل من 21 سنة", new[] { ("P09", 10), ("P11", 10), ("P06", 3) }),
                ("من 21 لـ 30 سنة", new[] { ("P09", 8), ("P11", 8), ("P06", 5) }),
                ("من 30 لـ 45 سنة", new[] { ("P03", 6), ("P14", 5), ("P01", 4) }),
                ("من 45 لـ 60 سنة", new[] { ("P03", 8), ("P17", 7), ("P14", 6) }),
                ("فوق 60 سنة", new[] { ("P04", 10), ("P17", 8), ("P07", 7) })
            });

            // Question 2: الوضع الوظيفي
            await CreateQuestion(context, 2, "إيه وضعك الوظيفي؟", new[]
            {
                ("موظف حكومة", new[] { ("P03", 10), ("P14", 6), ("P17", 6), ("P07", 5), ("P19", 5) }),
                ("موظف قطاع خاص", new[] { ("P03", 10), ("P02", 6), ("P14", 5), ("P06", 5), ("P17", 5) }),
                ("صاحب عمل / نشاط تجاري", new[] { ("P05", 10), ("P01", 7), ("P02", 7), ("P21", 5), ("P13", 5), ("P15", 5) }),
                ("صاحب مهنة حرة", new[] { ("P05", 8), ("P01", 7), ("P02", 6), ("P13", 5), ("P14", 5) }),
                ("طالب", new[] { ("P09", 10), ("P11", 10), ("P06", 6) }),
                ("متقاعد / على المعاش", new[] { ("P04", 10), ("P17", 8), ("P07", 7), ("P14", 6), ("P13", 5), ("P20", 5) }),
                ("لا يعمل حالياً", new[] { ("P06", 6), ("P09", 5), ("P11", 5), ("P12", 3) })
            });

            // Question 3: الدخل الشهري
            await CreateQuestion(context, 3, "إيه متوسط دخلك الشهري؟", new[]
            {
                ("أقل من 3000 جنيه", new[] { ("P06", 8), ("P09", 7), ("P11", 7), ("P12", 4) }),
                ("من 3000 لـ 5000 جنيه", new[] { ("P06", 9), ("P03", 6), ("P02", 5), ("P01", 4) }),
                ("من 5000 لـ 10000 جنيه", new[] { ("P03", 9), ("P02", 7), ("P06", 6), ("P14", 5) }),
                ("من 10000 لـ 20000 جنيه", new[] { ("P03", 10), ("P02", 8), ("P14", 7), ("P15", 6) }),
                ("أكثر من 20000 جنيه", new[] { ("P13", 10), ("P02", 9), ("P15", 8), ("P21", 7), ("P20", 6) })
            });

            // Question 4: الأسرة
            await CreateQuestion(context, 4, "كم عدد أفراد أسرتك؟", new[]
            {
                ("عازب / عزباء", new[] { ("P09", 9), ("P11", 9), ("P06", 5), ("P01", 3) }),
                ("متزوج بدون أطفال", new[] { ("P03", 8), ("P06", 7), ("P14", 6), ("P02", 5) }),
                ("متزوج مع 1-2 أطفال", new[] { ("P03", 9), ("P06", 8), ("P14", 7), ("P07", 6) }),
                ("متزوج مع 3+ أطفال", new[] { ("P03", 10), ("P06", 9), ("P14", 8), ("P07", 7), ("P17", 6) })
            });

            // Question 5: الادخار
            await CreateQuestion(context, 5, "هل تحب توفير أموالك؟", new[]
            {
                ("أوي كويس لأني بخطط للمستقبل", new[] { ("P14", 10), ("P07", 9), ("P17", 8), ("P20", 7), ("P21", 6) }),
                ("نعم بس أحياناً", new[] { ("P14", 7), ("P06", 7), ("P07", 6), ("P03", 5) }),
                ("أفضل أصرف أموالي", new[] { ("P02", 8), ("P01", 6), ("P09", 5), ("P11", 4) }),
                ("ما أفكرش في الموضوع", new[] { ("P06", 6), ("P01", 5), ("P12", 4) })
            });

            // Question 6: الاستثمار
            await CreateQuestion(context, 6, "هل تهتم بالاستثمار؟", new[]
            {
                ("نعم جداً وأحب المخاطرة", new[] { ("P18", 10), ("P19", 9), ("P21", 8), ("P10", 8) }),
                ("نعم بس بشكل آمن", new[] { ("P17", 9), ("P14", 8), ("P20", 7), ("P07", 6) }),
                ("ربما لكن ما أعرفش كويس", new[] { ("P14", 8), ("P17", 7), ("P06", 6), ("P01", 4) }),
                ("لا أفضل الحفاظ على أموالي", new[] { ("P06", 9), ("P12", 7), ("P01", 5) })
            });

            // Question 7: التكنولوجيا
            await CreateQuestion(context, 7, "هل تستخدم التطبيقات والإنترنت بانتظام؟", new[]
            {
                ("نعم جداً كل شيء أون لاين", new[] { ("P02", 10), ("P09", 8), ("P11", 8), ("P01", 6) }),
                ("نعم لكن أفضل الفروع", new[] { ("P03", 8), ("P06", 7), ("P01", 6), ("P02", 5) }),
                ("أحياناً فقط", new[] { ("P03", 7), ("P06", 7), ("P01", 6), ("P12", 4) }),
                ("لا أفضل التعامل المباشر", new[] { ("P03", 6), ("P06", 6), ("P12", 6), ("P14", 4) })
            });

            // Question 8: العملات الأجنبية
            await CreateQuestion(context, 8, "هل تتعامل مع عملات أجنبية؟", new[]
            {
                ("نعم بانتظام", new[] { ("P10", 10), ("P02", 7), ("P01", 5) }),
                ("أحياناً", new[] { ("P10", 7), ("P01", 6), ("P03", 5) }),
                ("لا لكن قد أحتاجها في المستقبل", new[] { ("P01", 7), ("P03", 6), ("P10", 4) }),
                ("لا على الإطلاق", new[] { ("P03", 7), ("P06", 6), ("P14", 5) })
            });

            // Question 9: الرغبات المالية
            await CreateQuestion(context, 9, "ما أهم شيء تبحث عنه في الحساب البنكي؟", new[]
            {
                ("عائد / فائدة عالية", new[] { ("P17", 10), ("P14", 9), ("P07", 8), ("P20", 7) }),
                ("سهولة التحويل والدفع", new[] { ("P02", 10), ("P01", 9), ("P03", 7) }),
                ("الأمان والثقة", new[] { ("P06", 10), ("P12", 8), ("P14", 7), ("P03", 5) }),
                ("خدمات متنوعة وشاملة", new[] { ("P13", 10), ("P02", 8), ("P15", 8), ("P03", 6) }),
                ("تخفيفات ورسوم منخفضة", new[] { ("P02", 9), ("P01", 8), ("P06", 6), ("P09", 5) })
            });

            // Question 10: المرحلة العمرية المتقدمة
            await CreateQuestion(context, 10, "إذا كنت في مرحلة متقدمة من العمر ما احتياجاتك؟", new[]
            {
                ("معاش منتظم وآمن", new[] { ("P04", 10), ("P17", 9), ("P07", 8), ("P20", 7) }),
                ("عائد شهري منتظم", new[] { ("P07", 10), ("P17", 9), ("P14", 8), ("P06", 6) }),
                ("حفظ الأموال للورثة", new[] { ("P14", 9), ("P17", 8), ("P20", 8), ("P21", 7) }),
                ("عدم التعقيد وسهولة الاستخدام", new[] { ("P06", 8), ("P03", 7), ("P12", 7), ("P04", 6) })
            });

            // Question 11: المرونة المالية
            await CreateQuestion(context, 11, "هل تحتاج لمرونة في سحب أموالك؟", new[]
            {
                ("نعم أحتاج سحب سريع وسهل", new[] { ("P02", 10), ("P01", 9), ("P06", 7) }),
                ("نعم لكن يمكنني الانتظار قليلاً", new[] { ("P02", 7), ("P06", 7), ("P01", 6), ("P14", 5) }),
                ("لا مشكلة أن أترك الأموال فترة", new[] { ("P14", 9), ("P17", 8), ("P20", 8), ("P07", 6) }),
                ("أريد قفل الأموال كلياً", new[] { ("P17", 10), ("P20", 9), ("P21", 8), ("P14", 7) })
            });

            // Question 12: الديانة والقيم
            await CreateQuestion(context, 12, "هل تفضل الحسابات الإسلامية؟", new[]
            {
                ("نعم أفضلها بشدة", new[] { ("P12", 10), ("P06", 6), ("P03", 5) }),
                ("نعم لكن لا مانع من التقليدية", new[] { ("P12", 6), ("P06", 7), ("P03", 6) }),
                ("لا فرق عندي", new[] { ("P03", 7), ("P06", 7), ("P02", 6), ("P14", 5) }),
                ("لا أفضل التقليدية فقط", new[] { ("P03", 8), ("P02", 7), ("P14", 6) })
            });

            // Question 13: التعليم والوعي المالي
            await CreateQuestion(context, 13, "هل تريد تطوير معرفتك المالية؟", new[]
            {
                ("نعم أريد تعليم مالي متقدم", new[] { ("P13", 10), ("P15", 9), ("P14", 8), ("P18", 7) }),
                ("نعم لكن بشكل بسيط", new[] { ("P14", 7), ("P06", 6), ("P03", 6), ("P01", 5) }),
                ("ربما في المستقبل", new[] { ("P03", 6), ("P06", 6), ("P14", 5), ("P01", 5) }),
                ("لا أنا راضي بما أعرفه", new[] { ("P03", 7), ("P06", 7), ("P01", 6) })
            });

            // Question 14: الخدمات الإضافية
            await CreateQuestion(context, 14, "هل تريد خدمات إضافية مثل التأمين والقروض؟", new[]
            {
                ("نعم أريد كل الخدمات", new[] { ("P13", 10), ("P02", 8), ("P15", 8), ("P03", 6) }),
                ("نعم بعض الخدمات", new[] { ("P03", 8), ("P02", 7), ("P14", 6), ("P01", 5) }),
                ("ربما في المستقبل", new[] { ("P03", 6), ("P06", 6), ("P14", 5), ("P02", 4) }),
                ("لا أفضل الحساب البسيط", new[] { ("P06", 8), ("P01", 7), ("P03", 6), ("P12", 4) })
            });

            // Question 15: التوصية النهائية
            await CreateQuestion(context, 15, "ما الذي سيجعلك تختار حسابك البنكي النهائي؟", new[]
            {
                ("السمعة والأمان", new[] { ("P13", 10), ("P15", 9), ("P03", 8), ("P14", 7) }),
                ("العائد والفائدة", new[] { ("P17", 10), ("P14", 9), ("P07", 8), ("P20", 7) }),
                ("سهولة الاستخدام", new[] { ("P02", 10), ("P01", 9), ("P09", 7), ("P11", 6) }),
                ("السعر المنخفض والعروض", new[] { ("P02", 10), ("P06", 8), ("P01", 7), ("P12", 6) }),
                ("الخدمة المميزة", new[] { ("P13", 10), ("P15", 9), ("P02", 8), ("P05", 7) })
            });
        }

        private static async Task CreateQuestion(UserDbContext context, int questionNumber, string textArabic, 
            (string optionText, (string productCode, int score)[] scores)[] options)
        {
            var question = new Question
            {
                QuestionNumber = questionNumber,
                TextArabic = textArabic,
                DisplayOrder = questionNumber,
                QuestionType = "SingleChoice",
                IsFinal = questionNumber == 15
            };

            context.Questions.Add(question);
            await context.SaveChangesAsync();

            int displayOrder = 1;
            foreach (var (optionText, scores) in options)
            {
                var option = new SurveyOption
                {
                    QuestionId = question.Id,
                    TextArabic = optionText,
                    DisplayOrder = displayOrder++
                };

                context.SurveyOptions.Add(option);
                await context.SaveChangesAsync();

                foreach (var (productCode, score) in scores)
                {
                    var product = context.Products.First(p => p.Code == productCode);
                    context.OptionScores.Add(new OptionScore
                    {
                        OptionId = option.Id,
                        ProductId = product.Id,
                        Score = score
                    });
                }
            }

            await context.SaveChangesAsync();
        }
    }
}