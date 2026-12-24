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

    public class AIGWLogDesensitizeConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Master switch for log masking configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>Built-in rule types: Phone, IdCard, BankCard, Email, IP, and Name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PredefinedRuleTypes")]
        public string[] PredefinedRuleTypes{ get; set; }

        /// <summary>
        /// <p>Custom rules. A maximum of 20 rules is allowed.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomRules")]
        public AIGWCustomDesensitizeRule[] CustomRules{ get; set; }

        /// <summary>
        /// <p>Data masking direction: Request or Response. If this parameter is left empty, both directions are masked by default.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scope")]
        public string[] Scope{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamArraySimple(map, prefix + "PredefinedRuleTypes.", this.PredefinedRuleTypes);
            this.SetParamArrayObj(map, prefix + "CustomRules.", this.CustomRules);
            this.SetParamArraySimple(map, prefix + "Scope.", this.Scope);
        }
    }
}

