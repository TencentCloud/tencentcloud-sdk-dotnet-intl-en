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

    public class DescribeLogStoresRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>List of zone IDs. You can pass in up to 100 zone IDs. To query data of all zones under the Tencent Cloud root account, use <code>["*"]</code> instead. To query account-level data, you must have permissions for all zone resources of this API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneIds")]
        public string[] ZoneIds{ get; set; }

        /// <summary>
        /// <p>Filter criteria. The maximum number of Filters.Values is 20. The detailed filter criteria are as follows:</p><ul><li>log-store-id: filters by log store ID;</li><li>area: filters by data area. Valid values: <ol>mainland: Chinese mainland;</ol><ol>overseas: global (excluding the Chinese mainland);</ol></li><li>log-type: filters by log type. Valid values: <ol>l7-access-logs: L7 access logs;</ol><ol>web-attack: managed rule logs.</ol></li></ul><p></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public AdvancedFilter[] Filters{ get; set; }

        /// <summary>
        /// <p>Number limit of paginated query. Default value: 20. Maximum value: 100.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>Offset of paginated query. Default value: 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "ZoneIds.", this.ZoneIds);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
        }
    }
}

