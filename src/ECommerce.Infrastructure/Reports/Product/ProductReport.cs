using ECommerce.Domain.Entities;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace ECommerce.Infrastructure.Reports;

public class ProductReport : IDocument
{
    private readonly List<Product> _products;

    public ProductReport(List<Product> products)
    {
        _products = products;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Margin(20);

            page.Header().Text("Product Report")
                .FontSize(18)
                .Bold();

            page.Content().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(); // Name
                    columns.RelativeColumn(); // Price
                    columns.RelativeColumn(); // Stock
                });

                table.Header(header =>
                {
                    header.Cell().Text("Name").Bold();
                    header.Cell().Text("Price").Bold();
                    header.Cell().Text("Stock").Bold();
                });

                foreach (var p in _products)
                {
                    table.Cell().Text(p.Name);
                    table.Cell().Text(p.Price.Amount.ToString());
                    table.Cell().Text(p.Stock.ToString());
                }
            });
        });
    }
}