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

    public class RebuildMediaTargetVideoStream : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Encoding format for video streams. Optional values:
        /// <li>libx264: H.264 encoding;</li>
        /// <li>libx265: H.265 encoding;</li>
        /// <li>av1: AOMedia Video 1 encoding.</li>
        /// Default video stream encoding format: H.264.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Codec")]
        public string Codec{ get; set; }

        /// <summary>
        /// Bitrate of video stream. Value range: 0 and [128, 35000]. Unit: kbps.
        /// When the value is 0, VOD automatically sets the bitrate.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bitrate")]
        public long? Bitrate{ get; set; }

        /// <summary>
        /// Video frame rate. Value range: [0, 100]. Unit: Hz. A value of 0 means the frame rate is consistent with the original video.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fps")]
        public long? Fps{ get; set; }

        /// <summary>
        /// Resolution adaptation. Available values:
        /// <li>open: enabled. At this point, Width represents the long side of the video, and Height represents the short side of the video;</li>
        /// <li>close: closed. At this point, Width represents the width of the video, and Height indicates the height of the video.</li>
        /// 
        /// Default value: open.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResolutionAdaptive")]
        public string ResolutionAdaptive{ get; set; }

        /// <summary>
        /// Maximum value of the video stream width (or long edge) in px. Value range: 0 and [128, 4096].
        /// <li>If both Width and Height are 0, the resolution is the same as the source.</li>
        /// <li>If Width is 0 but Height is not 0, the width will be proportionally scaled.</li>
        /// <li>If Width is not 0 but Height is 0, the height will be proportionally scaled.</li>
        /// <li>If both Width and Height are not 0, the resolution is as specified by the user.</li>
        /// 
        /// Default value: 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public long? Width{ get; set; }

        /// <summary>
        /// Maximum height (or short side) of the video stream. Value range: 0 and [128, 4096]. Unit: px.
        /// <li>If both Width and Height are 0, the resolution is the same as the source.</li>
        /// <li>If Width is 0 but Height is not 0, the width will be proportionally scaled.</li>
        /// <li>If Width is not 0 but Height is 0, the height will be proportionally scaled.</li>
        /// <li>If both Width and Height are not 0, the resolution is as specified by the user.</li>
        /// 
        /// Default value: 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public long? Height{ get; set; }

        /// <summary>
        /// Filling method. When the video stream configuration width and height parameters are inconsistent with the aspect ratio of the original video, the processing method for transcoding is "padding". Optional filling modes:
        /// <li>stretch: Stretch each frame to fill the entire screen, possibly causing the transcoded video to be "squashed" or "stretched";</li>
        /// <li>black: black bars, maintain video aspect ratio, edges filled with black.</li>
        /// 
        /// Default value: stretch.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FillType")]
        public string FillType{ get; set; }

        /// <summary>
        /// Interval between I-frames, in frames. Value range: 0 and [1, 100000].
        /// If this parameter is 0 or left blank, the system will automatically set the GOP length.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gop")]
        public long? Gop{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Codec", this.Codec);
            this.SetParamSimple(map, prefix + "Bitrate", this.Bitrate);
            this.SetParamSimple(map, prefix + "Fps", this.Fps);
            this.SetParamSimple(map, prefix + "ResolutionAdaptive", this.ResolutionAdaptive);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamSimple(map, prefix + "FillType", this.FillType);
            this.SetParamSimple(map, prefix + "Gop", this.Gop);
        }
    }
}

