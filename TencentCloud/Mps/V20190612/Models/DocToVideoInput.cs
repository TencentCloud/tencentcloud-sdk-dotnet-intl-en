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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class DocToVideoInput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Document link for video generation.</p><p>Supported document types: pdf, pptx, docx, png, jpg<br>Document count limit: 3<br>Document size limit: 10MB<br>Document page limit: 100</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileUrl")]
        public string[] FileUrl{ get; set; }

        /// <summary>
        /// <p>Prompt information for video generation.</p><p>Prompt length limit: 2,000 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompt")]
        public string Prompt{ get; set; }

        /// <summary>
        /// <p>Document-to-video model version number</p><p>Enumeration values:</p><ul><li>1.0: 1.0</li><li>1.0-lite: 1.0-lite</li></ul><p>Default value: 1.0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelVersion")]
        public string ModelVersion{ get; set; }

        /// <summary>
        /// <p>Documentation generation video model name</p><p>Enumeration values:</p><ul><li>WAND: WAND</li></ul><p>Default value: WAND</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>Aspect ratio of the generated video.</p><p>Enumeration values: </p><ul><li>16:9: 16:9</li><li>9:16: 9:16</li><li>1:1: 1:1</li></ul><p>Default value: 16:9</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ratio")]
        public string Ratio{ get; set; }

        /// <summary>
        /// <p>Language of the generated video.</p><p>Enumeration values: </p><ul><li>zh: Chinese</li><li>en: English</li><li>ja: Japanese</li><li>ko: Korean</li><li>ru: Russian</li><li>fr: French</li><li>es: Spanish</li><li>de: German</li></ul><p>Default value: zh</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Language")]
        public string Language{ get; set; }

        /// <summary>
        /// <p>Video duration for reference.</p><p>This is not an exact duration; it serves as a reference for the LLM only.</p><p>Range: [15, 1200]</p><p>Unit: second</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReferenceDuration")]
        public long? ReferenceDuration{ get; set; }

        /// <summary>
        /// <p>Whether the AI dubbing feature is enabled.</p><p>Default value: false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableTTS")]
        public bool? EnableTTS{ get; set; }

        /// <summary>
        /// <p>Voice ID. Valid only when AI dubbing feature is enabled.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoiceId")]
        public string VoiceId{ get; set; }

        /// <summary>
        /// <p>Whether PPTX high-fidelity clone mode is enabled.</p><p>When enabled, the content of the input PPTX document will be cloned as much as possible, but perfect cloning is not possible.<br>Animated effects cannot be cloned temporarily.</p><p>When enabled, ensure the input document contains at least one PPTX document.<br>If there are multiple PPTX documents, only the first document will be cloned with high fidelity.</p><p>Default value: false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PPTXFidelity")]
        public bool? PPTXFidelity{ get; set; }

        /// <summary>
        /// <p>Video generation mode.</p><p>Enumeration values:</p><ul><li>stage: Generation mode upon confirmation</li><li>auto: End-to-end direct generation mode</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// <p>Background image information used to generate the video.</p><p>It only takes effect when PreserveLayout is false.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Background")]
        public DocToVideoBackgroundInfo Background{ get; set; }

        /// <summary>
        /// <p>Watermark image information for video generation.</p><p>It only takes effect when PreserveLayout is false.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Watermark")]
        public DocToVideoWatermarkInfo Watermark{ get; set; }

        /// <summary>
        /// <p>Whether subtitle generation is enabled.</p><p>Default value: false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableCaption")]
        public bool? EnableCaption{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "FileUrl.", this.FileUrl);
            this.SetParamSimple(map, prefix + "Prompt", this.Prompt);
            this.SetParamSimple(map, prefix + "ModelVersion", this.ModelVersion);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "Ratio", this.Ratio);
            this.SetParamSimple(map, prefix + "Language", this.Language);
            this.SetParamSimple(map, prefix + "ReferenceDuration", this.ReferenceDuration);
            this.SetParamSimple(map, prefix + "EnableTTS", this.EnableTTS);
            this.SetParamSimple(map, prefix + "VoiceId", this.VoiceId);
            this.SetParamSimple(map, prefix + "PPTXFidelity", this.PPTXFidelity);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamObj(map, prefix + "Background.", this.Background);
            this.SetParamObj(map, prefix + "Watermark.", this.Watermark);
            this.SetParamSimple(map, prefix + "EnableCaption", this.EnableCaption);
        }
    }
}

