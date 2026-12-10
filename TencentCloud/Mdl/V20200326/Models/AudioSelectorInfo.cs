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

namespace TencentCloud.Mdl.V20200326.Models
{
    using System.Collections.Generic;

    public class AudioSelectorInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Audio name, which can contain 1-32 letters, digits, and underscores.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Audio `Pid` selection.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioPidSelection")]
        public AudioPidSelectionInfo AudioPidSelection{ get; set; }

        /// <summary>
        /// Audio input type. Value range: 'PID_SELECTOR' | 'TRACK_SELECTOR'. Default value: PID_SELECTOR.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioSelectorType")]
        public string AudioSelectorType{ get; set; }

        /// <summary>
        /// AudioTrack configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioTrackSelection")]
        public InputTracks AudioTrackSelection{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamObj(map, prefix + "AudioPidSelection.", this.AudioPidSelection);
            this.SetParamSimple(map, prefix + "AudioSelectorType", this.AudioSelectorType);
            this.SetParamObj(map, prefix + "AudioTrackSelection.", this.AudioTrackSelection);
        }
    }
}

