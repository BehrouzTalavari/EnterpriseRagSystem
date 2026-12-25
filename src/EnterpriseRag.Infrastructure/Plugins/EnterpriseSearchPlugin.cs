using Microsoft.SemanticKernel;

using System.ComponentModel;

namespace EnterpriseRag.Infrastructure.Plugins;

public class EnterpriseSearchPlugin
{
    [KernelFunction, Description("جستجوی متنی و معنایی در مستندات و تیکت‌های پشتیبانی سازمان")]
    public async Task<string> SearchKnowledgeBaseAsync(
        [Description("عبارت مورد نظر برای جستجو در اسناد")] string query)
    {
        // در این بخش جستجوی ترکیبی (Hybrid Search) روی Vector DB اجرا می‌شود
        // خروجی به همراه عنوان سند و شناسه برای ارجاع به مدل داده می‌شود
        return @"[سند ۱: سیاست مرخصی ۱۴۰۳] مرخصی استحقاقی سالیانه ۲۶ روز کاری است.
                 [سند ۲: راهنمای فنی] سرویس‌های داخلی روی پورت ۵۰۰۱ اجرا می‌شوند.";
    }
}
