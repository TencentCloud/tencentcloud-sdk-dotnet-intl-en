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

    public class QualityEnhanceTaskOutput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// File type, for example, mp4 or flv.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileType")]
        public string FileType{ get; set; }

        /// <summary>
        /// Media file playback address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileUrl")]
        public string FileUrl{ get; set; }

        /// <summary>
        /// Media file ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileId")]
        public string FileId{ get; set; }

        /// <summary>
        /// Output filename, up to 64 characters. By default, the system generates the filename.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediaName")]
        public string MediaName{ get; set; }

        /// <summary>
        /// Category ID, used to categorize and manage media. You can create a category and obtain the category ID through the [create category](https://www.tencentcloud.com/document/product/266/7812) API.
        /// <li>Default value: 0, indicate other categories.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassId")]
        public long? ClassId{ get; set; }

        /// <summary>
        /// Expiry date of the output file. The file will be deleted after this time. It never expires by default. The format is according to the ISO 8601 standard. For details, see [ISO date format description](https://www.tencentcloud.com/document/product/266/11732?from_cn_redirect=1#I).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileType", this.FileType);
            this.SetParamSimple(map, prefix + "FileUrl", this.FileUrl);
            this.SetParamSimple(map, prefix + "FileId", this.FileId);
            this.SetParamSimple(map, prefix + "MediaName", this.MediaName);
            this.SetParamSimple(map, prefix + "ClassId", this.ClassId);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
        }
    }
}

