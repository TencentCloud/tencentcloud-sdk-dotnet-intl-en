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

    public class DescribeRocketMQGroupsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cluster ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// Namespace of the consumption group. The 4.x common Cluster Namespace is fixed as: tdmq_default
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NamespaceId")]
        public string NamespaceId{ get; set; }

        /// <summary>
        /// Offset.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// Maximum number of entries per request. Range: [0–100]. Default value: 20.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// Topic name, which can be used to query all subscription groups under the topic
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterTopic")]
        public string FilterTopic{ get; set; }

        /// <summary>
        /// Consumer group query by consumer group name. Fuzzy query is supported
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterGroup")]
        public string FilterGroup{ get; set; }

        /// <summary>
        /// Sorts by the specified field. Valid value: subscribeNum: number of subscribed topics.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortedBy")]
        public string SortedBy{ get; set; }

        /// <summary>
        /// Sort in ascending or descending order. Valid values: `asc`, `desc`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortOrder")]
        public string SortOrder{ get; set; }

        /// <summary>
        /// Subscription group name. After it is specified, the information of only this subscription group will be returned.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterOneGroup")]
        public string FilterOneGroup{ get; set; }

        /// <summary>
        /// Group type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Types")]
        public string[] Types{ get; set; }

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
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "NamespaceId", this.NamespaceId);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "FilterTopic", this.FilterTopic);
            this.SetParamSimple(map, prefix + "FilterGroup", this.FilterGroup);
            this.SetParamSimple(map, prefix + "SortedBy", this.SortedBy);
            this.SetParamSimple(map, prefix + "SortOrder", this.SortOrder);
            this.SetParamSimple(map, prefix + "FilterOneGroup", this.FilterOneGroup);
            this.SetParamArraySimple(map, prefix + "Types.", this.Types);
            this.SetParamArrayObj(map, prefix + "TagFilters.", this.TagFilters);
        }
    }
}

