using EncyclopediaApp.Models;
using System.Collections.Generic;

namespace EncyclopediaApp.ViewModels
{
    public class UserProfileViewModel
    {
        public IEnumerable<Bookmark> Bookmarks { get; set; }
        public IEnumerable<ViewHistory> ViewHistory { get; set; }
    }
}