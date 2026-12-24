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

    public class AddCloudNativeAPIGatewayConsumerGroupAuthRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Gateway instance id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>Resource type.</p><p>Enumeration values:</p><ul><li>ModelAPI: model API</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>ID of the corresponding resource.</p><ul><li>When ResourceType=ModelAPI, it is the model API ID.</li><li>When ResourceType=MCPServer, it is the MCP Server ID.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>List of consumer group IDs (each ID starting with cg-), with a length of 1 to 10.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerGroupIds")]
        public string[] ConsumerGroupIds{ get; set; }

        /// <summary>
        /// <p>Available scope of the AI gateway model.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelScopes")]
        public AIGWModelScope[] ModelScopes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamArraySimple(map, prefix + "ConsumerGroupIds.", this.ConsumerGroupIds);
            this.SetParamArrayObj(map, prefix + "ModelScopes.", this.ModelScopes);
        }
    }
}

