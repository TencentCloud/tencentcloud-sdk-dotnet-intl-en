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

    public class AudioVolumeParam : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Whether to mute. Valid values: 0 and 1.
        /// <li>0: Not muted.</li>
        /// <li>1: Muted.</li>
        /// Default value: 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mute")]
        public long? Mute{ get; set; }

        /// <summary>
        /// Audio gain. Valid range: 0–10.
        /// <li>Greater than 1: Increase the volume.</li>
        /// <li>Less than 1: Decrease the volume.</li>
        /// <li>0 and 1: No change.</li>
        /// Default value: 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gain")]
        public float? Gain{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Mute", this.Mute);
            this.SetParamSimple(map, prefix + "Gain", this.Gain);
        }
    }
}

