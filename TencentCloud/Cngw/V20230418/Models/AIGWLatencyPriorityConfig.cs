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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWLatencyPriorityConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>List of route rules.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rules")]
        public AIGWLatencyPriorityRouteRule[] Rules{ get; set; }

        /// <summary>
        /// <p>Latency metrics.</p><p>Enumeration values:</p><ul><li>LLMLatency: LLM latency</li><li>NetworkLatency: network latency</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatencyMetric")]
        public string LatencyMetric{ get; set; }

        /// <summary>
        /// <p>Routing policy.</p><p>Valid values:</p><ul><li>FastMode: fast mode</li><li>BalanceMode: balanced mode</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteMode")]
        public string RouteMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Rules.", this.Rules);
            this.SetParamSimple(map, prefix + "LatencyMetric", this.LatencyMetric);
            this.SetParamSimple(map, prefix + "RouteMode", this.RouteMode);
        }
    }
}

