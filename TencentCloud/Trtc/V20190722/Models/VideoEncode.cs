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

namespace TencentCloud.Trtc.V20190722.Models
{
    using System.Collections.Generic;

    public class VideoEncode : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The width of the output stream (pixels). This parameter is required if audio and video are relayed. Value range: [0, 1920].
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public ulong? Width{ get; set; }

        /// <summary>
        /// Output stream is high and required for audio and video output. value ranges from 0 to 1920. unit: pixel value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public ulong? Height{ get; set; }

        /// <summary>
        /// The frame rate (fps) of the output stream. This parameter is required if audio and video are relayed. Value range: [0, 60].
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fps")]
        public ulong? Fps{ get; set; }

        /// <summary>
        /// The bitrate (Kbps) of the output stream. This parameter is required if audio and video are relayed. Value range: [0, 10000].
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BitRate")]
        public ulong? BitRate{ get; set; }

        /// <summary>
        /// The GOP (seconds) of the output stream. This parameter is required if audio and video are relayed. Value range: [1, 5].
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gop")]
        public ulong? Gop{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamSimple(map, prefix + "Fps", this.Fps);
            this.SetParamSimple(map, prefix + "BitRate", this.BitRate);
            this.SetParamSimple(map, prefix + "Gop", this.Gop);
        }
    }
}

