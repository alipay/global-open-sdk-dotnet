using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class MeterAlertPaginator
    {

        public MeterAlertPaginator() { }

        

        public MeterAlertPaginator( int? totalItems , int? currentPage , int? pageSize)
        {
            this.TotalItems = totalItems;
            this.CurrentPage = currentPage;
            this.PageSize = pageSize;
        }

            public int? TotalItems { get; set; }
            public int? CurrentPage { get; set; }
            public int? PageSize { get; set; }

        

    }

}
