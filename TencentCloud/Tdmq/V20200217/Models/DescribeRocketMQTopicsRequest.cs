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

namespace TencentCloud.Tdmq.V20200217.Models
{
    using System.Collections.Generic;

    public class DescribeRocketMQTopicsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Offset for query.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// Query limit.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// Cluster ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// Namespace of the topic. For 4.x common clusters, the Cluster Namespace is fixed as: tdmq_default
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NamespaceId")]
        public string NamespaceId{ get; set; }

        /// <summary>
        /// Filter by topic type. Valid values: `Normal`, `GlobalOrder`, `PartitionedOrder`, `Transaction`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterType")]
        public string[] FilterType{ get; set; }

        /// <summary>
        /// Search by topic name. Fuzzy query is supported.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterName")]
        public string FilterName{ get; set; }

        /// <summary>
        /// Filters by subscription consumer group name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterGroup")]
        public string FilterGroup{ get; set; }

        /// <summary>
        /// Tag filter
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagFilters")]
        public TagFilter[] TagFilters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "NamespaceId", this.NamespaceId);
            this.SetParamArraySimple(map, prefix + "FilterType.", this.FilterType);
            this.SetParamSimple(map, prefix + "FilterName", this.FilterName);
            this.SetParamSimple(map, prefix + "FilterGroup", this.FilterGroup);
            this.SetParamArrayObj(map, prefix + "TagFilters.", this.TagFilters);
        }
    }
}

