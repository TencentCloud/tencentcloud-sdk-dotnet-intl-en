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

    public class AiRecognitionTaskAsrFullTextResultOutputSubtitleItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Media asset subtitle ID, used for media asset subtitle management. It is valid only when Format is vtt.
        /// <font color=red>Note:</font> This field is invalid for tasks before 2024-11-01T10:00:00Z.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// Media asset subtitle name, used for player display. It is valid only when Format is vtt.
        /// <font color=red>Note:</font> This field is invalid for tasks before 2024-11-01T10:00:00Z.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Subtitle language.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Language")]
        public string Language{ get; set; }

        /// <summary>
        /// Subtitle file format. Valid values:
        /// <li>vtt: WebVTT subtitle file;</li>
        /// <li>srt: SRT subtitle file.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Format")]
        public string Format{ get; set; }

        /// <summary>
        /// Subtitle file Url.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Language", this.Language);
            this.SetParamSimple(map, prefix + "Format", this.Format);
            this.SetParamSimple(map, prefix + "Url", this.Url);
        }
    }
}

