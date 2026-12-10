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

namespace TencentCloud.Antiddos.V20200309.Models
{
    using System.Collections.Generic;

    public class DescribeListBGPInstancesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Starting offset of the page. Value: (number of pages – 1) * items per page.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// Number of items per page. The default value is 20 when `Limit = 0`. The maximum value is 100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// Filters by IP.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterIp")]
        public string FilterIp{ get; set; }

        /// <summary>
        /// Anti-DDoS instance ID filter. For example, `bgp-00000001`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterInstanceId")]
        public string FilterInstanceId{ get; set; }

        /// <summary>
        /// Filters by region. For example, `ap-guangzhou`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterRegion")]
        public string FilterRegion{ get; set; }

        /// <summary>
        /// Filters by name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterName")]
        public string FilterName{ get; set; }

        /// <summary>
        /// Line filter. Valid values: 1: BGP; 2: Non-BGP.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterLine")]
        public ulong? FilterLine{ get; set; }

        /// <summary>
        /// Filters by instance status. `idle`: Running; `attacking`: Being attacked; `blocking`: Being blocked.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterStatus")]
        public string FilterStatus{ get; set; }

        /// <summary>
        /// Filters by binding status. `bounding`: The instance is bound; `failed`: The binding failed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterBoundStatus")]
        public string FilterBoundStatus{ get; set; }

        /// <summary>
        /// Array of instance IDs
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterInstanceIdList")]
        public string[] FilterInstanceIdList{ get; set; }

        /// <summary>
        /// Enterprise edition. Values: `1` (the Convoy package included), `2` (the Convoy package not included)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterEnterpriseFlag")]
        public ulong? FilterEnterpriseFlag{ get; set; }

        /// <summary>
        /// Whether it’s a Lighthouse edition
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterLightFlag")]
        public ulong? FilterLightFlag{ get; set; }

        /// <summary>
        /// Whether it’s a Channel edition
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterChannelFlag")]
        public ulong? FilterChannelFlag{ get; set; }

        /// <summary>
        /// Filters by tag
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterTag")]
        public TagFilter FilterTag{ get; set; }

        /// <summary>
        /// Filters out trial instances. Values: `1` (emergency protection instances), `2` (PLG instances)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterTrialFlag")]
        public ulong? FilterTrialFlag{ get; set; }

        /// <summary>
        /// Filters out Convoy instances
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterConvoy")]
        public ulong? FilterConvoy{ get; set; }

        /// <summary>
        /// Whether to exclude the advanced information (such as `InstanceList[0].Usage`). Values: `true` (exclude), `false` (do not exclude). The default value is `false`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeAdvancedInfo")]
        public bool? ExcludeAdvancedInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "FilterIp", this.FilterIp);
            this.SetParamSimple(map, prefix + "FilterInstanceId", this.FilterInstanceId);
            this.SetParamSimple(map, prefix + "FilterRegion", this.FilterRegion);
            this.SetParamSimple(map, prefix + "FilterName", this.FilterName);
            this.SetParamSimple(map, prefix + "FilterLine", this.FilterLine);
            this.SetParamSimple(map, prefix + "FilterStatus", this.FilterStatus);
            this.SetParamSimple(map, prefix + "FilterBoundStatus", this.FilterBoundStatus);
            this.SetParamArraySimple(map, prefix + "FilterInstanceIdList.", this.FilterInstanceIdList);
            this.SetParamSimple(map, prefix + "FilterEnterpriseFlag", this.FilterEnterpriseFlag);
            this.SetParamSimple(map, prefix + "FilterLightFlag", this.FilterLightFlag);
            this.SetParamSimple(map, prefix + "FilterChannelFlag", this.FilterChannelFlag);
            this.SetParamObj(map, prefix + "FilterTag.", this.FilterTag);
            this.SetParamSimple(map, prefix + "FilterTrialFlag", this.FilterTrialFlag);
            this.SetParamSimple(map, prefix + "FilterConvoy", this.FilterConvoy);
            this.SetParamSimple(map, prefix + "ExcludeAdvancedInfo", this.ExcludeAdvancedInfo);
        }
    }
}

