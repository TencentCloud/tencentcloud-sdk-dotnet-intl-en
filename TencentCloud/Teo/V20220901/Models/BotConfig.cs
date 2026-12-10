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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class BotConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// bot switch. Valid values:
        /// <li>`on`: Enable;</li>
        /// <li>off: Disable.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public string Switch{ get; set; }

        /// <summary>
        /// Common detailed basic rules. If it is null, use the last set configuration by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BotManagedRule")]
        public BotManagedRule BotManagedRule{ get; set; }

        /// <summary>
        /// User profiling rule. If it is null, use the last set configuration by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BotPortraitRule")]
        public BotPortraitRule BotPortraitRule{ get; set; }

        /// <summary>
        /// Bot intelligent analysis. If it is null, use the last set configuration by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntelligenceRule")]
        public IntelligenceRule IntelligenceRule{ get; set; }

        /// <summary>
        /// Bot custom rule. If it is null, the last set configuration is used by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BotUserRules")]
        public BotUserRule[] BotUserRules{ get; set; }

        /// <summary>
        /// Bot active feature detection rule.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlgDetectRule")]
        public AlgDetectRule[] AlgDetectRule{ get; set; }

        /// <summary>
        /// Bot managed custom policy. This input parameter is optional and is only used as an output parameter.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Customizes")]
        public BotUserRule[] Customizes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamObj(map, prefix + "BotManagedRule.", this.BotManagedRule);
            this.SetParamObj(map, prefix + "BotPortraitRule.", this.BotPortraitRule);
            this.SetParamObj(map, prefix + "IntelligenceRule.", this.IntelligenceRule);
            this.SetParamArrayObj(map, prefix + "BotUserRules.", this.BotUserRules);
            this.SetParamArrayObj(map, prefix + "AlgDetectRule.", this.AlgDetectRule);
            this.SetParamArrayObj(map, prefix + "Customizes.", this.Customizes);
        }
    }
}

