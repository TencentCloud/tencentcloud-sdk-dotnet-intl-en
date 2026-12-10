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

    public class TranscodePlayInfo2017 : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Playback address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// Transcoding specification ID. See [transcoding parameter template](https://www.tencentcloud.com/document/product/266/33476?from_cn_redirect=1).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definition")]
        public long? Definition{ get; set; }

        /// <summary>
        /// Sum of the mean video stream bitrate and mean audio stream bitrate. Unit: bps.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bitrate")]
        public long? Bitrate{ get; set; }

        /// <summary>
        /// Maximum height of the video stream. Measurement unit: px.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public long? Height{ get; set; }

        /// <summary>
        /// Maximum video stream width in px.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public long? Width{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
            this.SetParamSimple(map, prefix + "Bitrate", this.Bitrate);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamSimple(map, prefix + "Width", this.Width);
        }
    }
}

