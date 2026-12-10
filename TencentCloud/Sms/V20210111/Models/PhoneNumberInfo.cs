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

namespace TencentCloud.Sms.V20210111.Models
{
    using System.Collections.Generic;

    public class PhoneNumberInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Error code for mobile number information query. `Ok` will be returned if the query is successful.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public string Code{ get; set; }

        /// <summary>
        /// Description of the error code for mobile number information query.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// Country (or region) code.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NationCode")]
        public string NationCode{ get; set; }

        /// <summary>
        /// Subscriber number in normal format such as 13711112222, without any prefix (country or region code).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubscriberNumber")]
        public string SubscriberNumber{ get; set; }

        /// <summary>
        /// The standardized mobile number in E.164 format after parsing, which is consistent with the parsed number for SMS message delivery. If the parsing fails, the original number will be returned.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhoneNumber")]
        public string PhoneNumber{ get; set; }

        /// <summary>
        /// Country or region code such as SG and US. If the country or region code cannot be identified, `DEF` will be returned by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsoCode")]
        public string IsoCode{ get; set; }

        /// <summary>
        /// Country code or region name such as Singapore. For more information, see [Global SMS Price Overview](https://www.tencentcloud.com/document/product/382/8414?pg=#3c47bbea-5699-48a6-83d3-6b97cf2a23bc)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsoName")]
        public string IsoName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Code", this.Code);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamSimple(map, prefix + "NationCode", this.NationCode);
            this.SetParamSimple(map, prefix + "SubscriberNumber", this.SubscriberNumber);
            this.SetParamSimple(map, prefix + "PhoneNumber", this.PhoneNumber);
            this.SetParamSimple(map, prefix + "IsoCode", this.IsoCode);
            this.SetParamSimple(map, prefix + "IsoName", this.IsoName);
        }
    }
}

