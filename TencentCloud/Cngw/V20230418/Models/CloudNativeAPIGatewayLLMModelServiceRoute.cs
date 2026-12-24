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

    public class CloudNativeAPIGatewayLLMModelServiceRoute : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Effective routing policy. The array must contain exactly one item. Top-level supports Weighted, ModelName, IntentRoute, LatencyPriority, TokenLengthRoute, CacheAwareRoute, and Auto. Secondary targets of TokenLengthRoute support ModelService, Weighted, and LatencyPriority. If Auto is selected, AutoRouteConfig must be filled in, and the gateway version must be 3.9.9 or later and support intelligent routing. When AUTO intelligent compression is enabled, the scenario must be text generation (Chat).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectedTypes")]
        public string[] SelectedTypes{ get; set; }

        /// <summary>
        /// <p>Weighted routing configuration, up to 10 entries.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeightedConfig")]
        public CloudNativeAPIGatewayLLMModelServiceRouteWeightedStrategy[] WeightedConfig{ get; set; }

        /// <summary>
        /// <p>Model name routing configuration, up to 10 entries.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelNameConfig")]
        public CloudNativeAPIGatewayLLMModelServiceRouteModelNameStrategy[] ModelNameConfig{ get; set; }

        /// <summary>
        /// <p>Intent recognition.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentRouteConfig")]
        public AIGWIntentRoute IntentRouteConfig{ get; set; }

        /// <summary>
        /// <p>Delayed routing.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatencyPriorityConfig")]
        public AIGWLatencyPriorityConfig LatencyPriorityConfig{ get; set; }

        /// <summary>
        /// <p>Prefix cache-aware routing.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheAwareRouteConfig")]
        public AIGWCacheAwareRouteConfig CacheAwareRouteConfig{ get; set; }

        /// <summary>
        /// <p>token length route.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenLengthRouteConfig")]
        public AIGWTokenLengthRoute TokenLengthRouteConfig{ get; set; }

        /// <summary>
        /// <p>Route session affinity configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteSessionAffinityConfig")]
        public AIGWRouteSessionAffinityConfig RouteSessionAffinityConfig{ get; set; }

        /// <summary>
        /// <p>AUTO intelligent routing configuration. Required when SelectedTypes is Auto.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRouteConfig")]
        public AIGWAutoRouteConfig AutoRouteConfig{ get; set; }

        /// <summary>
        /// <p>Whether model name matching is case-insensitive. When enabled, the request model name is compared with the MatchModelName rule without case sensitivity during ModelName routing. This is supported only when the gateway version &gt;= 3.9.9. For earlier versions, this field is returned as null.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CaseInsensitive")]
        public bool? CaseInsensitive{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "SelectedTypes.", this.SelectedTypes);
            this.SetParamArrayObj(map, prefix + "WeightedConfig.", this.WeightedConfig);
            this.SetParamArrayObj(map, prefix + "ModelNameConfig.", this.ModelNameConfig);
            this.SetParamObj(map, prefix + "IntentRouteConfig.", this.IntentRouteConfig);
            this.SetParamObj(map, prefix + "LatencyPriorityConfig.", this.LatencyPriorityConfig);
            this.SetParamObj(map, prefix + "CacheAwareRouteConfig.", this.CacheAwareRouteConfig);
            this.SetParamObj(map, prefix + "TokenLengthRouteConfig.", this.TokenLengthRouteConfig);
            this.SetParamObj(map, prefix + "RouteSessionAffinityConfig.", this.RouteSessionAffinityConfig);
            this.SetParamObj(map, prefix + "AutoRouteConfig.", this.AutoRouteConfig);
            this.SetParamSimple(map, prefix + "CaseInsensitive", this.CaseInsensitive);
        }
    }
}

