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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class ChildTemplateInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Adaptive bitrate transcoding template, sub-template Id.<br>When used as an input parameter, fill in this field to update a sub-template; Otherwise, a new sub-template will be created.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public long? TemplateId{ get; set; }

        /// <summary>
        /// <p>Sub-template name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateName")]
        public string TemplateName{ get; set; }

        /// <summary>
        /// <p>Video codec: h264/h265/origin. Default value: origin.</p><p>origin: Keep the original codec.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vcodec")]
        public string Vcodec{ get; set; }

        /// <summary>
        /// <p>Video bitrate. Value range: 0kbps - 8000kbps.<br>0 means keeping the original bitrate.<br>Note: Transcoding templates require a unique bitrate, so the final saved bitrate may differ from the input bitrate.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoBitrate")]
        public long? VideoBitrate{ get; set; }

        /// <summary>
        /// <p>Width. Default value: 0.<br>Value range: [0-3000].<br>The value must be a multiple of 2. 0 means the original width.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public long? Width{ get; set; }

        /// <summary>
        /// <p>Height. Default value: 0.<br>Value range: [0-3000].<br>The value must be a multiple of 2. 0 means the original height.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public long? Height{ get; set; }

        /// <summary>
        /// <p>Frame rate. Default value: 0.<br>Range: 0-60fps.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fps")]
        public long? Fps{ get; set; }

        /// <summary>
        /// <p>Keyframe interval, in seconds.<br>Default value: original interval.<br>Value range: 2-6.<br>All sub-templates under the same parent template must have the same gop, and gop is required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gop")]
        public long? Gop{ get; set; }

        /// <summary>
        /// <p>Whether to keep the video. 0: No; 1: Yes. Default value: 1.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedVideo")]
        public long? NeedVideo{ get; set; }

        /// <summary>
        /// <p>Whether to keep the audio. 0: No; 1: Yes. Default value: 1.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedAudio")]
        public long? NeedAudio{ get; set; }

        /// <summary>
        /// <p>Whether to use the original bitrate when the specified bitrate &gt; the original bitrate.<br>0: No; 1: Yes.<br>Default value: 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BitrateToOrig")]
        public long? BitrateToOrig{ get; set; }

        /// <summary>
        /// <p>Whether to use the original height when the specified height &gt; the original height.<br>0: No; 1: Yes.<br>Default value: 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeightToOrig")]
        public long? HeightToOrig{ get; set; }

        /// <summary>
        /// <p>Whether to use the original frame rate when the specified frame rate &gt; the original frame rate.<br>0: No; 1: Yes.<br>Default value: 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FpsToOrig")]
        public long? FpsToOrig{ get; set; }

        /// <summary>
        /// <p>Whether to use the short side as the height. 0: No; 1: Yes. Default value: 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShortEdgeAsHeight")]
        public long? ShortEdgeAsHeight{ get; set; }

        /// <summary>
        /// <p>HLS segment type.<br>Valid values: ts and fmp4.<br>Note: This parameter takes effect only when the encoding method is H.265.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HlsContainerFormat")]
        public string HlsContainerFormat{ get; set; }

        /// <summary>
        /// <p>Encoding tag.<br>Valid values: hvc1 and hev1.<br>Note: This parameter takes effect only when the HLS segment type is fmp4.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HlsMp4VideoCodecTag")]
        public string HlsMp4VideoCodecTag{ get; set; }

        /// <summary>
        /// <p>Substream audio coding type. Default value: Auto.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Acodec")]
        public string Acodec{ get; set; }

        /// <summary>
        /// <p>Substream audio bitrate</p><p>Unit: Kbps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioBitrate")]
        public long? AudioBitrate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "TemplateName", this.TemplateName);
            this.SetParamSimple(map, prefix + "Vcodec", this.Vcodec);
            this.SetParamSimple(map, prefix + "VideoBitrate", this.VideoBitrate);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamSimple(map, prefix + "Fps", this.Fps);
            this.SetParamSimple(map, prefix + "Gop", this.Gop);
            this.SetParamSimple(map, prefix + "NeedVideo", this.NeedVideo);
            this.SetParamSimple(map, prefix + "NeedAudio", this.NeedAudio);
            this.SetParamSimple(map, prefix + "BitrateToOrig", this.BitrateToOrig);
            this.SetParamSimple(map, prefix + "HeightToOrig", this.HeightToOrig);
            this.SetParamSimple(map, prefix + "FpsToOrig", this.FpsToOrig);
            this.SetParamSimple(map, prefix + "ShortEdgeAsHeight", this.ShortEdgeAsHeight);
            this.SetParamSimple(map, prefix + "HlsContainerFormat", this.HlsContainerFormat);
            this.SetParamSimple(map, prefix + "HlsMp4VideoCodecTag", this.HlsMp4VideoCodecTag);
            this.SetParamSimple(map, prefix + "Acodec", this.Acodec);
            this.SetParamSimple(map, prefix + "AudioBitrate", this.AudioBitrate);
        }
    }
}

