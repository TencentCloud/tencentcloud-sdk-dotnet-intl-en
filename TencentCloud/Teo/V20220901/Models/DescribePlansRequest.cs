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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class DescribePlansRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Filter criteria. The maximum number of Filters.Values is 20. The detailed filter criteria are as follows:<li>plan-type<br>  Filter by <strong>package type</strong>.<br>  Selectable types:<br>  plan-trial: trial package;<br>  plan-personal: personal plan;<br>  plan-basic: basic plan; <br>  plan-standard: Standard Edition Plan; <br>  plan-enterprise: enterprise plan. </li><li>plan-id<br>  Filter by <strong>Package ID</strong>. The package ID format is: edgeone-268z103ob0sx.</li><li>area<br>  Filter by <strong>package acceleration region</strong>.</li>  Service area. Selectable types:<br>  mainland: Chinese mainland;<br>  overseas: global (excluding Chinese mainland);<br>  global: global (including Chinese mainland).<br><li>status<br>  Filter by <strong>package status</strong>.<br>  Selectable statuses:<br>  normal: normal status;<br>  expiring-soon: expiring soon;<br>  expired: expired;<br>  isolated: isolated.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// Sorting field. Valid values:
        /// <li> enable-time: effective time;</li>
        /// <li> expire-time: expiration time.</li>Use the default value enable-time if not specified.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public string Order{ get; set; }

        /// <summary>
        /// Sorting order. Valid values:
        /// <li>asc: sort in ascending order;</li>
        /// <li>desc: descending order.</li>Use default value desc if not specified.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Direction")]
        public string Direction{ get; set; }

        /// <summary>
        /// Number limit of paginated query. Default value: 20. Maximum value: 200.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// The offset of paginated query. Default value: 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamSimple(map, prefix + "Direction", this.Direction);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
        }
    }
}

