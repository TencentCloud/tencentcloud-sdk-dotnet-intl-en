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

namespace TencentCloud.Ssl.V20191205.Models
{
    using System.Collections.Generic;

    public class CompanyInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Company Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompanyName")]
        public string CompanyName{ get; set; }

        /// <summary>
        /// company ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompanyId")]
        public long? CompanyId{ get; set; }

        /// <summary>
        /// Country of residence
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompanyCountry")]
        public string CompanyCountry{ get; set; }

        /// <summary>
        /// Company province
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompanyProvince")]
        public string CompanyProvince{ get; set; }

        /// <summary>
        /// Company located city
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompanyCity")]
        public string CompanyCity{ get; set; }

        /// <summary>
        /// Company's detailed address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompanyAddress")]
        public string CompanyAddress{ get; set; }

        /// <summary>
        /// company phone number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompanyPhone")]
        public string CompanyPhone{ get; set; }

        /// <summary>
        /// Company document type. Valid values:
        /// TYDMZ (unified social credit code): This field is required only for CFCA certs and not required for other types.
        /// OTHERS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdType")]
        public string IdType{ get; set; }

        /// <summary>
        /// Company identification number, value ranges from...to...
        /// TYDMZ (unified social credit code): 11532xxxxxxxx24820
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdNumber")]
        public string IdNumber{ get; set; }

        /// <summary>
        /// Tag.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tags[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CompanyName", this.CompanyName);
            this.SetParamSimple(map, prefix + "CompanyId", this.CompanyId);
            this.SetParamSimple(map, prefix + "CompanyCountry", this.CompanyCountry);
            this.SetParamSimple(map, prefix + "CompanyProvince", this.CompanyProvince);
            this.SetParamSimple(map, prefix + "CompanyCity", this.CompanyCity);
            this.SetParamSimple(map, prefix + "CompanyAddress", this.CompanyAddress);
            this.SetParamSimple(map, prefix + "CompanyPhone", this.CompanyPhone);
            this.SetParamSimple(map, prefix + "IdType", this.IdType);
            this.SetParamSimple(map, prefix + "IdNumber", this.IdNumber);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

