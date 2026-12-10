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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class CreateTagInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Tag name (required, up to 255 characters).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Tag description (optional, up to 1,000 characters).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Management status (optional, default: 1, unmanaged).</p><p>Valid values:</p><ul><li>1: UNCONTROLLED: unmanaged</li><li>2: SYSTEM_CONTROLLED: system-defined and managed</li><li>3: CUSTOMER_CONTROLLED: user-defined and managed</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Control")]
        public long? Control{ get; set; }

        /// <summary>
        /// <p>List of tag values (optional). This parameter is optional when Type=4 (desensitization tag).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValues")]
        public CreateTagValueInfo[] TagValues{ get; set; }

        /// <summary>
        /// <p>Tag type.</p><p>Valid values:</p><ul><li>1: Governance tag</li><li>2: Custom tag</li><li>3: Attribute tag</li><li>4: Desensitization tag</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// <p>Tag source type.</p><p>Valid values:</p><ul><li>1: System tag</li><li>2: Custom tag</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceType")]
        public long? SourceType{ get; set; }

        /// <summary>
        /// <p>List of security compliance types. This parameter is valid only for desensitization tags (Type=4).</p><p>Valid values: PII / GDPR / HIPAA / PCI-DSS / CCPA / PDPA.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityTypes")]
        public string[] SecurityTypes{ get; set; }

        /// <summary>
        /// <p>ID of the associated desensitization policy. This parameter is valid only when Type=4 (desensitization tag), and can be empty. An empty string indicates that no policy is associated and only the tag is created.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyId")]
        public string PolicyId{ get; set; }

        /// <summary>
        /// <p>Workspace ID of the associated caller. This parameter is valid only when PolicyId is not empty.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyBindingWorkspaceId")]
        public string PolicyBindingWorkspaceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Control", this.Control);
            this.SetParamArrayObj(map, prefix + "TagValues.", this.TagValues);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "SourceType", this.SourceType);
            this.SetParamArraySimple(map, prefix + "SecurityTypes.", this.SecurityTypes);
            this.SetParamSimple(map, prefix + "PolicyId", this.PolicyId);
            this.SetParamSimple(map, prefix + "PolicyBindingWorkspaceId", this.PolicyBindingWorkspaceId);
        }
    }
}

