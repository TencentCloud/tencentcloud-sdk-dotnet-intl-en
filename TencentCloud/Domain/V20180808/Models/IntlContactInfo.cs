/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Domain.V20180808.Models
{
    using System.Collections.Generic;

    public class IntlContactInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The city name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("City")]
        public string City{ get; set; }

        /// <summary>
        /// The country or region name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Country")]
        public string Country{ get; set; }

        /// <summary>
        /// The email address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }

        /// <summary>
        /// The domain registrant.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationName")]
        public string OrganizationName{ get; set; }

        /// <summary>
        /// The province or state name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Province")]
        public string Province{ get; set; }

        /// <summary>
        /// The name of the registrant.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistrantName")]
        public string RegistrantName{ get; set; }

        /// <summary>
        /// The registrant type. Valid values: `I` (individual), `E` (organization).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistrantType")]
        public string RegistrantType{ get; set; }

        /// <summary>
        /// The detailed address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Street")]
        public string Street{ get; set; }

        /// <summary>
        /// The mobile number.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Telephone")]
        public string Telephone{ get; set; }

        /// <summary>
        /// The zip code.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZipCode")]
        public string ZipCode{ get; set; }

        /// <summary>
        /// The first name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstName")]
        public string FirstName{ get; set; }

        /// <summary>
        /// The last name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastName")]
        public string LastName{ get; set; }

        /// <summary>
        /// The company name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompanyName")]
        public string CompanyName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "City", this.City);
            this.SetParamSimple(map, prefix + "Country", this.Country);
            this.SetParamSimple(map, prefix + "Email", this.Email);
            this.SetParamSimple(map, prefix + "OrganizationName", this.OrganizationName);
            this.SetParamSimple(map, prefix + "Province", this.Province);
            this.SetParamSimple(map, prefix + "RegistrantName", this.RegistrantName);
            this.SetParamSimple(map, prefix + "RegistrantType", this.RegistrantType);
            this.SetParamSimple(map, prefix + "Street", this.Street);
            this.SetParamSimple(map, prefix + "Telephone", this.Telephone);
            this.SetParamSimple(map, prefix + "ZipCode", this.ZipCode);
            this.SetParamSimple(map, prefix + "FirstName", this.FirstName);
            this.SetParamSimple(map, prefix + "LastName", this.LastName);
            this.SetParamSimple(map, prefix + "CompanyName", this.CompanyName);
        }
    }
}

