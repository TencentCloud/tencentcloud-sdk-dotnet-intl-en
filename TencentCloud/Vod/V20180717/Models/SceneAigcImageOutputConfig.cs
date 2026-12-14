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

    public class SceneAigcImageOutputConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Storage mode</p><p>Valid values:</p><ul><li>Temporary: Temporary storage. The generated video file will not be stored in VOD. A temporary access URL valid for 7 days can be obtained in the event notification.</li><li>Permanent: Permanent storage. The generated video file will be stored in VOD. The FileId can be obtained in the event notification.</li></ul><p>Default value: Temporary</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageMode")]
        public string StorageMode{ get; set; }

        /// <summary>
        /// <p>Output file name, up to 64 characters. If not specified, the system will generate a file name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediaName")]
        public string MediaName{ get; set; }

        /// <summary>
        /// <p>Category ID for media category management. You can create a category and obtain the category ID through the <a href="https://www.tencentcloud.com/document/product/266/7812?from_cn_redirect=1">Create Category</a> API.</p><li>Default value: 0, which indicates Other.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassId")]
        public long? ClassId{ get; set; }

        /// <summary>
        /// <p>Expiration time of the output file. The file will be deleted after the expiration time. By default, the file never expires. The time is in ISO 8601 format. For details, see <a href="https://www.tencentcloud.com/document/product/266/11732?from_cn_redirect=1#I">ISO Date Format</a>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// <p>Specifies the aspect ratio of the generated image. The input format is W:H.<br>This field is valid in the following scenarios:</p><ul><li>Product image generation. Valid values: 1:1, 3:2, 2:3, 3:4, 4:3, 4:5, 5:4, 16:9, 9:16, and 21:9.</li><li>AI image expansion. Valid values: 1:1, 3:2, 2:3, 3:4, 4:3, 4:5, 5:4, 9:16, 16:9, and 21:9. This parameter can be used together with ImageWidth and ImageHeight. The rules are as follows: <ol><li>If only AspectRatio is specified, adaptive adjustment is performed based on the input image.</li><li>If AspectRatio and ImageWidth are specified, ImageHeight is calculated from the two, and vice versa.</li><li>If AspectRatio, ImageWidth, and ImageHeight are all specified, ImageWidth and ImageHeight take precedence.</li></ol></li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AspectRatio")]
        public string AspectRatio{ get; set; }

        /// <summary>
        /// <p>Output image encoding format parameter.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncodeConfig")]
        public ImageSceneAigcEncodeConfig EncodeConfig{ get; set; }

        /// <summary>
        /// <p>Output image width. <strong>This field is valid only for <code>outpainting (AI image expansion)</code> and <code>ai_try_on (AI outfit change)</code> scenarios</strong>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageWidth")]
        public ulong? ImageWidth{ get; set; }

        /// <summary>
        /// <p>Output image height. <strong>This field is valid only for <code>outpainting (AI image expansion)</code> and <code>ai_try_on (AI outfit change)</code> scenarios</strong>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageHeight")]
        public ulong? ImageHeight{ get; set; }

        /// <summary>
        /// <p>Output resolution. This field is valid only for the <code>ai_try_on</code> scenario. Valid values: 1K, 2K, and 4K.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resolution")]
        public string Resolution{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StorageMode", this.StorageMode);
            this.SetParamSimple(map, prefix + "MediaName", this.MediaName);
            this.SetParamSimple(map, prefix + "ClassId", this.ClassId);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "AspectRatio", this.AspectRatio);
            this.SetParamObj(map, prefix + "EncodeConfig.", this.EncodeConfig);
            this.SetParamSimple(map, prefix + "ImageWidth", this.ImageWidth);
            this.SetParamSimple(map, prefix + "ImageHeight", this.ImageHeight);
            this.SetParamSimple(map, prefix + "Resolution", this.Resolution);
        }
    }
}

