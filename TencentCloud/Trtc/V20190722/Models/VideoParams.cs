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

    public class VideoParams : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The video width in pixels. The value of this parameter cannot be larger than 1920, and the result of multiplying `Width` and `Height` cannot exceed 1920 x 1080. The default value is `360`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public ulong? Width{ get; set; }

        /// <summary>
        /// The video height in pixels. The value of this parameter cannot be larger than 1920, and the result of multiplying `Width` and `Height` cannot exceed 1920 x 1080. The default value is `640`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public ulong? Height{ get; set; }

        /// <summary>
        /// The video frame rate. Value range: [1, 60]. Default: 15.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fps")]
        public ulong? Fps{ get; set; }

        /// <summary>
        /// The video bitrate (bps). Value range: [64000, 8192000]. Default: 550000.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BitRate")]
        public ulong? BitRate{ get; set; }

        /// <summary>
        /// The keyframe interval (seconds). Default value: 10.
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

