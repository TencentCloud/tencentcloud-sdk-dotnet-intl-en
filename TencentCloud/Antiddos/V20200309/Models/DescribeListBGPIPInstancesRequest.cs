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

    public class DescribeListBGPIPInstancesRequest : TencentCloud.Common.AbstractModel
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
        /// IP filter
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterIp")]
        public string FilterIp{ get; set; }

        /// <summary>
        /// Anti-DDoS instance ID filter. For example, you can filter the Anti-DDoS Advanced instance ID by `bgpip-00000001`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterInstanceId")]
        public string FilterInstanceId{ get; set; }

        /// <summary>
        /// Anti-DDoS Advanced line filter. Valid values:
        /// `1`: BGP line
        /// `2`: China Telecom
        /// `3`: China Unicom
        /// `4`: China Mobile
        /// `99`: third-party line
        /// ]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterLine")]
        public ulong? FilterLine{ get; set; }

        /// <summary>
        /// Region filter. For example, `ap-guangzhou`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterRegion")]
        public string FilterRegion{ get; set; }

        /// <summary>
        /// Name filter
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterName")]
        public string FilterName{ get; set; }

        /// <summary>
        /// Whether to obtain only Anti-DDoS EIP instances. `1`: Yes; `0`: No.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterEipType")]
        public long? FilterEipType{ get; set; }

        /// <summary>
        /// Anti-DDoS Advanced instance binding status filter. Valid values: `BINDING`, `BIND`, `UNBINDING`, `UNBIND`. This filter is only valid when `FilterEipType = 1`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterEipEipAddressStatus")]
        public string[] FilterEipEipAddressStatus{ get; set; }

        /// <summary>
        /// Whether to obtain only Anti-DDoS instances with Sec-MCA enabled. Valid values: `1` (only obtain Anti-DDoS instances with Sec-MCA enabled) and `0` (obtain other Anti-DDoS instances).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterDamDDoSStatus")]
        public long? FilterDamDDoSStatus{ get; set; }

        /// <summary>
        /// Filters by the status of bound resources. Values: `idle` (normal), `attacking` (being attacked), `blocking` (being blocked), `trial` (in trial)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterStatus")]
        public string FilterStatus{ get; set; }

        /// <summary>
        /// Filters by the instance CNAME
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterCname")]
        public string FilterCname{ get; set; }

        /// <summary>
        /// Filters by the instance ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterInstanceIdList")]
        public string[] FilterInstanceIdList{ get; set; }

        /// <summary>
        /// Searches by tag
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterTag")]
        public TagFilter FilterTag{ get; set; }

        /// <summary>
        /// Filters by package type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterPackType")]
        public string[] FilterPackType{ get; set; }

        /// <summary>
        /// Filters out Convoy instances
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterConvoy")]
        public ulong? FilterConvoy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "FilterIp", this.FilterIp);
            this.SetParamSimple(map, prefix + "FilterInstanceId", this.FilterInstanceId);
            this.SetParamSimple(map, prefix + "FilterLine", this.FilterLine);
            this.SetParamSimple(map, prefix + "FilterRegion", this.FilterRegion);
            this.SetParamSimple(map, prefix + "FilterName", this.FilterName);
            this.SetParamSimple(map, prefix + "FilterEipType", this.FilterEipType);
            this.SetParamArraySimple(map, prefix + "FilterEipEipAddressStatus.", this.FilterEipEipAddressStatus);
            this.SetParamSimple(map, prefix + "FilterDamDDoSStatus", this.FilterDamDDoSStatus);
            this.SetParamSimple(map, prefix + "FilterStatus", this.FilterStatus);
            this.SetParamSimple(map, prefix + "FilterCname", this.FilterCname);
            this.SetParamArraySimple(map, prefix + "FilterInstanceIdList.", this.FilterInstanceIdList);
            this.SetParamObj(map, prefix + "FilterTag.", this.FilterTag);
            this.SetParamArraySimple(map, prefix + "FilterPackType.", this.FilterPackType);
            this.SetParamSimple(map, prefix + "FilterConvoy", this.FilterConvoy);
        }
    }
}

