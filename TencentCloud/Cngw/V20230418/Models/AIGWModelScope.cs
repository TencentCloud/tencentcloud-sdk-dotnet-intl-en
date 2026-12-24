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

    public class AIGWModelScope : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Scope type.</p><p>Enumeration values:</p><ul><li>ALL: Allow all access</li><li>ALLOWLIST: List of models allowed to access</li><li>MAG: Model access group</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScopeType")]
        public string ScopeType{ get; set; }

        /// <summary>
        /// <p>List of models allowed to access. Set this parameter when ScopeType=ALLOWLIST.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowList")]
        public string[] AllowList{ get; set; }

        /// <summary>
        /// <p>Model access group. Set this parameter when ScopeType=MAG.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MagRefs")]
        public string[] MagRefs{ get; set; }

        /// <summary>
        /// <p>List of models and providers allowed to access. If set, this list is used as the model scope.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowedModels")]
        public AIGWAllowedModel[] AllowedModels{ get; set; }

        /// <summary>
        /// <p>Unified time window for the ALL or MAG scope. This parameter is mutually exclusive with ModelTimeWindows.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeWindow")]
        public AIGWTimeWindowConfig TimeWindow{ get; set; }

        /// <summary>
        /// <p>Time window for each model and provider combination within the ALLOWLIST scope.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelTimeWindows")]
        public AIGWModelTimeWindow[] ModelTimeWindows{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ScopeType", this.ScopeType);
            this.SetParamArraySimple(map, prefix + "AllowList.", this.AllowList);
            this.SetParamArraySimple(map, prefix + "MagRefs.", this.MagRefs);
            this.SetParamArrayObj(map, prefix + "AllowedModels.", this.AllowedModels);
            this.SetParamObj(map, prefix + "TimeWindow.", this.TimeWindow);
            this.SetParamArrayObj(map, prefix + "ModelTimeWindows.", this.ModelTimeWindows);
        }
    }
}

