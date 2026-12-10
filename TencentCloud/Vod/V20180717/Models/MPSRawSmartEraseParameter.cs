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

    public class MPSRawSmartEraseParameter : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Removal Type</p><ul><li>subtitle removal</li><li>watermark removal</li><li>privacy protection</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EraseType")]
        public string EraseType{ get; set; }

        /// <summary>
        /// <p>Subtitle erasing configuration;<br>This field is required when the value of EraseType is set to subtitle.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EraseSubtitleConfig")]
        public MPSSmartEraseSubtitleConfig EraseSubtitleConfig{ get; set; }

        /// <summary>
        /// <p>Watermark erasing configuration.<br>This field is required when the value of EraseType is set to watermark.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EraseWatermarkConfig")]
        public MPSSmartEraseWatermarkConfig EraseWatermarkConfig{ get; set; }

        /// <summary>
        /// <p>Privacy protection configuration.<br>This field is required when the value of EraseType is privacy.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErasePrivacyConfig")]
        public MPSSmartErasePrivacyConfig ErasePrivacyConfig{ get; set; }

        /// <summary>
        /// <p>id of the subtitle removal suppression template.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleEmbedId")]
        public long? SubtitleEmbedId{ get; set; }

        /// <summary>
        /// <p>Suppression configuration, enabled by default, moves subtitles back to the original subtitle position.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseOriginalPos")]
        public long? UseOriginalPos{ get; set; }

        /// <summary>
        /// <p>Suppression configuration, enabled by default. When enabled, use the original subtitle font size.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseOriginalSize")]
        public long? UseOriginalSize{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EraseType", this.EraseType);
            this.SetParamObj(map, prefix + "EraseSubtitleConfig.", this.EraseSubtitleConfig);
            this.SetParamObj(map, prefix + "EraseWatermarkConfig.", this.EraseWatermarkConfig);
            this.SetParamObj(map, prefix + "ErasePrivacyConfig.", this.ErasePrivacyConfig);
            this.SetParamSimple(map, prefix + "SubtitleEmbedId", this.SubtitleEmbedId);
            this.SetParamSimple(map, prefix + "UseOriginalPos", this.UseOriginalPos);
            this.SetParamSimple(map, prefix + "UseOriginalSize", this.UseOriginalSize);
        }
    }
}

