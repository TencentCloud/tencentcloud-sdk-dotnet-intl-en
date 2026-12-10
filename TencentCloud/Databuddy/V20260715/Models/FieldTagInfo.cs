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

    public class FieldTagInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Field name (required); In the label clearing scenario (LabelId=-1), it is the name of the field to be cleared.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldName")]
        public string FieldName{ get; set; }

        /// <summary>
        /// <p>Tag ID</p><p>Special value: -1 indicates "clear tag", which only takes effect in the BatchAttachAssetTag API: The server will clear all existing field tags under this FieldName. When -1 is used, FieldName is required, and other fields can be left empty.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelId")]
        public string LabelId{ get; set; }

        /// <summary>
        /// Tag name (optional)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelName")]
        public string LabelName{ get; set; }

        /// <summary>
        /// <p>Tag type</p><p>Valid values:</p><ul><li>1: GOVERNANCE_LABEL: Governance tag</li><li>2: CUSTOM_LABEL: Custom tag</li><li>3: PROPERTY_LABEL: Property tag</li><li>4: DESENSITIZATION_LABEL: Desensitization tag</li></ul><p>Field tagging rule: LabelValue is required for non-desensitization tags (1/2/3); LabelValue can be empty for desensitization tags (4).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelType")]
        public long? LabelType{ get; set; }

        /// <summary>
        /// Field type (optional), such as string, int, bigint, etc.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldType")]
        public string FieldType{ get; set; }

        /// <summary>
        /// Tag value ID (optional); Recommended for non-desensitization tags (LabelType!=4); Can be 0 for property tags (LabelType=3); Can be left empty for desensitization tags (LabelType=4) and the clear tag scenario (LabelId=-1).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelValueId")]
        public string LabelValueId{ get; set; }

        /// <summary>
        /// Tag value; Required for non-desensitization tags (LabelType!=4), for example, governance/custom/property tags all need to carry business semantic values; Can be empty for desensitization tags (LabelType=4) and the clear tag scenario (LabelId=-1).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelValue")]
        public string LabelValue{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FieldName", this.FieldName);
            this.SetParamSimple(map, prefix + "LabelId", this.LabelId);
            this.SetParamSimple(map, prefix + "LabelName", this.LabelName);
            this.SetParamSimple(map, prefix + "LabelType", this.LabelType);
            this.SetParamSimple(map, prefix + "FieldType", this.FieldType);
            this.SetParamSimple(map, prefix + "LabelValueId", this.LabelValueId);
            this.SetParamSimple(map, prefix + "LabelValue", this.LabelValue);
        }
    }
}

