using System.Collections.Generic;

namespace Library.Infrastructure.DTOs
{
    public class CategoryDto
    {
        public string Name { get; set; } = string.Empty;
        public List<int> BookIds { get; set; } = new();
    }
}
