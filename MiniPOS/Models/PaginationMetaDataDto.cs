using MiniPOS.Services;

namespace MiniPOS.Models
{
  
    public class PaginatedResponse<T>
    {
        public PaginationMetadata Metadata { get; set; }

        
        public IEnumerable<T> Data { get; set; }

        
        public PaginatedResponse(IEnumerable<T> data, PaginationMetadata metadata)
        {
            Data = data;
            Metadata = metadata;
        }
    }
}