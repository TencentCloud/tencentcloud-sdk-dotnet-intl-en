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

    public class DescribeBaselineDetectListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <li>PolicyName - string - required: no - policy name</li>
        /// <li>PolicyDetectStatus - int - required: no - 1: detecting 2: detection completed</li>
        /// <li>FirstTime - string - required: no - start time</li>
        /// <li>LastTime - string - required: no - end time</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// Limit Entries, 10 by default, up to 100
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// Offset, which is 0 by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// Sorting Method: [ASC: Ascending Order, DESC: Descending Order]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public string Order{ get; set; }

        /// <summary>
        /// Sorting column: [HostCount|StartTime|StopTime]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("By")]
        public string By{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamSimple(map, prefix + "By", this.By);
        }
    }
}

