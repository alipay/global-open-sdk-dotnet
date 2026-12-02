using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class AgenticGoods
    {

        public AgenticGoods() { }

        

        public AgenticGoods( string referenceGoodsId , string goodsName , Amount goodsUnitAmount , string goodsQuantity , string goodsUrl , string goodsCategory)
        {
            this.ReferenceGoodsId = referenceGoodsId;
            this.GoodsName = goodsName;
            this.GoodsUnitAmount = goodsUnitAmount;
            this.GoodsQuantity = goodsQuantity;
            this.GoodsUrl = goodsUrl;
            this.GoodsCategory = goodsCategory;
        }

            public string ReferenceGoodsId { get; set; }
            public string GoodsName { get; set; }
            public Amount GoodsUnitAmount { get; set; }
            public string GoodsQuantity { get; set; }
            public string GoodsUrl { get; set; }
            public string GoodsCategory { get; set; }

        

    }

}
