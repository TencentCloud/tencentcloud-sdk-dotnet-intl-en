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

    public class AIGWLLMModelServiceSubRoute : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Effective routing algorithm type: weighted routing, model name routing, parameter routing, etc. Weighted/ModelName/Query (multiple values are reserved, but only one can be specified for now).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectedTypes")]
        public string[] SelectedTypes{ get; set; }

        /// <summary>
        /// <p>Weighted routing configuration, up to 10 entries.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeightedConfig")]
        public CloudNativeAPIGatewayLLMModelServiceRouteWeightedStrategy[] WeightedConfig{ get; set; }

        /// <summary>
        /// <p>Delayed routing.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatencyPriorityConfig")]
        public AIGWLatencyPriorityConfig LatencyPriorityConfig{ get; set; }

        /// <summary>
        /// <p>Specifies the model route (currently only used for sub-route selection during Token length-based routing).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceConfig")]
        public AIGWRouteModelServiceConfig ModelServiceConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "SelectedTypes.", this.SelectedTypes);
            this.SetParamArrayObj(map, prefix + "WeightedConfig.", this.WeightedConfig);
            this.SetParamObj(map, prefix + "LatencyPriorityConfig.", this.LatencyPriorityConfig);
            this.SetParamObj(map, prefix + "ModelServiceConfig.", this.ModelServiceConfig);
        }
    }
}

