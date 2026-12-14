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

    public class AigcImageTaskInputFileInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Type of the input file. Valid values: <li>File: VOD media file.</li> <li>Url: Accessible Url.</li> <li>Base64: Base64 string converted from an image or video.</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>Media file ID of the image file, which is the globally unique identifier of the file in VOD and is assigned by the VOD backend after successful upload. You can obtain this field from the <a href="https://www.tencentcloud.com/document/product/266/7830?from_cn_redirect=1">video upload completion event notification</a> or the <a href="https://console.cloud.tencent.com/vod/media">VOD console</a>. This parameter is valid only when Type is File.<br>Note:</p><ol><li>Images smaller than 7 MB are recommended.</li><li>Valid image formats: jpeg, jpg, png, and webp.</li></ol>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileId")]
        public string FileId{ get; set; }

        /// <summary>
        /// <p>Accessible file URL. This parameter is valid only when Type is Url. Note: 1. Images smaller than 7 MB are recommended. 2. Valid image formats: jpeg, jpg, png, and webp.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// <p>Accessible file Base64. This parameter is valid only when Type is Base64. Note:</p><ol><li>The total size of all files cannot exceed 7 MB to avoid exceeding the 10 MB packet size limit of cloud APIs after conversion to Base64.</li><li>Valid image formats: jpeg, jpg, png, and webp.</li><li>Do not include prefixes such as data:image/jpeg;base64,.</li></ol>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Base64")]
        public string Base64{ get; set; }

        /// <summary>
        /// <p>Description of the input image, which helps the model understand the image. This parameter is valid only for GEM 2.5 and GEM 3.0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// <p><strong>Valid only when ModelName is OG</strong>. Image type.</p><p>Valid values:</p><ul><li>mask: Image mask.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReferenceType")]
        public string ReferenceType{ get; set; }

        /// <summary>
        /// <p>Custom Id, generally used to reference a reference image in the Prompt.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "FileId", this.FileId);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "Base64", this.Base64);
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamSimple(map, prefix + "ReferenceType", this.ReferenceType);
            this.SetParamSimple(map, prefix + "Id", this.Id);
        }
    }
}

