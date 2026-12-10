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

namespace TencentCloud.Sqlserver.V20180328.Models
{
    using System.Collections.Generic;

    public class DescribeSpecSellStatusRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// AZ ID. For example, ap-guangzhou-3.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// Instance specification ID, which can be obtained by calling the DescribeProductConfig API.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecIdSet")]
        public ulong?[] SpecIdSet{ get; set; }

        /// <summary>
        /// Database version, which can be obtained by calling the DescribeProductConfig API.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DBVersion")]
        public string DBVersion{ get; set; }

        /// <summary>
        /// Product ID, which can be obtained by calling the DescribeProductConfig API.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pid")]
        public ulong? Pid{ get; set; }

        /// <summary>
        /// Payment mode. POST: pay-as-you-go; PRE: monthly subscription.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public string PayMode{ get; set; }

        /// <summary>
        /// Currency. CNY; USD.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Currency")]
        public string Currency{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamArraySimple(map, prefix + "SpecIdSet.", this.SpecIdSet);
            this.SetParamSimple(map, prefix + "DBVersion", this.DBVersion);
            this.SetParamSimple(map, prefix + "Pid", this.Pid);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "Currency", this.Currency);
        }
    }
}

