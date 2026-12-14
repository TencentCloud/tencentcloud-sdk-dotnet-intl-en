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

    public class VideoTrackItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Media material source of the video clip, which can be:
        /// <li>VOD media file ID.</li>
        /// <li>Download URL of other media files.</li>
        /// Note: When you use the download URL of other media files as the material source and access control (such as hotlink protection) is enabled, you need to include access control parameters (such as the hotlink protection signature) in the URL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceMedia")]
        public string SourceMedia{ get; set; }

        /// <summary>
        /// Start time of the video clip in the material file, in seconds. Default value: 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceMediaStartTime")]
        public float? SourceMediaStartTime{ get; set; }

        /// <summary>
        /// Duration of the video clip, in seconds. By default, the length of the video material itself is used, indicating that the entire material is captured. If the source file is an image, Duration must be greater than 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public float? Duration{ get; set; }

        /// <summary>
        /// Target duration of the video clip, in seconds.
        /// <li>When TargetDuration is not specified or is set to 0, the target duration is the same as Duration.</li>
        /// <li>When TargetDuration is set to a value greater than 0, the video clip will be sped up or slowed down so that the duration of the output clip equals TargetDuration.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetDuration")]
        public float? TargetDuration{ get; set; }

        /// <summary>
        /// Video origin position. Valid values:
        /// <li>Center: The coordinate origin is the center position, such as the center of the canvas.</li>
        /// Default value: Center.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoordinateOrigin")]
        public string CoordinateOrigin{ get; set; }

        /// <summary>
        /// Horizontal distance between the origin of the video clip and the origin of the canvas. Supports two formats: % and px.
        /// <li>When the string ends with %, it indicates that XPos of the video clip is at the specified percentage of the canvas width. For example, 10% means XPos is 10% of the canvas width.</li>
        /// <li>When the string ends with px, it indicates that the unit of XPos of the video clip is pixel. For example, 100px means XPos is 100 pixels.</li>
        /// Default value: 0px.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("XPos")]
        public string XPos{ get; set; }

        /// <summary>
        /// Vertical distance between the origin of the video clip and the origin of the canvas. Supports two formats: % and px.
        /// <li>When the string ends with %, it indicates that YPos of the video clip is at the specified percentage of the canvas height. For example, 10% means YPos is 10% of the canvas height.</li>
        /// <li>When the string ends with px, it indicates that the unit of YPos of the video clip is pixel. For example, 100px means YPos is 100 pixels.</li>
        /// Default value: 0px.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("YPos")]
        public string YPos{ get; set; }

        /// <summary>
        /// Width of the video clip. Supports two formats: % and px.
        /// <li>When the string ends with %, it indicates that Width of the video clip is a percentage of the canvas width. For example, 10% means Width is 10% of the canvas width.</li>
        /// <li>When the string ends with px, it indicates that the unit of Width of the video clip is pixel. For example, 100px means Width is 100 pixels.</li>
        /// <li>When both Width and Height are empty, the Width and Height of the video material itself are used.</li>
        /// <li>When Width is empty and Height is not empty, Width is scaled proportionally.</li>
        /// <li>When Width is not empty and Height is empty, Height is scaled proportionally.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public string Width{ get; set; }

        /// <summary>
        /// Height of the video clip. Supports two formats: % and px.
        /// <li>When the string ends with %, it indicates that Height of the video clip is a percentage of the canvas height. For example, 10% means Height is 10% of the canvas height;
        /// </li><li>When the string ends with px, it indicates that the unit of Height of the video clip is pixel. For example, 100px means Height is 100 pixels.</li>
        /// <li>When both Width and Height are empty, the Width and Height of the video material itself are used.</li>
        /// <li>When Width is empty and Height is not empty, Width is scaled proportionally.</li>
        /// <li>When Width is not empty and Height is empty, Height is scaled proportionally.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public string Height{ get; set; }

        /// <summary>
        /// Performs operations on the audio, such as muting.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioOperations")]
        public AudioTransform[] AudioOperations{ get; set; }

        /// <summary>
        /// Performs operations on the image, such as image rotation.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageOperations")]
        public ImageTransform[] ImageOperations{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SourceMedia", this.SourceMedia);
            this.SetParamSimple(map, prefix + "SourceMediaStartTime", this.SourceMediaStartTime);
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
            this.SetParamSimple(map, prefix + "TargetDuration", this.TargetDuration);
            this.SetParamSimple(map, prefix + "CoordinateOrigin", this.CoordinateOrigin);
            this.SetParamSimple(map, prefix + "XPos", this.XPos);
            this.SetParamSimple(map, prefix + "YPos", this.YPos);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamArrayObj(map, prefix + "AudioOperations.", this.AudioOperations);
            this.SetParamArrayObj(map, prefix + "ImageOperations.", this.ImageOperations);
        }
    }
}

