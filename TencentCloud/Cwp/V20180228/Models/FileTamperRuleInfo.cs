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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class FileTamperRuleInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Rule name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Rule Type. 0: System Rule; 1: User Rule
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleCategory")]
        public ulong? RuleCategory{ get; set; }

        /// <summary>
        /// Number of affected hosts
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostCount")]
        public ulong? HostCount{ get; set; }

        /// <summary>
        /// Update time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// Creation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Status. 0: Enabled; 1: Disabled
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// Rule ID, which is set to 0 for system rules
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// Whether global 0: no; 1: yes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsGlobal")]
        public ulong? IsGlobal{ get; set; }

        /// <summary>
        /// Risk Level. 0: None; 1: High-Risk; 2: Medium-Risk; 3: Low-Risk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public ulong? Level{ get; set; }

        /// <summary>
        /// Number of write entries for a subrule.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WriteRuleCount")]
        public ulong? WriteRuleCount{ get; set; }

        /// <summary>
        /// Number of read entries for a subrule.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadRuleCount")]
        public ulong? ReadRuleCount{ get; set; }

        /// <summary>
        /// Number of read and write entries for a subrule.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadWriteRuleCount")]
        public ulong? ReadWriteRuleCount{ get; set; }

        /// <summary>
        /// Monitoring behavior
        /// <li>read: read file</li>
        /// <li>write: modify file</li>
        /// <li>read-write: read and modify file</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileAction")]
        public string FileAction{ get; set; }

        /// <summary>
        /// Allowlisted processing type
        /// <li>cur: add only the current item to an allowlist</li>
        /// <li>all: add all objects that meet the conditions to the allowlist</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddWhiteType")]
        public string AddWhiteType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "RuleCategory", this.RuleCategory);
            this.SetParamSimple(map, prefix + "HostCount", this.HostCount);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "IsGlobal", this.IsGlobal);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "WriteRuleCount", this.WriteRuleCount);
            this.SetParamSimple(map, prefix + "ReadRuleCount", this.ReadRuleCount);
            this.SetParamSimple(map, prefix + "ReadWriteRuleCount", this.ReadWriteRuleCount);
            this.SetParamSimple(map, prefix + "FileAction", this.FileAction);
            this.SetParamSimple(map, prefix + "AddWhiteType", this.AddWhiteType);
        }
    }
}

