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

    public class CreateCloudNativeAPIGatewayConsumerRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Gateway instance id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>Consumer name, up to 60 characters. It must be unique within the same gateway.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Priority.</p><p>Enumeration values:</p><ul><li>High: High priority</li><li>Medium: Medium priority</li><li>Low: Low priority</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Priority")]
        public string Priority{ get; set; }

        /// <summary>
        /// <p>Consumer description, up to 200 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Call business source. Valid values: Legacy and CustomOrganization. If omitted or an empty string, Legacy is used. Legacy retains the original behavior. CustomOrganization is used for custom organization structures. This field does not replace authentication, does not change resource ownership, and does not override RequestSource. The source is stored in the request content of the operation record.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationSource")]
        public string OperationSource{ get; set; }

        /// <summary>
        /// <p>Only CustomOrganization uses Active or Disabled. The default value is Active. Legacy does not add status behavior.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Key association method. Select one of the three enumeration values. If not specified, the legacy logic is used (equivalent to None or Existing, depending on whether SecretKeyId is specified).</p><p>Valid values:</p><ul><li>Existing: Select an existing key</li><li>AutoGenerate: Automatically generate and associate a key</li><li>None: Do not associate a key for now</li></ul><p>Default value: None</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretBindType")]
        public string SecretBindType{ get; set; }

        /// <summary>
        /// <p>Parameter body for automatically generating a key. Required only when SecretBindType=&quot;AutoGenerate&quot;. Do not include it in other branches, otherwise InvalidParameterValue.CreateError is returned.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoSecretKey")]
        public AutoSecretKey AutoSecretKey{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Priority", this.Priority);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "OperationSource", this.OperationSource);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "SecretBindType", this.SecretBindType);
            this.SetParamObj(map, prefix + "AutoSecretKey.", this.AutoSecretKey);
        }
    }
}

