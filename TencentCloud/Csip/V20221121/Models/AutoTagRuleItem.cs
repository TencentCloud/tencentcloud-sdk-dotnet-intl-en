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

    public class AutoTagRuleItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Rule ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleID")]
        public ulong? RuleID{ get; set; }

        /// <summary>
        /// <p>rule name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// <p>Tag.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tag")]
        public string Tag{ get; set; }

        /// <summary>
        /// <p>Description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Switch status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// <p>Asset type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTypes")]
        public string[] AssetTypes{ get; set; }

        /// <summary>
        /// <p>Port</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ports")]
        public string[] Ports{ get; set; }

        /// <summary>
        /// <p>Open status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenStatuses")]
        public string[] OpenStatuses{ get; set; }

        /// <summary>
        /// <p>Rule priority</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Priority")]
        public ulong? Priority{ get; set; }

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
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleID", this.RuleID);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "Tag", this.Tag);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamArraySimple(map, prefix + "AssetTypes.", this.AssetTypes);
            this.SetParamArraySimple(map, prefix + "Ports.", this.Ports);
            this.SetParamArraySimple(map, prefix + "OpenStatuses.", this.OpenStatuses);
            this.SetParamSimple(map, prefix + "Priority", this.Priority);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

