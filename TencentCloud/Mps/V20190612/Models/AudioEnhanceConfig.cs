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

    public class AudioEnhanceConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Audio noise reduction configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Denoise")]
        public AudioDenoiseConfig Denoise{ get; set; }

        /// <summary>
        /// <p>Audio separation configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Separate")]
        public AudioSeparateConfig Separate{ get; set; }

        /// <summary>
        /// <p>Volume equalization configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeBalance")]
        public VolumeBalanceConfig VolumeBalance{ get; set; }

        /// <summary>
        /// <p>Audio improvement configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Beautify")]
        public AudioBeautifyConfig Beautify{ get; set; }

        /// <summary>
        /// <p>Audio enhancement edit.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioEnhanceEdit")]
        public AudioEnhanceEditConfig AudioEnhanceEdit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Denoise.", this.Denoise);
            this.SetParamObj(map, prefix + "Separate.", this.Separate);
            this.SetParamObj(map, prefix + "VolumeBalance.", this.VolumeBalance);
            this.SetParamObj(map, prefix + "Beautify.", this.Beautify);
            this.SetParamObj(map, prefix + "AudioEnhanceEdit.", this.AudioEnhanceEdit);
        }
    }
}

