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

    public class PriceInfoNew : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The domain suffix, such as `.com`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tld")]
        public string Tld{ get; set; }

        /// <summary>
        /// The purchase years. Value range: [1-10]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Year")]
        public ulong? Year{ get; set; }

        /// <summary>
        /// The original price of the domain.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Price")]
        public float? Price{ get; set; }

        /// <summary>
        /// The current price of the domain.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealPrice")]
        public float? RealPrice{ get; set; }

        /// <summary>
        /// The domain purchase type. Valid values: `new`, `renew`, `redem` (redeem), `tran` (transfer in).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operation")]
        public string Operation{ get; set; }

        /// <summary>
        /// The title.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Title")]
        public string Title{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Tld", this.Tld);
            this.SetParamSimple(map, prefix + "Year", this.Year);
            this.SetParamSimple(map, prefix + "Price", this.Price);
            this.SetParamSimple(map, prefix + "RealPrice", this.RealPrice);
            this.SetParamSimple(map, prefix + "Operation", this.Operation);
            this.SetParamSimple(map, prefix + "Title", this.Title);
        }
    }
}

