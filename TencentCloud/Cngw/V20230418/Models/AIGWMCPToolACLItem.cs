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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWMCPToolACLItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>MCP tool ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolId")]
        public string ToolId{ get; set; }

        /// <summary>
        /// <p>MCP tool name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolName")]
        public string ToolName{ get; set; }

        /// <summary>
        /// <p>MCP tool authentication type.</p><p>Valid values:</p><ul><li>None: inherits the server authentication type.</li><li>Allow: allowlist.</li><li>Deny: blocklist.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ACLType")]
        public string ACLType{ get; set; }

        /// <summary>
        /// <p>List of associated consumer IDs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ACLConsumers")]
        public AIGWACLSubject[] ACLConsumers{ get; set; }

        /// <summary>
        /// <p>List of associated consumer group IDs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ACLConsumerGroups")]
        public AIGWACLSubject[] ACLConsumerGroups{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ToolId", this.ToolId);
            this.SetParamSimple(map, prefix + "ToolName", this.ToolName);
            this.SetParamSimple(map, prefix + "ACLType", this.ACLType);
            this.SetParamArrayObj(map, prefix + "ACLConsumers.", this.ACLConsumers);
            this.SetParamArrayObj(map, prefix + "ACLConsumerGroups.", this.ACLConsumerGroups);
        }
    }
}

