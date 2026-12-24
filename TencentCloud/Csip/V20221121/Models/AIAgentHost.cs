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

    public class AIAgentHost : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Host UUID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UUID")]
        public string UUID{ get; set; }

        /// <summary>
        /// <p>Instance ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }

        /// <summary>
        /// <p>Instance name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>List of AI Agents on the host.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentList")]
        public AIAgentAgentInfo[] AgentList{ get; set; }

        /// <summary>
        /// <p>List of host metadata risks. A risk is counted if any Agent on the host is hit.</p><p>Valid values:</p><ul><li>AK_TMP: Temporary keys can be obtained from metadata.</li><li>USER_DATA: User data can be obtained from metadata.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetadataRiskList")]
        public string[] MetadataRiskList{ get; set; }

        /// <summary>
        /// <p>First detection time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityTimeFirst")]
        public string IdentityTimeFirst{ get; set; }

        /// <summary>
        /// <p>Last detection time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityTimeLast")]
        public string IdentityTimeLast{ get; set; }

        /// <summary>
        /// <p>Asset identification method.</p><p>Valid values:</p><ul><li>ASSET: Asset identification</li><li>NETWORK: Network identification</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityMethod")]
        public string IdentityMethod{ get; set; }

        /// <summary>
        /// <p>Sandbox information of the host: Traffic/command sandbox plugin status and statistics of each module.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SandboxStat")]
        public AIAgentHostSandbox SandboxStat{ get; set; }

        /// <summary>
        /// <p>Skill scan statistics of the host.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkillStat")]
        public SkillHostStat SkillStat{ get; set; }

        /// <summary>
        /// <p>Host paid edition.</p><p>Valid values:</p><ul><li>Empty (unknown paid edition: CVM information missing)</li><li>BASIC: Basic</li><li>PRO: Pro</li><li>ULTIMATE: Ultimate</li><li>CHEAP_PRO: Inclusive Pro</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayStatus")]
        public string PayStatus{ get; set; }

        /// <summary>
        /// <p>Basic host information, including machine type, IP, tags, unique host ID, and region.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineInfo")]
        public AIAgentMachineInfo MachineInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UUID", this.UUID);
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamArrayObj(map, prefix + "AgentList.", this.AgentList);
            this.SetParamArraySimple(map, prefix + "MetadataRiskList.", this.MetadataRiskList);
            this.SetParamSimple(map, prefix + "IdentityTimeFirst", this.IdentityTimeFirst);
            this.SetParamSimple(map, prefix + "IdentityTimeLast", this.IdentityTimeLast);
            this.SetParamSimple(map, prefix + "IdentityMethod", this.IdentityMethod);
            this.SetParamObj(map, prefix + "SandboxStat.", this.SandboxStat);
            this.SetParamObj(map, prefix + "SkillStat.", this.SkillStat);
            this.SetParamSimple(map, prefix + "PayStatus", this.PayStatus);
            this.SetParamObj(map, prefix + "MachineInfo.", this.MachineInfo);
        }
    }
}

