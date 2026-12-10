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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class AbnormalProcessSystemChildRuleInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Sub-policy status. Valid values: `true` (enabled); `false` (disabled).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsEnable")]
        public bool? IsEnable{ get; set; }

        /// <summary>
        /// Sub-policy ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public string RuleId{ get; set; }

        /// <summary>
        /// Policy mode. `RULE_MODE_RELEASE`: Allow.
        ///    `RULE_MODE_ALERT`: Alert.
        ///    `RULE_MODE_HOLDUP`: Block.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleMode")]
        public string RuleMode{ get; set; }

        /// <summary>
        /// Behavior type detected by the sub-policy
        /// `PROXY_TOOL`: Proxy.
        /// `TRANSFER_CONTROL`: Lateral movement.
        /// `ATTACK_CMD`: Malicious command.
        /// `REVERSE_SHELL`: Reverse shell.
        /// `FILELESS`: Fileless execution.
        /// `RISK_CMD`: High-risk command.
        /// `ABNORMAL_CHILD_PROC`: Unusual start found in the child process of the sensitive service.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleType")]
        public string RuleType{ get; set; }

        /// <summary>
        /// Threat Level. HIGH: High; MIDDLE: Medium; LOW: Low
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleLevel")]
        public string RuleLevel{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IsEnable", this.IsEnable);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "RuleMode", this.RuleMode);
            this.SetParamSimple(map, prefix + "RuleType", this.RuleType);
            this.SetParamSimple(map, prefix + "RuleLevel", this.RuleLevel);
        }
    }
}

