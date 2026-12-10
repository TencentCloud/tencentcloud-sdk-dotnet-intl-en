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

    public class UpdateTagValueInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Tag value ID (required). 0 indicates a new tag value. Source: TagValueId in Items[].TagValues[] returned by ListTags.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValueId")]
        public long? TagValueId{ get; set; }

        /// <summary>
        /// Tag value content (optional; if not passed, the original value is retained).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValue")]
        public string TagValue{ get; set; }

        /// <summary>
        /// Tag value weight (optional; if not passed, the original value is retained).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Weight")]
        public long? Weight{ get; set; }

        /// <summary>
        /// Deletion flag: true - Deletes the tag value, false - Retains it.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteFlag")]
        public bool? DeleteFlag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TagValueId", this.TagValueId);
            this.SetParamSimple(map, prefix + "TagValue", this.TagValue);
            this.SetParamSimple(map, prefix + "Weight", this.Weight);
            this.SetParamSimple(map, prefix + "DeleteFlag", this.DeleteFlag);
        }
    }
}

