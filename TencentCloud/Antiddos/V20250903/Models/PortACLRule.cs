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

namespace TencentCloud.Antiddos.V20250903.Models
{
    using System.Collections.Generic;

    public class PortACLRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Source port range.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourcePortRange")]
        public PortRange SourcePortRange{ get; set; }

        /// <summary>
        /// <p>Destination port range.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestinationPortRange")]
        public PortRange DestinationPortRange{ get; set; }

        /// <summary>
        /// <p>Protocol type.</p><p>Valid values:</p><ul><li>all: All protocols.</li><li>tcp: TCP protocol.</li><li>udp: UDP protocol.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// <p>Action.</p><p>Valid values:</p><ul><li>drop: Drop.</li><li>allow: Allow.</li><li>forward: Continue protection, that is, continue to execute the next protection sub-policy module instead of other rules in port filtering.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public string Action{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "SourcePortRange.", this.SourcePortRange);
            this.SetParamObj(map, prefix + "DestinationPortRange.", this.DestinationPortRange);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "Action", this.Action);
        }
    }
}

