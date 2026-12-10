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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class DescribeRansomDefenseEventsListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Pagination parameters (The maximum quantity is 100)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// Pagination parameter
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// Filter criteria
        /// <li>HostName- string- host name</li>
        /// <li>Status - Uint64: 0 - pending; 1 processed; 2 -trusted</li>
        /// <li>HostIp - String - host IP</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filters[] Filters{ get; set; }

        /// <summary>
        /// Sorting method: ASC / DESC
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public string Order{ get; set; }

        /// <summary>
        /// Sorting field, supporting CreateTime
        /// </summary>
        [Newtonsoft.Json.JsonProperty("By")]
        public string By{ get; set; }

        /// <summary>
        /// Event Creation Start Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateBeginTime")]
        public string CreateBeginTime{ get; set; }

        /// <summary>
        /// Incident creation end time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateEndTime")]
        public string CreateEndTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamSimple(map, prefix + "By", this.By);
            this.SetParamSimple(map, prefix + "CreateBeginTime", this.CreateBeginTime);
            this.SetParamSimple(map, prefix + "CreateEndTime", this.CreateEndTime);
        }
    }
}

