using System;

namespace DapperShop.DataAccess.DeletedLogs;

public class DeletedProduct
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime DeletedAt { get; set; }
}