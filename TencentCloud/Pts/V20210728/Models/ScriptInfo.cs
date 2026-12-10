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

namespace TencentCloud.Pts.V20210728.Models
{
    using System.Collections.Generic;

    public class ScriptInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Filename.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// File size.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Size")]
        public long? Size{ get; set; }

        /// <summary>
        /// File type.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Update time.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedAt")]
        public string UpdatedAt{ get; set; }

        /// <summary>
        /// Base64-encoded file content.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncodedContent")]
        public string EncodedContent{ get; set; }

        /// <summary>
        /// Base64-encoded har structure.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncodedHttpArchive")]
        public string EncodedHttpArchive{ get; set; }

        /// <summary>
        /// Script weight, range 1-100.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadWeight")]
        public long? LoadWeight{ get; set; }

        /// <summary>
        /// File ID.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileId")]
        public string FileId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Size", this.Size);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "UpdatedAt", this.UpdatedAt);
            this.SetParamSimple(map, prefix + "EncodedContent", this.EncodedContent);
            this.SetParamSimple(map, prefix + "EncodedHttpArchive", this.EncodedHttpArchive);
            this.SetParamSimple(map, prefix + "LoadWeight", this.LoadWeight);
            this.SetParamSimple(map, prefix + "FileId", this.FileId);
        }
    }
}

