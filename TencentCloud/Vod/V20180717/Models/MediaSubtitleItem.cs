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

    public class MediaSubtitleItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Unique identifier of the subtitle.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// Subtitle name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Subtitle language. Common values are as follows:
        /// <li>zh: Chinese;</li>
        /// <li>en: English;</li>
        /// <li>ja: Japanese;</li>
        /// <li>ko: Korean;</li>
        /// <li>vi: Vietnamese;</li>
        /// <li>ms: Malay;</li>
        /// <li>th: Thai;</li>
        /// <li>pt: Portuguese;</li>
        /// <li>tr: Turkish;</li>
        /// <li>ar: Arabic;</li>
        /// <li>es: Spanish;</li>
        /// <li>hi: Hindi;</li>
        /// <li>fr: French.</li>
        /// For other values, see [RFC5646](https://tools.ietf.org/html/rfc5646).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Language")]
        public string Language{ get; set; }

        /// <summary>
        /// Subtitle format. Valid values:
        /// <li>vtt</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Format")]
        public string Format{ get; set; }

        /// <summary>
        /// Subtitle URL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// Subtitle source. Value range:
        /// <li>UserUploaded: user upload;</li>
        /// <li>AIRecognition: AI recognition through speech recognition or speech translation generation.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }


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
            this.SetParamSimple(map, prefix + "Source", this.Source);
        }
    }
}

