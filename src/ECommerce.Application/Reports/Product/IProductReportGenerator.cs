using ECommerce.Domain.Constants;

namespace ECommerce.Application.Reports.Product;

public interface IProductReportService
{
    byte[] GenerateProductReport(List<Domain.Entities.Product> products);
}