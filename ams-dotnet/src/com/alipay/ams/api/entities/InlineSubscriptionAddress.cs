using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class InlineSubscriptionAddress
    {

        public InlineSubscriptionAddress() { }

        

        public InlineSubscriptionAddress( string country , string state , string city , string address , string addressDetail , string zipcode)
        {
            this.Country = country;
            this.State = state;
            this.City = city;
            this.Address = address;
            this.AddressDetail = addressDetail;
            this.Zipcode = zipcode;
        }

            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string Country { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string State { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string City { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string Address { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string AddressDetail { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string Zipcode { get; set; }

        

    }

}
