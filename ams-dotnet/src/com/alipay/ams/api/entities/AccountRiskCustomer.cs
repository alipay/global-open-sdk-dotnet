using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class AccountRiskCustomer
    {

        public AccountRiskCustomer() { }

        

        public AccountRiskCustomer( string customerId , string referenceCustomerId , string email , string firstName , string lastName)
        {
            this.CustomerId = customerId;
            this.ReferenceCustomerId = referenceCustomerId;
            this.Email = email;
            this.FirstName = firstName;
            this.LastName = lastName;
        }

            public string CustomerId { get; set; }
            public string ReferenceCustomerId { get; set; }
            public string Email { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }

        

    }

}
