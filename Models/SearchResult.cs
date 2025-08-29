using System;
using System.Collections.Generic;

namespace EncyclopediaApp.Models
{
    public class SearchResult
    {
        public IEnumerable<Article> Articles { get; set; }
        public int TotalItems { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
    }
}