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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class RiskRuleInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Risk check item ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleID")]
        public string RuleID{ get; set; }

        /// <summary>
        /// <p>Cloud vendor name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>Instance type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// <p>Risk name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskTitle")]
        public string RiskTitle{ get; set; }

        /// <summary>
        /// <p>Check type.</p><p>Valid values:</p><ul><li>network_security: Network security</li><li>data_security: Data security</li><li>account_security: Account security</li><li>basic_security: Basic security</li><li>security_audit: Security audit</li><li>config_security: Configuration security</li><li>auth_control: Authentication control</li><li>permission_control: Permission control</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckType")]
        public string CheckType{ get; set; }

        /// <summary>
        /// <p>Risk level.</p><p>Valid values:</p><ul><li>critical: Critical</li><li>high: High</li><li>medium: Medium</li><li>low: Low</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskLevel")]
        public string RiskLevel{ get; set; }

        /// <summary>
        /// <p>Risk impact</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskInfluence")]
        public string RiskInfluence{ get; set; }

        /// <summary>
        /// <p>Link to the risk remediation guide report</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskFixAdvance")]
        public string RiskFixAdvance{ get; set; }

        /// <summary>
        /// <p>Boundary control.</p><p>Valid values:</p><ul><li>emergency: Emergency risk governance</li><li>expose: Boundary control</li><li>asset_weakness: Cloud asset hardening</li><li>safety_protection: Security protection improvement</li><li>optimize: Deep optimization</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DispositionType")]
        public string DispositionType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleID", this.RuleID);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "RiskTitle", this.RiskTitle);
            this.SetParamSimple(map, prefix + "CheckType", this.CheckType);
            this.SetParamSimple(map, prefix + "RiskLevel", this.RiskLevel);
            this.SetParamSimple(map, prefix + "RiskInfluence", this.RiskInfluence);
            this.SetParamSimple(map, prefix + "RiskFixAdvance", this.RiskFixAdvance);
            this.SetParamSimple(map, prefix + "DispositionType", this.DispositionType);
        }
    }
}

