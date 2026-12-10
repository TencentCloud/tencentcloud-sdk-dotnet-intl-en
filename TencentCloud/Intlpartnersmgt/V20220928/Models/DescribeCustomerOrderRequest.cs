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

namespace TencentCloud.Intlpartnersmgt.V20220928.Models
{
    using System.Collections.Generic;

    public class DescribeCustomerOrderRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Start point of the query time window. Filter by order `create_time`. Must be in the same year as `end_time`.</p><p>Parameter format: Time format yyyy-MM-dd HH:mm:ss, for example, 2026-07-23 15:04:05</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>End point of the query time window. Filter by order `create_time`. Must be in the same year as `start_time`.</p><p>Parameter format: Time format yyyy-MM-dd HH:mm:ss, for example, 2026-10-22 15:04:05</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>UIN of the queried sub-customer.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerUin")]
        public long? CustomerUin{ get; set; }

        /// <summary>
        /// <p>Sub-customer type: `Customer` = direct sub-customer, `ResellerCustomer` = indirect sub-customer (sub-customer under a second-level distributor). Only a master distributor can pass `ResellerCustomer`; otherwise, no permission is returned. A sub-customer does not need to pass this parameter when querying itself.</p><p>Valid values:</p><ul><li>`Customer`: direct sub-customer</li><li>`ResellerCustomer`: indirect sub-customer</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerUinType")]
        public string CustomerUinType{ get; set; }

        /// <summary>
        /// <p>Number of entries per page.</p><p>Value range: [1, 200]</p><p>Default value: 10</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// <p>Page number.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Page")]
        public long? Page{ get; set; }

        /// <summary>
        /// <p>Order display status. Multiple values are supported with OR: 1 = unpaid, 2 = processing, 5 = completed, 6 = refunded, 7 = canceled, 8 = expired, 9 = shipment failed and refunded. Passing other values returns a parameter error.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long?[] Status{ get; set; }

        /// <summary>
        /// <p>Sub-order number.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderId")]
        public string OrderId{ get; set; }

        /// <summary>
        /// <p>Main order number.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BigDealId")]
        public string BigDealId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "CustomerUin", this.CustomerUin);
            this.SetParamSimple(map, prefix + "CustomerUinType", this.CustomerUinType);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "Page", this.Page);
            this.SetParamArraySimple(map, prefix + "Status.", this.Status);
            this.SetParamSimple(map, prefix + "OrderId", this.OrderId);
            this.SetParamSimple(map, prefix + "BigDealId", this.BigDealId);
        }
    }
}

