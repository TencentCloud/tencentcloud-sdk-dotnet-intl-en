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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class MediaVideoStreamItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Bitrate of the video stream. Unit: bps.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bitrate")]
        public long? Bitrate{ get; set; }

        /// <summary>
        /// Height of the video stream. Unit: px.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public long? Height{ get; set; }

        /// <summary>
        /// Video stream width. Unit: px.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public long? Width{ get; set; }

        /// <summary>
        /// Video stream encoding format, for example, h264.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Codec")]
        public string Codec{ get; set; }

        /// <summary>
        /// Frame rate. Measurement unit: hz.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fps")]
        public long? Fps{ get; set; }

        /// <summary>
        /// Colorspace.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColorPrimaries")]
        public string ColorPrimaries{ get; set; }

        /// <summary>
        /// Colorspace.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColorSpace")]
        public string ColorSpace{ get; set; }

        /// <summary>
        /// Colorspace.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColorTransfer")]
        public string ColorTransfer{ get; set; }

        /// <summary>
        /// HDR type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HdrType")]
        public string HdrType{ get; set; }

        /// <summary>
        /// Video Codecs.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Codecs")]
        public string Codecs{ get; set; }

        /// <summary>
        /// Numerator of the frame rate.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FpsNumerator")]
        public long? FpsNumerator{ get; set; }

        /// <summary>
        /// Denominator of the frame rate.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FpsDenominator")]
        public long? FpsDenominator{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Bitrate", this.Bitrate);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Codec", this.Codec);
            this.SetParamSimple(map, prefix + "Fps", this.Fps);
            this.SetParamSimple(map, prefix + "ColorPrimaries", this.ColorPrimaries);
            this.SetParamSimple(map, prefix + "ColorSpace", this.ColorSpace);
            this.SetParamSimple(map, prefix + "ColorTransfer", this.ColorTransfer);
            this.SetParamSimple(map, prefix + "HdrType", this.HdrType);
            this.SetParamSimple(map, prefix + "Codecs", this.Codecs);
            this.SetParamSimple(map, prefix + "FpsNumerator", this.FpsNumerator);
            this.SetParamSimple(map, prefix + "FpsDenominator", this.FpsDenominator);
        }
    }
}

