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

    public class AigcVideoTaskInputFileInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Input video file type. Valid values: <li>File: on-demand media file;</li> <li>Url: accessible URL;</li> <li>Base64: Base64 string of an image or transcoded video;</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>File category. Valid values:</p><ul><li>Image: image;</li><li>Video: video;</li><li>Audio: audio;</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// <p>Media file ID, the globally unique identifier of the file on VOD, assigned by the VOD backend after successful upload. You can obtain this field in the <a href="https://www.tencentcloud.com/document/product/266/7830?from_cn_redirect=1">video upload completion event notification</a> or the <a href="https://console.cloud.tencent.com/vod/media">VOD console</a>. This parameter is valid when Type is File. Description:</p><ol><li>Images less than 10M are recommended.</li><li>Image format values: jpeg, jpg, png.</li></ol>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileId")]
        public string FileId{ get; set; }

        /// <summary>
        /// <p>Accessible file URL. This parameter is valid when Type is Url.<br>Description:</p><ol><li>An image less than 10M is recommended.</li><li>Image format values: jpeg, jpg, png.</li></ol>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// <p>Accessible file Base64. This parameter is valid when Type is Base64. Description:</p><ol><li>The total size of all files must not exceed 7MB to avoid exceeding the 10MB upper limit of message size for cloud APIs after conversion to Base64.</li><li>Image format should be: jpeg, jpg, png, webp.</li><li>Video format should be: mp4, mov, avi.</li><li>Do not include prefixes such as data:image/jpeg;base64,.</li></ol>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Base64")]
        public string Base64{ get; set; }

        /// <summary>
        /// <p>Reference Type, applicable to GV, Kling, and PixVerse models.<br>Note:<br>When using the GV model, it can be used as a reference method. Available values: asset represents material, style represents style;<br>When using the Kling model and Category is Video, it can distinguish reference video types. feature represents a feature reference video, base represents the video to be edited;<br>When using the PixVerse model, it can be used for multi-image (subject) reference generation mode. Available values: subject represents subject, background represents background;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReferenceType")]
        public string ReferenceType{ get; set; }

        /// <summary>
        /// <p>Usage: Vidu subject Id.<br>Vidu subject Id: prompt can be used via @subject Id. Valid when Category is Image.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectId")]
        public string ObjectId{ get; set; }

        /// <summary>
        /// <p>Suitable for Vidu-q2 model.<br>When all images carry a subject Id, you can set a timbre Id for the subject. Valid when Category is Image. Timbre list: https://shengshu.feishu.cn/sheets/EgFvs6DShhiEBStmjzccr5gonOg</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoiceId")]
        public string VoiceId{ get; set; }

        /// <summary>
        /// <p>Whether to retain the original sound of the video. Valid when Category is Video. Values are as follows:</p><li>Enabled: retain</li><li>Disabled: not retain</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeepOriginalSound")]
        public string KeepOriginalSound{ get; set; }

        /// <summary>
        /// <p>Used to distinguish whether the input image is for <strong>first (last) frame to video</strong>, <strong>image to video</strong>, or <strong>reference to video</strong>. Available values:</p><ul><li>FirstFrame: for the first frame of first (last) frame to video or image to video;</li><li>Reference: for reference to video;</li><li>LastFrame: for the last frame of first (last) frame to video;</li></ul><p><strong>Note: FirstFrame is selected by default.</strong></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Usage")]
        public string Usage{ get; set; }

        /// <summary>
        /// <p><strong>Only effective for the multi-image (subject) reference mode of the PixVerse model</strong>. Assign a name to the image for more precise results. Usage: When this field value is "kitten", use @kitten in the Prompt to accurately describe the scenario. There must be a space after @Text, for example, @kitten run. The name referenced in the Prompt must be identical to this field.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamSimple(map, prefix + "FileId", this.FileId);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "Base64", this.Base64);
            this.SetParamSimple(map, prefix + "ReferenceType", this.ReferenceType);
            this.SetParamSimple(map, prefix + "ObjectId", this.ObjectId);
            this.SetParamSimple(map, prefix + "VoiceId", this.VoiceId);
            this.SetParamSimple(map, prefix + "KeepOriginalSound", this.KeepOriginalSound);
            this.SetParamSimple(map, prefix + "Usage", this.Usage);
            this.SetParamSimple(map, prefix + "Text", this.Text);
        }
    }
}

