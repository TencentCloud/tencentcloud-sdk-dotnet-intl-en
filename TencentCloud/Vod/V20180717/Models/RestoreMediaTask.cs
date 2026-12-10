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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class RestoreMediaTask : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// File ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileId")]
        public string FileId{ get; set; }

        /// <summary>
        /// Original storage type of the file.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginalStorageClass")]
        public string OriginalStorageClass{ get; set; }

        /// <summary>
        /// Target storage type of the file. For temporary retrieval, the target storage class is the same as the original storage class.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetStorageClass")]
        public string TargetStorageClass{ get; set; }

        /// <summary>
        /// Retrieval mode. Valid values:
        /// <li>Expedited: speed mode</li>
        /// <li>Standard: standard mode</li>
        /// <li>Bulk: batch mode</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestoreTier")]
        public string RestoreTier{ get; set; }

        /// <summary>
        /// Temporary retrieval replica validity period in days. For permanent retrieval, the value is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestoreDay")]
        public long? RestoreDay{ get; set; }

        /// <summary>
        /// Deprecated.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        [System.Obsolete]
        public long? Status{ get; set; }

        /// <summary>
        /// Deprecated.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        [System.Obsolete]
        public string Message{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileId", this.FileId);
            this.SetParamSimple(map, prefix + "OriginalStorageClass", this.OriginalStorageClass);
            this.SetParamSimple(map, prefix + "TargetStorageClass", this.TargetStorageClass);
            this.SetParamSimple(map, prefix + "RestoreTier", this.RestoreTier);
            this.SetParamSimple(map, prefix + "RestoreDay", this.RestoreDay);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Message", this.Message);
        }
    }
}

