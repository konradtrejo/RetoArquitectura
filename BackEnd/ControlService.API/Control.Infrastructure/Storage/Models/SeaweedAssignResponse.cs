using System;
using System.Collections.Generic;
using System.Text;

namespace Control.Infrastructure.Storage.Models
{
    public class SeaweedAssignResponse
    {
        public string Fid { get; set; } = default!;
        public string Url { get; set; } = default!;
        public string PublicUrl { get; set; } = default!;
        public int Count { get; set; }
    }
}
