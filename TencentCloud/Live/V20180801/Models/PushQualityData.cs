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

    public class PushQualityData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The time of the data in the format of “%Y-%m-%d %H:%M:%S.%ms” (accurate to the millisecond).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Time")]
        public string Time{ get; set; }

        /// <summary>
        /// The push domain.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PushDomain")]
        public string PushDomain{ get; set; }

        /// <summary>
        /// The push path.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppName")]
        public string AppName{ get; set; }

        /// <summary>
        /// The IP address of the push client.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientIp")]
        public string ClientIp{ get; set; }

        /// <summary>
        /// The push start time in the format of “%Y-%m-%d %H:%M:%S.%ms” (accurate to the millisecond).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BeginPushTime")]
        public string BeginPushTime{ get; set; }

        /// <summary>
        /// The resolution.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resolution")]
        public string Resolution{ get; set; }

        /// <summary>
        /// The video codec.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VCodec")]
        public string VCodec{ get; set; }

        /// <summary>
        /// The audio codec.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ACodec")]
        public string ACodec{ get; set; }

        /// <summary>
        /// The push sequence number, which uniquely identifies a push.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sequence")]
        public string Sequence{ get; set; }

        /// <summary>
        /// The video frame rate.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoFps")]
        public ulong? VideoFps{ get; set; }

        /// <summary>
        /// The video bitrate (bps).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoRate")]
        public ulong? VideoRate{ get; set; }

        /// <summary>
        /// The audio frame rate.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioFps")]
        public ulong? AudioFps{ get; set; }

        /// <summary>
        /// The audio bitrate (bps).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioRate")]
        public ulong? AudioRate{ get; set; }

        /// <summary>
        /// The local elapsed time (milliseconds). The greater the difference between the local elapsed time and audio/video elapsed time, the poorer the push quality and the more severe the upstream lag.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalTs")]
        public ulong? LocalTs{ get; set; }

        /// <summary>
        /// The video elapsed time (milliseconds).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoTs")]
        public ulong? VideoTs{ get; set; }

        /// <summary>
        /// The audio elapsed time (milliseconds).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioTs")]
        public ulong? AudioTs{ get; set; }

        /// <summary>
        /// The video bitrate (Kbps) in the metadata.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetaVideoRate")]
        public ulong? MetaVideoRate{ get; set; }

        /// <summary>
        /// The audio bitrate (Kbps) in the metadata.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetaAudioRate")]
        public ulong? MetaAudioRate{ get; set; }

        /// <summary>
        /// The frame rate in the metadata.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MateFps")]
        public ulong? MateFps{ get; set; }

        /// <summary>
        /// The push parameter.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StreamParam")]
        public string StreamParam{ get; set; }

        /// <summary>
        /// The bandwidth (Mbps).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bandwidth")]
        public float? Bandwidth{ get; set; }

        /// <summary>
        /// The traffic (MB).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Flux")]
        public float? Flux{ get; set; }

        /// <summary>
        /// The IP address of the push client.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerIp")]
        public string ServerIp{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Time", this.Time);
            this.SetParamSimple(map, prefix + "PushDomain", this.PushDomain);
            this.SetParamSimple(map, prefix + "AppName", this.AppName);
            this.SetParamSimple(map, prefix + "ClientIp", this.ClientIp);
            this.SetParamSimple(map, prefix + "BeginPushTime", this.BeginPushTime);
            this.SetParamSimple(map, prefix + "Resolution", this.Resolution);
            this.SetParamSimple(map, prefix + "VCodec", this.VCodec);
            this.SetParamSimple(map, prefix + "ACodec", this.ACodec);
            this.SetParamSimple(map, prefix + "Sequence", this.Sequence);
            this.SetParamSimple(map, prefix + "VideoFps", this.VideoFps);
            this.SetParamSimple(map, prefix + "VideoRate", this.VideoRate);
            this.SetParamSimple(map, prefix + "AudioFps", this.AudioFps);
            this.SetParamSimple(map, prefix + "AudioRate", this.AudioRate);
            this.SetParamSimple(map, prefix + "LocalTs", this.LocalTs);
            this.SetParamSimple(map, prefix + "VideoTs", this.VideoTs);
            this.SetParamSimple(map, prefix + "AudioTs", this.AudioTs);
            this.SetParamSimple(map, prefix + "MetaVideoRate", this.MetaVideoRate);
            this.SetParamSimple(map, prefix + "MetaAudioRate", this.MetaAudioRate);
            this.SetParamSimple(map, prefix + "MateFps", this.MateFps);
            this.SetParamSimple(map, prefix + "StreamParam", this.StreamParam);
            this.SetParamSimple(map, prefix + "Bandwidth", this.Bandwidth);
            this.SetParamSimple(map, prefix + "Flux", this.Flux);
            this.SetParamSimple(map, prefix + "ServerIp", this.ServerIp);
        }
    }
}

