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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class DescribeShippersRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// -shipperName: Filter by [delivery rule name].
        /// Type: String.
        ///     Required: No
        /// -shipperId: Filter by [Delivery Rule ID].
        /// Type: String.
        ///     Required: No
        /// -topicId: Filter by [log topic].
        /// Type: String.
        ///     Required: No
        /// -taskStatus: Filter by [task running status]. Supported values: `0`: stop, `1`: running, `2`: exception.
        /// Type: String
        ///     Required: No
        /// 
        /// Each request can have up to 10 Filters. The upper limit of Filter.Values is 10.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// Page offset. Default value: 0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// Maximum number of entries per page. Default value: 20. Maximum value: 100
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// Control whether the relevant fields in Filters use exact matching. 0: Default value, fuzzy matching for shipperName. 1: Exact match for shipperName.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreciseSearch")]
        public ulong? PreciseSearch{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "PreciseSearch", this.PreciseSearch);
        }
    }
}

