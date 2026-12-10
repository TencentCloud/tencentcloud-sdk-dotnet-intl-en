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

    public class AttachTagInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Tag ID (required). Source: Items[].TagId returned by ListTags. When Type=2 (custom tag) and CreateCustomTag=true, you can pass 0, and the server will automatically create a tag based on TagName.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagId")]
        public long? TagId{ get; set; }

        /// <summary>
        /// <p>Tag name. Required when Type=2 and CreateCustomTag=true. The server will find or create a tag by this name. For other types, this parameter is optional and is used only for logging/display.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagName")]
        public string TagName{ get; set; }

        /// <summary>
        /// <p>Tag value ID. Source: Items[].TagValues[].TagValueId returned by ListTags. For Type=1, it must already exist. For Type=2, you can pass 0 (a tag value is automatically created based on TagValue, and only one is created at a time). For Type=3, it can be 0. For Type=4, pass 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValueId")]
        public long? TagValueId{ get; set; }

        /// <summary>
        /// <p>Tag value content. For Type=1, it must already exist. For Type=2, if it is not empty, the corresponding tag value is automatically created. For Type=3, it can be empty. For Type=4, leave it empty.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValue")]
        public string TagValue{ get; set; }

        /// <summary>
        /// <p>Tag type (required). Valid values: 1 - Governance tag (both the tag and tag value must already exist), 2 - Custom tag (automatically created when CreateCustomTag=true), 3 - Attribute tag (only the tag is verified to exist), 4 - Masking tag (only the tag is verified to exist, with no tag value).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// <p>Whether to automatically create a custom tag (only valid when Type=2). true: If TagName does not exist, it is automatically created; if TagValue is not empty, the tag value is automatically created. false: No automatic creation is performed, and TagId must already exist.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateCustomTag")]
        public bool? CreateCustomTag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TagId", this.TagId);
            this.SetParamSimple(map, prefix + "TagName", this.TagName);
            this.SetParamSimple(map, prefix + "TagValueId", this.TagValueId);
            this.SetParamSimple(map, prefix + "TagValue", this.TagValue);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "CreateCustomTag", this.CreateCustomTag);
        }
    }
}

