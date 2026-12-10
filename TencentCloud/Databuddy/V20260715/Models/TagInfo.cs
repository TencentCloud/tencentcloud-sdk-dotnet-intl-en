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

    public class TagInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Tag ID (required as an input parameter).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelId")]
        public string LabelId{ get; set; }

        /// <summary>
        /// Tag name (required as an input parameter).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelName")]
        public string LabelName{ get; set; }

        /// <summary>
        /// <p>Tag type (required as an input parameter).</p><p>Valid values:</p><ul><li>1: GOVERNANCE_LABEL: Governance label (manually created on the tag management page)</li><li>2: CUSTOM_LABEL: Custom label (automatically created during tagging)</li><li>3: PROPERTY_LABEL: Property label (Key-Value pair)</li><li>4: DESENSITIZATION_LABEL: Desensitization label (bound to a desensitization policy)</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// Tag value ID (optional). It can be 0 for property labels. It is optional when LabelType=4 (desensitization label).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelValueId")]
        public string LabelValueId{ get; set; }

        /// <summary>
        /// Tag value (optional). It is optional when LabelType=4 (desensitization label).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelValue")]
        public string LabelValue{ get; set; }

        /// <summary>
        /// [Output parameter only. Do not specify it as an input parameter.] Indicates whether the tag has been physically deleted (true = deleted).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDeleted")]
        public bool? IsDeleted{ get; set; }

        /// <summary>
        /// [Input parameter only. Not returned as an output parameter.] Indicates whether to automatically create a custom label (optional, default: false). true: If LabelName is not empty and the label does not exist, a custom label with LabelType=2 (CUSTOM_LABEL) is automatically created. false: Only existing labels are used for tagging, and an error is reported if the label does not exist.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateCustomLabel")]
        public bool? CreateCustomLabel{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LabelId", this.LabelId);
            this.SetParamSimple(map, prefix + "LabelName", this.LabelName);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "LabelValueId", this.LabelValueId);
            this.SetParamSimple(map, prefix + "LabelValue", this.LabelValue);
            this.SetParamSimple(map, prefix + "IsDeleted", this.IsDeleted);
            this.SetParamSimple(map, prefix + "CreateCustomLabel", this.CreateCustomLabel);
        }
    }
}

