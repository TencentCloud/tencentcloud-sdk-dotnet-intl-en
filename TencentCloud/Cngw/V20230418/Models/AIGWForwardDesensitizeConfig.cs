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

    public class AIGWForwardDesensitizeConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Master switch for forwarding data masking configuration.</p>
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
        /// <p>Placeholder format for built-in rules. The maximum length is 32 characters. If this parameter is left empty, the default value is [{type}].</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlaceholderFormat")]
        public string PlaceholderFormat{ get; set; }

        /// <summary>
        /// <p>Handling of data masking failures: Reject (reject the request) or Skip (skip data masking and forward the request).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnFailure")]
        public string OnFailure{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamArraySimple(map, prefix + "PredefinedRuleTypes.", this.PredefinedRuleTypes);
            this.SetParamArrayObj(map, prefix + "CustomRules.", this.CustomRules);
            this.SetParamSimple(map, prefix + "PlaceholderFormat", this.PlaceholderFormat);
            this.SetParamSimple(map, prefix + "OnFailure", this.OnFailure);
        }
    }
}

