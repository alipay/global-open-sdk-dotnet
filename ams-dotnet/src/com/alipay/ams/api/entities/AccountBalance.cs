using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class AccountBalance
    {

        public AccountBalance() { }

        

        public AccountBalance( string currency , Amount availableBalance , Amount frozenBalance , Amount totalBalance , string accountNo)
        {
            this.Currency = currency;
            this.AvailableBalance = availableBalance;
            this.FrozenBalance = frozenBalance;
            this.TotalBalance = totalBalance;
            this.AccountNo = accountNo;
        }

            public string Currency { get; set; }
            public Amount AvailableBalance { get; set; }
            public Amount FrozenBalance { get; set; }
            public Amount TotalBalance { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string AccountNo { get; set; }

        

    }

}
