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

namespace TencentCloud.Config.V20220802.Models
{
    using System.Collections.Generic;

    public class CompliancePackRuleForManage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Unique rule ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Identifier")]
        public string Identifier{ get; set; }

        /// <summary>
        /// <p>rule name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// <p>Description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Risk level.</p><p>Valid values: 1 (high risk), 2 (medium risk), and 3 (low risk).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskLevel")]
        public long? RiskLevel{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Update time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>Compliance package rules.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompliancePackRules")]
        public CompliancePackRules[] CompliancePackRules{ get; set; }

        /// <summary>
        /// <p>Rule number information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Control")]
        public Control[] Control{ get; set; }

        /// <summary>
        /// <p>Resource type.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceTypes")]
        public string[] ResourceTypes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Identifier", this.Identifier);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "RiskLevel", this.RiskLevel);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamArrayObj(map, prefix + "CompliancePackRules.", this.CompliancePackRules);
            this.SetParamArrayObj(map, prefix + "Control.", this.Control);
            this.SetParamArraySimple(map, prefix + "ResourceTypes.", this.ResourceTypes);
        }
    }
}

