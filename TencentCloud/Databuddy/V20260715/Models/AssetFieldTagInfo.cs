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

    public class AssetFieldTagInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Tag ID. Special value: -1 indicates clearing the tag, and the server clears all field tags under this FieldName.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagId")]
        public long? TagId{ get; set; }

        /// <summary>
        /// Tag name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagName")]
        public string TagName{ get; set; }

        /// <summary>
        /// Tag type. Valid values: 1-governance tag, 2-custom tag, 3-attribute tag, 4-desensitization tag.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// Field name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldName")]
        public string FieldName{ get; set; }

        /// <summary>
        /// Field type, such as string and int.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldType")]
        public string FieldType{ get; set; }

        /// <summary>
        /// Tag value ID. For attribute tags, it can be 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValueId")]
        public long? TagValueId{ get; set; }

        /// <summary>
        /// Tag value. Required for non-desensitization tags.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValue")]
        public string TagValue{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TagId", this.TagId);
            this.SetParamSimple(map, prefix + "TagName", this.TagName);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "FieldName", this.FieldName);
            this.SetParamSimple(map, prefix + "FieldType", this.FieldType);
            this.SetParamSimple(map, prefix + "TagValueId", this.TagValueId);
            this.SetParamSimple(map, prefix + "TagValue", this.TagValue);
        }
    }
}

