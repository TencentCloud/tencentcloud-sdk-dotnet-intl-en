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

    public class ModifyCloudNativeAPIGatewayMCPToolACLRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Gateway instance ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>MCP service ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerId")]
        public string ServerId{ get; set; }

        /// <summary>
        /// <p>MCP tool ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolId")]
        public string ToolId{ get; set; }

        /// <summary>
        /// <p>Authentication type.</p><p>Valid values:</p><ul><li>None: Inherits the server authentication type.</li><li>Allow: Allowlist.</li><li>Deny: Blocklist.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ACLType")]
        public string ACLType{ get; set; }

        /// <summary>
        /// <p>List of consumer IDs to associate.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ACLConsumerIds")]
        public string[] ACLConsumerIds{ get; set; }

        /// <summary>
        /// <p>List of consumer group IDs to associate.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ACLConsumerGroupIds")]
        public string[] ACLConsumerGroupIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "ServerId", this.ServerId);
            this.SetParamSimple(map, prefix + "ToolId", this.ToolId);
            this.SetParamSimple(map, prefix + "ACLType", this.ACLType);
            this.SetParamArraySimple(map, prefix + "ACLConsumerIds.", this.ACLConsumerIds);
            this.SetParamArraySimple(map, prefix + "ACLConsumerGroupIds.", this.ACLConsumerGroupIds);
        }
    }
}

