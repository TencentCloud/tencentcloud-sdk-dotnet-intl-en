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

    public class RuleContentRaspAllow : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Allowlist method</p><p>Valid values:</p><ul><li>0: Allowlist by malicious signature</li><li>1: Allowlist by request URL</li><li>2: IP/URL blocking (not supported yet)</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterType")]
        public long? FilterType{ get; set; }

        /// <summary>
        /// <p>Match mode</p><p>Valid values:</p><ul><li>0: Exact match</li><li>1: Prefix match</li><li>2: Suffix match</li><li>4: Any match</li><li>5: Partial match</li><li>6: Regex match</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchMode")]
        public long? MatchMode{ get; set; }

        /// <summary>
        /// <p>Match content.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// <p>Attack type id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackType")]
        public string AttackType{ get; set; }

        /// <summary>
        /// <p>Source IP or IP/IP range. Supports ipv4. Separate multiple entries with semicolons (;).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IP")]
        public string IP{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FilterType", this.FilterType);
            this.SetParamSimple(map, prefix + "MatchMode", this.MatchMode);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "AttackType", this.AttackType);
            this.SetParamSimple(map, prefix + "IP", this.IP);
        }
    }
}

