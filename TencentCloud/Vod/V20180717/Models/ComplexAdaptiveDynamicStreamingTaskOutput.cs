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

    public class ComplexAdaptiveDynamicStreamingTaskOutput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Adaptive bitrate template ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definition")]
        public ulong? Definition{ get; set; }

        /// <summary>
        /// Adaptive bitrate packaging format. Available values:
        /// <li>HLS;</li>
        /// <li>MPEG-DASH.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Format")]
        public string Format{ get; set; }

        /// <summary>
        /// DRM solution type. Available values:
        /// <li>Empty string: unencrypted;</li>
        /// <li>SimpleAES;</li>
        /// <li>Widevine;</li>
        /// <li>FairPlay.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DrmType")]
        public string DrmType{ get; set; }

        /// <summary>
        /// Playback address of the adaptive bitrate stream.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
            this.SetParamSimple(map, prefix + "Format", this.Format);
            this.SetParamSimple(map, prefix + "DrmType", this.DrmType);
            this.SetParamSimple(map, prefix + "Url", this.Url);
        }
    }
}

