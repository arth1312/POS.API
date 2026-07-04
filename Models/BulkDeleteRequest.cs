using System;
using System.Collections.Generic;

namespace POS.Models
{
    public class BulkDeleteRequest
    {
        public List<Guid> PublicIds { get; set; } = new List<Guid>();
    }
}
