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

namespace TencentCloud.Billing.V20180709.Models
{
    using System.Collections.Generic;

    public class DescribeDealsByCondRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Start time 
        /// Example :2016-01-01 00:00:00.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// End time 
        /// Example:2016-02-01 00:00:00. 
        /// It is recommended that the span does not exceed 3 months.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// The number of records per page. The default is 20, and the maximum is 1,000.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// The page number the records start from, starting from 0. The default is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// Order status, default is 4 (successful order)
        /// Status of the order
        /// 1: unpaid
        /// 2: paid 
        /// 3: shipment in progress
        /// 4: shipped
        /// 5: Shipment Failed
        /// 6: Refunded
        /// 7: Ticket closed
        /// 8: Order expired
        /// 9: Order invalid
        /// 10: product invalidated
        /// 11: third-party payment refused
        /// 12: payment in process
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// Sub-order number
        /// Example: 202202021234567
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderId")]
        public string OrderId{ get; set; }

        /// <summary>
        /// Large order number.
        /// Example: 202202021234566
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BigDealId")]
        public string BigDealId{ get; set; }

        /// <summary>
        /// Resource ID
        /// Example:ins-a2bb34
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// Order status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusSet")]
        public long?[] StatusSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "OrderId", this.OrderId);
            this.SetParamSimple(map, prefix + "BigDealId", this.BigDealId);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamArraySimple(map, prefix + "StatusSet.", this.StatusSet);
        }
    }
}

