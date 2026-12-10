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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class MiniTagItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Tag display color.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Color")]
        public string Color{ get; set; }

        /// <summary>
        /// Tag description.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Tag ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public ulong? ID{ get; set; }

        /// <summary>
        /// Tag key (Chinese).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagKey")]
        public string TagKey{ get; set; }

        /// <summary>
        /// Tag value (Chinese).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValue")]
        public string TagValue{ get; set; }

        /// <summary>
        /// Tag key (English).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagKeyEn")]
        public string TagKeyEn{ get; set; }

        /// <summary>
        /// Tag value (English).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValueEn")]
        public string TagValueEn{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Color", this.Color);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "TagKey", this.TagKey);
            this.SetParamSimple(map, prefix + "TagValue", this.TagValue);
            this.SetParamSimple(map, prefix + "TagKeyEn", this.TagKeyEn);
            this.SetParamSimple(map, prefix + "TagValueEn", this.TagValueEn);
        }
    }
}

