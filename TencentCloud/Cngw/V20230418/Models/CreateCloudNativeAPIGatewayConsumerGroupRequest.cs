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

    public class CreateCloudNativeAPIGatewayConsumerGroupRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Gateway instance id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>Consumer group name, up to 60 characters. It must be unique within the same gateway.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Enablement status.</p><p>Enumeration values:</p><ul><li>Enable: Enable</li><li>Disable: Disable</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Consumer group description, up to 200 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Call business source. Valid values: Legacy and CustomOrganization. If omitted or an empty string, Legacy is used. Legacy retains the original behavior. CustomOrganization is used for custom organization structures. This field does not replace authentication, does not change resource ownership, and does not override RequestSource. The source is stored in the request content of the operation record.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationSource")]
        public string OperationSource{ get; set; }

        /// <summary>
        /// <p>Used only for CustomOrganization. 1–32 UUIDs of custom parent departments under the current gateway. Multiple parent relationships are fully retained. If omitted, the custom root is used. An empty array is invalid. Synced departments or unowned groups cannot be used. This field is not used for Legacy.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentConsumerGroupIds")]
        public string[] ParentConsumerGroupIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "OperationSource", this.OperationSource);
            this.SetParamArraySimple(map, prefix + "ParentConsumerGroupIds.", this.ParentConsumerGroupIds);
        }
    }
}

