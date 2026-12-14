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

    public class TagItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Primary key ID of the tag.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagId")]
        public string TagId{ get; set; }

        /// <summary>
        /// Tag name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagName")]
        public string TagName{ get; set; }

        /// <summary>
        /// Tag description.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Workspace: all - across workspaces; other values - workspace isolation.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// Management status. Valid values: 1 - UNCONTROLLED: unmanaged; 2 - SYSTEM_CONTROLLED: system-defined and managed; 3 - CUSTOMER_CONTROLLED: user-defined and managed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Control")]
        public long? Control{ get; set; }

        /// <summary>
        /// UIN of the Tencent Cloud sub-account that created the tag.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUserUin")]
        public string CreateUserUin{ get; set; }

        /// <summary>
        /// UIN of the Tencent Cloud sub-account that last modified the tag.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateUserUin")]
        public string UpdateUserUin{ get; set; }

        /// <summary>
        /// Creation time (a millisecond timestamp).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Update time (a millisecond timestamp).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// List of tag values. This parameter can be empty when TagType=4 (desensitized tag).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValues")]
        public TagValueItem[] TagValues{ get; set; }

        /// <summary>
        /// Tag type. Valid values: 1 - GOVERNANCE_LABEL: Governance tag; 2 - CUSTOM_LABEL: Custom tag; 3 - PROPERTY_LABEL: Property tag; 4 - DESENSITIZATION_LABEL: Desensitized tag.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// Tag source type. Valid values: 1 - system; 2 - custom.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceType")]
        public long? SourceType{ get; set; }

        /// <summary>
        /// Security compliance type (valid only when Type=4). Valid values: PII/GDPR/HIPAA/PCI-DSS/CCPA/PDPA.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityTypes")]
        public string[] SecurityTypes{ get; set; }

        /// <summary>
        /// Brief information of the associated desensitization policy (returned only when Type=4).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaskPolicy")]
        public TagMaskPolicyBrief MaskPolicy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TagId", this.TagId);
            this.SetParamSimple(map, prefix + "TagName", this.TagName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "Control", this.Control);
            this.SetParamSimple(map, prefix + "CreateUserUin", this.CreateUserUin);
            this.SetParamSimple(map, prefix + "UpdateUserUin", this.UpdateUserUin);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamArrayObj(map, prefix + "TagValues.", this.TagValues);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "SourceType", this.SourceType);
            this.SetParamArraySimple(map, prefix + "SecurityTypes.", this.SecurityTypes);
            this.SetParamObj(map, prefix + "MaskPolicy.", this.MaskPolicy);
        }
    }
}

