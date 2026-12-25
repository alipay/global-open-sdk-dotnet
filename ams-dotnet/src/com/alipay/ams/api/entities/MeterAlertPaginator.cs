using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class MeterAlertPaginator
    {

        public MeterAlertPaginator() { }

        

        public MeterAlertPaginator( long? totalItems , int? currentPage , int? pageSize)
        {
            this.TotalItems = totalItems;
            this.CurrentPage = currentPage;
            this.PageSize = pageSize;
        }

            public long? TotalItems { get; set; }
            public int? CurrentPage { get; set; }
            public int? PageSize { get; set; }

        

    }

}
