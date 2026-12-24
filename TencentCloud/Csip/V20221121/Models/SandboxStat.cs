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

    public class SandboxStat : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Sandbox module name</p><p>Valid values:</p><ul><li>ACL: Access control</li><li>DLP: Data leakage prevention</li><li>LLM_AUDIT: LLM audit</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Number of enabled rules</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleEnabledCount")]
        public long? RuleEnabledCount{ get; set; }

        /// <summary>
        /// <p>Total number of rules, that is, the number of custom rules that are not deleted</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleCount")]
        public long? RuleCount{ get; set; }

        /// <summary>
        /// <p>Number of effective assets, that is, the number of hosts covered by at least one enabled host rule of this module</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetEnabledCount")]
        public long? AssetEnabledCount{ get; set; }

        /// <summary>
        /// <p>Total number of assets, that is, the number of AI Agent hosts</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetCount")]
        public long? AssetCount{ get; set; }

        /// <summary>
        /// <p>Number of unresolved alerts</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertCount")]
        public long? AlertCount{ get; set; }

        /// <summary>
        /// <p>Number of new alerts today, counted by the time when alerts are first generated</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertNewCount")]
        public long? AlertNewCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "RuleEnabledCount", this.RuleEnabledCount);
            this.SetParamSimple(map, prefix + "RuleCount", this.RuleCount);
            this.SetParamSimple(map, prefix + "AssetEnabledCount", this.AssetEnabledCount);
            this.SetParamSimple(map, prefix + "AssetCount", this.AssetCount);
            this.SetParamSimple(map, prefix + "AlertCount", this.AlertCount);
            this.SetParamSimple(map, prefix + "AlertNewCount", this.AlertNewCount);
        }
    }
}

