using CDM.Domain.Entities;
using CDM.Domain.Enums;

namespace CDM.Domain.Specifications;

public class DocumentSpec : Specification<Document>
{
    public DocumentSpec(string? searchText, DocumentType? documentType, bool? active, DateTime? createdFrom, DateTime? createdTo)
    {
        if (documentType != null)
        {
            Query.Where(r => r.DocumentType == documentType);
        }
        if (active != null)
        {

            if (active.Value)
            {
                Query.Where(r => r.Active == true);
            }
            else
            {
                Query.Where(r => r.Active == false);
            }

        }




        if (!string.IsNullOrEmpty(searchText))
        {
            var search = searchText.Trim().ToLower();
            Query.Where(u =>
                u.Name.ToLower().Contains(search));
        }

        if (createdFrom.HasValue)
        {
            Query.Where(r => r.CreatedAt >= createdFrom.Value);
        }

        if (createdTo.HasValue)
        {
            Query.Where(r => r.CreatedAt <= createdTo.Value);
        }
    }
}
