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

    public class ComposeAudioStream : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The codec of the audio stream. Valid values:
        /// <li>`AAC`: AAC (default), which is used for the MP4 container. </li>
        /// <li>`MP3`: MP3 codec, which is used for the MP3 container. </li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Codec")]
        public string Codec{ get; set; }

        /// <summary>
        /// The sample rate (Hz) of the audio stream.
        /// <li>16000 (default)</li>
        /// <li>32000</li>
        /// <li>44100</li>
        /// <li>48000</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SampleRate")]
        public long? SampleRate{ get; set; }

        /// <summary>
        /// The number of sound channels. Valid values:
        /// u200c<li>`1`: Mono. </li>
        /// <li>`2`: Dual (default). </li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioChannel")]
        public long? AudioChannel{ get; set; }

        /// <summary>
        /// Reference bitrate, in kbps. Value range: 26-10000.
        /// If set, the encoder will try to encode at this bitrate.
        /// If not set, the service will automatically adopt a suitable bitrate based on audio parameters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bitrate")]
        public long? Bitrate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Codec", this.Codec);
            this.SetParamSimple(map, prefix + "SampleRate", this.SampleRate);
            this.SetParamSimple(map, prefix + "AudioChannel", this.AudioChannel);
            this.SetParamSimple(map, prefix + "Bitrate", this.Bitrate);
        }
    }
}

