using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text;

namespace Classwork9_1_ASP.NET.HtmlHelpers
{
    public static class StarRatingHelper
    {
        public static IHtmlContent StarRating(this IHtmlHelper htmlHelper, int rating)
        {
            rating = Math.Max(0, Math.Min(5, rating));

            var sb = new StringBuilder();

            for (int i = 1; i <= 5; i++)
            {
                if (i <= rating)
                    sb.Append("<span style='color: gold; font-size:20px;'>&#9733;</span>");
                else
                    sb.Append("<span style='color: lightgray; font-size:20px;'>&#9734;</span>");
            }

            return new HtmlString(sb.ToString());
        }
    }
}
