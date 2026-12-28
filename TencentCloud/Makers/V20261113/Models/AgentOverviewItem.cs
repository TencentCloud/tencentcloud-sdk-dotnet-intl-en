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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class AgentOverviewItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Metric identifier, such as agent_call, model_call, model_error_rate, model_avg_latency, token_total, and avg_token_per_model.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// <p>Metric display name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }

        /// <summary>
        /// <p>Metric value.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public float? Value{ get; set; }

        /// <summary>
        /// <p>Unit, such as % and s.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Unit")]
        public string Unit{ get; set; }

        /// <summary>
        /// <p>Percentage change compared to the previous period or the same period last year.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Yoy")]
        public float? Yoy{ get; set; }

        /// <summary>
        /// <p>Change semantics: higherIsBetter or lowerIsBetter.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeltaSemantic")]
        public string DeltaSemantic{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "Label", this.Label);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "Unit", this.Unit);
            this.SetParamSimple(map, prefix + "Yoy", this.Yoy);
            this.SetParamSimple(map, prefix + "DeltaSemantic", this.DeltaSemantic);
        }
    }
}

