using CDM.Domain.Entities;
using CDM.Domain.Enums;

namespace CDM.Domain.Specifications;

public class PublicDocumentSpec : Specification<Document>
{
  

    public PublicDocumentSpec(string? searchText, DocumentType? documentType)
    {
        Query.Where(r => r.Active);
        if (documentType != null)
        {
            Query.Where(r => r.DocumentType == documentType);
        }
        



        if (!string.IsNullOrEmpty(searchText))
        {
            var search = searchText.Trim().ToLower();
            Query.Where(u =>
                u.Name.ToLower().Contains(search));
        }

  
    }
}
