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

    public class UpdateTagInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Tag ID (required). Source: Items[].TagId returned by ListTags or TagIds[] returned by CreateTags.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagId")]
        public long? TagId{ get; set; }

        /// <summary>
        /// Tag name (optional; Cannot be modified for system tags with SourceType=1).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Tag description (optional).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Management status (optional; If not passed, the original value remains unchanged). Valid values: 1-UNCONTROLLED, 2-SYSTEM_CONTROLLED, 3-CUSTOMER_CONTROLLED.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Control")]
        public long? Control{ get; set; }

        /// <summary>
        /// List of tag values (optional; Cannot be modified for system tags with SourceType=1). Source of TagValues[].TagValueId: Items[].TagValues[].TagValueId returned by ListTags (0 indicates a new addition).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValues")]
        public UpdateTagValueInfo[] TagValues{ get; set; }

        /// <summary>
        /// Security specification change (only valid for Type=4 desensitization tags). If not passed, the original value remains unchanged. If SecurityTypes.Values=[] (empty array) is passed, it is explicitly cleared. If a non-empty value is passed, it is overwritten. Valid values: PII/GDPR/HIPAA/PCI-DSS/CCPA/PDPA.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityTypes")]
        public UpdateSecurityTypes SecurityTypes{ get; set; }

        /// <summary>
        /// Desensitization policy association change (only valid for Type=4 desensitization tags). If not passed, the original association remains unchanged. If PolicyId is non-empty, it is associated or replaced. If PolicyId is an empty string, it is unbound. ⚠️ A desensitization tag can be associated with only 1 desensitization policy at a time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Policy")]
        public UpdatePolicyAttaching Policy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TagId", this.TagId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Control", this.Control);
            this.SetParamArrayObj(map, prefix + "TagValues.", this.TagValues);
            this.SetParamObj(map, prefix + "SecurityTypes.", this.SecurityTypes);
            this.SetParamObj(map, prefix + "Policy.", this.Policy);
        }
    }
}

