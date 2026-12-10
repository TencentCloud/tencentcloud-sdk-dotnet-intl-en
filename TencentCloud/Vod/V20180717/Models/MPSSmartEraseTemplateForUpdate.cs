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

    public class MPSSmartEraseTemplateForUpdate : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Unique identifier of the intelligent erasure template</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definition")]
        public long? Definition{ get; set; }

        /// <summary>
        /// <p>Length limit for the smart erasing template name: 64 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Removal Type</p><ul><li>subtitle removal</li><li>watermark removal</li><li>privacy protection</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EraseType")]
        public string EraseType{ get; set; }

        /// <summary>
        /// <p>Length limit for the description information of the smart erasing template: 256 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comment")]
        public string Comment{ get; set; }

        /// <summary>
        /// <p>Subtitle erasing configuration. It takes effect when the value of EraseType is set to subtitle, or when the value of EraseType is left unspecified but the original EraseType value of the modified template is subtitle.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EraseSubtitleConfig")]
        public MPSSmartEraseSubtitleConfig EraseSubtitleConfig{ get; set; }

        /// <summary>
        /// <p>Watermark erasing configuration. The value of EraseType can be set to watermark or left unspecified. This parameter is valid only when the value of EraseType of the corresponding template is set to watermark.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EraseWatermarkConfig")]
        public MPSSmartEraseWatermarkConfig EraseWatermarkConfig{ get; set; }

        /// <summary>
        /// <p>Privacy protection configuration. The value of EraseType can be set to privacy or left unspecified. This parameter is valid only when the value of EraseType of the corresponding template is set to privacy.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErasePrivacyConfig")]
        public MPSSmartErasePrivacyConfig ErasePrivacyConfig{ get; set; }

        /// <summary>
        /// <p>Width of the sample video or image, in pixels.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SampleWidth")]
        public ulong? SampleWidth{ get; set; }

        /// <summary>
        /// <p>Height of the sample video or image, in pixels.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SampleHeight")]
        public ulong? SampleHeight{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "EraseType", this.EraseType);
            this.SetParamSimple(map, prefix + "Comment", this.Comment);
            this.SetParamObj(map, prefix + "EraseSubtitleConfig.", this.EraseSubtitleConfig);
            this.SetParamObj(map, prefix + "EraseWatermarkConfig.", this.EraseWatermarkConfig);
            this.SetParamObj(map, prefix + "ErasePrivacyConfig.", this.ErasePrivacyConfig);
            this.SetParamSimple(map, prefix + "SampleWidth", this.SampleWidth);
            this.SetParamSimple(map, prefix + "SampleHeight", this.SampleHeight);
        }
    }
}

