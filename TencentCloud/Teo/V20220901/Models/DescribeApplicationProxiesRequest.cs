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

    public class DescribeApplicationProxiesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Site ID. This parameter is required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// Filter criteria. The maximum number of Filters.Values is 20. The detailed filter criteria are as follows:<li>proxy-id<br>   Filter by <strong>proxy ID</strong>. A proxy ID is in the format of proxy-ev2sawbwfd.<br>   Type: String<br>   Required: No</li><li>zone-id<br>   Filter by <strong>site ID</strong>. A site ID is in the format of zone-vawer2vadg.<br>   Type: String<br>   Required: No</li><li>rule-tag<br>   Filter rules under an application proxy by <strong>rule tag</strong>. A rule tag is in the format of rule-service-1.<br>   Type: String<br>   Required: No</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// Paginated query offset. Default value: 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// The limit of paginated query. Default value: 20. Maximum value: 1,000.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
        }
    }
}

