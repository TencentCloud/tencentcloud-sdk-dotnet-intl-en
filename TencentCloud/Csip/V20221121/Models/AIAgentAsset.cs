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

    public class AIAgentAsset : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ID identifier</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public string ID{ get; set; }

        /// <summary>
        /// <p>agent name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentName")]
        public string AgentName{ get; set; }

        /// <summary>
        /// <p>Model name used by the agent</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentModel")]
        public string[] AgentModel{ get; set; }

        /// <summary>
        /// <p>Instance ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }

        /// <summary>
        /// <p>Instance name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>metadata risk list. It has the following enumeration values: 1. AK_TMP  2. USER_DATA</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetadataRiskList")]
        public string[] MetadataRiskList{ get; set; }

        /// <summary>
        /// <p>First detection time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityTimeFirst")]
        public string IdentityTimeFirst{ get; set; }

        /// <summary>
        /// <p>Latest detected time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityTimeLast")]
        public string IdentityTimeLast{ get; set; }

        /// <summary>
        /// <p>Detection method. It has the following enumeration values: 1. FINGER: detected by asset fingerprinting. 2. NETWORK: detected by network access mode</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityMethod")]
        public string IdentityMethod{ get; set; }

        /// <summary>
        /// <p>Exposure status. It has the following enumeration values: 1. EXPOSED; 2. UNEXPOSED;</p><ol start="3"><li>UNKNOWN;</li></ol>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExposureStatus")]
        public string ExposureStatus{ get; set; }

        /// <summary>
        /// <p>Corresponding path when metadata is at risk</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetadataRiskURL")]
        public string MetadataRiskURL{ get; set; }

        /// <summary>
        /// <p>Credential Skill installation status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkillState")]
        public SkillState SkillState{ get; set; }

        /// <summary>
        /// <p>Traffic sandbox plug-in status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficPluginState")]
        public TrafficPluginState TrafficPluginState{ get; set; }

        /// <summary>
        /// <p>Traffic sandbox rule status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficRuleState")]
        public TrafficRuleState[] TrafficRuleState{ get; set; }

        /// <summary>
        /// <p>Command sandbox plug-in status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommandPluginState")]
        public CommandPluginState CommandPluginState{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "AgentName", this.AgentName);
            this.SetParamArraySimple(map, prefix + "AgentModel.", this.AgentModel);
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamArraySimple(map, prefix + "MetadataRiskList.", this.MetadataRiskList);
            this.SetParamSimple(map, prefix + "IdentityTimeFirst", this.IdentityTimeFirst);
            this.SetParamSimple(map, prefix + "IdentityTimeLast", this.IdentityTimeLast);
            this.SetParamSimple(map, prefix + "IdentityMethod", this.IdentityMethod);
            this.SetParamSimple(map, prefix + "ExposureStatus", this.ExposureStatus);
            this.SetParamSimple(map, prefix + "MetadataRiskURL", this.MetadataRiskURL);
            this.SetParamObj(map, prefix + "SkillState.", this.SkillState);
            this.SetParamObj(map, prefix + "TrafficPluginState.", this.TrafficPluginState);
            this.SetParamArrayObj(map, prefix + "TrafficRuleState.", this.TrafficRuleState);
            this.SetParamObj(map, prefix + "CommandPluginState.", this.CommandPluginState);
        }
    }
}

