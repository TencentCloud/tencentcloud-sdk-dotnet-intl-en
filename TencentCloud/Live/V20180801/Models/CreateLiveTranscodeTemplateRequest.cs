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

    public class CreateLiveTranscodeTemplateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Template name, for example, 900p. Only letters and digits are supported.<br>Length limit:<br>  Standard transcoding: 1-10 characters<br>  TSC transcoding: 3-10 characters</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateName")]
        public string TemplateName{ get; set; }

        /// <summary>
        /// <p>Video bitrate. Value range: 0kbps - 8000kbps.<br>0 means keeping the original bitrate.<br>Note: Transcoding templates require a unique bitrate, so the final saved bitrate may differ from the input bitrate.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoBitrate")]
        public long? VideoBitrate{ get; set; }

        /// <summary>
        /// <p>Audio coding. Default value: Auto.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Acodec")]
        public string Acodec{ get; set; }

        /// <summary>
        /// <p>Audio bitrate. Default value: 0.<br>Range: 0-500.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioBitrate")]
        public long? AudioBitrate{ get; set; }

        /// <summary>
        /// <p>Video codec: h264/h265/origin. Default value: origin.</p><p>origin: Keep the original codec.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vcodec")]
        public string Vcodec{ get; set; }

        /// <summary>
        /// <p>Template description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Whether to keep the video. 0: No; 1: Yes. Default value: 1.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedVideo")]
        public long? NeedVideo{ get; set; }

        /// <summary>
        /// <p>Width. Default value: 0.<br>Value range: [0-3000].<br>The value must be a multiple of 2. 0 means the original width.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public long? Width{ get; set; }

        /// <summary>
        /// <p>Whether to keep the audio. 0: No; 1: Yes. Default value: 1.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedAudio")]
        public long? NeedAudio{ get; set; }

        /// <summary>
        /// <p>Height. Default value: 0.<br>Value range: [0-3000].<br>The value must be a multiple of 2. 0 means the original height.<br>Required for TSC templates (when AiTransCode = 1).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public long? Height{ get; set; }

        /// <summary>
        /// <p>Frame rate. Default value: 0.<br>Range: 0-60fps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fps")]
        public long? Fps{ get; set; }

        /// <summary>
        /// <p>Keyframe interval, in seconds.<br>Default value: original interval.<br>Range: 1-6.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gop")]
        public long? Gop{ get; set; }

        /// <summary>
        /// <p>Rotation angle. Default value: 0.<br>Valid values: 0, 90, 180, and 270.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rotate")]
        public long? Rotate{ get; set; }

        /// <summary>
        /// <p>Encoding quality:<br>baseline/main/high. Default value: baseline.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Profile")]
        public string Profile{ get; set; }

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
        /// <p>Whether it is a TSC template. 0: No; 1: Yes. Default value: 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiTransCode")]
        public long? AiTransCode{ get; set; }

        /// <summary>
        /// <p>TSC video bitrate compression ratio.<br>TSC target bitrate = VideoBitrate * (1-AdaptBitratePercent)</p><p>Value range: 0.0 to 0.5<br>Smart bitrate reduction: 0.5 to 0.9.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdaptBitratePercent")]
        public float? AdaptBitratePercent{ get; set; }

        /// <summary>
        /// <p>Whether to use the short side as the height. 0: No; 1: Yes. Default value: 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShortEdgeAsHeight")]
        public long? ShortEdgeAsHeight{ get; set; }

        /// <summary>
        /// <p>DRM encryption type. Valid values: fairplay, normalaes, and widevine.<br>If this parameter is not passed or is an empty string, the previous DRM configuration is cleared.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DRMType")]
        public string DRMType{ get; set; }

        /// <summary>
        /// <p>DRM encryption items. Valid values: AUDIO, SD, HD, UHD1, and UHD2. The last four values form a group, and only one of them can be selected.<br>If this parameter is not passed or is an empty string, the previous DRM configuration is cleared.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DRMTracks")]
        public string DRMTracks{ get; set; }

        /// <summary>
        /// <p>Whether to create adaptive bitrate. Default value: 0.<br>0: No.<br>1: Yes.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAdaptiveBitRate")]
        public long? IsAdaptiveBitRate{ get; set; }

        /// <summary>
        /// <p>Adaptive bitrate, sub-transcoding template information. This parameter is valid only when IsAdaptiveBitRate is 1.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdaptiveChildren")]
        public ChildTemplateInfo[] AdaptiveChildren{ get; set; }

        /// <summary>
        /// <p>HLS segment type.<br>Valid values: ts, fmp4, and empty string.<br>Note: This parameter takes effect only when the encoding method is H.265. For non-H.265 encoding, you can set this field to an empty string.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HlsContainerFormat")]
        public string HlsContainerFormat{ get; set; }

        /// <summary>
        /// <p>Encoding tag.<br>Valid values: hvc1, hev1, and empty string.<br>Note: This parameter takes effect only when the HLS segment type is fmp4. For non-fmp4 segment types, you can set this field to an empty string.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HlsMp4VideoCodecTag")]
        public string HlsMp4VideoCodecTag{ get; set; }

        /// <summary>
        /// <p>Face blurring feature.<br>0 or not specified: Disable.<br>1: Enable.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenFaceBlur")]
        public long? OpenFaceBlur{ get; set; }

        /// <summary>
        /// <p>Loudness.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Loudness")]
        public float? Loudness{ get; set; }

        /// <summary>
        /// <p>Live subtitling template Id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleTemplateId")]
        public long? SubtitleTemplateId{ get; set; }

        /// <summary>
        /// <p>Whether to enable smart bitrate reduction. 1 indicates smart bitrate reduction. If smart bitrate reduction is enabled, AiTransCode = 1, Height = 0, VideoBitrate = 0, AdaptBitratePercent, and AudienceThreshold must be passed.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudienceDrivenTranscode")]
        public long? AudienceDrivenTranscode{ get; set; }

        /// <summary>
        /// <p>Threshold of the number of viewers for smart bitrate reduction. This parameter is required when AudienceDrivenTranscode = 1.</p><p>Value range: [100, 1000000]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudienceThreshold")]
        public long? AudienceThreshold{ get; set; }

        /// <summary>
        /// <p>Audio sample rate, which controls the audio sampling frequency.</p><p>Unit: Hz</p><p>Only 44100 and 48000 are supported. 0 indicates that this item is not configured.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioSampleRate")]
        public long? AudioSampleRate{ get; set; }

        /// <summary>
        /// <p>Number of audio channels.</p><p>Unit: channel</p><p>1=mono, 2=stereo</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioChannels")]
        public long? AudioChannels{ get; set; }

        /// <summary>
        /// <p>Whether to passthrough SEI information    </p><p>0=No, 1=Yes</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassthroughSEI")]
        public long? PassthroughSEI{ get; set; }

        /// <summary>
        /// <p>Threshold of the duration to stop the stream when no one is watching</p><p>Unit: seconds</p><p>Value range: 15–86400. 0 indicates that this item is not configured. Only standard transcoding and TSC templates are supported. Adaptive bitrate templates do not support the transcoding stop duration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdleStopTime")]
        public long? IdleStopTime{ get; set; }

        /// <summary>
        /// <p>Maximum video bitrate</p><p>Value range: [101, 2000]</p><p>Unit: kbps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxVideoBitrate")]
        public long? MaxVideoBitrate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateName", this.TemplateName);
            this.SetParamSimple(map, prefix + "VideoBitrate", this.VideoBitrate);
            this.SetParamSimple(map, prefix + "Acodec", this.Acodec);
            this.SetParamSimple(map, prefix + "AudioBitrate", this.AudioBitrate);
            this.SetParamSimple(map, prefix + "Vcodec", this.Vcodec);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "NeedVideo", this.NeedVideo);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "NeedAudio", this.NeedAudio);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamSimple(map, prefix + "Fps", this.Fps);
            this.SetParamSimple(map, prefix + "Gop", this.Gop);
            this.SetParamSimple(map, prefix + "Rotate", this.Rotate);
            this.SetParamSimple(map, prefix + "Profile", this.Profile);
            this.SetParamSimple(map, prefix + "BitrateToOrig", this.BitrateToOrig);
            this.SetParamSimple(map, prefix + "HeightToOrig", this.HeightToOrig);
            this.SetParamSimple(map, prefix + "FpsToOrig", this.FpsToOrig);
            this.SetParamSimple(map, prefix + "AiTransCode", this.AiTransCode);
            this.SetParamSimple(map, prefix + "AdaptBitratePercent", this.AdaptBitratePercent);
            this.SetParamSimple(map, prefix + "ShortEdgeAsHeight", this.ShortEdgeAsHeight);
            this.SetParamSimple(map, prefix + "DRMType", this.DRMType);
            this.SetParamSimple(map, prefix + "DRMTracks", this.DRMTracks);
            this.SetParamSimple(map, prefix + "IsAdaptiveBitRate", this.IsAdaptiveBitRate);
            this.SetParamArrayObj(map, prefix + "AdaptiveChildren.", this.AdaptiveChildren);
            this.SetParamSimple(map, prefix + "HlsContainerFormat", this.HlsContainerFormat);
            this.SetParamSimple(map, prefix + "HlsMp4VideoCodecTag", this.HlsMp4VideoCodecTag);
            this.SetParamSimple(map, prefix + "OpenFaceBlur", this.OpenFaceBlur);
            this.SetParamSimple(map, prefix + "Loudness", this.Loudness);
            this.SetParamSimple(map, prefix + "SubtitleTemplateId", this.SubtitleTemplateId);
            this.SetParamSimple(map, prefix + "AudienceDrivenTranscode", this.AudienceDrivenTranscode);
            this.SetParamSimple(map, prefix + "AudienceThreshold", this.AudienceThreshold);
            this.SetParamSimple(map, prefix + "AudioSampleRate", this.AudioSampleRate);
            this.SetParamSimple(map, prefix + "AudioChannels", this.AudioChannels);
            this.SetParamSimple(map, prefix + "PassthroughSEI", this.PassthroughSEI);
            this.SetParamSimple(map, prefix + "IdleStopTime", this.IdleStopTime);
            this.SetParamSimple(map, prefix + "MaxVideoBitrate", this.MaxVideoBitrate);
        }
    }
}

