

namespace book_store.api.Models;

public class Category
{
   public Guid Id { get; set; } = Guid.NewGuid();
   public string Name { get; set; } = string.Empty;
}
